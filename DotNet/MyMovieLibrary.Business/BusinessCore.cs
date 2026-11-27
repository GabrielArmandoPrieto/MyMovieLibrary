using Azure.Storage.Blobs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MyMovieLibrary.Business.Api.Hubs;
using MyMovieLibrary.Business.Entities;
using MyMovieLibrary.Business.Entities.Core;
using MyMovieLibrary.Business.Entities.System;
using MyMovieLibrary.Business.Queue;
using MyMovieLibrary.Common;
using MyMovieLibrary.Common.DTOs;
using MyMovieLibrary.Tmdb;
using MyMovieLibrary.Tmdb.DTOs;
using SixLabors.ImageSharp.Formats.Webp;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Transactions;
using static MyMovieLibrary.Tmdb.APICore;

namespace MyMovieLibrary.Business;

/**
 TODO:
- Include a scheduled job that checks all deaths reported in the last 6 months and updates matching records...
 */

/// <summary>
/// Identifies the type and target storage folder of a media image asset.
/// </summary>
public enum ImageType
{
    Movie,
    MovieBackdrop,
    MoviePoster,
    TvSerie,
    TvSerieBackdrop,
    TvSerieSeason,
    TvSerieEpisode,
    Person,
}

/**
 TODO Infra: Configure UptimeRobot/Cron-Job keep-alive pings for SmarterASP.net and send an email notification when the 4:00 AM job finishes.
 */
/// <summary>
/// Core ingestion, synchronization, and media asset processing engine for movies, TV series, seasons, episodes, and cast/crew.
/// </summary>
public class BusinessCore
{
    #region [ Constructor ]
    /// <summary>
    /// Initializes a new instance of <see cref="BusinessCore"/> with its database contexts, external provider, queue, and storage dependencies.
    /// </summary>
    public BusinessCore(
        CoreContext coreContext,
        IApiProvider apiProvider,
        IQueueManager queueManager,
        ImageDownloader imgDownloader,
        AzureBlobStorageService azureStorage,
        SystemCore systemCore,
        SystemContext systemContext,
        IHubContext<MediaQueueHub>? hubContext = null)
    {
        CoreContext = coreContext;
        ApiProvider = apiProvider;
        _queueManager = queueManager;
        ImgDownloader = imgDownloader;
        _azureStorage = azureStorage;
        SystemContext = systemContext;
        SystemCore = systemCore;
        _hubContext = hubContext;
    }
    #endregion

    #region [ Properties ]
    private AzureBlobStorageService _azureStorage { get; }
    private CoreContext CoreContext { get; }
    private SystemContext SystemContext { get; }
    private SystemCore SystemCore { get; }
    private IApiProvider ApiProvider { get; }
    private IQueueManager _queueManager { get; }
    private ImageDownloader ImgDownloader { get; }
    private IHubContext<MediaQueueHub>? _hubContext { get; }

    /// <summary>
    /// Gets all supported secondary languages excluding English (<see cref="Common.Languages.en"/>).
    /// </summary>
    private IEnumerable<Languages> ExtraLanguages
    {
        get
        {
            return Enum.GetValues<Languages>().Where(n => n != Common.Languages.en);
        }
    }
    #endregion

    #region [ EnqueueMedia ]
    /// <summary>
    /// Represents the outcome of attempting to enqueue a media entity for ingestion.
    /// </summary>
    public enum EnqueueMediaResult
    {
        Success,
        IdRequired,
        Wait24HoursToTryAgain,
        AlreadyPosted
    }

    /// <summary>
    /// Validates and enqueues a media item (<paramref name="id"/> and <paramref name="type"/>) for background metadata and asset processing.
    /// </summary>
    public async Task<EnqueueMediaResult> EnqueueMedia(string id, MediaTypes type)
    {
        if (id.IsNullOrEmpty()) return EnqueueMediaResult.IdRequired;
        if (SystemCore.GetFutureTasks().FirstOrDefault(n => n.MediaId == id && n.MediaType == type) != null)
        {
            return EnqueueMediaResult.AlreadyPosted;
        }
        {
            // Resolve the local entity ID if already present in CoreContext to enforce the 24-hour re-queue cooldown
            int? IdLocalEntityId = type switch
            {
                MediaTypes.movie => await CoreContext.Movies
                    .Where(ApiProvider.GetCriteria(id))
                    .Select(n => ((Entities.Core.Movie)n).IdMovie)
                    .FirstOrDefaultAsync(),
                MediaTypes.tv => await CoreContext.TvSeries
                    .Where(ApiProvider.GetCriteria(id))
                    .Select(n => ((Entities.Core.TvSeries)n).IdTvSerie)
                    .FirstOrDefaultAsync(),
                MediaTypes.person => await CoreContext.CastAndCrews
                    .Where(ApiProvider.GetCriteria(id))
                    .Select(n => ((Entities.Core.CastAndCrew)n).IdCastAndCrew)
                    .FirstOrDefaultAsync(),
                _ => null
            };

            if (IdLocalEntityId.HasValue)
            {
                var TaskFound = await SystemContext.MediaTasks
                    .Where(n => n.EntityId == IdLocalEntityId.Value && n.MediaType == (byte)type)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                if (TaskFound != null && (DateTime.UtcNow - TaskFound.PostedOn).TotalHours < 24)
                {
                    return EnqueueMediaResult.Wait24HoursToTryAgain;
                }
            }
        }

        #region [ EnqueueMediaWorker ]
        // Fetches localized titles across all configured languages and writes the media processing task to the queue
        var EnqueueMediaWorker = async (string id, MediaTypes type) =>
        {
            var enqueue = async (Func<Languages, Task<IEnqueue>> callback) =>
            {
                var ExtraLanguages = Enum.GetValues<Languages>().Where(n => n != Languages.en);
                var mediaEN = await callback(Languages.en);
                Dictionary<Languages, string> mediaTitle = new(await Task.WhenAll(ExtraLanguages.Select(async language =>
                {
                    var x = await callback(language);
                    return new KeyValuePair<Languages, string>(language, x!.DisplayTitle);
                })))
            {
                { Languages.en, mediaEN.DisplayTitle }
            };

                Console.WriteLine($"Enqueued {id}-{mediaTitle[Languages.en]}");
                await _queueManager.WriteTaskAsync(new ProcessingTaskMedia(Guid.NewGuid(), id, mediaTitle, mediaEN?.Poster?.Small, type, DateTime.UtcNow, null), false);
            };

            switch (type)
            {
                case MediaTypes.movie:
                    await enqueue(async (language) => await ApiProvider.MovieDetails(id, language));
                    break;

                case MediaTypes.tv:
                    await enqueue(async (language) => await ApiProvider.TvShowDetails(id, language));
                    break;

                case MediaTypes.person:
                    await enqueue(async (language) => await ApiProvider.PersonDetails(id, language));
                    break;

                default: throw new Exception($"Invalid type: {type.ToString()}");
            }
        };
        #endregion

        await _queueManager.WriteTaskAsync(new ProcessingTaskMedia(Guid.NewGuid(), id, null, null, type, DateTime.UtcNow, async (p, ct) =>
        {
            await EnqueueMediaWorker(p.MediaId!, p.MediaType);
            return 1;
        }), true);
        return EnqueueMediaResult.Success;
    }
    #endregion

    #region [ ProcessMediaTask ]
    /// <summary>
    /// Executes the full ingestion pipeline for a queued <see cref="ProcessingTaskMedia"/> item, including metadata, credits, localization, and image downloads.
    /// </summary>
    public async Task ProcessMediaTask(ProcessingTaskMedia task, ProcessMediaTaskBaseTables tables, CancellationToken ct)
    {
        await CheckForPendingDownloads(ct);
        await SystemContext.SaveChangesAsync(ct);
        List<Func<Task>> downloadImgCallback = new();

        #region [ ExecuteCodeInsideTransaction ]
        // Opens a database connection and runs the async handler within a CoreContext transaction
        var ExecuteCodeInsideTransaction = async (Func<Task<int>> handler) =>
        {
            await CoreContext.Database.OpenConnectionAsync(ct);

            using (var transactionCore = await CoreContext.Database.BeginTransactionAsync(ct))
            {
                try
                {
                    await handler();

                    await transactionCore.CommitAsync(ct);
                }
                catch
                {
                    await transactionCore.RollbackAsync(ct);
                    throw;
                }
                finally
                {
                    await CoreContext.Database.CloseConnectionAsync();
                }
            }
        };
        #endregion

        #region [ CheckCastAndCrew ]
        // Ensures all referenced cast/crew external IDs exist in CoreContext and queues profile image downloads
        var CheckCastAndCrew = async (string[] ids0, bool alreadyInTransaction = false) =>
        {
            var ids = ids0.Where(n => !string.IsNullOrEmpty(n) && n != "0").ToArray();

            #region [ GetCastAndCrewOnDB ]
            var GetCastAndCrewOnDB = () => (from c in CoreContext.CastAndCrews.Where(ApiProvider.GetCriteria(ids))
                                            select new
                                            {
                                                externalId = ApiProvider.GetExternalId(c),
                                                CastAndCrew = c as Entities.Core.CastAndCrew
                                            }).ToList();
            #endregion

            #region [ Code ]
            {
                var ItemsOnDB = GetCastAndCrewOnDB().ToArray();
                var code = async () =>
                {
                    var ItemsToInsert = await Task.WhenAll(ids.Except(ItemsOnDB.Select(n => n.externalId)).Select(async id =>
                    {
                        var x = await ApiProvider.PersonDetails(id);
                        if (x == null) { throw new Exception($"Invalid returning Value from API - PersonDetails:{id}"); }
                        var links = await ApiProvider.PersonDetailsExternalLinks(id);
                        var Db = new Entities.Core.CastAndCrew
                        {
                            Name = x.DisplayName,
                            Biography = String.IsNullOrEmpty(x.Biography) ? null : x.Biography,
                            Birthday = x.Birthday,
                            Deathday = x.Deathday,
                            IdGender = (byte)x.Gender,
                            PlaceOfBirth = x.PlaceOfBirth,
                            Popularity = x.Popularity,
                            ProfileImg = x.Profile != null
                        };

                        ApiProvider.SetExternalId(Db, id);
                        if (links != null) ApiProvider.SetExternalIds(Db, links);
                        return new
                        {
                            Id = id,
                            img = x!.Profile,
                            Db
                        };
                    }).ToArray());

                    if (ItemsToInsert.Length > 0)
                    {
                        CoreContext.CastAndCrews.AddRange(ItemsToInsert.Select(n => n.Db));
                        await CoreContext.SaveChangesAsync(ct);

                        downloadImgCallback.Add(async () =>
                        {
                            var semaphore = new SemaphoreSlim(10);
                            var pendings = ItemsToInsert.Where(n => n.Db.ProfileImg).Select(async item =>
                            {
                                await semaphore.WaitAsync();

                                try
                                {
                                    await DownloadImg(item.Id, ImageType.Person, item.Db, item.img!, ct);
                                }

                                finally
                                {
                                    semaphore.Release();
                                }
                            });

                            await Task.WhenAll(pendings);
                        });

                        foreach (var language in ExtraLanguages)
                        {
                            var x = await Task.WhenAll(ItemsToInsert
                                .Select(async n => new { n.Db.IdCastAndCrew, Db = await ApiProvider.PersonDetails(n.Id, language) }));

                            var ItemsToInsertByLanguage = x
                                .Where(n => n.Db != null)
                                .Where(n => !string.IsNullOrEmpty(n.Db!.Biography))
                                .Select(n => new CastAndCrewSpecsByLanguage
                                {
                                    IdCastAndCrew = n.IdCastAndCrew,
                                    IdLanguage = (byte)language,
                                    Biography = n.Db!.Biography
                                }).ToArray();

                            if (ItemsToInsertByLanguage.Length > 0)
                            {
                                CoreContext.CastAndCrewSpecsByLanguages.AddRange(ItemsToInsertByLanguage);
                            }
                        }
                        await CoreContext.SaveChangesAsync(ct);
                    }

                    return 1;
                };

                if (!alreadyInTransaction)
                {
                    await ExecuteCodeInsideTransaction(code);
                }
                else
                {
                    await code();
                }
            }
            #endregion

            return GetCastAndCrewOnDB();
        };
        #endregion

        #region [ Botar ]
        #region [ For All Mankind ]
        {
            //var Temporada = 4;
            ////var x = await ApiProvider.Search("for all mankind", Languages.es);
            //var y = await ApiProvider.TvShowSeasonDetails("87917", Temporada, Languages.es);
            //var Episodios = y!.Episodes.Select(n => n.Name).Aggregate((c, n) => $"{c}{Environment.NewLine}{n}");
        }
        #endregion
        #endregion

        #region [ GetDepartmentsBasedOn ]
        // Ensures crew departments exist in CoreContext and returns the matching Department entities
        var GetDepartmentsBasedOn = async (IEnumerable<ICrewItem> crew) =>
        {
            {
                var Departments = CoreContext.Departments.ToArray();
                var DepartmentsToInsert = crew.Select(n => n.EffectiveDepartment)
                    .Except(Departments.Select(n => n.Department1), new EqualComparer_String_OrdinalIgnoreCase())
                    .Select(n => new Entities.Core.Department
                    {
                        Department1 = n
                    })
                    .ToArray();

                if (DepartmentsToInsert.Length > 0)
                {
                    CoreContext.Departments.AddRange(DepartmentsToInsert);
                    await CoreContext.SaveChangesAsync();
                }
            }

            var departments = crew.Select(n => n.EffectiveDepartment).ToArray();
            return CoreContext.Departments.Where(n => departments.Contains(n.Department1)).ToArray();
        };
        #endregion

        #region [ UpdatePercentage ]
        // Updates task progress and broadcasts real-time updates to SignalR clients
        Action<decimal> UpdatePercentage = progress =>
        {
            task.Progress = progress;
            Console.WriteLine($"{task.Progress} - {task.Step}");

            // Emit task progress update to all connected SignalR clients in real time
            if (_hubContext != null)
            {
                _hubContext.Clients.All.SendAsync("TaskProgressUpdated", task, cancellationToken: ct);
            }
        };
        #endregion

        #region [ CrawlMovie ]
        // Fetches movie metadata, credits, and localized specs, then inserts or updates the movie record
        var CrawlMovie = async () =>
        {
            var MediaInfo = await ApiProvider.MovieDetails(task.MediaId!);

            if (MediaInfo != null)
            {
                var Credits = await ApiProvider.MovieCredits(task.MediaId!);
                var CastAndCrewRef = await CheckCastAndCrew(Credits!.GetIDs());
                var MovieDepartments = await GetDepartmentsBasedOn(Credits!.crew);
                var UpdateMediaImages = (Entities.Core.Movie movie) =>
                {
                    downloadImgCallback.Add(async () =>
                    {
                        if (MediaInfo.Backdrop != null)
                        {
                            await DownloadImg(MediaInfo.Id, ImageType.MovieBackdrop, movie, MediaInfo.Backdrop, ct);
                        }

                        if (MediaInfo.Poster != null)
                        {
                            await DownloadImg(MediaInfo.Id, ImageType.MoviePoster, movie, MediaInfo.Poster, ct);
                        }
                    });
                };

                UpdatePercentage(.4m);

                await ExecuteCodeInsideTransaction(async () =>
                {
                    //----------------------------------------------------------------------------------
                    // Already Exist??? 
                    //----------------------------------------------------------------------------------
                    var InfoDB = CoreContext.Movies
                        .Include(m => m.MoviesSpecsByLanguages)
                        .Where(ApiProvider.GetCriteria(MediaInfo.Id)).Select(n => n as Entities.Core.Movie).FirstOrDefault();
                    if (InfoDB != null)
                    {
                        #region [ Update Info ]
                        InfoDB.Title = MediaInfo.DisplayTitle;
                        InfoDB.Overview = MediaInfo.Overview;
                        InfoDB.BackdropImg = MediaInfo.Backdrop != null;
                        InfoDB.PosterImg = MediaInfo.Poster != null;
                        InfoDB.Budget = MediaInfo.Budget;
                        InfoDB.Revenue = MediaInfo.Revenue;
                        InfoDB.Runtime = (short)(MediaInfo.RuntimeMinutes ?? 0);
                        InfoDB.ReleaseDate = MediaInfo.ReleaseDate ?? DateOnly.MinValue;

                        {
                            var MovieExtraSpecsDB = InfoDB.MoviesSpecsByLanguages.ToArray();

                            var MovieExtraSpecsToInsert = (await Task.WhenAll(ExtraLanguages
                                .Where(l => !MovieExtraSpecsDB.Select(x => (Languages)x.IdLanguage).Contains(l))
                                .Select(async language =>
                                {
                                    var x = await ApiProvider.MovieDetails(task.MediaId!, language);
                                    return new MoviesSpecsByLanguage
                                    {
                                        IdMovie = InfoDB.IdMovie,
                                        Title = x!.DisplayTitle,
                                        Overview = x!.Overview,
                                        IdLanguage = (byte)language
                                    };
                                })))
                                .Where(n => !string.IsNullOrEmpty(n.Title) || !string.IsNullOrEmpty(n.Overview))
                                .ToArray();

                            if (MovieExtraSpecsToInsert.Length > 0) CoreContext.MoviesSpecsByLanguages.AddRange(MovieExtraSpecsToInsert);

                            var MovieExtraSpecsToUpdate = (await Task.WhenAll(
                                (from l in ExtraLanguages
                                 join d in MovieExtraSpecsDB on l equals (Languages)d.IdLanguage
                                 select new
                                 {
                                     language = l,
                                     Db = d
                                 })
                                .Select(async a =>
                                {
                                    return new
                                    {
                                        Api = await ApiProvider.MovieDetails(task.MediaId!, a.language),
                                        a.Db
                                    };
                                })))
                                .Where(n => n.Db.Title != n.Api!.DisplayTitle || n.Db.Overview != n.Api!.Overview)
                                .ToArray();

                            if (MovieExtraSpecsToUpdate.Length > 0)
                            {
                                MovieExtraSpecsToUpdate.ToList().ForEach(n =>
                                {
                                    n.Db.Title = n.Api!.DisplayTitle ?? n.Db.Title;
                                    n.Db.Overview = n.Api.Overview ?? n.Db.Overview;
                                });
                            }
                        }

                        UpdatePercentage(.8m);
                        await CoreContext.SaveChangesAsync(ct);
                        UpdateMediaImages(InfoDB);
                        task.EntityId = InfoDB.IdMovie;
                        #endregion
                    }
                    else
                    {
                        #region [ Create ]
                        {
                            Entities.Core.Movie MyMovie = new()
                            {
                                Title = MediaInfo.DisplayTitle,
                                Overview = MediaInfo.Overview,
                                BackdropImg = MediaInfo.Backdrop != null,
                                PosterImg = MediaInfo.Poster != null,
                                Budget = MediaInfo.Budget,
                                Revenue = MediaInfo.Revenue,
                                Runtime = (short)(MediaInfo.RuntimeMinutes ?? 0),
                                ReleaseDate = MediaInfo.ReleaseDate ?? DateOnly.MinValue,
                            };
                            ApiProvider.SetExternalId(MyMovie, MediaInfo.Id);
                            var links = await ApiProvider.MovieExternalLinks(MediaInfo.Id);
                            if (links != null) ApiProvider.SetExternalIds(MyMovie, links!);

                            if (MediaInfo.OriginCountries.Count() > 0)
                            {
                                MyMovie.IdCountries = CoreContext.Countries.Where(n => MediaInfo.OriginCountries.Contains(n.Iso31661)).ToArray();
                            }

                            if (MediaInfo.Genres.Count() > 0)
                            {
                                var IdGenres = CoreContext.Genres.Where(ApiProvider.GetCriteria(MediaInfo.Genres.ToArray())).Select(n => (n as Entities.Core.Genre)!).ToArray();
                                MyMovie.IdGenres = IdGenres;
                            }

                            CoreContext.Movies.Add(MyMovie);
                            await CoreContext.SaveChangesAsync(ct);
                            UpdatePercentage(.3m);

                            if (Credits != null)
                            {
                                var CastToInsert = (from cast in Credits.Cast
                                                    join d in CastAndCrewRef on cast.Id equals d.externalId
                                                    select new MoviesCast
                                                    {
                                                        Character = cast.Character,
                                                        IdMovie = MyMovie.IdMovie,
                                                        IdCastAndCrew = d.CastAndCrew.IdCastAndCrew
                                                    }).Distinct(new EqualComparer_Cast()).Select(n => (MoviesCast)n)
                                                    .ToArray();

                                var CrewToInsert = (from crew in Credits.crew
                                                    join d in CastAndCrewRef on crew.Id equals d.externalId
                                                    join dep in MovieDepartments on crew.EffectiveDepartment equals dep.Department1
                                                    select new MoviesCrew
                                                    {
                                                        IdMovie = MyMovie.IdMovie,
                                                        IdCastAndCrew = d.CastAndCrew.IdCastAndCrew,
                                                        IdDepartment = dep.IdDepartment
                                                    }).Distinct(new EqualComparer_Crew()).Select(n => (MoviesCrew)n)
                                                    .ToArray();

                                if (CastToInsert.Length > 0) CoreContext.MoviesCasts.AddRange(CastToInsert);
                                if (CrewToInsert.Length > 0) CoreContext.MoviesCrews.AddRange(CrewToInsert);
                            }
                            UpdatePercentage(.5m);

                            var MovieExtraSpecs = (await Task.WhenAll(ExtraLanguages
                                .Select(async language =>
                                {
                                    var x = await ApiProvider.MovieDetails(task.MediaId!, language);
                                    return new MoviesSpecsByLanguage
                                    {
                                        IdMovie = MyMovie.IdMovie,
                                        IdLanguage = (byte)language,
                                        Title = x!.DisplayTitle,
                                        Overview = x!.Overview
                                    };
                                })))
                                .Where(n => !string.IsNullOrEmpty(n.Title) || !string.IsNullOrEmpty(n.Overview))
                                .ToArray();

                            if (MovieExtraSpecs.Length > 0) CoreContext.MoviesSpecsByLanguages.AddRange(MovieExtraSpecs);
                            await CoreContext.SaveChangesAsync(ct);
                            UpdateMediaImages(MyMovie);
                            task.EntityId = MyMovie.IdMovie;
                            UpdatePercentage(.8m);
                        }
                        #endregion
                    }

                    return 1;
                });
            }
        };
        #endregion

        #region [ CrawlTvSerie ]
        // Fetches TV show metadata, credits, localized specs, seasons, and episodes
        var CrawlTvSerie = async () =>
        {
            var MediaInfo = await ApiProvider.TvShowDetails(task.MediaId!);
            if (MediaInfo != null)
            {
                var Credits = await ApiProvider.TvShowCredits(task.MediaId!);
                var CastAndCrewRef = await CheckCastAndCrew(Credits!.GetIDs());
                var TvSerieDepartments = await GetDepartmentsBasedOn(Credits!.crew);
                UpdatePercentage(.3m);

                #region [ ProcessSeasons ]
                // Synchronizes seasons, episodes, localized specs, and episode cast/crew for a TV series
                var ProcessSeasons = async (Entities.Core.TvSeries item) =>
                {
                    task.Step = ProcessingTaskMediaStep.Seasons;
                    UpdatePercentage(.4m);

                    #region [ GetAPISeasons ]
                    // Retrieves season details from the API and tags guest stars with season/episode numbers
                    var GetAPISeasons = async (Languages language = Languages.en) =>
                    {
                        #region [ UpdatePercentChunks ]
                        var UpdatePercentChunks = (Languages language) =>
                        {
                            if (language == Languages.en && item.NumberOfSeasons.HasValue)
                            {
                                var chunks = (0.1m / item.NumberOfSeasons.Value);
                                UpdatePercentage(task.Progress + chunks);
                            }
                        };
                        #endregion

                        List<ITvSeasonDetails> arr = new();
                        for (int s = 0; s < item.NumberOfSeasons; s++)
                        {
                            var MySeason = await ApiProvider.TvShowSeasonDetails(task.MediaId!, s + 1, language);
                            if (MySeason != null) arr.Add(MySeason);
                            UpdatePercentChunks(language);
                        }

                        byte Season = 1;
                        var MySeasons = arr.Select(n => new
                        {
                            Season = Season++,
                            Api = n
                        }).ToArray();

                        MySeasons.ToList().ForEach(s =>
                        {
                            s.Api.Episodes.ToList().ForEach(n =>
                            {
                                n.GuestStars.ToList().ForEach(x =>
                                {
                                    x.internalSeason = s.Season;
                                    x.internalEpisode = (short)n.EpisodeNumber;
                                });
                            });
                        });

                        return MySeasons;
                    };
                    #endregion

                    var MySeasonsAPI = await GetAPISeasons();
                    var getSeasonsDB = () => CoreContext.TvSeriesSeasons
                        .Include(n => n.TvSeriesEpisodes)
                        .Where(n => n.IdTvSerie == item.IdTvSerie).ToList();

                    var MySeasonsDb = getSeasonsDB();
                    var SeasonsToInsert = (from api in MySeasonsAPI
                                           join p in MySeasonsAPI.Select(n => n.Season).Except(MySeasonsDb.Select(n => n.Season)) on api.Season equals p
                                           select new
                                           {
                                               img = api.Api.Poster,
                                               api.Api,
                                               Db = new Entities.Core.TvSeriesSeason
                                               {
                                                   IdTvSerie = item.IdTvSerie,
                                                   Season = api.Season,
                                                   Title = api.Api.Title!,
                                                   Overview = api.Api.Overview!,
                                                   AirDate = api.Api.AirDate ?? DateOnly.MinValue,
                                                   PosterImg = api.Api.Poster != null
                                               }
                                           }).ToArray();

                    var SeasonsToUpdate = (from api in MySeasonsAPI
                                           join db in MySeasonsDb on api.Season equals db.Season
                                           where api.Api.Overview != db.Overview || api.Api.Title != db.Title || !db.PosterImg || db.AirDate == DateOnly.MinValue
                                           select new
                                           {
                                               api,
                                               db
                                           }).ToArray();

                    if (SeasonsToUpdate.Length > 0)
                    {
                        foreach (var season in SeasonsToUpdate)
                        {
                            season.db.Title = season.api.Api.Title!;
                            season.db.Overview = season.api.Api.Overview ?? "";
                            season.db.AirDate = season.api.Api.AirDate ?? DateOnly.MinValue;
                            var hadPoster = season.db.PosterImg;
                            season.db.PosterImg = season.api.Api.Poster != null;

                            if (!hadPoster && season.db.PosterImg)
                            {
                                downloadImgCallback.Add(async () =>
                                {
                                    await DownloadImg(season.api.Api.Id, ImageType.TvSerieSeason, season.db, season.api.Api.Poster!, ct);
                                });
                            }
                        }
                    }

                    if (SeasonsToInsert.Length > 0)
                    {
                        CoreContext.TvSeriesSeasons.AddRange(SeasonsToInsert.Select(n => n.Db));
                        await CoreContext.SaveChangesAsync(ct);

                        var SeasonsToInsertByLanguage = (await Task.WhenAll(SeasonsToInsert.SelectMany(n => ExtraLanguages.Select(async language =>
                        {
                            var api = await ApiProvider.TvShowSeasonDetails(task.MediaId!, n.Db.Season, language);
                            return new Entities.Core.TvSeriesSeasonSpecsByLanguage
                            {
                                IdTvSerieSeason = n.Db.IdTvSerieSeason,
                                IdLanguage = (byte)language,
                                Title = api!.Title,
                                Overview = api!.Overview
                            };
                        }))))
                        .Where(n => !string.IsNullOrEmpty(n.Title) || !string.IsNullOrEmpty(n.Overview))
                        .ToArray();

                        CoreContext.TvSeriesSeasonSpecsByLanguages.AddRange(SeasonsToInsertByLanguage);
                        await CoreContext.SaveChangesAsync(ct);

                        downloadImgCallback.Add(async () =>
                        {
                            var semaphore = new SemaphoreSlim(10);
                            var pendings = SeasonsToInsert.Where(n => n.Api.Poster != null).Select(async seasonCreated =>
                            {
                                await semaphore.WaitAsync();

                                try
                                {
                                    await DownloadImg(seasonCreated.Api.Id, ImageType.TvSerieSeason, seasonCreated.Db, seasonCreated.Api.Poster!, ct);
                                }


                                finally
                                {
                                    semaphore.Release();
                                }
                            });

                            await Task.WhenAll(pendings);
                        });

                        MySeasonsDb = getSeasonsDB();
                        UpdatePercentage(.6m);
                    }
                    else
                    {
                        UpdatePercentage(.6m);
                    }

                    #region [ Episodes ]
                    {
                        var MyEpisodeIdsAPI = MySeasonsAPI.SelectMany(n => n.Api.Episodes.Select(n1 => n1.Id)).ToArray();
                        var TvSerieEpisodesCore = CoreContext.TvSeriesEpisodes.Where(ApiProvider.GetCriteria(MyEpisodeIdsAPI)).Select(n => new {
                            IdOnExternal = ApiProvider.GetExternalId(n),
                            episodeRef = n as TvSeriesEpisode
                        }).ToList();

                        var IdsOnExternal = TvSerieEpisodesCore.Select(n => n.IdOnExternal);
                        var EpisodesToInsert = (from episodeId in MySeasonsAPI.SelectMany(n => n.Api.Episodes.Select(n1 => n1.Id)).Except(IdsOnExternal)
                                                join api2 in MySeasonsAPI.SelectMany(n => n.Api.Episodes.Select(n1 => new { n.Season, Episode = n1 })) on episodeId equals api2.Episode.Id
                                                join Db in MySeasonsDb on api2.Season equals Db.Season
                                                select new
                                                {
                                                    api2.Season,
                                                    IdExternal = episodeId,
                                                    img = api2.Episode.Still,
                                                    Db = new Entities.Core.TvSeriesEpisode
                                                    {
                                                        IdTvSerieSeason = Db.IdTvSerieSeason,
                                                        Episode = (short)api2.Episode.EpisodeNumber,
                                                        Title = api2.Episode.Name,
                                                        Overview = api2.Episode.Overview,
                                                        AirDate = api2.Episode.AirDate,
                                                        EpisodeImg = api2.Episode.Still != null,
                                                        RunTime = (short?)api2.Episode.Runtime
                                                    }
                                                })
                                                .Where(n => n.Db.Episode > 0)
                                                .ToArray();

                        var EpisodesToUpdate = (from episodeId in MySeasonsAPI.SelectMany(n => n.Api.Episodes.Select(n1 => n1.Id))
                                                join core in TvSerieEpisodesCore on episodeId equals core.IdOnExternal
                                                join api2 in MySeasonsAPI.SelectMany(n => n.Api.Episodes.Select(n1 => new { n.Season, Episode = n1 })) on episodeId equals api2.Episode.Id
                                                join Db in MySeasonsDb on api2.Season equals Db.Season
                                                where api2.Episode.Name != core.episodeRef.Title
                                                    || api2.Episode.Overview != core.episodeRef.Overview
                                                    || (!core.episodeRef.EpisodeImg && api2.Episode.Still != null)
                                                select new
                                                {
                                                    core = core.episodeRef,
                                                    api2
                                                }).ToArray();



                        #region [ UpdatePercentChunks ]
                        var UpdatePercentChunks = () =>
                        {
                            if (EpisodesToInsert.Length > 0)
                            {
                                var chunks = (0.1m / EpisodesToInsert.Length);
                                UpdatePercentage(task.Progress + chunks);
                            }
                        };
                        #endregion


                        foreach (var episodeToInsert in EpisodesToInsert)
                        {
                            ApiProvider.SetExternalId(episodeToInsert.Db, episodeToInsert.IdExternal);
                            var links = await ApiProvider.TvShowEpisodeExternalLinks(MediaInfo.Id, episodeToInsert.Season, episodeToInsert.Db.Episode);
                            UpdatePercentChunks();
                            if (links != null)
                            {
                                ApiProvider.SetExternalIds(episodeToInsert.Db, links!);
                            }
                        }

                        foreach (var episodeToUpdate in EpisodesToUpdate)
                        {
                            episodeToUpdate.core.Title = episodeToUpdate.api2.Episode.Name;
                            episodeToUpdate.core.Overview = episodeToUpdate.api2.Episode.Overview;
                            episodeToUpdate.core.RunTime = (short?)episodeToUpdate.api2.Episode.Runtime;

                            if (!episodeToUpdate.core.EpisodeImg && episodeToUpdate.api2.Episode.Still != null)
                            {
                                episodeToUpdate.core.EpisodeImg = true;
                                downloadImgCallback.Add(async () =>
                                {
                                    await DownloadImg(episodeToUpdate.api2.Episode.Id, ImageType.TvSerieEpisode, episodeToUpdate.core, episodeToUpdate.api2.Episode.Still, ct);
                                });
                            }
                        }

                        CoreContext.TvSeriesEpisodes.AddRange(EpisodesToInsert.Select(n => n.Db));
                        await CoreContext.SaveChangesAsync(ct);

                        downloadImgCallback.Add(async () =>
                        {
                            var semaphore = new SemaphoreSlim(10);
                            var pendings = EpisodesToInsert.Select(async img =>
                            {
                                await semaphore.WaitAsync();

                                try
                                {
                                    await DownloadImg(img.IdExternal, ImageType.TvSerieEpisode, img.Db, img.img, ct);
                                }

                                finally
                                {
                                    semaphore.Release();
                                }
                            });

                            await Task.WhenAll(pendings);
                        });


                        // Fetches localized episode titles and overviews for each secondary language
                        var GetEpisodesToInsertSpecs = async (Languages language) =>
                        {
                            var MySeasonsAPIByLanguage = await GetAPISeasons(language);

                            return from api2 in MySeasonsAPIByLanguage.SelectMany(n => n.Api.Episodes)
                                   join external in EpisodesToInsert on api2.Id equals ApiProvider.GetExternalId(external.Db)
                                   select new Entities.Core.TvSeriesEpisodeSpecsByLanguage
                                   {
                                       IdTvSerieEpisode = external.Db.IdTvSerieEpisode,
                                       IdLanguage = (byte)language,
                                       Title = api2.Name,
                                       Overview = api2.Overview
                                   };
                        };


                        var EpisodesToInsertSpecs = (await Task.WhenAll(ExtraLanguages.Select(language => GetEpisodesToInsertSpecs(language)))).SelectMany(n => n).ToArray();
                        if (EpisodesToInsertSpecs != null)
                        {
                            CoreContext.TvSeriesEpisodeSpecsByLanguages.AddRange(EpisodesToInsertSpecs);
                            await CoreContext.SaveChangesAsync(ct);
                        }

                        var CastAndCrewEpisodesAPI = (await Task.WhenAll(EpisodesToInsert.Select(async n =>
                        {
                            var x = await ApiProvider.TvShowEpisodeCredits(task.MediaId!, n.Season, n.Db.Episode);
                            if (x != null)
                            {
                                x.Cast.ToList().ForEach(n1 =>
                                {
                                    n1.internalSeason = n.Season;
                                    n1.internalEpisode = n.Db.Episode;
                                });

                                x.crew.ToList().ForEach(n1 =>
                                {
                                    n1.internalSeason = n.Season;
                                    n1.internalEpisode = n.Db.Episode;
                                });
                            }

                            return x;
                        })));

                        var CastAndCrewIds = (CastAndCrewEpisodesAPI.SelectMany(n => n!.Cast)
                            .Union(CastAndCrewEpisodesAPI.SelectMany(n => n!.crew), new EqualComparer_ICrewItem())
                            .Union(MySeasonsAPI.SelectMany(n => n.Api.Episodes).SelectMany(n => n.GuestStars), new EqualComparer_ICrewItem()))
                            .Select(n => n.Id).Distinct().ToArray();

                        var TvSerieDepartments = await GetDepartmentsBasedOn(CastAndCrewEpisodesAPI.SelectMany(n => n!.crew));
                        var CastAndCrew = await CheckCastAndCrew(CastAndCrewIds, true);
                        var CastToInsertBrute = (from api in CastAndCrewEpisodesAPI.SelectMany(n => n!.Cast)
                                                 join c in CastAndCrew on api.Id equals c.externalId
                                                 select new
                                                 {
                                                     Season = api.internalSeason,
                                                     Episode = api.internalEpisode,
                                                     Db = new Entities.Core.TvSeriesCast
                                                     {
                                                         IdTvSerie = item.IdTvSerie,
                                                         IdCastAndCrew = c.CastAndCrew.IdCastAndCrew,
                                                         Character = api.Character
                                                     }
                                                 })
                                                 .Union(from api in MySeasonsAPI.SelectMany(n => n.Api.Episodes).SelectMany(n => n.GuestStars)
                                                        join c in CastAndCrew on api.Id equals c.externalId
                                                        select new
                                                        {
                                                            Season = api.internalSeason,
                                                            Episode = api.internalEpisode,
                                                            Db = new Entities.Core.TvSeriesCast
                                                            {
                                                                IdTvSerie = item.IdTvSerie,
                                                                IdCastAndCrew = c.CastAndCrew.IdCastAndCrew,
                                                                Character = api.Character
                                                            }
                                                        });

                        var TvSeriesCastsDB = CoreContext.TvSeriesCasts.Where(n => n.IdTvSerie == item.IdTvSerie).ToList();

                        var CastToInsert = CastToInsertBrute
                            .Select(n => n.Db)
                            .Distinct(new EqualComparer_Cast())
                            .Except(TvSeriesCastsDB, new EqualComparer_Cast())
                            .Select(n => (n as Entities.Core.TvSeriesCast)!)
                            .ToArray();


                        var CrewToInsertBrute = (from api in CastAndCrewEpisodesAPI.SelectMany(n => n!.crew)
                                                 join c in CastAndCrew on api.Id equals c.externalId
                                                 join dep in TvSerieDepartments on api.EffectiveDepartment equals dep.Department1
                                                 select new
                                                 {
                                                     Season = api.internalSeason,
                                                     Episode = api.internalEpisode,
                                                     Db = new Entities.Core.TvSeriesCrew
                                                     {
                                                         IdTvSerie = item.IdTvSerie,
                                                         IdCastAndCrew = c.CastAndCrew.IdCastAndCrew,
                                                         IdDepartment = dep.IdDepartment
                                                     }
                                                 }).ToArray();

                        var TvSeriesCrewsDB = CoreContext.TvSeriesCrews.Where(n => n.IdTvSerie == item.IdTvSerie).ToList();

                        var CrewToInsert = CrewToInsertBrute
                            .Select(n => n.Db)
                            .Distinct(new EqualComparer_Crew())
                            .Except(TvSeriesCrewsDB, new EqualComparer_Crew())
                            .Select(n => (n as Entities.Core.TvSeriesCrew)!)
                            .ToArray();


                        CoreContext.TvSeriesCasts.AddRange(CastToInsert);
                        CoreContext.TvSeriesCrews.AddRange(CrewToInsert);
                        await CoreContext.SaveChangesAsync(ct);
                        UpdatePercentage(.8m);

                        #region [ Episode's Cast & Crew ]
                        {
                            //----------------------------------------------------------------------------------
                            // Cast...
                            //----------------------------------------------------------------------------------
                            (from Db in TvSeriesCastsDB
                             join brute in CastToInsertBrute on new { Db.IdCastAndCrew, Db.Character } equals new { brute.Db.IdCastAndCrew, brute.Db.Character }
                             join episode in EpisodesToInsert on new { Season = brute.Season!.Value, Episode = brute.Episode!.Value } equals new { episode.Season, episode.Db.Episode }
                             select new
                             {
                                 Episode = episode.Db,
                                 Db
                             })
                             .GroupBy(n => n.Episode)
                                .ToList().ForEach(n => n.Key!.IdTvSeriesCasts = n.Select(n1 => n1.Db).ToArray());

                            //----------------------------------------------------------------------------------
                            // Crew...
                            //----------------------------------------------------------------------------------
                            (from Db in TvSeriesCrewsDB
                             join brute in CrewToInsertBrute on new { Db.IdCastAndCrew, Db.IdDepartment } equals new { brute.Db.IdCastAndCrew, brute.Db.IdDepartment }
                             join episode in EpisodesToInsert on new { Season = brute.Season!.Value, Episode = brute.Episode!.Value } equals new { episode.Season, episode.Db.Episode }
                             select new
                             {
                                 Episode = episode.Db,
                                 Db
                             })
                             .GroupBy(n => n.Episode)
                                .ToList().ForEach(n => n.Key!.IdTvSerieCrews = n.Select(n1 => n1.Db).ToArray());

                            await CoreContext.SaveChangesAsync(ct);
                        }
                        #endregion
                    }
                    #endregion

                    UpdatePercentage(.9m);
                };
                #endregion


                await ExecuteCodeInsideTransaction(async () =>
                {
                    //----------------------------------------------------------------------------------
                    // Only Proceed if it's a new one... 
                    //----------------------------------------------------------------------------------
                    var InfoDBExternal = CoreContext.TvSeries.Where(ApiProvider.GetCriteria(MediaInfo.Id)).Select(n => n as Entities.Core.TvSeries).FirstOrDefault();
                    var Status = CoreContext.TvSeriesStatuses.ToArray();
                    if (InfoDBExternal == null)
                    {
                        Entities.Core.TvSeries MyTvSerie = new()
                        {
                            Title = MediaInfo.DisplayTitle,
                            Overview = MediaInfo.Overview,
                            BackdropImg = MediaInfo.Backdrop != null,
                            PosterImg = MediaInfo.Poster != null,
                            IdTvSerieStatus = Status.First(n => n.TvSerieStatus == MediaInfo.Status).IdTvSerieStatus,
                            NumberOfEpisodes = (short?)MediaInfo.NumberOfEpisodes,
                            NumberOfSeasons = (byte?)MediaInfo.NumberOfSeasons,
                            FirstAirDate = MediaInfo.FirstAirDate,
                            LastAirDate = MediaInfo.LastAirDate,
                        };

                        ApiProvider.SetExternalId(MyTvSerie, MediaInfo.Id);
                        var links = await ApiProvider.TvShowExternalLinks(MediaInfo.Id);

                        if (links != null) ApiProvider.SetExternalIds(MyTvSerie, links!);
                        CoreContext.TvSeries.Add(MyTvSerie);

                        #region [ Genres ]
                        {
                            var TvSerieGenres = CoreContext.Genres
                                                             .Where(ApiProvider.GetCriteria(MediaInfo.Genres.ToArray()))
                                                             .Select(n => n as Entities.Core.Genre).ToArray();


                            if (TvSerieGenres.Length > 0)
                            {
                                MyTvSerie.IdGenres = TvSerieGenres!;
                            }
                        }
                        #endregion

                        await CoreContext.SaveChangesAsync(ct);
                        downloadImgCallback.Add(async () =>
                        {
                            if (MediaInfo.Poster != null) await DownloadImg(MediaInfo.Id, ImageType.TvSerie, MyTvSerie, MediaInfo.Poster, ct);
                            if (MediaInfo.Backdrop != null) await DownloadImg(MediaInfo.Id, ImageType.TvSerieBackdrop, MyTvSerie, MediaInfo.Backdrop, ct);
                        });

                        #region [ CastAndCrew ]
                        if (Credits != null)
                        {
                            var CastToInsert = (from cast in Credits.Cast
                                                join d in CastAndCrewRef on cast.Id equals d.externalId
                                                select new TvSeriesCast
                                                {
                                                    Character = cast.Character,
                                                    IdTvSerie = MyTvSerie.IdTvSerie,
                                                    IdCastAndCrew = d.CastAndCrew.IdCastAndCrew,
                                                    MainCast = cast.Order
                                                }).Distinct(new EqualComparer_Cast()).Select(n => (TvSeriesCast)n);


                            var CrewToInsert = (from crew in Credits.crew
                                                join d in CastAndCrewRef on crew.Id equals d.externalId
                                                join dep in TvSerieDepartments on crew.EffectiveDepartment equals dep.Department1
                                                select new TvSeriesCrew
                                                {
                                                    IdTvSerie = MyTvSerie.IdTvSerie,
                                                    IdCastAndCrew = d.CastAndCrew.IdCastAndCrew,
                                                    IdDepartment = dep.IdDepartment
                                                }).Distinct(new EqualComparer_Crew()).Select(n => (TvSeriesCrew)n);


                            if (CastToInsert.Count() > 0) CoreContext.TvSeriesCasts.AddRange(CastToInsert);
                            if (CrewToInsert.Count() > 0) CoreContext.TvSeriesCrews.AddRange(CrewToInsert);
                        }
                        #endregion

                        #region [ Extra Specs ]
                        {
                            var TvSeriesExtraSpecs = (await Task.WhenAll(ExtraLanguages
                                .Select(async language =>
                                {
                                    var x = await ApiProvider.TvShowDetails(task.MediaId!, language);
                                    return new TvSeriesSpecsByLanguage
                                    {
                                        IdTvSerie = MyTvSerie.IdTvSerie,
                                        IdLanguage = (byte)language,
                                        Title = x!.DisplayTitle,
                                        Overview = x!.Overview
                                    };
                                })))
                                .Where(n => !string.IsNullOrEmpty(n.Title) || !string.IsNullOrEmpty(n.Overview));

                            if (TvSeriesExtraSpecs.Count() > 0) CoreContext.TvSeriesSpecsByLanguages.AddRange(TvSeriesExtraSpecs);
                        }
                        #endregion

                        await CoreContext.SaveChangesAsync(ct);
                        await ProcessSeasons(MyTvSerie);
                        task.EntityId = MyTvSerie.IdTvSerie;
                    }
                    else
                    {
                        InfoDBExternal.IdTvSerieStatus = Status.First(n => n.TvSerieStatus == MediaInfo.Status).IdTvSerieStatus;
                        InfoDBExternal.NumberOfEpisodes = (short?)MediaInfo.NumberOfEpisodes;
                        InfoDBExternal.NumberOfSeasons = (byte?)MediaInfo.NumberOfSeasons;
                        InfoDBExternal.LastAirDate = MediaInfo.LastAirDate;

                        await ProcessSeasons(InfoDBExternal);
                        task.EntityId = InfoDBExternal.IdTvSerie;
                    }

                    return 1;
                });
            }

            return 1;
        };
        #endregion

        #region [ CrawlPerson ]
        // Updates an existing person's details, localized biographies, and profile image
        var CrawlPerson = async () =>
        {
            var MediaInfo = await ApiProvider.PersonDetails(task.MediaId!);
            UpdatePercentage(.2m);
            if (MediaInfo != null)
            {
                var CastAndCrewRef = await CheckCastAndCrew([MediaInfo.Id]);
                UpdatePercentage(.4m);
                var UpdateMediaImages = (Entities.Core.CastAndCrew item) =>
                {
                    downloadImgCallback.Add(async () =>
                    {
                        if (MediaInfo.Profile != null)
                        {
                            await DownloadImg(MediaInfo.Id, ImageType.Person, item, MediaInfo.Profile, ct);
                        }
                    });
                };

                await ExecuteCodeInsideTransaction(async () =>
                {
                    var InfoDB = CoreContext.CastAndCrews.Where(ApiProvider.GetCriteria(MediaInfo.Id)).Select(n => n as Entities.Core.CastAndCrew).FirstOrDefault();
                    if (InfoDB != null)
                    {
                        #region [ Update Info ]
                        UpdateMediaImages(InfoDB);
                        InfoDB.Name = MediaInfo.DisplayName;
                        InfoDB.Biography = MediaInfo.Biography;
                        InfoDB.Birthday = MediaInfo.Birthday;
                        InfoDB.Deathday = MediaInfo.Deathday;
                        InfoDB.Popularity = MediaInfo.Popularity;
                        InfoDB.PlaceOfBirth = MediaInfo.PlaceOfBirth;
                        InfoDB.ProfileImg = MediaInfo.Profile != null;

                        var InfoExtraSpecsDB = CoreContext.CastAndCrewSpecsByLanguages
                            .Where(n => n.IdCastAndCrew == InfoDB.IdCastAndCrew)
                            .ToArray();

                        var CastAndCrewExtraSpecsToInsert = (await Task.WhenAll(ExtraLanguages
                            .Where(l => !InfoExtraSpecsDB.Select(x => (Languages)x.IdLanguage).Contains(l))
                            .Select(async language =>
                            {
                                var x = await ApiProvider.PersonDetails(task.MediaId!, language);
                                return new CastAndCrewSpecsByLanguage
                                {
                                    IdCastAndCrew = InfoDB.IdCastAndCrew,
                                    IdLanguage = (byte)language,
                                    Biography = x.Biography
                                };
                            })))
                            .Where(n => !string.IsNullOrEmpty(n.Biography))
                            .ToArray();

                        if (CastAndCrewExtraSpecsToInsert.Length > 0) CoreContext.CastAndCrewSpecsByLanguages.AddRange(CastAndCrewExtraSpecsToInsert);

                        var CastAndCrewExtraSpecsToUpdate = (await Task.WhenAll(
                            (from l in ExtraLanguages
                             join d in InfoExtraSpecsDB on l equals (Languages)d.IdLanguage
                             select new
                             {
                                 language = l,
                                 Db = d
                             })
                            .Select(async a =>
                            {
                                return new
                                {
                                    Api = await ApiProvider.PersonDetails(task.MediaId!, a.language),
                                    a.Db
                                };
                            })))
                            .Where(n => n.Db.Biography != n.Api!.Biography)
                            .ToArray();

                        if (CastAndCrewExtraSpecsToUpdate.Length > 0)
                        {
                            CastAndCrewExtraSpecsToUpdate.ToList().ForEach(n =>
                            {
                                n.Db.Biography = n.Api!.Biography ?? n.Db.Biography;
                            });
                        }

                        await CoreContext.SaveChangesAsync(ct);
                        task.EntityId = InfoDB.IdCastAndCrew;
                        UpdatePercentage(.8m);
                        #endregion
                    }

                    //----------------------------------------------------------------------------------
                    // No insert needed here; CheckCastAndCrew creates new records when missing
                    //----------------------------------------------------------------------------------

                    return await Task.FromResult(1);
                });
            }

            return 1;
        };
        #endregion

        switch (task.MediaType)
        {
            case MediaTypes.movie:
                await CrawlMovie();
                break;

            case MediaTypes.tv:
                await CrawlTvSerie();
                break;

            case MediaTypes.person:
                await CrawlPerson();
                break;
        }

        task.Step = ProcessingTaskMediaStep.Attachments;
        var chunks = (1 - task.Progress) / downloadImgCallback.Count;
        foreach (var imgProcess in downloadImgCallback)
        {
            await imgProcess();
            UpdatePercentage(task.Progress + chunks);
        }

        await SystemContext.SaveChangesAsync(ct);
        await CoreContext.SaveChangesAsync(ct);
    }
    #endregion

    #region [ CheckBaseTables ]
    /// <summary>
    /// Synchronizes base lookup tables (genres, departments, countries, and their localized specs) and returns lookup dictionaries.
    /// </summary>
    public async Task<ProcessMediaTaskBaseTables> CheckBaseTables(CancellationToken ct)
    {
        var transactionOptions = new TransactionOptions
        {
            IsolationLevel = IsolationLevel.ReadCommitted,
            Timeout = TransactionManager.DefaultTimeout
        };

        await CoreContext.Database.OpenConnectionAsync(ct);

        using (var transactionCore = await CoreContext.Database.BeginTransactionAsync(ct))
        {
            try
            {
                // Materialize into lists in memory to avoid keeping open data readers on DbContext
                var GetGenresDB = () => CoreContext.Genres.Select(Db => new
                {
                    Db
                }).ToList();

                var GetDepartmentsDB = () => CoreContext.Departments.ToList();
                var GetCountriesDB = () => CoreContext.Countries.ToList();

                //----------------------------------------------------------------------------------
                // Genres 
                //----------------------------------------------------------------------------------
                {
                    #region [ CheckGenresFrom ]
                    // Inserts missing genres from the API and links existing database genres missing external IDs
                    Func<IGenres, Task<int>> CheckGenresFrom = async apiGenres =>
                    {
                        //----------------------------------------------------------------------------------
                        // 1.- Records not present in DB... 
                        //----------------------------------------------------------------------------------
                        #region [ Code ]
                        {
                            var GenresDB = GetGenresDB();
                            var GenresToInsert = apiGenres!.Items
                                .Where(n => !GenresDB.Exists(d => string.Equals(d.Db.Genre1, n.Name, StringComparison.OrdinalIgnoreCase)))
                                .Select(n => new
                                {
                                    n.Id,
                                    Db = new Entities.Core.Genre
                                    {
                                        Genre1 = n.Name
                                    }
                                }).ToArray();

                            if (GenresToInsert.Length > 0)
                            {
                                foreach (var item in GenresToInsert)
                                {
                                    ApiProvider.SetExternalId(item.Db, item.Id);
                                }

                                CoreContext.Genres.AddRange(GenresToInsert.Select(n => n.Db));
                                await CoreContext.SaveChangesAsync(ct);
                            }
                        }
                        #endregion

                        //----------------------------------------------------------------------------------
                        // 2.- Records present in DB, but not Provider Id referenced... 
                        //----------------------------------------------------------------------------------
                        #region [ Code ]
                        {
                            var MovieGenresDB = GetGenresDB();
                            var GenresToUpdate = (from apiRecords in apiGenres!.Items
                                                  join dbRecords in MovieGenresDB on apiRecords.Name equals dbRecords.Db.Genre1
                                                  where ApiProvider.GetExternalId(dbRecords.Db) == null
                                                  select new
                                                  {
                                                      apiRecords.Id,
                                                      dbRecords.Db,
                                                  }).ToArray();

                            if (GenresToUpdate.Length > 0)
                            {
                                foreach (var item in GenresToUpdate)
                                {
                                    ApiProvider.SetExternalId(item.Db, item.Id);
                                }

                                await CoreContext.SaveChangesAsync(ct);
                            }
                        }
                        #endregion

                        return await Task.FromResult<int>(1);
                    };
                    #endregion

                    await CheckGenresFrom((await ApiProvider.MovieGenres(Languages.en))!);
                    await CheckGenresFrom((await ApiProvider.TvGenres(Languages.en))!);

                    #region [ CheckGenresLanguagesFrom ]
                    // Inserts missing localized genre names for the specified language
                    Func<IGenres, Languages, Task<int>> CheckGenresLanguagesFrom = async (apiGenres, language) =>
                    {
                        var GenresDB = (from Db in CoreContext.Genres.ToList()
                                        join api in apiGenres!.Items on ApiProvider.GetExternalId(Db) equals api.Id
                                        select new
                                        {
                                            Db,
                                            api
                                        }).ToList();

                        // Load already-registered genre IDs for this language into memory
                        var existingLanguageGenreIds = await CoreContext.GenresSpecsByLanguages
                            .Where(n => n.IdLanguage == (byte)language)
                            .Select(n => n.IdGenre)
                            .ToListAsync(ct);

                        var existingSet = new HashSet<int>(existingLanguageGenreIds);

                        // Filter cleanly in memory to avoid SQL translation collisions
                        var GenresToInsert = GenresDB
                            .Where(a => !existingSet.Contains(a.Db.IdGenre))
                            .Select(a => new GenresSpecsByLanguage
                            {
                                IdGenre = a.Db.IdGenre,
                                IdLanguage = (byte)language,
                                Genre = a.api.Name
                            })
                            .ToArray();

                        if (GenresToInsert.Length > 0)
                        {
                            CoreContext.GenresSpecsByLanguages.AddRange(GenresToInsert);
                            return await CoreContext.SaveChangesAsync(ct);
                        }

                        return 0;
                    };
                    #endregion

                    foreach (var language in ExtraLanguages)
                    {
                        await CheckGenresLanguagesFrom((await ApiProvider.MovieGenres(language))!, language);
                        await CheckGenresLanguagesFrom((await ApiProvider.TvGenres(language))!, language);
                    }
                }

                //----------------------------------------------------------------------------------
                // Departments... 
                //----------------------------------------------------------------------------------
                {
                    var DepartmentsApi = (await ApiProvider.Jobs(Languages.en))!;
                    var DepartmentsToInsert = (from api in DepartmentsApi
                                               join api2 in DepartmentsApi.Select(n => n.Department.ToLower()).Except(GetDepartmentsDB().Select(n => n.Department1.ToLower())) on api.Department.ToLower() equals api2.ToLower()
                                               select new Department
                                               {
                                                   Department1 = api.Department
                                               }).ToArray();

                    if (DepartmentsToInsert.Length > 0)
                    {
                        CoreContext.Departments.AddRange(DepartmentsToInsert);
                        await CoreContext.SaveChangesAsync(ct);
                    }
                }

                //----------------------------------------------------------------------------------
                // Countries 
                //----------------------------------------------------------------------------------
                {
                    #region [ Base Table... ]
                    {
                        var CountriesAPI = (await ApiProvider.Countries(Languages.en))!;
                        byte IdCountry = GetCountriesDB().Any() ? GetCountriesDB().Max(n => n.IdCountry) : (byte)0;
                        var CountriesToInsert = (from api in CountriesAPI
                                                 join api2 in CountriesAPI.Select(n => n.IsoCode).Except(GetCountriesDB().Select(n => n.Iso31661)) on api.IsoCode equals api2
                                                 select new Entities.Core.Country
                                                 {
                                                     IdCountry = ++IdCountry,
                                                     Iso31661 = api.IsoCode,
                                                     Country1 = api.NativeName
                                                 }).ToArray();

                        if (CountriesToInsert.Length > 0)
                        {
                            CoreContext.Countries.AddRange(CountriesToInsert);
                            await CoreContext.SaveChangesAsync(ct);
                        }
                    }
                    #endregion

                    #region [ Other Languages supported... ]
                    foreach (var language in ExtraLanguages)
                    {
                        var CountriesAPI = (await ApiProvider.Countries(language))!;

                        // Load existing language specs into memory to avoid keeping an open DataReader
                        var existingLanguageCountryIds = await CoreContext.CountriesSpecsByLanguages
                            .Where(n => n.IdLanguage == (byte)language)
                            .Select(n => n.IdCountry)
                            .ToListAsync(ct);

                        var existingCountrySet = new HashSet<byte>(existingLanguageCountryIds);
                        var CountriesDB = GetCountriesDB();

                        var CountriesToInsert = (from a in CountriesDB
                                                 where !existingCountrySet.Contains(a.IdCountry)
                                                 join api in CountriesAPI on a.Iso31661 equals api.IsoCode
                                                 select new CountriesSpecsByLanguage
                                                 {
                                                     IdCountry = a.IdCountry,
                                                     IdLanguage = (byte)language,
                                                     Iso31661 = a.Iso31661,
                                                     Country = api.NativeName
                                                 }).ToArray();

                        if (CountriesToInsert.Length > 0)
                        {
                            CoreContext.CountriesSpecsByLanguages.AddRange(CountriesToInsert);
                            await CoreContext.SaveChangesAsync(ct);
                        }
                    }
                    #endregion
                }

                await transactionCore.CommitAsync(ct);

                return new(
                    GetGenresDB().ToDictionary(k => ApiProvider.GetExternalId(k.Db)!, v => v.Db.IdGenre),
                    GetCountriesDB().ToDictionary(k => k.Iso31661, v => v.IdCountry),
                    GetDepartmentsDB().ToDictionary(k => k.Department1, v => v.IdDepartment));
            }
            catch
            {
                await transactionCore.RollbackAsync(ct);
                throw;
            }
            finally
            {
                await CoreContext.Database.CloseConnectionAsync();
            }
        }
    }
    #endregion

    #region [ DownloadImg ]
    /// <summary>
    /// Downloads and uploads the image referenced by a <see cref="PendingDownload"/> record.
    /// </summary>
    private async Task<bool> DownloadImgCoreProcess(PendingDownload item, CancellationToken ct) => await DownloadImgCoreProcess(item.Url, item.FileName, (ImageType)item.ImageType, ct);
    //private async Task<bool> DownloadImgCoreProcess(string url, string fileName, ImageType type, CancellationToken ct) => await ImgDownloader.Process(url, fileName, type.ToString(), ct);
    /// <summary>
    /// Uploads an image from <paramref name="url"/> to Azure Blob Storage under the specified <see cref="ImageType"/> folder.
    /// </summary>
    private async Task<bool> DownloadImgCoreProcess(string url, string fileName, ImageType type, CancellationToken ct) => await _azureStorage.UploadImageFromUrlAsync(url, fileName, type.ToString(), ct);

    /// <summary>
    /// Attempts to download and store an entity image, recording a <see cref="PendingDownload"/> entry on failure.
    /// </summary>
    private async Task<bool> DownloadImg(object id, ImageType type, IImageAccesor entityItem, IImage apiItem, CancellationToken ct)
    {
        #region [ CreatePendingRecord ]
        // Clears the image flag on the entity and queues a retry record in PendingDownloads
        var CreatePendingRecord = () =>
        {
            UpdateImageFlagOnEntity(type, entityItem.EntityId, false);
            SystemContext.PendingDownloads.Add(new()
            {
                EntityId = entityItem.EntityId,
                ImageType = (byte)type,
                Url = apiItem?.Small!,
                FileName = entityItem.GetImgBasedOn(type)
            });
        };
        #endregion

        try
        {
            if (apiItem?.Small != null)
            {
                var Downloaded = await DownloadImgCoreProcess(apiItem.Small, entityItem.GetImgBasedOn(type), type, ct);
                if (!Downloaded)
                {
                    CreatePendingRecord();
                    return false;
                }

                return true;
            }
        }
        catch
        {
            CreatePendingRecord();
            throw new Exception($"Couldn't download images regarding {type.ToString()}.{id}");
        }

        return false;
    }
    #endregion

    #region [ UpdateImageFlagOnEntity ]
    /// <summary>
    /// Sets the image availability flag on the corresponding media or person entity in <see cref="CoreContext"/>.
    /// </summary>
    bool UpdateImageFlagOnEntity(ImageType type, int entityId, bool on)
    {
        switch (type)
        {
            case ImageType.Movie:
            case ImageType.MovieBackdrop:
            case ImageType.MoviePoster:
                var MyMovie = CoreContext.Movies.Where(n => n.IdMovie == entityId).FirstOrDefault();
                if (MyMovie != null)
                {
                    switch (type)
                    {
                        case ImageType.Movie:
                        case ImageType.MoviePoster:
                            MyMovie.PosterImg = on;
                            break;

                        case ImageType.MovieBackdrop:
                            MyMovie.BackdropImg = on;
                            break;
                    }

                    return true;
                }
                break;

            case ImageType.TvSerie:
            case ImageType.TvSerieBackdrop:
                var MyTvSerie = CoreContext.TvSeries.Where(n => n.IdTvSerie == entityId).FirstOrDefault();
                if (MyTvSerie != null)
                {
                    switch (type)
                    {
                        case ImageType.TvSerie:
                            MyTvSerie.PosterImg = on;
                            break;

                        case ImageType.TvSerieBackdrop:
                            MyTvSerie.BackdropImg = on;
                            break;
                    }

                    return true;
                }
                break;

            case ImageType.TvSerieSeason:
                var MySeason = CoreContext.TvSeriesSeasons.Where(n => n.IdTvSerieSeason == entityId).FirstOrDefault();
                if (MySeason != null)
                {
                    MySeason.PosterImg = on;
                    return true;
                }
                break;

            case ImageType.TvSerieEpisode:
                var MyEpisode = CoreContext.TvSeriesEpisodes.Where(n => n.IdTvSerieEpisode == entityId).FirstOrDefault();
                if (MyEpisode != null)
                {
                    MyEpisode.EpisodeImg = on;
                    return true;
                }
                break;

            case ImageType.Person:
                var MyCastAndCrew = CoreContext.CastAndCrews.Where(n => n.IdCastAndCrew == entityId).FirstOrDefault();
                if (MyCastAndCrew != null)
                {
                    MyCastAndCrew.ProfileImg = on;
                    return true;
                }
                break;
        }

        return false;
    }
    #endregion

    #region [ CheckForPendingDownloads ]
    /// <summary>
    /// Retries queued <see cref="PendingDownload"/> items concurrently, updates entity flags, and purges completed or expired entries.
    /// </summary>
    public async Task<bool> CheckForPendingDownloads(CancellationToken ct)
    {
        var pending = await SystemContext.PendingDownloads.AsTracking().ToListAsync(ct);
        if (!pending.Any()) return true;

        var successfulDownloads = new System.Collections.Concurrent.ConcurrentBag<PendingDownload>();
        var semaphore = new SemaphoreSlim(10);

        var tasks = pending.Select(async item =>
        {
            await semaphore.WaitAsync(ct);
            try
            {
                if (await DownloadImgCoreProcess(item, ct))
                {
                    successfulDownloads.Add(item);
                }
                else
                {
                    item.Attempts++;
                }
            }
            finally
            {
                semaphore.Release();
            }
        });

        await Task.WhenAll(tasks);

        var itemsToUpdateOnContext = false;
        foreach (var item in successfulDownloads)
        {
            if (UpdateImageFlagOnEntity((ImageType)item.ImageType, item.EntityId, true))
            {
                itemsToUpdateOnContext = true;
            }
        }

        if (successfulDownloads.Any())
        {
            SystemContext.PendingDownloads.RemoveRange(successfulDownloads.Where(n => n.Attempts <= 100));
        }

        var deadItems = pending.Where(n => n.Attempts > 100);
        if (deadItems.Any()) SystemContext.PendingDownloads.RemoveRange(deadItems);

        if (itemsToUpdateOnContext) await CoreContext.SaveChangesAsync(ct);
        await SystemContext.SaveChangesAsync(ct);

        return true;
    }
    #endregion

    #region [ Methods to delete ]
    /// <summary>
    /// Legacy/utility method placeholder for migrating actor blob names and querying a sample movie title.
    /// </summary>
    public async void MigrarNombresActoresAzure()
    {
        //await _azureStorage.MigrarNombresActoresAzureAsync();
        var x = CoreContext.Movies.FirstOrDefault(n => n.Title.Contains("the rock"));
        if (x != null)
        {

        }
    }

    /// <summary>
    /// Backfills missing <see cref="Entities.Core.CastAndCrew.Popularity"/> values in batches from the external API provider.
    /// </summary>
    public async Task ActualizacionDePopularidad()
    {
        int pageSize = 100;
        int delayMs = 500;

        int totalProcesados = 0;

        while (true)
        {
            // 1. Fetch only the next batch of people missing a popularity score
            var batch = await CoreContext.CastAndCrews
                .Where(n => !n.Popularity.HasValue)
                .Take(pageSize)
                .ToListAsync();

            // Exit once no records without popularity remain
            if (!batch.Any())
            {
                break;
            }

            Console.WriteLine($"--- Processing batch of {batch.Count} cast/crew records ---");

            foreach (var cast in batch)
            {
                try
                {
                    var myAPI = await ApiProvider.PersonDetails(cast.Tmdbid!.Value.ToString());

                    if (myAPI != null)
                    {
                        cast.Popularity = myAPI.Popularity;
                        Console.WriteLine($"[{++totalProcesados}] {cast.Name} - Ok: {cast.Popularity}");
                    }
                    else
                    {
                        // Set 0 so the record is marked processed and excluded from subsequent queries
                        cast.Popularity = 0;
                        Console.WriteLine($"[{++totalProcesados}] {cast.Name} - No data found in TMDB");
                    }

                    // Delay between requests to avoid rate-limiting the API or saturating the network
                    await Task.Delay(delayMs);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Error processing {cast.Name} (ID: {cast.Tmdbid}): {ex.Message}");
                    cast.Popularity = 0;
                    await Task.Delay(1000); // Extra backoff delay on error
                }
            }

            // 2. Persist the current batch to the database
            Console.WriteLine("--> Saving batch to database...");
            await CoreContext.SaveChangesAsync();

            // 3. Clear the change tracker to release tracked entities and keep memory usage low
            CoreContext.ChangeTracker.Clear();
        }

        Console.WriteLine("¡¡¡Process finished 100%!!!");
    }
    #endregion

    #region [ CheckPersonChanges ]
    /// <summary>
    /// Checks external person changes between <paramref name="startDate"/> and <paramref name="endDate"/> and updates <c>Deathday</c> for matching records.
    /// </summary>
    public async Task CheckPersonChanges(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken)
    {
        var deceasedPersons = await ApiProvider.PersonChanges(
            startDate,
            endDate,
            async (ids) =>
            {
                return await CoreContext.CastAndCrews
                    .Where(c => ids.Contains(c.IdCastAndCrew) && c.Deathday == null)
                    .Select(c => c.IdCastAndCrew)
                    .ToListAsync(cancellationToken);
            });

        if (!deceasedPersons.Any()) return;
        foreach (var person in deceasedPersons)
        {
            if (int.TryParse(person.Id, out int idCastAndCrew))
            {
                var entity = await CoreContext.CastAndCrews.FindAsync(new object[] { idCastAndCrew }, cancellationToken);
                if (entity != null)
                {
                    entity.Deathday = person.Deathday;
                }
            }
        }

        await CoreContext.SaveChangesAsync(cancellationToken);
    }
    #endregion

    #region [ Test ]
    /// <summary>
    /// Ad-hoc maintenance/testing routine for backfilling TV series cast, crew, and episode credit links.
    /// </summary>
    public async Task Test(CancellationToken ct)
    {
        return;
        List<Func<Task>> downloadImgCallback = new();

        #region [ ExecuteCodeInsideTransaction ]
        // Executes an async operation inside a CoreContext transaction
        var ExecuteCodeInsideTransaction = async (Func<Task<int>> handler) =>
        {
            await CoreContext.Database.OpenConnectionAsync(ct);

            using (var transactionCore = await CoreContext.Database.BeginTransactionAsync(ct))
            {
                try
                {
                    await handler();

                    await transactionCore.CommitAsync(ct);
                }
                catch
                {
                    await transactionCore.RollbackAsync(ct);
                    throw;
                }
                finally
                {
                    await CoreContext.Database.CloseConnectionAsync();
                }
            }
        };
        #endregion

        #region [ CheckCastAndCrew ]
        // Ensures referenced cast and crew members exist in CoreContext
        var CheckCastAndCrew = async (string[] ids0, bool alreadyInTransaction = false) =>
        {
            var ids = ids0.Where(n => !string.IsNullOrEmpty(n) && n != "0").ToArray();

            #region [ GetCastAndCrewOnDB ]
            var GetCastAndCrewOnDB = () => (from c in CoreContext.CastAndCrews.Where(ApiProvider.GetCriteria(ids))
                                            select new
                                            {
                                                externalId = ApiProvider.GetExternalId(c),
                                                CastAndCrew = c as Entities.Core.CastAndCrew
                                            }).ToList();
            #endregion

            #region [ Code ]
            {
                var ItemsOnDB = GetCastAndCrewOnDB().ToArray();
                var code = async () =>
                {
                    var ItemsToInsert = await Task.WhenAll(ids.Except(ItemsOnDB.Select(n => n.externalId)).Select(async id =>
                    {
                        var x = await ApiProvider.PersonDetails(id);
                        if (x == null) { throw new Exception($"Invalid returning Value from API - PersonDetails:{id}"); }
                        var links = await ApiProvider.PersonDetailsExternalLinks(id);
                        var Db = new Entities.Core.CastAndCrew
                        {
                            Name = x.DisplayName,
                            Biography = String.IsNullOrEmpty(x.Biography) ? null : x.Biography,
                            Birthday = x.Birthday,
                            Deathday = x.Deathday,
                            IdGender = (byte)x.Gender,
                            PlaceOfBirth = x.PlaceOfBirth,
                            Popularity = x.Popularity,
                            ProfileImg = x.Profile != null
                        };

                        ApiProvider.SetExternalId(Db, id);
                        if (links != null) ApiProvider.SetExternalIds(Db, links);
                        return new
                        {
                            Id = id,
                            img = x!.Profile,
                            Db
                        };
                    }).ToArray());

                    if (ItemsToInsert.Length > 0)
                    {
                        CoreContext.CastAndCrews.AddRange(ItemsToInsert.Select(n => n.Db));
                        await CoreContext.SaveChangesAsync(ct);

                        downloadImgCallback.Add(async () =>
                        {
                            var semaphore = new SemaphoreSlim(10);
                            var pendings = ItemsToInsert.Where(n => n.Db.ProfileImg).Select(async item =>
                            {
                                await semaphore.WaitAsync();

                                try
                                {
                                    await DownloadImg(item.Id, ImageType.Person, item.Db, item.img!, ct);
                                }

                                finally
                                {
                                    semaphore.Release();
                                }
                            });

                            await Task.WhenAll(pendings);
                        });

                        foreach (var language in ExtraLanguages)
                        {
                            var x = await Task.WhenAll(ItemsToInsert
                                .Select(async n => new { n.Db.IdCastAndCrew, Db = await ApiProvider.PersonDetails(n.Id, language) }));

                            var ItemsToInsertByLanguage = x
                                .Where(n => n.Db != null)
                                .Where(n => !string.IsNullOrEmpty(n.Db!.Biography))
                                .Select(n => new CastAndCrewSpecsByLanguage
                                {
                                    IdCastAndCrew = n.IdCastAndCrew,
                                    IdLanguage = (byte)language,
                                    Biography = n.Db!.Biography
                                }).ToArray();

                            if (ItemsToInsertByLanguage.Length > 0)
                            {
                                CoreContext.CastAndCrewSpecsByLanguages.AddRange(ItemsToInsertByLanguage);
                            }
                        }
                        await CoreContext.SaveChangesAsync(ct);
                    }

                    return 1;
                };

                if (!alreadyInTransaction)
                {
                    await ExecuteCodeInsideTransaction(code);
                }
                else
                {
                    await code();
                }
            }
            #endregion

            return GetCastAndCrewOnDB();
        };
        #endregion

        #region [ GetDepartmentsBasedOn ]
        // Ensures crew departments exist in CoreContext and returns the matching Department entities
        var GetDepartmentsBasedOn = async (IEnumerable<ICrewItem> crew) =>
        {
            {
                var Departments = CoreContext.Departments.ToArray();
                var DepartmentsToInsert = crew.Select(n => n.EffectiveDepartment)
                    .Except(Departments.Select(n => n.Department1), new EqualComparer_String_OrdinalIgnoreCase())
                    .Select(n => new Entities.Core.Department
                    {
                        Department1 = n
                    })
                    .ToArray();

                if (DepartmentsToInsert.Length > 0)
                {
                    CoreContext.Departments.AddRange(DepartmentsToInsert);
                    await CoreContext.SaveChangesAsync();
                }
            }

            var departments = crew.Select(n => n.EffectiveDepartment).ToArray();
            return CoreContext.Departments.Where(n => departments.Contains(n.Department1)).ToArray();
        };
        #endregion

        var SeriesProcessed = await CoreContext.TvSeriesCasts
            .AsNoTracking()
            .Select(n => n.IdTvSerie)
            .ToArrayAsync();

        var MyPointersSeries = (await CoreContext.TvSeries
            .AsNoTracking()
            .ToArrayAsync())
            .Where(n => n.Tmdbid != null && !SeriesProcessed.Contains(n.IdTvSerie))
            .Select(n => new
            {
                n.IdTvSerie,
                n.NumberOfSeasons,
                n.Title,
                n.Tmdbid
            }).ToArray();

        foreach (var MyTvSerie in MyPointersSeries)
        {
            Console.WriteLine();
            Console.Write(MyTvSerie.Title);

            #region [ GetAPISeasons ]
            // Retrieves season details from the API and stamps guest stars with season and episode numbers
            var GetAPISeasons = async (Languages language = Languages.en) =>
            {
                List<ITvSeasonDetails> arr = new();
                for (int s = 0; s < MyTvSerie.NumberOfSeasons; s++)
                {
                    var MySeason = await ApiProvider.TvShowSeasonDetails(MyTvSerie.Tmdbid.ToString(), s + 1, language);
                    if (MySeason != null) arr.Add(MySeason);
                }

                byte Season = 1;
                var MySeasons = arr.Select(n => new
                {
                    Season = Season++,
                    Api = n
                }).ToArray();

                MySeasons.ToList().ForEach(s =>
                {
                    s.Api.Episodes.ToList().ForEach(n =>
                    {
                        n.GuestStars.ToList().ForEach(x =>
                        {
                            x.internalSeason = s.Season;
                            x.internalEpisode = (short)n.EpisodeNumber;
                        });
                    });
                });

                return MySeasons;
            };
            #endregion

            var MyPointersSerieEpisodes = (await CoreContext.TvSeriesEpisodes
                .Include(n => n.IdTvSerieSeasonNavigation)
                .AsSplitQuery()
                .ToArrayAsync())
                .Where(n => n.IdTvSerieSeasonNavigation.IdTvSerie == MyTvSerie.IdTvSerie)
                .Select(n => new
                {
                    n.IdTvSerieEpisode,
                    n.IdTvSerieSeason,
                    n.IdTvSerieSeasonNavigation.Season,
                    n.Episode,
                    n.Tmdbid,
                    Db = n
                }).ToArray();

            await ExecuteCodeInsideTransaction(async () =>
            {
                downloadImgCallback = new();

                #region [ Code ]
                var Credits = await ApiProvider.TvShowCredits(MyTvSerie.Tmdbid.ToString());
                var CastAndCrewRef = await CheckCastAndCrew(Credits!.GetIDs(), true);
                var TvSerieDepartments = await GetDepartmentsBasedOn(Credits!.crew);

                #region [ CastAndCrew ]
                if (Credits != null)
                {
                    var CastToInsert = (from cast in Credits.Cast
                                        join d in CastAndCrewRef on cast.Id equals d.externalId
                                        select new TvSeriesCast
                                        {
                                            Character = cast.Character,
                                            IdTvSerie = MyTvSerie.IdTvSerie,
                                            IdCastAndCrew = d.CastAndCrew.IdCastAndCrew,
                                            MainCast = cast.Order
                                        }).Distinct(new EqualComparer_Cast()).Select(n => (TvSeriesCast)n);

                    if (CastToInsert.Count() > 0) CoreContext.TvSeriesCasts.AddRange(CastToInsert);
                    await CoreContext.SaveChangesAsync(ct);
                }
                #endregion

                var CastAndCrewEpisodesAPI = (await Task.WhenAll(MyPointersSerieEpisodes.Select(async n =>
                {
                    try
                    {
                        var x = await ApiProvider.TvShowEpisodeCredits(MyTvSerie.Tmdbid.ToString(), n.Season, n.Episode);
                        if (x != null)
                        {
                            x.Cast.ToList().ForEach(n1 =>
                            {
                                n1.internalSeason = n.Season;
                                n1.internalEpisode = n.Episode;
                            });
                        }

                        return x;
                    }

                    catch
                    {
                        Console.WriteLine($" - No credits found for S{n.Season}E{n.Episode}");
                    }

                    return null;
                })));

                // Find a valid episode containing main cast entries (Order != null) to use as a fallback template
                var EpisodeModel = CastAndCrewEpisodesAPI.FirstOrDefault(n => n != null && n.Cast.Any(n1 => n1.Order.HasValue));

                if (EpisodeModel != null)
                {
                    for (int i = 0; i < CastAndCrewEpisodesAPI.Count(); i++)
                    {
                        if (CastAndCrewEpisodesAPI[i] == null)
                        {
                            var epPointer = MyPointersSerieEpisodes[i];

                            // Clone only main cast entries where Order != null
                            var clonedMainCast = EpisodeModel.Cast
                                .Where(c => c.Order.HasValue)
                                .Select(c =>
                                {
                                    var crewItem = (CrewItem)c;
                                    return new CrewItem(
                                        _Id: crewItem._Id,
                                        Name: crewItem.Name,
                                        OriginalName: crewItem.OriginalName,
                                        Character: crewItem.Character,
                                        KnownForDepartment: crewItem.KnownForDepartment,
                                        Department: crewItem.Department,
                                        Gender: crewItem.Gender,
                                        ProfilePath: crewItem.ProfilePath,
                                        Popularity: crewItem.Popularity,
                                        Order: crewItem.Order
                                    )
                                    {
                                        internalSeason = epPointer.Season,
                                        internalEpisode = epPointer.Episode
                                    };
                                })
                                .ToList();

                            // Clone the crew list for the missing episode credits
                            var clonedCrew = EpisodeModel.crew
                                .Select(c =>
                                {
                                    var crewItem = (CrewItem)c;
                                    return new CrewItem(
                                        _Id: crewItem._Id,
                                        Name: crewItem.Name,
                                        OriginalName: crewItem.OriginalName,
                                        Character: crewItem.Character,
                                        KnownForDepartment: crewItem.KnownForDepartment,
                                        Department: crewItem.Department,
                                        Gender: crewItem.Gender,
                                        ProfilePath: crewItem.ProfilePath,
                                        Popularity: crewItem.Popularity,
                                        Order: crewItem.Order
                                    )
                                    {
                                        internalSeason = epPointer.Season,
                                        internalEpisode = epPointer.Episode
                                    };
                                })
                                .ToList();

                            CastAndCrewEpisodesAPI[i] = new Crew(clonedMainCast, clonedCrew);
                        }
                    }
                }

                var MySeasonsAPI = await GetAPISeasons();
                var CastAndCrewIds = (CastAndCrewEpisodesAPI.SelectMany(n => n!.Cast)
                    .Union(MySeasonsAPI.SelectMany(n => n.Api.Episodes).SelectMany(n => n.GuestStars), new EqualComparer_ICrewItem()))
                    .Select(n => n.Id).Distinct().ToArray();

                TvSerieDepartments = await GetDepartmentsBasedOn(CastAndCrewEpisodesAPI.SelectMany(n => n!.crew));
                var CastAndCrew = await CheckCastAndCrew(CastAndCrewIds, true);
                var CastToInsertBrute = (from api in CastAndCrewEpisodesAPI.SelectMany(n => n!.Cast)
                                         join c in CastAndCrew on api.Id equals c.externalId
                                         select new
                                         {
                                             Season = api.internalSeason,
                                             Episode = api.internalEpisode,
                                             Db = new Entities.Core.TvSeriesCast
                                             {
                                                 IdTvSerie = MyTvSerie.IdTvSerie,
                                                 IdCastAndCrew = c.CastAndCrew.IdCastAndCrew,
                                                 Character = api.Character
                                             }
                                         })
                                         .Union(from api in MySeasonsAPI.SelectMany(n => n.Api.Episodes).SelectMany(n => n.GuestStars)
                                                join c in CastAndCrew on api.Id equals c.externalId
                                                select new
                                                {
                                                    Season = api.internalSeason,
                                                    Episode = api.internalEpisode,
                                                    Db = new Entities.Core.TvSeriesCast
                                                    {
                                                        IdTvSerie = MyTvSerie.IdTvSerie,
                                                        IdCastAndCrew = c.CastAndCrew.IdCastAndCrew,
                                                        Character = api.Character
                                                    }
                                                });

                var TvSeriesCastsDB = CoreContext.TvSeriesCasts.Where(n => n.IdTvSerie == MyTvSerie.IdTvSerie).ToList();
                var CastToInsertToEpisode = CastToInsertBrute
                    .Select(n => n.Db)
                    .Distinct(new EqualComparer_Cast())
                    .Except(TvSeriesCastsDB, new EqualComparer_Cast())
                    .Select(n => (n as Entities.Core.TvSeriesCast)!)
                    .ToArray();
                if (CastToInsertToEpisode.Length > 0) CoreContext.TvSeriesCasts.AddRange(CastToInsertToEpisode);
                await CoreContext.SaveChangesAsync(ct);

                //----------------------------------------------------------------------------------
                // Cast...
                //----------------------------------------------------------------------------------
                (from Db in TvSeriesCastsDB
                 join brute in CastToInsertBrute on new { Db.IdCastAndCrew, Db.Character } equals new { brute.Db.IdCastAndCrew, brute.Db.Character }
                 join episode in MyPointersSerieEpisodes on new { Season = brute.Season!.Value, Episode = brute.Episode!.Value } equals new { episode.Season, episode.Episode }
                 select new
                 {
                     Episode = episode.Db,
                     Db
                 })
                 .GroupBy(n => n.Episode)
                    .ToList().ForEach(n =>
                    {
                        n.Key!.IdTvSeriesCasts = n.Select(n1 => n1.Db).ToArray();
                    });

                await CoreContext.SaveChangesAsync(ct);
                #endregion

                Console.Write($" - ({downloadImgCallback.Count()}) Images...");
                foreach (var imgProcess in downloadImgCallback)
                {
                    await imgProcess();
                }

                await SystemContext.SaveChangesAsync(ct);
                await CoreContext.SaveChangesAsync(ct);

                return 1;
            });
        }
    }
    #endregion
}

/// <summary>
/// Compares <see cref="IEntityCrew"/> items by provider ID, cast/crew ID, and department ID.
/// </summary>
internal class EqualComparer_Crew : IEqualityComparer<IEntityCrew>
{
    #region [ Equals ]
    /// <summary>
    /// Determines whether two crew entities match on ID, cast/crew ID, and department ID.
    /// </summary>
    public bool Equals(IEntityCrew x, IEntityCrew y) => x.Id == y.Id && x.IdCastAndCrew == y.IdCastAndCrew && x.IdDepartment == y.IdDepartment;
    #endregion

    #region [ GetHashCode ]
    /// <summary>
    /// Returns a constant hash code for dictionary/set equality grouping.
    /// </summary>
    public int GetHashCode(IEntityCrew obj)
    {
        return 0;
    }
    #endregion
}

/// <summary>
/// Compares <see cref="IEntityCast"/> items by provider ID, cast/crew ID, and case-insensitive character name.
/// </summary>
internal class EqualComparer_Cast : IEqualityComparer<IEntityCast>
{
    #region [ Equals ]
    /// <summary>
    /// Determines whether two cast entities match on ID, cast/crew ID, and character name.
    /// </summary>
    public bool Equals(IEntityCast x, IEntityCast y) => x.Id == y.Id && x.IdCastAndCrew == y.IdCastAndCrew && x.Character.Equals(y.Character, StringComparison.OrdinalIgnoreCase);
    #endregion

    #region [ GetHashCode ]
    /// <summary>
    /// Returns a constant hash code for dictionary/set equality grouping.
    /// </summary>
    public int GetHashCode(IEntityCast obj)
    {
        return 0;
    }
    #endregion
}

/// <summary>
/// Compares <see cref="ICrewItem"/> entries by ID, effective department, and character name.
/// </summary>
internal class EqualComparer_ICrewItem : IEqualityComparer<ICrewItem>
{
    #region [ Equals ]
    /// <summary>
    /// Determines whether two crew/guest items match on ID, effective department, and character name.
    /// </summary>
    public bool Equals(ICrewItem x, ICrewItem y) =>
        x.Id == y.Id &&
        x.EffectiveDepartment == y.EffectiveDepartment &&
        ((string.IsNullOrEmpty(x.Character) && string.IsNullOrEmpty(y.Character)) || (x.Character == y.Character));
    #endregion

    #region [ GetHashCode ]
    /// <summary>
    /// Returns a constant hash code for dictionary/set equality grouping.
    /// </summary>
    public int GetHashCode(ICrewItem obj)
    {
        return 0;
    }
    #endregion
}