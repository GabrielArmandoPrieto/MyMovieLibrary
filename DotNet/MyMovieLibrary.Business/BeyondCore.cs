using MD5Hash;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using MyMovieLibrary.Business.Entities.Beyond;
using MyMovieLibrary.Business.Entities.Beyond.Payloads;
using MyMovieLibrary.Business.Entities.Core;
using MyMovieLibrary.Business.Queue;
using MyMovieLibrary.Business.Search;
using MyMovieLibrary.Business.Services;
using MyMovieLibrary.Common;
using MyMovieLibrary.Common.DTOs;
using MyMovieLibrary.Tmdb.DTOs;
using NLog.Filters;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Principal;
using static Azure.Core.HttpHeader;
using static MyMovieLibrary.Business.BeyondCore;

namespace MyMovieLibrary.Business;

public enum EntityToAddDirectoryType
{
    movie,
    tv,
    tvSeason,
    tvEpisode,
    directory
}

public enum AutomaticTranslationType
{
    movie,
    tv,
    tvEpisodesOfTv,
    tvSeason,
    tvEpisodesOfSeason,
    tvEpisode
}

public enum EntityToAddCDType
{
    movie,
    tv,
    tvSeason,
    tvEpisode
}

public class BeyondCore
{
    private readonly ILogger<BeyondCore> _logger;

    #region [ Constructor ]
    /// <summary>
    /// Initializes a new instance of the <see cref="BeyondCore"/> class with required database contexts, external API providers, logging, and translation services.
    /// </summary>
    public BeyondCore(
        BeyondContext beyondContext,
        ILogger<BeyondCore> _logger,
        CoreContext coreContext,
        IApiProvider apiProvider,
        GeminiTranslationService geminiService
    )
    {
        CoreContext = coreContext;
        BeyondContext = beyondContext;
        ApiProvider = apiProvider;
        this._logger = _logger;
        GeminiService = geminiService;
    }
    #endregion

    #region [ Properties ]
    private BeyondContext BeyondContext { get; }
    private CoreContext CoreContext { get; }
    private IApiProvider ApiProvider { get; }
    private GeminiTranslationService GeminiService { get; }
    #endregion

    #region [ ExecuteCodeInsideTransaction ]
    /// <summary>
    /// Opens a database connection and executes the specified asynchronous operation within an explicit transaction,
    /// committing changes if the predicate evaluates to true or rolling back otherwise.
    /// </summary>
    private async Task<T> ExecuteCodeInsideTransaction<T>(Func<T, bool> commitOnPositive, Func<Task<T>> handler)
    {
        await BeyondContext.Database.OpenConnectionAsync();

        using (var transactionCore = await BeyondContext.Database.BeginTransactionAsync())
        {
            try
            {
                var payload = await handler();
                if (commitOnPositive(payload))
                {
                    await BeyondContext.SaveChangesAsync();
                    await transactionCore.CommitAsync();
                }
                else
                {
                    await transactionCore.RollbackAsync();
                }
                return payload;
            }
            catch
            {
                await transactionCore.RollbackAsync();
                throw;
            }
            finally
            {
                await BeyondContext.Database.CloseConnectionAsync();
            }
        }
    }
    #endregion

    #region [ GetBookmarks ]
    /// <summary>
    /// Maps a collection of bookmark entities to localized payload DTOs based on the requested language.
    /// </summary>
    private Entities.Beyond.Payloads.Bookmark[]? GetBookmarks(IEnumerable<Entities.Beyond.Bookmark> b, Languages language)
    {
        #region [ GetBookmarks ]
        Func<IEnumerable<Entities.Beyond.Bookmark>, Entities.Beyond.Payloads.Bookmark[]?> GetBookmarks = b =>
        {
            if (b != null && b.Count() > 0)
            {
                var GetTitle = (Entities.Beyond.Bookmark b1) =>
                {
                    var specs = b1.BookmarksSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language);
                    return specs?.Bookmark ?? b1.Bookmark1;
                };

                return b
                  .Select(n => new Entities.Beyond.Payloads.Bookmark(n.IdBookmark.EncodeNumber(), GetTitle(n)))
                  .ToArray();
            }

            return null;
        };
        #endregion

        #region [ GetBookmarksEN ]
        Func<IEnumerable<Entities.Beyond.Bookmark>, Entities.Beyond.Payloads.Bookmark[]?> GetBookmarksEN = b =>
        {
            if (b != null && b.Count() > 0)
            {
                return b
                  .Select(n => new Entities.Beyond.Payloads.Bookmark(n.IdBookmark.EncodeNumber(), n.Bookmark1))
                  .ToArray();
            }

            return null;
        };
        #endregion

        return language == Languages.en ? GetBookmarksEN(b) : GetBookmarks(b);
    }
    #endregion


    #region [ Directories ]
    public enum DirectoryResults
    {
        Success,
        Error,
        Empty,
        NotExist,
        AlreadyExist,
        NeedsConfirmation,
        InvalidOperation,
        DestinationFolderIsASubfolder
    }

    #region [ Public Methods ]
    public record DirectoryCreateResponse(DirectoryResults Result, DirectoryPayload? Entity = null);

    public record DirectoryPayload(string idDirectory, string directory);

    public record BulkMediaUpdate(string idEntity, EntityToAddDirectoryType type, string? title, string? overview);

    public record EntitiesAddToDirectory(string idEntity, EntityToAddDirectoryType type);

    public record EntityAddRemoveToDirectoryPayload(DirectoryResults result, IEnumerable<DirectoryContentItem>? directoryContents = null);

    public record DirectoryContent(DirectoryItem[] Crumbs, DirectoryContentItem[] Contents, Entities.Beyond.Payloads.Bookmark[]? Bookmarks);
    public record DirectoryItem(string IdDirectory, string Directory);
    public record DirectoryContentItem(
      string Title,
      EntityToAddDirectoryType Type,
      string Id,
      string Url = "",
      string? IdTvSerie = null,
      string? TitleWithNoSE = null,
      string? IdTvSerieSeason = null,
      byte? Season = null,
      short? Episode = null,
      bool? childrens = null,
      int? order = null);

    private Func<IEnumerable<DirectoryContentItem_>, IEnumerable<DirectoryContentItem>> MapArrDirectoryContents_ = arr => arr.Select(n => new DirectoryContentItem(
        n.Title,
        n.Type,
        n.Id.EncodeNumber(),
        n.Url,
        n.IdTvSerie.EncodeNumber(),
        n.TitleWithNoSE,
        n.IdTvSerieSeason.EncodeNumber(),
        n.Season,
        n.Episode,
        n.childrens,
        n.order));

    public record GetDirectoriesMap(string IdDirectory, string Directory, bool Childrens);

    /// <summary>
    /// Creates a new virtual directory under an optional parent directory after validating non-empty and unique naming.
    /// </summary>
    public async Task<DirectoryCreateResponse> DirectoryCreate(string directory, string? parent)
    {
        try
        {
            var x = await DirectoryCreate(directory, parent.DecodeNumber());
            return new(x.Result, x.Entity != null ? new(x.Entity.IdDirectory.EncodeNumber(), x.Entity.Directory1) : null);
        }

        catch
        {
            return new(DirectoryResults.Error);
        }
    }

    /// <summary>
    /// Updates an existing directory's name and/or parent folder, preventing circular moves into its own descendant hierarchy.
    /// </summary>
    public async Task<DirectoryResults> DirectoryUpdate(string idDirectory, string directory, string? parent)
    {
        try
        {
            if (!idDirectory.DecodeNumber().HasValue) { return DirectoryResults.Error; }
            return await DirectoryUpdate(idDirectory.DecodeNumber()!.Value, directory, parent.DecodeNumber());
        }

        catch
        {
            return DirectoryResults.Error;
        }
    }

    /// <summary>
    /// Deletes a directory and its hierarchy, requiring explicit confirmation if it contains nested folders or media items.
    /// </summary>
    public async Task<DirectoryResults> DirectoryDelete(string idDirectory, bool confirmation = false)
    {
        try
        {
            if (!idDirectory.DecodeNumber().HasValue) { return DirectoryResults.Error; }
            return await DirectoryDelete(idDirectory.DecodeNumber()!.Value, confirmation);
        }

        catch
        {
            return DirectoryResults.Error;
        }
    }

    /// <summary>
    /// Retrieves child directories for a given parent directory (or root level when null), indicating whether each contains subfolders or media.
    /// </summary>
    public async Task<List<GetDirectoriesMap>> GetDirectories(string? parentId = null)
    {
        try
        {
            return (await GetDirectories(parentId.DecodeNumber())).Select(n => new GetDirectoriesMap(n.IdDirectory.EncodeNumber(), n.Directory, n.Childrens)).ToList();
        }

        catch
        {
            return new();
        }
    }

    /// <summary>
    /// Retrieves breadcrumb navigation, subdirectories, localized media items, and assigned bookmarks for a specific directory.
    /// </summary>
    public async Task<DirectoryContent?> GetDirectoryContents(string idDirectory, Languages language = Languages.en)
    {
        try
        {
            var x = await GetDirectoryContents(idDirectory.DecodeNumber()!.Value, language);
            return new DirectoryContent(
              x.Crumbs.Select(n => new DirectoryItem(n.IdDirectory.EncodeNumber(), n.Label)).ToArray(),
              x.Contents.Length > 0 ? MapArrDirectoryContents_(x.Contents).ToArray() : [],
              x.Bookmarks);
        }

        catch (Exception ex)
        {
            return null;
        }
    }

    /// <summary>
    /// Retrieves a full search-formatted summary of all media items contained directly within the specified directory.
    /// </summary>
    public async Task<SearchPayload> GetDirectoryContentsSummary(string idDirectory, Languages language = Languages.en)
    {
        try
        {
            var x = await GetDirectoryContentsSummary(idDirectory.DecodeNumber()!.Value, language);
            return new()
            {
                Result = x.Result,
                Payload = x.Payload == null ? null : x.Payload!.Select(n => new SearchResults(
                n.Id.EncodeNumber(),
                n.ReleaseDate,
                n.ImgUrl,
                n.Type,
                n.MediaType,
                n.Title,
                n.Overview,
                n.Cd,
                n.IdCd.EncodeNumber(),
                n.Directory,
                n.IdDirectory.EncodeNumber(),
                n.Serie,
                n.IdSerie.HasValue ? n.IdSerie.Value.EncodeNumber() : null,
                n.Season,
                n.IdSeason.HasValue ? n.IdSeason.Value.EncodeNumber() : null,
                n.Episode,
                n.bookmarks))
            };
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { idDirectory, language });
            return new() { Result = SearchResult.Error };
        }
    }

    /// <summary>
    /// Assigns a media entity or subdirectory to a target directory and inherits all bookmarks associated with the directory and its ancestors.
    /// </summary>
    public async Task<EntityAddRemoveToDirectoryPayload> EntityAddToDirectory(string idDirectory, string idEntity, EntityToAddDirectoryType type, Languages language = Languages.en)
    {
        try
        {
            var x = (await EntityAddToDirectory(idDirectory.DecodeNumber()!.Value, idEntity.DecodeNumber()!.Value, type, language));
            return new(x.result, x.directoryContents != null ? MapArrDirectoryContents_(x.directoryContents) : null);
        }

        catch
        {
            return new(DirectoryResults.Error);
        }
    }

    /// <summary>
    /// Detaches one or more media entities from their assigned directory and returns the updated directory contents.
    /// </summary>
    public async Task<EntityAddRemoveToDirectoryPayload> EntitiesRemoveFromDirectory(string idDirectory, EntitiesAddToDirectory[] items, Languages language = Languages.en)
    {
        try
        {
            var x = (await EntitiesRemoveFromDirectory(idDirectory.DecodeNumber()!.Value, items.Select(n => new EntitiesAddToDirectory_(n.idEntity.DecodeNumber()!.Value, n.type)).ToArray(), language));
            return new(x.result, x.directoryContents != null ? MapArrDirectoryContents_(x.directoryContents) : null);
        }

        catch
        {
            return new(DirectoryResults.Error);
        }
    }
    #endregion

    #region [ Private Methods ]
    protected record BulkMediaUpdate_(int idEntity, EntityToAddDirectoryType type, string? title, string? overview);

    protected record EntitiesAddToDirectory_(int idEntity, EntityToAddDirectoryType type);

    protected record EntityAddRemoveToDirectoryPayload_(DirectoryResults result, IEnumerable<DirectoryContentItem_>? directoryContents = null);

    protected record DirectoryCreateResponse_(DirectoryResults Result, Entities.Beyond.Directory? Entity = null);

    protected async Task<DirectoryCreateResponse_> DirectoryCreate(string directory, int? parent)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(directory)) return new DirectoryCreateResponse_(DirectoryResults.Empty);
            if (BeyondContext.Directories.Any(n => n.Directory1 == directory.Trim() && n.ParentId == parent)) return new DirectoryCreateResponse_(DirectoryResults.AlreadyExist);
            Entities.Beyond.Directory d = new() { Directory1 = directory.Trim() };
            if (parent.HasValue)
            {
                var p = await BeyondContext.Directories.FindAsync(parent);
                if (p != null) d.Parent = p;
            }

            BeyondContext.Directories.Add(d);

            await BeyondContext.SaveChangesAsync();
            return new DirectoryCreateResponse_(DirectoryResults.Success, d);
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { directory, parent });
        }

        return new DirectoryCreateResponse_(DirectoryResults.Error);
    }

    protected async Task<DirectoryResults> DirectoryUpdate(int idDirectory, string directory, int? parent)
    {
        try
        {
            var d = await BeyondContext.Directories.FindAsync(idDirectory);
            if (d == null) return DirectoryResults.NotExist;
            if (string.IsNullOrWhiteSpace(directory)) return DirectoryResults.Empty;
            if (BeyondContext.Directories.Any(n => n.Directory1 == directory.Trim() && n.ParentId == parent && n.IdDirectory != idDirectory)) return DirectoryResults.AlreadyExist;
            Entities.Beyond.Directory? p = parent.HasValue ? await BeyondContext.Directories.FindAsync(parent) : null;
            {
                if (p != null)
                {
                    var crumbs = p.GetDirectoryBreadcrumbs(BeyondContext);
                    if (crumbs.Any(n => n.IdDirectory == idDirectory)) return DirectoryResults.DestinationFolderIsASubfolder;
                }
            }

            d.Directory1 = directory.Trim();
            d.Parent = p;

            await BeyondContext.SaveChangesAsync();
            return DirectoryResults.Success;
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { idDirectory, directory, parent });
        }

        return DirectoryResults.Error;
    }

    /// <summary>
    /// Recursively traverses and marks a directory and all its nested subdirectories for removal from the context.
    /// </summary>
    private void DirectoryDeleteRecursiveCheck(int idDirectory)
    {
        var d = BeyondContext.Directories.Include(n => n.InverseParent).Where(n => n.IdDirectory == idDirectory).FirstOrDefault();
        if (d != null && d.InverseParent.Count() > 0)
        {
            foreach (var d2 in d.InverseParent)
            {
                DirectoryDeleteRecursiveCheck(d2.IdDirectory);
            }
        }

        if (d != null)
        {
            BeyondContext.Directories.Remove(d);
        }
    }
    protected async Task<DirectoryResults> DirectoryDelete(int idDirectory, bool confirmation = false)
    {
        try
        {
            var hasFiles = await BeyondContext.Directories
              .Where(n => n.IdDirectory == idDirectory)
              .AnyAsync(n => n.Movies.Any()
                || n.TvSeries.Any()
                || n.TvSeriesSeasons.Any()
                || n.TvSeriesEpisodes.Any()
                || n.InverseParent.Any());

            if (hasFiles && !confirmation) return DirectoryResults.NeedsConfirmation;
            await ExecuteCodeInsideTransaction(r => r == 1, async () =>
            {
                DirectoryDeleteRecursiveCheck(idDirectory);
                await BeyondContext.SaveChangesAsync();
                return 1;
            });

            return DirectoryResults.Success;
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { idDirectory, confirmation });
        }

        return DirectoryResults.Error;
    }

    protected record GetDirectoriesMap_(int IdDirectory, string Directory, bool Childrens);
    protected async Task<List<GetDirectoriesMap_>> GetDirectories(int? parentId = null)
    {
        return await BeyondContext.Directories
          .Where(n => n.ParentId == parentId)
          .Select(n => new GetDirectoriesMap_(
            n.IdDirectory,
            n.Directory1,
            n.InverseParent.Any()
              || n.Movies.Any()
              || n.TvSeries.Any()
              || n.TvSeriesSeasons.Any()
              || n.TvSeriesEpisodes.Any()
          ))
          .AsNoTracking()
          .ToListAsync();
    }

    /// <summary>
    /// Internal Use...
    /// </summary>
    protected record DirectoryContent_(DirectoryPathNode[] Crumbs, DirectoryContentItem_[] Contents, Entities.Beyond.Payloads.Bookmark[]? Bookmarks);
    protected record DirectoryContentItem_(string Title, EntityToAddDirectoryType Type, int Id, string Url = "", int? IdTvSerie = null, string? TitleWithNoSE = null, int? IdTvSerieSeason = null, byte? Season = null, short? Episode = null, bool? childrens = null, int? order = null);
    /// <summary>
    /// Internal Use...
    /// </summary>
    internal record RenderInfoTvSeriesMap_(int idTvSerie, int idTvSerieSeason, int idTvSerieEpisode, byte season, short episode, string title, string url, int? idDirectory = null, int? idCd = null, int? order = null)
    {
        public string Title => $"S{season.ToString("00")}E{episode.ToString("00")} - {title}";
    }
    protected async Task<DirectoryContent_> GetDirectoryContents(int idDirectory, Languages language = Languages.en)
    {
        #region [ RenderInfoMovies ]
        Func<IEnumerable<Entities.Beyond.Movie>, DirectoryContentItem_[]> RenderInfoMovies = (IEnumerable<Entities.Beyond.Movie> movies0) =>
        {
            if (movies0 == null || !movies0.Any()) return [];

            int[] ids = movies0.Select(n => n.IdMovie).ToArray();
            if (language == Languages.en)
            {
                ids = movies0.Where(n => string.IsNullOrEmpty(n.Title)).Select(n => n.IdMovie).ToArray();
                if (ids.Length > 0)
                {
                    var m0 = CoreContext.Movies.Where(n => ids.Contains(n.IdMovie)).ToDictionary(n => n.IdMovie);
                    var m1 = CoreContext.Movies.Where(n => ids.Contains(n.IdMovie)).ToArray().Select(n => new DirectoryContentItem_(n.Title, EntityToAddDirectoryType.movie, n.IdMovie, n.GetUrlImg, order: n.ReleaseDate.asInt())).ToArray();
                    var m2 = movies0.Where(n => !ids.Contains(n.IdMovie)).Select(n => new DirectoryContentItem_(n.Title!, EntityToAddDirectoryType.movie, n.IdMovie, m0[n.IdMovie].GetUrlImg, order: m0[n.IdMovie].ReleaseDate.asInt()));
                    return m1.Union(m2).ToArray();
                }
            }

            var beyondData = BeyondContext.Movies
                .Include(n => n.MoviesSpecsByLanguages)
                .Where(n => ids.Contains(n.IdMovie))
                .AsNoTracking()
                .ToDictionary(n => n.IdMovie);

            var coreData = CoreContext.Movies
              .Include(n => n.MoviesSpecsByLanguages)
              .Where(n => ids.Contains(n.IdMovie))
              .AsNoTracking()
              .ToDictionary(n => n.IdMovie);

            var finalContents = new List<DirectoryContentItem_>();

            foreach (var id in ids)
            {
                string? resolvedTitle = null;

                resolvedTitle = beyondData[id].MoviesSpecsByLanguages
                  .FirstOrDefault(l => l.IdLanguage == (byte)language)?.Title;

                if (string.IsNullOrEmpty(resolvedTitle))
                    resolvedTitle = beyondData[id].Title;

                if (string.IsNullOrEmpty(resolvedTitle))
                    resolvedTitle = coreData[id].MoviesSpecsByLanguages
                      .FirstOrDefault(l => l.IdLanguage == (byte)language)?.Title;

                if (string.IsNullOrEmpty(resolvedTitle))
                    resolvedTitle = coreData[id].Title;

                finalContents.Add(new DirectoryContentItem_(resolvedTitle!, EntityToAddDirectoryType.movie, id, coreData[id].GetUrlImg, order: coreData[id].ReleaseDate.asInt()));
            }

            return finalContents.OrderBy(n => n.order ?? 9999999999).ToArray();
        };
        #endregion

        #region [ RenderInfoTvSeries ]
        Func<IEnumerable<Entities.Beyond.TvSeries>,
          IEnumerable<Entities.Beyond.TvSeriesSeason>,
          IEnumerable<Entities.Beyond.TvSeriesEpisode>,
          IEnumerable<int>, DirectoryContentItem_[]> RenderInfoTvSeries = (IEnumerable<Entities.Beyond.TvSeries> tvSeries,
                                                      IEnumerable<Entities.Beyond.TvSeriesSeason> tvSeriesSeasons,
                                                      IEnumerable<Entities.Beyond.TvSeriesEpisode> tvSeriesEpisodes,
                                                      IEnumerable<int> tvSeriesEpisodesSetOnOtherCD) =>
      {
          List<RenderInfoTvSeriesMap_> FinalContents = new();

          var selectedTvSeries = !(tvSeries == null || !tvSeries.Any());
          var selectedTvSeriesSeasons = !(tvSeriesSeasons == null || !tvSeriesSeasons.Any());
          var selectedTvSeriesEpisodes = !(tvSeriesEpisodes == null || !tvSeriesEpisodes.Any());

          if (!selectedTvSeries && !selectedTvSeriesSeasons && !selectedTvSeriesEpisodes) return [];

          #region [ ProcessEpisodes ]
          var ProcessEpisodes = (
            IEnumerable<Entities.Core.TvSeries> series,
            IEnumerable<Entities.Core.TvSeriesSeason> seasons,
            IEnumerable<Entities.Core.TvSeriesEpisode> episodes) =>
          {
              try
              {
                  var GetEpisodeIdsToInsert = () => episodes.Select(n => n.IdTvSerieEpisode).Except(FinalContents.Select(n => n.idTvSerieEpisode).Union(tvSeriesEpisodesSetOnOtherCD));
                  var GetEpisodesToInsert = () => from e1 in episodes
                                                  join i in GetEpisodeIdsToInsert() on e1.IdTvSerieEpisode equals i
                                                  select e1;

                  var BeyondEpisodes = BeyondContext.TvSeriesEpisodes
                    .Include(n => n.TvSeriesEpisodeSpecsByLanguages)
                    .Where(n => episodes.Select(n => n.IdTvSerieEpisode).Contains(n.IdTvSerieEpisode)).ToDictionary(n => n.IdTvSerieEpisode);

                  var CoreEpisodes = CoreContext.TvSeriesEpisodes
                    .Include(n => n.TvSeriesEpisodeSpecsByLanguages)
                    .Where(n => episodes.Select(n => n.IdTvSerieEpisode).Contains(n.IdTvSerieEpisode)).ToDictionary(n => n.IdTvSerieEpisode);

                  #region [ GetTitle ]
                  var GetTitle = (int id) =>
                  {
                      if (language == Languages.en) return episodes.First(n => n.IdTvSerieEpisode == id).Title;

                      {
                          if (BeyondEpisodes.TryGetValue(id, out var e))
                          {
                              var specs = e.TvSeriesEpisodeSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language);
                              if (!string.IsNullOrEmpty(specs?.Title))
                              {
                                  return specs.Title;
                              }
                              else if (!string.IsNullOrEmpty(e.Title))
                              {
                                  return e.Title;
                              }
                          }
                      }

                      {
                          var e = CoreEpisodes[id];
                          var specs = e.TvSeriesEpisodeSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language);
                          if (!string.IsNullOrEmpty(specs?.Title))
                          {
                              return specs.Title;
                          }

                          return e.Title;
                      }
                  };
                  #endregion

                  #region [ GetIdCD ]
                  var GetIdCD = (int id) =>
                  {
                      if (BeyondEpisodes.TryGetValue(id, out var e))
                      {
                          if (e.IdCd.HasValue) return e.IdCd;
                      }

                      return null;
                  };
                  #endregion

                  #region [ GetIdDirectory ]
                  var GetIdDirectory = (int id) =>
                  {
                      if (BeyondEpisodes.TryGetValue(id, out var e))
                      {
                          if (e.IdDirectory.HasValue) return e.IdDirectory;
                      }

                      return null;
                  };
                  #endregion

                  var EpisodesToInsert = from e in GetEpisodesToInsert()
                                         join s in seasons on e.IdTvSerieSeason equals s.IdTvSerieSeason
                                         join tv in series on s.IdTvSerie equals tv.IdTvSerie
                                         select new RenderInfoTvSeriesMap_(
                                           s.IdTvSerie,
                                           s.IdTvSerieSeason,
                                           e.IdTvSerieEpisode,
                                           s.Season,
                                           e.Episode,
                                           GetTitle(e.IdTvSerieEpisode),
                                           s.PosterImg ? s.GetUrlImg : tv.GetUrlImg,
                                           GetIdDirectory(e.IdTvSerieEpisode),
                                           GetIdCD(e.IdTvSerieEpisode),
                                           e.AirDate.asInt());

                  FinalContents.AddRange(EpisodesToInsert);
              }

              finally
              {
                  var TvSerieIds = FinalContents.Select(n => n.idTvSerie).Distinct();
                  var TvSerieSeasonIds = FinalContents.Select(n => n.idTvSerieSeason).Distinct();
                  var RecordsByIdSeasonToIgnore = BeyondContext.TvSeriesSeasons
                    .Where(n => TvSerieIds.Contains(n.IdTvSerie)
                        && n.IdDirectory != null
                        && n.IdDirectory != idDirectory)
                    .Select(n => n.IdTvSerieSeason)
                    .ToArray();

                  var RecordsByIdEpisodeToIgnore = BeyondContext.TvSeriesEpisodes
                    .Where(n => TvSerieSeasonIds.Contains(n.IdTvSerieSeason)
                       && n.IdDirectory != null
                       && n.IdDirectory != idDirectory)
                    .Select(n => n.IdTvSerieEpisode)
                    .ToArray();

                  FinalContents = FinalContents.Where(n => (
                    !RecordsByIdSeasonToIgnore.Contains(n.idTvSerieSeason) && !RecordsByIdEpisodeToIgnore.Contains(n.idTvSerieEpisode))
                    || (n.idDirectory ?? 0) == idDirectory).ToList();
              }

              return 1;
          };
          #endregion

          if (selectedTvSeries)
          {
              var tv = CoreContext.TvSeries.Where(n0 => tvSeries!.Select(n => n.IdTvSerie).Contains(n0.IdTvSerie)).ToArray();
              var tvSeasons = CoreContext.TvSeriesSeasons.Where(n0 => tv.Select(n => n.IdTvSerie).Contains(n0.IdTvSerie)).ToArray();
              var tvEpisodes = CoreContext.TvSeriesEpisodes.Where(n0 => tvSeasons.Select(n => n.IdTvSerieSeason).Contains(n0.IdTvSerieSeason)).ToArray();
              ProcessEpisodes(tv, tvSeasons, tvEpisodes);
          }

          if (selectedTvSeriesSeasons)
          {
              var tv = CoreContext.TvSeries.Where(n0 => tvSeriesSeasons!.Select(n => n.IdTvSerie).Contains(n0.IdTvSerie)).ToArray();
              var tvSeasons = CoreContext.TvSeriesSeasons.Where(n0 => tvSeriesSeasons!.Select(n => n.IdTvSerieSeason).Contains(n0.IdTvSerieSeason)).ToArray();
              var tvEpisodes = CoreContext.TvSeriesEpisodes.Where(n0 => tvSeasons.Select(n => n.IdTvSerieSeason).Contains(n0.IdTvSerieSeason)).ToArray();
              ProcessEpisodes(tv, tvSeasons, tvEpisodes);
          }

          if (selectedTvSeriesEpisodes)
          {
              var tvEpisodes = CoreContext.TvSeriesEpisodes.Where(n0 => tvSeriesEpisodes!.Select(n => n.IdTvSerieEpisode).Contains(n0.IdTvSerieEpisode)).ToArray();
              var tvSeasons = CoreContext.TvSeriesSeasons.Where(n0 => tvEpisodes.Select(n => n.IdTvSerieSeason).Contains(n0.IdTvSerieSeason)).ToArray();
              var tv = CoreContext.TvSeries.Where(n0 => tvSeasons.Select(n => n.IdTvSerie).Contains(n0.IdTvSerie)).ToArray();
              ProcessEpisodes(tv, tvSeasons, tvEpisodes);
          }

          return FinalContents.Select(n => new DirectoryContentItem_(
            n.Title,
            EntityToAddDirectoryType.tvEpisode,
            n.idTvSerieEpisode,
            n.url,
            n.idTvSerie,
            n.title,
            n.idTvSerieSeason,
            n.season,
            n.episode,
            null,
            n.order))
          .OrderBy(n => n.order)
          .ToArray();
      };
        #endregion

        #region [ RenderInfoDirectories ]
        Func<Task<DirectoryContentItem_[]>> RenderInfoDirectories = async () =>
        {
            var x = await GetDirectories(idDirectory);
            return x.Select(n => new DirectoryContentItem_(Title: n.Directory, Type: EntityToAddDirectoryType.directory, Id: n.IdDirectory, childrens: n.Childrens, order: null))
              .OrderBy(n => n.Title)
              .ToArray();
        };
        #endregion

        var Subdirectories = await RenderInfoDirectories();

        var n = await BeyondContext.Directories
          .Include(n => n.Movies)
          .Include(n => n.TvSeries)
          .Include(n => n.TvSeriesSeasons)
          .Include(n => n.TvSeriesEpisodes)
          .Include(n => n.DirectoriesBookmarksTags)
            .ThenInclude(n => n.IdBookmarkNavigation)
              .ThenInclude(n => n.BookmarksSpecsByLanguages)
          .Where(n => n.IdDirectory == idDirectory)
          .AsNoTracking()
          .AsSplitQuery()
          .Select(n => new
          {
              Crumbs = n.GetDirectoryBreadcrumbs(BeyondContext),
              Bookmarks = n.DirectoriesBookmarksTags.Select(n1 => n1.IdBookmarkNavigation),
              n.Movies,
              n.TvSeries,
              n.TvSeriesSeasons,
              n.TvSeriesEpisodes
          }).FirstAsync();

        var SeasonIds = n.TvSeriesSeasons.Select(n => n.IdTvSerieSeason).ToArray();
        var tvSeriesEpisodesSetOnOtherCD = (await BeyondContext.TvSeriesEpisodes
          .Where(n => SeasonIds.Contains(n.IdTvSerieSeason) && (n.IdDirectory != null && n.IdDirectory != idDirectory))
          .AsNoTracking()
          .ToArrayAsync())
          .Select(n => n.IdTvSerieEpisode);

        var Contents0 = RenderInfoMovies(n.Movies)
          .Union(RenderInfoTvSeries(n.TvSeries, n.TvSeriesSeasons, n.TvSeriesEpisodes, tvSeriesEpisodesSetOnOtherCD));

        List<DirectoryContentItem_> Contents = new();
        if (Subdirectories.Count() > 0) Contents.AddRange(Subdirectories);
        if (Contents0.Count() > 0) Contents.AddRange(Contents0.OrderBy(n => n.order).ThenBy(n => n.Title));

        return new DirectoryContent_(n!.Crumbs, Contents.ToArray(), GetBookmarks(n.Bookmarks, language));
    }

    public async Task<SearchPayload_> GetDirectoryContentsSummary(int idDirectory, Languages language = Languages.en)
    {
        var directoryData = await BeyondContext.Directories
          .Include(n => n.Movies)
          .Include(n => n.TvSeries)
          .Include(n => n.TvSeriesSeasons)
          .Include(n => n.TvSeriesEpisodes)
          .Where(n => n.IdDirectory == idDirectory)
          .AsNoTracking()
          .AsSplitQuery()
          .Select(n => new
          {
              Movies = n.Movies.Select(n => new EntitiesAddToDirectory_(n.IdMovie, EntityToAddDirectoryType.movie)),
              TvSeries = n.TvSeries.Select(n => new EntitiesAddToDirectory_(n.IdTvSerie, EntityToAddDirectoryType.tv)),
              TvSeasons = n.TvSeriesSeasons.Select(n => new EntitiesAddToDirectory_(n.IdTvSerieSeason, EntityToAddDirectoryType.tvSeason)),
              TvEpisodes = n.TvSeriesEpisodes.Select(n => new EntitiesAddToDirectory_(n.IdTvSerieEpisode, EntityToAddDirectoryType.tvEpisode))
          })
          .FirstOrDefaultAsync();

        var defaultValue = () => new SearchPayload_ { Result = SearchResult.Success, Payload = [] };
        if (directoryData == null)
        {
            return defaultValue();
        }

        var items = directoryData.Movies
          .Concat(directoryData.TvSeries)
          .Concat(directoryData.TvSeasons)
          .Concat(directoryData.TvEpisodes).ToArray();

        if (items.Length == 0)
        {
            return defaultValue();
        }

        return await Search_(criteria: null, language: language, page: 1000, pageSize: 20, allPages: true, items: items);
    }

    protected async Task<EntityAddRemoveToDirectoryPayload_> EntityAddToDirectory(int idDirectory, int idEntity, EntityToAddDirectoryType type, Languages language = Languages.en)
    {
        try
        {
            var d = await BeyondContext.Directories.FindAsync(idDirectory);
            if (d == null) return new EntityAddRemoveToDirectoryPayload_(DirectoryResults.NotExist);

            var bookmarksFound = await d.GetBookmarksForDirectoryAndAncestors(BeyondContext);
            var setValues = (IEntityToAddDirectoryCD obj) =>
            {
                obj.Id = idEntity;
                obj.IdDirectory = idDirectory;
            };

            var NotExistPayload = () => new EntityAddRemoveToDirectoryPayload_(DirectoryResults.NotExist);

            switch (type)
            {
                case EntityToAddDirectoryType.movie:
                    {
                        if (!await CoreContext.Movies.AnyAsync(n => n.IdMovie == idEntity)) return NotExistPayload();
                        var MyMovie = await BeyondContext.Movies.FindAsync(idEntity);

                        #region [ AddBookmarksFromDirectory ]
                        var AddBookmarksFromDirectory = async (Entities.Beyond.Movie m) =>
                        {
                            if (bookmarksFound.Count() > 0)
                            {
                                var BookmarkIds = bookmarksFound.Select(n => n.IdBookmark);
                                var BookmarksOnDB = await BeyondContext.MoviesBookmarksTags
                                  .Where(n => n.IdMovie == m.Id && BookmarkIds.Contains(n.IdBookmark))
                                  .AsNoTracking()
                                  .ToListAsync();

                                var EntitiesToAdd = BookmarkIds.Except(BookmarksOnDB.Select(n => n.IdBookmark)).Select(n => new Entities.Beyond.MoviesBookmarksTag
                                {
                                    IdBookmark = n,
                                    IdMovie = m.Id
                                });

                                BeyondContext.MoviesBookmarksTags.AddRange(EntitiesToAdd);
                            }
                        };
                        #endregion

                        if (MyMovie == null)
                        {
                            Entities.Beyond.Movie m = new();
                            setValues(m);
                            BeyondContext.Movies.Add(m);
                            await AddBookmarksFromDirectory(m);
                        }
                        else
                        {
                            setValues(MyMovie);
                            await AddBookmarksFromDirectory(MyMovie);
                        }
                    }
                    break;

                case EntityToAddDirectoryType.tv:
                    {
                        if (!await CoreContext.TvSeries.AnyAsync(n => n.IdTvSerie == idEntity)) return NotExistPayload();
                        var MyTvSerie = await BeyondContext.TvSeries.FindAsync(idEntity);

                        #region [ AddBookmarksFromDirectory ]
                        var AddBookmarksFromDirectory = async (Entities.Beyond.TvSeries m) =>
                        {
                            if (bookmarksFound.Count() > 0)
                            {
                                var BookmarkIds = bookmarksFound.Select(n => n.IdBookmark);
                                var BookmarksOnDB = await BeyondContext.TvSeriesBookmarksTags
                                  .Where(n => n.IdTvSerie == m.Id && BookmarkIds.Contains(n.IdBookmark))
                                  .AsNoTracking()
                                  .ToListAsync();

                                var EntitiesToAdd = BookmarkIds.Except(BookmarksOnDB.Select(n => n.IdBookmark)).Select(n => new Entities.Beyond.TvSeriesBookmarksTag
                                {
                                    IdBookmark = n,
                                    IdTvSerie = m.Id
                                });

                                BeyondContext.TvSeriesBookmarksTags.AddRange(EntitiesToAdd);
                            }
                        };
                        #endregion

                        if (MyTvSerie == null)
                        {
                            Entities.Beyond.TvSeries m = new();
                            setValues(m);
                            BeyondContext.TvSeries.Add(m);
                            await AddBookmarksFromDirectory(m);
                        }
                        else
                        {
                            setValues(MyTvSerie);
                            await AddBookmarksFromDirectory(MyTvSerie);
                        }
                    }
                    break;

                case EntityToAddDirectoryType.tvSeason:
                    {
                        if (!await CoreContext.TvSeriesSeasons.AnyAsync(n => n.IdTvSerieSeason == idEntity)) return NotExistPayload();
                        var MyTvSeason = await BeyondContext.TvSeriesSeasons.FindAsync(idEntity);
                        var MyCore = await CoreContext.TvSeriesSeasons.FindAsync(idEntity);

                        #region [ AddBookmarksFromDirectory ]
                        var AddBookmarksFromDirectory = async (Entities.Beyond.TvSeriesSeason m) =>
                        {
                            if (bookmarksFound.Count() > 0)
                            {
                                var BookmarkIds = bookmarksFound.Select(n => n.IdBookmark);
                                var BookmarksOnDB = await BeyondContext.TvSeriesSeasonBookmarksTags
                                  .Where(n => n.IdTvSerieSeason == m.Id && BookmarkIds.Contains(n.IdBookmark))
                                  .AsNoTracking()
                                  .ToListAsync();

                                var EntitiesToAdd = BookmarkIds.Except(BookmarksOnDB.Select(n => n.IdBookmark)).Select(n => new Entities.Beyond.TvSeriesSeasonBookmarksTag
                                {
                                    IdBookmark = n,
                                    IdTvSerieSeason = m.Id
                                });

                                BeyondContext.TvSeriesSeasonBookmarksTags.AddRange(EntitiesToAdd);
                            }
                        };
                        #endregion

                        if (MyTvSeason == null)
                        {
                            Entities.Beyond.TvSeriesSeason m = new();
                            setValues(m);
                            m.IdTvSerie = MyCore!.IdTvSerie;
                            m.IdTvSerieSeason = MyCore.IdTvSerieSeason;
                            m.Season = MyCore!.Season;
                            BeyondContext.TvSeriesSeasons.Add(m);
                            await AddBookmarksFromDirectory(m);
                        }
                        else
                        {
                            setValues(MyTvSeason);
                            await AddBookmarksFromDirectory(MyTvSeason);
                        }
                    }
                    break;

                case EntityToAddDirectoryType.tvEpisode:
                    {
                        if (!await CoreContext.TvSeriesEpisodes.AnyAsync(n => n.IdTvSerieEpisode == idEntity)) return NotExistPayload();
                        var MyTvEpisode = await BeyondContext.TvSeriesEpisodes.FindAsync(idEntity);
                        var MyCore = await CoreContext.TvSeriesEpisodes.FindAsync(idEntity);

                        #region [ AddBookmarksFromDirectory ]
                        var AddBookmarksFromDirectory = async (Entities.Beyond.TvSeriesEpisode m) =>
                        {
                            if (bookmarksFound.Count() > 0)
                            {
                                var BookmarkIds = bookmarksFound.Select(n => n.IdBookmark);
                                var BookmarksOnDB = await BeyondContext.TvSeriesEpisodeBookmarksTags
                                  .Where(n => n.IdTvSerieEpisode == m.Id && BookmarkIds.Contains(n.IdBookmark))
                                  .AsNoTracking()
                                  .ToListAsync();

                                var EntitiesToAdd = BookmarkIds.Except(BookmarksOnDB.Select(n => n.IdBookmark)).Select(n => new Entities.Beyond.TvSeriesEpisodeBookmarksTag
                                {
                                    IdBookmark = n,
                                    IdTvSerieEpisode = m.Id
                                });

                                BeyondContext.TvSeriesEpisodeBookmarksTags.AddRange(EntitiesToAdd);
                            }
                        };
                        #endregion

                        if (MyTvEpisode == null)
                        {
                            Entities.Beyond.TvSeriesEpisode m = new();
                            setValues(m);
                            m.IdTvSerieSeason = MyCore!.IdTvSerieSeason;
                            m.Episode = MyCore.Episode;
                            BeyondContext.TvSeriesEpisodes.Add(m);
                            await AddBookmarksFromDirectory(m);
                        }
                        else
                        {
                            setValues(MyTvEpisode);
                            await AddBookmarksFromDirectory(MyTvEpisode);
                        }
                    }

                    break;

                case EntityToAddDirectoryType.directory:
                    if (!await BeyondContext.Directories.AnyAsync(n => n.IdDirectory == idEntity)) return NotExistPayload();
                    if (idEntity == idDirectory) return new EntityAddRemoveToDirectoryPayload_(DirectoryResults.InvalidOperation);
                    var MyDirectory = await BeyondContext.Directories.FindAsync(idEntity);
                    if (MyDirectory == null)
                    {
                        return new EntityAddRemoveToDirectoryPayload_(DirectoryResults.NotExist);
                    }

                    MyDirectory.ParentId = idDirectory;
                    break;
            }

            await BeyondContext.SaveChangesAsync();
            return new EntityAddRemoveToDirectoryPayload_(DirectoryResults.Success, (await GetDirectoryContents(idDirectory, language)).Contents);
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { idDirectory, idEntity, type, language });
        }

        return new EntityAddRemoveToDirectoryPayload_(DirectoryResults.Error);
    }

    protected async Task<EntityAddRemoveToDirectoryPayload_> EntitiesRemoveFromDirectory(int idDirectory, EntitiesAddToDirectory_[] items, Languages language = Languages.en)
    {
        try
        {
            var GetItemsBy = (EntityToAddDirectoryType type) =>
            {
                if (items.Where(n => n.type == type).Select(n => n.idEntity).ToArray() is var ids && ids.Length > 0) return ids;
                return new int[0];
            };

            var MovieIds = GetItemsBy(EntityToAddDirectoryType.movie);
            var TvIds = GetItemsBy(EntityToAddDirectoryType.tv);
            var SeasonIds = GetItemsBy(EntityToAddDirectoryType.tvSeason);
            var EpisodeIds = GetItemsBy(EntityToAddDirectoryType.tvEpisode);

            var MoviesFound = MovieIds.Length > 0 ? await BeyondContext.Movies.Where(n => MovieIds.Contains(n.IdMovie)).ToListAsync() : new List<Entities.Beyond.Movie>();
            var TvsFound = TvIds.Length > 0 ? await BeyondContext.TvSeries.Where(n => TvIds.Contains(n.IdTvSerie)).ToListAsync() : new List<Entities.Beyond.TvSeries>();
            var TvSeasonFound = SeasonIds.Length > 0 ? await BeyondContext.TvSeriesSeasons.Where(n => SeasonIds.Contains(n.IdTvSerieSeason)).ToListAsync() : new List<Entities.Beyond.TvSeriesSeason>();
            var TvEpisodeFound = EpisodeIds.Length > 0 ? await BeyondContext.TvSeriesEpisodes.Where(n => EpisodeIds.Contains(n.IdTvSerieEpisode)).ToListAsync() : new List<Entities.Beyond.TvSeriesEpisode>();

            List<IEntityToAddDirectoryCD> recordsToUpdate =
            [
              ..MoviesFound,
        ..TvsFound,
        ..TvSeasonFound,
        ..TvEpisodeFound,
      ];
            recordsToUpdate.ForEach(record => record.IdDirectory = null);

            await BeyondContext.SaveChangesAsync();
            return new EntityAddRemoveToDirectoryPayload_(DirectoryResults.Success, (await GetDirectoryContents(idDirectory, language)).Contents);
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { idDirectory, items, language });
        }

        return new EntityAddRemoveToDirectoryPayload_(DirectoryResults.Error);
    }
    #endregion
    #endregion

    #region [ Bookmarks ]
    public enum BookmarkResults
    {
        Success,
        Error,
        Empty,
        NotExist,
        AlreadyExist,
        NeedsConfirmation,
        canCreateOnlyOnEN
    }

    #region [ Public Methods ]
    public record BookmarkPayload(string idBookmark, string bookmark);

    public record BookmarkCreateResponse(BookmarkResults Result, BookmarkPayload? Entity = null);

    public record BookmarkSelectResponse(string idBookmark, string bookmark, string? notes);

    /// <summary>
    /// Searches and paginates bookmarks matching the optional criteria, resolving localized titles and notes for the specified language.
    /// </summary>
    public async Task<IEnumerable<BookmarkSelectResponse>> BookmarkSelect(string? criteria, Languages language, int page, int pageSize = -1)
    {
        try
        {
            return (await BookmarkSelect_(criteria, language, page, pageSize))
              .Select(n => new BookmarkSelectResponse(n.idBookmark.EncodeNumber(), n.bookmark, n.notes));

        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { criteria, language, page, pageSize });
            return [];
        }
    }

    /// <summary>
    /// Creates a new bookmark tag (enforcing English as the base creation language) after validating uniqueness.
    /// </summary>
    public async Task<BookmarkCreateResponse> BookmarkCreate(string bookmark, string? notes, Languages language = Languages.en)
    {
        try
        {
            if (language != Languages.en) return new BookmarkCreateResponse(BookmarkResults.canCreateOnlyOnEN);
            var x = await BookmarkCreate_(bookmark, notes, language);
            return new(x.Result, x.Entity == null ? null : new(x.Entity.IdBookmark.EncodeNumber(), x.Entity.Bookmark1));
        }

        catch
        {
            return new(BookmarkResults.Error);
        }
    }

    /// <summary>
    /// Updates a bookmark's base English values or creates/updates its localized specification for a secondary language.
    /// </summary>
    public async Task<BookmarkResults> BookmarkUpdate(string idBookmark, string bookmark, string? notes, Languages language = Languages.en)
    {
        try
        {
            return await BookmarkUpdate((short)idBookmark.DecodeNumber()!.Value, bookmark, notes, language);
        }

        catch
        {
            return BookmarkResults.Error;
        }
    }

    /// <summary>
    /// Deletes a bookmark tag, requiring explicit confirmation if it is currently assigned to any media items.
    /// </summary>
    public async Task<BookmarkResults> BookmarkDelete(string idBookmark, bool confirmation = false)
    {
        try
        {
            return await BookmarkDelete((short)idBookmark.DecodeNumber()!.Value, confirmation);
        }

        catch
        {
            return BookmarkResults.Error;
        }
    }

    /// <summary>
    /// Recursively applies a bookmark tag to all media items inside a directory and its subdirectories.
    /// </summary>
    public async Task<BookmarkResults> BookmarksAddToContentsInDirectory(string idBookmark, string idDirectory)
    {
        try
        {
            return await BookmarksAddToContentsInDirectory((short)idBookmark.DecodeNumber()!.Value, idDirectory.DecodeNumber()!.Value);
        }

        catch
        {
            return BookmarkResults.Error;
        }
    }

    /// <summary>
    /// Recursively removes a bookmark tag from all media items inside a directory and its subdirectories.
    /// </summary>
    public async Task<BookmarkResults> BookmarksRemoveContentsFromDirectory(string idBookmark, string idDirectory)
    {
        try
        {
            return await BookmarksRemoveContentsFromDirectory((short)idBookmark.DecodeNumber()!.Value, idDirectory.DecodeNumber()!.Value);
        }

        catch
        {
            return BookmarkResults.Error;
        }
    }

    /// <summary>
    /// Attaches or detaches a bookmark tag to/from a single media entity or recursively across a directory tree.
    /// </summary>
    public async Task<BookmarkResults> BookmarksAddTo(string idBookmark, string idEntity, EntityToAddDirectoryType type, bool runingInsideATransaction = false)
    {
        try
        {
            return await BookmarksAddTo((short)idBookmark.DecodeNumber()!.Value, idEntity.DecodeNumber()!.Value, type, runingInsideATransaction);
        }

        catch
        {
            return BookmarkResults.Error;
        }
    }

    public async Task<BookmarkResults> BookmarksRemoveFrom(string idBookmark, string idEntity, EntityToAddDirectoryType type, bool runingInsideATransaction = false)
    {
        try
        {
            return await BookmarksRemoveFrom((short)idBookmark.DecodeNumber()!.Value, idEntity.DecodeNumber()!.Value, type, runingInsideATransaction);
        }

        catch
        {
            return BookmarkResults.Error;
        }
    }

    /// <summary>
    /// Attaches or detaches a bookmark tag across a batch of media entities within a single database transaction.
    /// </summary>
    public async Task<BookmarkResults> BookmarksAddToEntities(string idBookmark, EntitiesAddToDirectory[] items)
    {
        try
        {
            return await BookmarksAddToEntities((short)idBookmark.DecodeNumber()!.Value, items.Select(n => new EntitiesAddToDirectory_(n.idEntity.DecodeNumber()!.Value, n.type)).ToArray());
        }

        catch
        {
            return BookmarkResults.Error;
        }
    }

    public async Task<BookmarkResults> BookmarksRemoveFromEntities(string idBookmark, EntitiesAddToDirectory[] items)
    {
        try
        {
            return await BookmarksRemoveFromEntities((short)idBookmark.DecodeNumber()!.Value, items.Select(n => new EntitiesAddToDirectory_(n.idEntity.DecodeNumber()!.Value, n.type)).ToArray());
        }

        catch
        {
            return BookmarkResults.Error;
        }
    }
    #endregion

    #region [ Private Methods ]
    private record BookmarkCreateResponse_(BookmarkResults Result, Entities.Beyond.Bookmark? Entity = null);

    private record BookmarkSelectResponse_(short idBookmark, string bookmark, string? notes);
    private async Task<IEnumerable<BookmarkSelectResponse_>> BookmarkSelect_(string? criteria, Languages language, int page, int pageSize = -1)
    {
        var GetRecords = async () =>
        {
            if (language == Languages.en)
            {
                if (criteria.IsNullOrEmpty())
                {
                    return (await BeyondContext.Bookmarks
                      .AsNoTracking()
                      .ToArrayAsync())
                      .Select(n => new BookmarkSelectResponse_(n.IdBookmark, n.Bookmark1, n.Notes));
                }

                return (await BeyondContext.Bookmarks
                  .Where(n => n.Bookmark1.Contains(criteria!) || (n.Notes != null && n.Notes.Contains(criteria!)))
                  .AsNoTracking()
                  .ToArrayAsync())
                  .Select(n => new BookmarkSelectResponse_(n.IdBookmark, n.Bookmark1, n.Notes));
            }

            var GetBookmarksSpecs = async () =>
            {
                if (criteria.IsNullOrEmpty())
                {
                    return await BeyondContext.BookmarksSpecsByLanguages
                      .Where(n => n.IdLanguage == (byte)language)
                      .AsNoTracking()
                      .ToDictionaryAsync(n => n.IdBookmark);
                }

                return await BeyondContext.BookmarksSpecsByLanguages
                  .Where(n => n.IdLanguage == (byte)language && (n.Bookmark.Contains(criteria!) || (n.Notes != null && n.Notes.Contains(criteria!))))
                  .AsNoTracking()
                  .ToDictionaryAsync(n => n.IdBookmark);
            };
            var BookmarkSpecs = await GetBookmarksSpecs();
            var BookmarkIds = BookmarkSpecs.Select(n => n.Value.IdBookmark);

            return (await BeyondContext.Bookmarks
              .Where(n => (criteria != null && BookmarkIds.Contains(n.IdBookmark)) || (criteria == null || criteria == ""))
              .AsNoTracking()
              .ToArrayAsync())
              .Select(n =>
              {
                  Entities.Beyond.BookmarksSpecsByLanguage? spec = null;
                  if (BookmarkSpecs.ContainsKey(n.IdBookmark)) spec = BookmarkSpecs[n.IdBookmark];
                  return new BookmarkSelectResponse_(n.IdBookmark, spec?.Bookmark ?? n.Bookmark1, spec?.Notes ?? n.Notes);
              });
        };

        var result = await GetRecords();
        if (pageSize > 0)
        {
            return result
              .OrderBy(n => n.bookmark)
              .Skip((page - 1) * pageSize)
              .Take(pageSize);
        }

        return result.OrderBy(n => n.bookmark);
    }

    private async Task<BookmarkCreateResponse_> BookmarkCreate_(string bookmark, string? notes, Languages language = Languages.en)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(bookmark)) return new BookmarkCreateResponse_(BookmarkResults.Empty);
            if (BeyondContext.Bookmarks.Any(n => n.Bookmark1 == bookmark.Trim())) return new BookmarkCreateResponse_(BookmarkResults.AlreadyExist);
            Entities.Beyond.Bookmark b = new()
            {
                Bookmark1 = bookmark.Trim(),
                Notes = notes != null ? notes.Trim() : null
            };

            if (language != Languages.en)
            {
                b.BookmarksSpecsByLanguages = [new() {
          IdLanguage = (byte)language,
          Bookmark = b.Bookmark1,
          Notes = b.Notes
        }];
            }

            BeyondContext.Bookmarks.Add(b);

            await BeyondContext.SaveChangesAsync();
            return new BookmarkCreateResponse_(BookmarkResults.Success, b);
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { bookmark, notes, language });
        }

        return new BookmarkCreateResponse_(BookmarkResults.Error);
    }

    private async Task<BookmarkResults> BookmarkUpdate(short idBookmark, string bookmark, string? notes, Languages language = Languages.en)
    {
        try
        {
            var b = await BeyondContext
              .Bookmarks
              .Include(n => n.BookmarksSpecsByLanguages)
              .FirstOrDefaultAsync(n => n.IdBookmark == idBookmark);

            if (b == null) return BookmarkResults.NotExist;
            if (string.IsNullOrWhiteSpace(bookmark)) return BookmarkResults.Empty;
            if (BeyondContext.Bookmarks.Any(n => n.Bookmark1 == bookmark.Trim() && n.IdBookmark != idBookmark)) return BookmarkResults.AlreadyExist;

            if (language == Languages.en)
            {
                b.Bookmark1 = bookmark.Trim();
                b.Notes = notes != null ? notes.Trim() : null;
            }
            else
            {
                var b2 = b.BookmarksSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language);
                if (b2 == null)
                {
                    b.BookmarksSpecsByLanguages.Add(new()
                    {
                        IdLanguage = (byte)language,
                        Bookmark = bookmark.Trim(),
                        Notes = notes != null ? notes.Trim() : null
                    });
                }
                else
                {
                    b2.Bookmark = bookmark.Trim();
                    b2.Notes = notes != null ? notes.Trim() : null;
                }
            }

            await BeyondContext.SaveChangesAsync();
            return BookmarkResults.Success;
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { idBookmark, bookmark, notes, language });
        }

        return BookmarkResults.Error;
    }

    private async Task<BookmarkResults> BookmarkDelete(short idBookmark, bool confirmation = false)
    {
        try
        {
            var hasReferences = await BeyondContext.Bookmarks
              .Where(n => n.IdBookmark == idBookmark)
              .AnyAsync(n => n.MoviesBookmarksTags.Any()
                || n.TvSeriesBookmarksTags.Any()
                || n.TvSeriesSeasonBookmarksTags.Any()
                || n.TvSeriesEpisodeBookmarksTags.Any());

            if (hasReferences && !confirmation) return BookmarkResults.NeedsConfirmation;
            var b = await BeyondContext.Bookmarks.FindAsync(idBookmark);
            if (b != null)
            {
                BeyondContext.Bookmarks.Remove(b);
                await BeyondContext.SaveChangesAsync();
            }

            return BookmarkResults.Success;
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { idBookmark, confirmation });
        }

        return BookmarkResults.Error;
    }

    internal async Task<BookmarkResults> BookmarksAddToContentsInDirectory(short idBookmark, int idDirectory)
    {
        #region [ AddTagMovie ]
        Func<int, Task<BookmarkResults>> AddTagMovie = async (int id) =>
        {
            if (await BeyondContext.MoviesBookmarksTags.AnyAsync(n => n.IdMovie == id && n.IdBookmark == idBookmark))
            {
                return BookmarkResults.Success;
            }

            BeyondContext.MoviesBookmarksTags.Add(new()
            {
                IdMovie = id,
                IdBookmark = idBookmark
            });

            return BookmarkResults.Success;
        };
        #endregion

        #region [ AddTagTv ]
        Func<int, Task<BookmarkResults>> AddTagTv = async (int id) =>
        {
            if (await BeyondContext.TvSeriesBookmarksTags.AnyAsync(n => n.IdTvSerie == id && n.IdBookmark == idBookmark))
            {
                return BookmarkResults.Success;
            }

            BeyondContext.TvSeriesBookmarksTags.Add(new()
            {
                IdTvSerie = id,
                IdBookmark = idBookmark
            });

            return BookmarkResults.Success;
        };
        #endregion

        #region [ AddTagTvSeason ]
        Func<int, Task<BookmarkResults>> AddTagTvSeason = async (int id) =>
        {
            if (await BeyondContext.TvSeriesSeasonBookmarksTags.AnyAsync(n => n.IdTvSerieSeason == id && n.IdBookmark == idBookmark))
            {
                return BookmarkResults.Success;
            }

            BeyondContext.TvSeriesSeasonBookmarksTags.Add(new()
            {
                IdTvSerieSeason = id,
                IdBookmark = idBookmark
            });

            return BookmarkResults.Success;
        };
        #endregion

        #region [ AddTagTvEpisode ]
        Func<int, Task<BookmarkResults>> AddTagTvEpisode = async (int id) =>
        {
            if (await BeyondContext.TvSeriesEpisodeBookmarksTags.AnyAsync(n => n.IdTvSerieEpisode == id && n.IdBookmark == idBookmark))
            {
                return BookmarkResults.Success;
            }

            BeyondContext.TvSeriesEpisodeBookmarksTags.Add(new()
            {
                IdTvSerieEpisode = id,
                IdBookmark = idBookmark
            });

            return BookmarkResults.Success;
        };
        #endregion

        var MyDirectory = await BeyondContext.Directories
      .Include(n => n.Movies)
      .Include(n => n.TvSeries)
      .Include(n => n.TvSeriesSeasons)
      .Include(n => n.TvSeriesEpisodes)
      .Include(n => n.InverseParent)
      .Where(n => n.IdDirectory == idDirectory)
      .FirstOrDefaultAsync();

        if (MyDirectory == null)
        {
            return BookmarkResults.NotExist;
        }

        var contents = MyDirectory.Movies.Select(n => new { Type = EntityToAddDirectoryType.movie, Id = n.IdMovie })
          .Union(MyDirectory.TvSeries.Select(n => new { Type = EntityToAddDirectoryType.tv, Id = n.IdTvSerie }))
          .Union(MyDirectory.TvSeriesSeasons.Select(n => new { Type = EntityToAddDirectoryType.tvSeason, Id = n.IdTvSerieSeason }).Distinct())
          .Union(MyDirectory.TvSeriesEpisodes.Select(n => new { Type = EntityToAddDirectoryType.tvEpisode, Id = n.IdTvSerieEpisode }));

        var IsPositive = (BookmarkResults result) => new BookmarkResults[] { BookmarkResults.Success }.Contains(result);
        foreach (var item in contents)
        {
            switch (item.Type)
            {
                case EntityToAddDirectoryType.movie:
                    {
                        var x = await AddTagMovie(item.Id!);
                        if (!IsPositive(x)) return x;
                    }
                    break;

                case EntityToAddDirectoryType.tv:
                    {
                        var x = await AddTagTv(item.Id!);
                        if (!IsPositive(x)) return x;
                    }
                    break;

                case EntityToAddDirectoryType.tvSeason:
                    {
                        var x = await AddTagTvSeason(item.Id!);
                        if (!IsPositive(x)) return x;
                    }
                    break;

                case EntityToAddDirectoryType.tvEpisode:
                    {
                        var x = await AddTagTvEpisode(item.Id!);
                        if (!IsPositive(x)) return x;
                    }
                    break;
            }
        }

        foreach (var directory in MyDirectory.InverseParent)
        {
            var x = await BookmarksAddToContentsInDirectory(idBookmark, directory.IdDirectory);
            if (x != BookmarkResults.Success) return x;
        }

        return BookmarkResults.Success;
    }

    internal async Task<BookmarkResults> BookmarksRemoveContentsFromDirectory(short idBookmark, int idDirectory)
    {
        #region [ RemoveTagMovie ]
        Func<int, Task<BookmarkResults>> RemoveTagMovie = async (int id) =>
        {
            var b = await BeyondContext.MoviesBookmarksTags.FirstOrDefaultAsync(n => n.IdMovie == id && n.IdBookmark == idBookmark);
            if (b != null) BeyondContext.MoviesBookmarksTags.Remove(b);
            return BookmarkResults.Success;
        };
        #endregion

        #region [ RemoveTagTv ]
        Func<int, Task<BookmarkResults>> RemoveTagTv = async (int id) =>
        {
            var b = await BeyondContext.TvSeriesBookmarksTags.FirstOrDefaultAsync(n => n.IdTvSerie == id && n.IdBookmark == idBookmark);
            if (b != null) BeyondContext.TvSeriesBookmarksTags.Remove(b);
            return BookmarkResults.Success;
        };
        #endregion

        #region [ RemoveTagTvSeason ]
        Func<int, Task<BookmarkResults>> RemoveTagTvSeason = async (int id) =>
        {
            var b = await BeyondContext.TvSeriesSeasonBookmarksTags.FirstOrDefaultAsync(n => n.IdTvSerieSeason == id && n.IdBookmark == idBookmark);
            if (b != null) BeyondContext.TvSeriesSeasonBookmarksTags.Remove(b);
            return BookmarkResults.Success;
        };
        #endregion

        #region [ RemoveTagTvEpisode ]
        Func<int, Task<BookmarkResults>> RemoveTagTvEpisode = async (int id) =>
        {
            var b = await BeyondContext.TvSeriesEpisodeBookmarksTags.FirstOrDefaultAsync(n => n.IdTvSerieEpisode == id && n.IdBookmark == idBookmark);
            if (b != null) BeyondContext.TvSeriesEpisodeBookmarksTags.Remove(b);
            return BookmarkResults.Success;
        };
        #endregion

        var MyDirectory = await BeyondContext.Directories
      .Include(n => n.Movies)
      .Include(n => n.TvSeries)
      .Include(n => n.TvSeriesSeasons)
      .Include(n => n.TvSeriesEpisodes)
      .Include(n => n.InverseParent)
      .Where(n => n.IdDirectory == idDirectory)
      .FirstOrDefaultAsync();

        if (MyDirectory == null)
        {
            return BookmarkResults.NotExist;
        }

        var contents = MyDirectory.Movies.Select(n => new { Type = EntityToAddDirectoryType.movie, Id = n.IdMovie })
          .Union(MyDirectory.TvSeries.Select(n => new { Type = EntityToAddDirectoryType.tv, Id = n.IdTvSerie }))
          .Union(MyDirectory.TvSeriesSeasons.Select(n => new { Type = EntityToAddDirectoryType.tvSeason, Id = n.IdTvSerieSeason }).Distinct())
          .Union(MyDirectory.TvSeriesEpisodes.Select(n => new { Type = EntityToAddDirectoryType.tvEpisode, Id = n.IdTvSerieEpisode }));

        var IsPositive = (BookmarkResults result) => new BookmarkResults[] { BookmarkResults.Success }.Contains(result);
        foreach (var item in contents)
        {
            switch (item.Type)
            {
                case EntityToAddDirectoryType.movie:
                    {
                        var x = await RemoveTagMovie(item.Id!);
                        if (!IsPositive(x)) return x;
                    }
                    break;

                case EntityToAddDirectoryType.tv:
                    {
                        var x = await RemoveTagTv(item.Id!);
                        if (!IsPositive(x)) return x;
                    }
                    break;

                case EntityToAddDirectoryType.tvSeason:
                    {
                        var x = await RemoveTagTvSeason(item.Id!);
                        if (!IsPositive(x)) return x;
                    }
                    break;

                case EntityToAddDirectoryType.tvEpisode:
                    {
                        var x = await RemoveTagTvEpisode(item.Id!);
                        if (!IsPositive(x)) return x;
                    }
                    break;
            }
        }

        foreach (var directory in MyDirectory.InverseParent)
        {
            var x = await BookmarksRemoveContentsFromDirectory(idBookmark, directory.IdDirectory);
            if (x != BookmarkResults.Success) return x;
        }

        return BookmarkResults.Success;
    }

    internal async Task<BookmarkResults> BookmarksAddTo(short idBookmark, int idEntity, EntityToAddDirectoryType type, bool runingInsideATransaction = false)
    {
        try
        {
            #region [ AddTagMovie ]
            Func<int, Task<BookmarkResults>> AddTagMovie = async (int id) =>
            {
                if (await CoreContext.Movies.AnyAsync(n => n.IdMovie == id))
                {
                    if (await BeyondContext.MoviesBookmarksTags.AnyAsync(n => n.IdMovie == id && n.IdBookmark == idBookmark))
                    {
                        return BookmarkResults.Success;
                    }

                    if (!await BeyondContext.Movies.AnyAsync(n => n.IdMovie == id))
                    {
                        BeyondContext.Movies.Add(new()
                        {
                            IdMovie = id
                        });
                    }

                    BeyondContext.MoviesBookmarksTags.Add(new()
                    {
                        IdMovie = id,
                        IdBookmark = idBookmark
                    });

                    return BookmarkResults.Success;
                }

                return BookmarkResults.NotExist;
            };
            #endregion

            #region [ AddTagTv ]
            Func<int, Task<BookmarkResults>> AddTagTv = async (int id) =>
            {
                if (await CoreContext.TvSeries.AnyAsync(n => n.IdTvSerie == id))
                {

                    if (await BeyondContext.TvSeriesBookmarksTags.AnyAsync(n => n.IdTvSerie == id && n.IdBookmark == idBookmark))
                    {
                        return BookmarkResults.Success;
                    }

                    if (!await BeyondContext.TvSeries.AnyAsync(n => n.IdTvSerie == id))
                    {
                        BeyondContext.TvSeries.Add(new()
                        {
                            IdTvSerie = id
                        });
                    }

                    BeyondContext.TvSeriesBookmarksTags.Add(new()
                    {
                        IdTvSerie = id,
                        IdBookmark = idBookmark
                    });

                    return BookmarkResults.Success;
                }

                return BookmarkResults.NotExist;
            };
            #endregion

            #region [ AddTagTvSeason ]
            Func<int, Task<BookmarkResults>> AddTagTvSeason = async (int id) =>
            {
                if (await CoreContext.TvSeriesSeasons.AnyAsync(n => n.IdTvSerieSeason == id))
                {
                    if (await BeyondContext.TvSeriesSeasonBookmarksTags.AnyAsync(n => n.IdTvSerieSeason == id && n.IdBookmark == idBookmark))
                    {
                        return BookmarkResults.Success;
                    }

                    if (!await BeyondContext.TvSeriesSeasons.AnyAsync(n => n.IdTvSerieSeason == id))
                    {
                        var MyCore = await CoreContext.TvSeriesSeasons.FindAsync(id);
                        BeyondContext.TvSeriesSeasons.Add(new()
                        {
                            IdTvSerieSeason = id,
                            IdTvSerie = MyCore!.IdTvSerie,
                            Season = MyCore!.Season
                        });
                    }

                    BeyondContext.TvSeriesSeasonBookmarksTags.Add(new()
                    {
                        IdTvSerieSeason = id,
                        IdBookmark = idBookmark
                    });

                    return BookmarkResults.Success;
                }

                return BookmarkResults.NotExist;
            };
            #endregion

            #region [ AddTagTvEpisode ]
            Func<int, Task<BookmarkResults>> AddTagTvEpisode = async (int id) =>
            {
                if (await CoreContext.TvSeriesEpisodes.AnyAsync(n => n.IdTvSerieEpisode == id))
                {
                    if (await BeyondContext.TvSeriesEpisodeBookmarksTags.AnyAsync(n => n.IdTvSerieEpisode == id && n.IdBookmark == idBookmark))
                    {
                        return BookmarkResults.Success;
                    }

                    if (!await BeyondContext.TvSeriesEpisodes.AnyAsync(n => n.IdTvSerieEpisode == id))
                    {
                        var MyCore = await CoreContext.TvSeriesEpisodes.FindAsync(id);
                        BeyondContext.TvSeriesEpisodes.Add(new()
                        {
                            IdTvSerieEpisode = id,
                            IdTvSerieSeason = MyCore!.IdTvSerieSeason,
                            Episode = MyCore.Episode
                        });
                    }

                    BeyondContext.TvSeriesEpisodeBookmarksTags.Add(new()
                    {
                        IdTvSerieEpisode = id,
                        IdBookmark = idBookmark
                    });

                    return BookmarkResults.Success;
                }

                return BookmarkResults.NotExist;
            };
            #endregion

            #region [ AddTagDirectory ]
            Func<int, Task<BookmarkResults>> AddTagDirectory = async (int id) =>
            {
                if (await BeyondContext.DirectoriesBookmarksTags.AnyAsync(n => n.IdDirectory == id && n.IdBookmark == idBookmark))
                {
                    return BookmarkResults.Success;
                }

                BeyondContext.DirectoriesBookmarksTags.Add(new() { IdDirectory = id, IdBookmark = idBookmark });
                return BookmarkResults.Success;
            };
            #endregion

            switch (type)
            {
                case EntityToAddDirectoryType.movie:
                    {
                        var x = await AddTagMovie(idEntity);
                        if (x != BookmarkResults.Success) return x;
                    }
                    break;

                case EntityToAddDirectoryType.tv:
                    {
                        var x = await AddTagTv(idEntity);
                        if (x != BookmarkResults.Success) return x;
                    }
                    break;

                case EntityToAddDirectoryType.tvSeason:
                    {
                        var x = await AddTagTvSeason(idEntity);
                        if (x != BookmarkResults.Success) return x;
                    }
                    break;

                case EntityToAddDirectoryType.tvEpisode:
                    {
                        var x = await AddTagTvEpisode(idEntity);
                        if (x != BookmarkResults.Success) return x;
                    }
                    break;

                case EntityToAddDirectoryType.directory:
                    {
                        if (runingInsideATransaction)
                        {
                            var x = await AddTagDirectory(idEntity);
                            if (x != BookmarkResults.Success) return x;

                            return await BookmarksAddToContentsInDirectory(idBookmark, idEntity);
                        }

                        return await ExecuteCodeInsideTransaction(r => r == BookmarkResults.Success, async () =>
                        {
                            var x = await AddTagDirectory(idEntity);
                            if (x != BookmarkResults.Success) return x;

                            return await BookmarksAddToContentsInDirectory(idBookmark, idEntity);
                        });
                    }
            }

            if (!runingInsideATransaction) await BeyondContext.SaveChangesAsync();
            return BookmarkResults.Success;
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { idBookmark, idEntity, type, runingInsideATransaction });
        }

        return BookmarkResults.Error;
    }

    internal async Task<BookmarkResults> BookmarksRemoveFrom(short idBookmark, int idEntity, EntityToAddDirectoryType type, bool runingInsideATransaction = false)
    {
        try
        {
            #region [ RemoveTagMovie ]
            Func<int, Task<BookmarkResults>> RemoveTagMovie = async (int id) =>
            {
                var b = await BeyondContext.MoviesBookmarksTags.FirstOrDefaultAsync(n => n.IdMovie == id && n.IdBookmark == idBookmark);
                if (b != null) BeyondContext.MoviesBookmarksTags.Remove(b);
                return BookmarkResults.Success;
            };
            #endregion

            #region [ RemoveTagTv ]
            Func<int, Task<BookmarkResults>> RemoveTagTv = async (int id) =>
            {
                var b = await BeyondContext.TvSeriesBookmarksTags.FirstOrDefaultAsync(n => n.IdTvSerie == id && n.IdBookmark == idBookmark);
                if (b != null) BeyondContext.TvSeriesBookmarksTags.Remove(b);
                return BookmarkResults.Success;
            };
            #endregion

            #region [ RemoveTagTvSeason ]
            Func<int, Task<BookmarkResults>> RemoveTagTvSeason = async (int id) =>
            {
                var b = await BeyondContext.TvSeriesSeasonBookmarksTags.FirstOrDefaultAsync(n => n.IdTvSerieSeason == id && n.IdBookmark == idBookmark);
                if (b != null) BeyondContext.TvSeriesSeasonBookmarksTags.Remove(b);
                return BookmarkResults.Success;
            };
            #endregion

            #region [ RemoveTagTvEpisode ]
            Func<int, Task<BookmarkResults>> RemoveTagTvEpisode = async (int id) =>
            {
                var b = await BeyondContext.TvSeriesEpisodeBookmarksTags.FirstOrDefaultAsync(n => n.IdTvSerieEpisode == id && n.IdBookmark == idBookmark);
                if (b != null) BeyondContext.TvSeriesEpisodeBookmarksTags.Remove(b);
                return BookmarkResults.Success;
            };
            #endregion

            #region [ RemoveTagDirectory ]
            Func<int, Task<BookmarkResults>> RemoveTagDirectory = async (int id) =>
            {
                var b = await BeyondContext.DirectoriesBookmarksTags.FirstOrDefaultAsync(n => n.IdDirectory == id && n.IdBookmark == idBookmark);
                if (b != null) BeyondContext.DirectoriesBookmarksTags.Remove(b);
                return BookmarkResults.Success;
            };
            #endregion

            switch (type)
            {
                case EntityToAddDirectoryType.movie:
                    {
                        var x = await RemoveTagMovie(idEntity);
                        if (x != BookmarkResults.Success) return x;
                    }
                    break;

                case EntityToAddDirectoryType.tv:
                    {
                        var x = await RemoveTagTv(idEntity);
                        if (x != BookmarkResults.Success) return x;
                    }
                    break;

                case EntityToAddDirectoryType.tvSeason:
                    {
                        var x = await RemoveTagTvSeason(idEntity);
                        if (x != BookmarkResults.Success) return x;
                    }
                    break;

                case EntityToAddDirectoryType.tvEpisode:
                    {
                        var x = await RemoveTagTvEpisode(idEntity);
                        if (x != BookmarkResults.Success) return x;
                    }
                    break;

                case EntityToAddDirectoryType.directory:
                    {
                        if (runingInsideATransaction)
                        {
                            var x = await RemoveTagDirectory(idEntity);
                            if (x != BookmarkResults.Success) return x;

                            return await BookmarksRemoveContentsFromDirectory(idBookmark, idEntity);
                        }

                        return await ExecuteCodeInsideTransaction(r => r == BookmarkResults.Success, async () => {
                            var x = await RemoveTagDirectory(idEntity);
                            if (x != BookmarkResults.Success) return x;

                            return await BookmarksRemoveContentsFromDirectory(idBookmark, idEntity);
                        });
                    }
            }

            if (!runingInsideATransaction) await BeyondContext.SaveChangesAsync();
            return BookmarkResults.Success;
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { idBookmark, idEntity, type, runingInsideATransaction });
        }

        return BookmarkResults.Error;
    }

    private async Task<BookmarkResults> BookmarksAddToEntities(short idBookmark, EntitiesAddToDirectory_[] items)
    {
        return await ExecuteCodeInsideTransaction(r => r == BookmarkResults.Success, async () =>
        {
            foreach (var item in items)
            {
                var result = await BookmarksAddTo(idBookmark, item.idEntity, item.type, true);

                if (result != BookmarkResults.Success) return result;
            }

            return BookmarkResults.Success;
        });
    }

    private async Task<BookmarkResults> BookmarksRemoveFromEntities(short idBookmark, EntitiesAddToDirectory_[] items)
    {
        return await ExecuteCodeInsideTransaction(r => r == BookmarkResults.Success, async () =>
        {
            foreach (var item in items)
            {
                var result = await BookmarksRemoveFrom(idBookmark, item.idEntity, item.type, true);

                if (result != BookmarkResults.Success) return result;
            }

            return BookmarkResults.Success;
        });
    }
    #endregion
    #endregion

    #region [ CD ]
    public enum CDResults
    {
        Success,
        Error,
        Empty,
        NotExist,
        AlreadyExist,
        NeedsConfirmation,
        InvalidOperation
    }

    #region [ Public Methods ]
    public record CDContent(
    string Title,
    EntityToAddCDType Type,
    string Id,
    string Url = "",
    string? IdTvSerie = null,
    string? TitleWithNoSE = null,
    string? IdTvSerieSeason = null,
    byte? Season = null,
    short? Episode = null,
    int? order = null);

    private Func<IEnumerable<CDContent_>, IEnumerable<CDContent>> MapArrCDContents_ = arr => arr.Select(n => new CDContent(
        n.Title,
        n.Type,
        n.Id.EncodeNumber(),
        n.Url,
        n.IdTvSerie.EncodeNumber(),
        n.TitleWithNoSE,
        n.IdTvSerieSeason.EncodeNumber(),
        n.Season,
        n.Episode,
        n.order));

    public record CDPayload(string idCd, string letter);

    public record EntitiesAddToCD(string idEntity, EntityToAddCDType type);

    public record CDCreateResponse(CDResults Result, CDPayload? Entity = null);

    public record EntityAddRemoveToCDPayload(CDResults result, IEnumerable<CDContent>? cdContents = null);

    /// <summary>
    /// Creates a new physical disc (CD) entry identified by an uppercase letter and disc number if it does not already exist.
    /// </summary>
    public async Task<CDResults> CDCreate(char letter, short number)
    {
        try
        {
            var x = await CDCreate_(letter, number);
            return x.Result;
        }

        catch
        {
            return CDResults.Error;
        }
    }

    /// <summary>
    /// Updates the letter and number designation of an existing physical disc (CD), ensuring no duplicate combination exists.
    /// </summary>
    public async Task<CDResults> CDUpdate(string idCD, char letter, short number)
    {
        try
        {
            return await CDUpdate((short)idCD.DecodeNumber()!.Value, letter, number);
        }

        catch
        {
            return CDResults.Error;
        }
    }

    /// <summary>
    /// Deletes a physical disc (CD) record, requiring explicit confirmation if media entities are still linked to it.
    /// </summary>
    public async Task<CDResults> CDDelete(string idCD, bool confirmation = false)
    {
        try
        {
            return await CDDelete((short)idCD.DecodeNumber()!.Value, confirmation);
        }

        catch
        {
            return CDResults.Error;
        }
    }

    /// <summary>
    /// Retrieves all movies and TV series episodes assigned to a specific physical disc (CD) with localized titles.
    /// </summary>
    public async Task<IEnumerable<CDContent>> GetCDContents(string idCD, Languages language = Languages.en)
    {
        try
        {
            return MapArrCDContents_((await GetCDContents((short)idCD.DecodeNumber()!.Value, language)));
        }

        catch
        {
            return [];
        }
    }

    public record GetCDsResponse(string idCd, string title);

    /// <summary>
    /// Retrieves all physical discs (CDs) or a specific disc by ID, ordered by letter and number.
    /// </summary>
    public async Task<IEnumerable<GetCDsResponse>> GetCDs(string? idCd)
    {
        try
        {
            var x = await GetCDs_(idCd.DecodeNumber());
            return x != null ? x.Select(n => new GetCDsResponse(n.idCd.EncodeNumber(), n.title)) : [];
        }
        catch
        {
            return [];
        }
    }

    /// <summary>
    /// Retrieves a full search-formatted summary of all media entities stored on a specific physical disc (CD).
    /// </summary>
    public async Task<SearchPayload> GetCDContentsSummary(string idCD, Languages language = Languages.en)
    {
        try
        {
            var x = await GetCDContentsSummary(idCD.DecodeNumber()!.Value, language);
            return new()
            {
                Result = x.Result,
                Payload = x.Payload == null ? null : x.Payload!.Select(n => new SearchResults(
                n.Id.EncodeNumber(),
                n.ReleaseDate,
                n.ImgUrl,
                n.Type,
                n.MediaType,
                n.Title,
                n.Overview,
                n.Cd,
                n.IdCd.EncodeNumber(),
                n.Directory,
                n.IdDirectory.EncodeNumber(),
                n.Serie,
                n.IdSerie.HasValue ? n.IdSerie.Value.EncodeNumber() : null,
                n.Season,
                n.IdSeason.HasValue ? n.IdSeason.Value.EncodeNumber() : null,
                n.Episode,
                n.bookmarks))
            };
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { idCD, language });
            return new() { Result = SearchResult.Error };
        }
    }

    /// <summary>
    /// Assigns or unassigns media entities to/from a physical disc (CD) and returns the refreshed disc contents.
    /// </summary>
    public async Task<EntityAddRemoveToCDPayload> EntityAddToCD(string idCD, string idEntity, EntityToAddCDType type, Languages language = Languages.en)
    {
        try
        {
            var x = await EntityAddToCD((short)idCD.DecodeNumber()!.Value, idEntity.DecodeNumber()!.Value, type, language);
            return new EntityAddRemoveToCDPayload(x.result, x.cdContents != null ? MapArrCDContents_(x.cdContents) : null);
        }

        catch
        {
            return new EntityAddRemoveToCDPayload(CDResults.Error);
        }
    }

    public async Task<EntityAddRemoveToCDPayload> EntitiesRemoveFromCD(string idCD, EntitiesAddToCD[] items, Languages language = Languages.en)
    {
        try
        {
            var x = await EntitiesRemoveFromCD((short)idCD.DecodeNumber()!.Value, items.Select(n => new EntitiesAddToCD_(n.idEntity.DecodeNumber()!.Value, n.type)).ToArray(), language);
            return new(x.result, x.cdContents == null ? null : MapArrCDContents_(x.cdContents));
        }

        catch
        {
            return new(CDResults.Error);
        }
    }
    #endregion

    #region [ Private Methods ]
    private record EntitiesAddToCD_(int idEntity, EntityToAddCDType type);

    private record CDCreateResponse_(CDResults Result, Entities.Beyond.Cd? Entity = null);

    private record EntityAddRemoveToCDPayload_(CDResults result, IEnumerable<CDContent_>? cdContents = null);

    private async Task<CDCreateResponse_> CDCreate_(char letter, short number)
    {
        var letter0 = letter.ToString().ToUpper();
        try
        {
            if (await BeyondContext.Cds.AnyAsync(n => n.Letter == letter0 && n.Number == number)) return new CDCreateResponse_(CDResults.AlreadyExist);
            Entities.Beyond.Cd MyNewCD = new()
            {
                Letter = letter0,
                Number = number
            };
            BeyondContext.Cds.Add(MyNewCD);

            await BeyondContext.SaveChangesAsync();
            return new CDCreateResponse_(CDResults.Success, MyNewCD);
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { letter, number });
        }

        return new CDCreateResponse_(CDResults.Error);
    }

    private async Task<CDResults> CDUpdate(short idCD, char letter, short number)
    {
        try
        {
            var letter0 = letter.ToString().ToUpper();
            if (await BeyondContext.Cds.AnyAsync(n => n.Letter == letter0 && n.Number == number && n.IdCd != idCD)) return CDResults.AlreadyExist;
            var MyCD = await BeyondContext.Cds.FindAsync(idCD);
            if (MyCD == null) return CDResults.NotExist;

            MyCD.Letter = letter0;
            MyCD.Number = number;

            await BeyondContext.SaveChangesAsync();
            return CDResults.Success;
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { idCD, letter, number });
        }

        return CDResults.Error;
    }

    private async Task<CDResults> CDDelete(short idCD, bool confirmation)
    {
        try
        {
            var hasReferences = await BeyondContext.Cds
              .Where(n => n.IdCd == idCD)
              .AnyAsync(n => n.Movies.Any()
                || n.TvSeries.Any()
                || n.TvSeriesSeasons.Any()
                || n.TvSeriesEpisodes.Any());

            if (hasReferences && !confirmation) return CDResults.NeedsConfirmation;
            var c = await BeyondContext.Cds.FindAsync(idCD);
            if (c != null)
            {
                BeyondContext.Cds.Remove(c);
                await BeyondContext.SaveChangesAsync();
            }

            return CDResults.Success;
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { idCD, confirmation });
        }

        return CDResults.Error;
    }

    /// <summary>
    /// Internal Use...
    /// </summary>
    internal record CDContent_(string Title, EntityToAddCDType Type, int Id, string Url = "", int? IdTvSerie = null, string? TitleWithNoSE = null, int? IdTvSerieSeason = null, byte? Season = null, short? Episode = null, int? order = null);

    private async Task<IEnumerable<CDContent_>> GetCDContents(int idCD, Languages language = Languages.en)
    {
        #region [ RenderInfoMovies ]
        Func<IEnumerable<Entities.Beyond.Movie>, CDContent_[]> RenderInfoMovies = (IEnumerable<Entities.Beyond.Movie> movies0) =>
        {
            if (movies0 == null || !movies0.Any()) return [];

            int[] ids = movies0.Select(n => n.IdMovie).ToArray();
            if (language == Languages.en)
            {
                ids = movies0.Where(n => string.IsNullOrEmpty(n.Title)).Select(n => n.IdMovie).ToArray();
                if (ids.Length > 0)
                {
                    var m0 = CoreContext.Movies.Where(n => ids.Contains(n.IdMovie)).ToDictionary(n => n.IdMovie);
                    var m1 = CoreContext.Movies.Where(n => ids.Contains(n.IdMovie)).ToArray().Select(n => new CDContent_(n.Title, EntityToAddCDType.movie, n.IdMovie, n.GetUrlImg, order: n.ReleaseDate.asInt())).ToArray();
                    var m2 = movies0.Where(n => !ids.Contains(n.IdMovie)).Select(n => new CDContent_(n.Title!, EntityToAddCDType.movie, n.IdMovie, m0[n.IdMovie].GetUrlImg, order: m0[n.IdMovie].ReleaseDate.asInt()));
                    return m1.Union(m2).ToArray();
                }
            }

            var beyondData = BeyondContext.Movies
                .Include(n => n.MoviesSpecsByLanguages)
                .Where(n => ids.Contains(n.IdMovie))
                .AsNoTracking()
                .ToDictionary(n => n.IdMovie);

            var coreData = CoreContext.Movies
              .Include(n => n.MoviesSpecsByLanguages)
              .Where(n => ids.Contains(n.IdMovie))
              .AsNoTracking()
              .ToDictionary(n => n.IdMovie);

            var finalContents = new List<CDContent_>();

            foreach (var id in ids)
            {
                string? resolvedTitle = null;

                resolvedTitle = beyondData[id].MoviesSpecsByLanguages
                  .FirstOrDefault(l => l.IdLanguage == (byte)language)?.Title;

                if (string.IsNullOrEmpty(resolvedTitle))
                    resolvedTitle = beyondData[id].Title;

                if (string.IsNullOrEmpty(resolvedTitle))
                    resolvedTitle = coreData[id].MoviesSpecsByLanguages
                      .FirstOrDefault(l => l.IdLanguage == (byte)language)?.Title;

                if (string.IsNullOrEmpty(resolvedTitle))
                    resolvedTitle = coreData[id].Title;

                finalContents.Add(new CDContent_(resolvedTitle!, EntityToAddCDType.movie, id, coreData[id].GetUrlImg, order: coreData[id].ReleaseDate.asInt()));
            }

            return finalContents.OrderBy(n => n.order).ToArray();
        };
        #endregion

        #region [ RenderInfoTvSeries ]
        Func<IEnumerable<Entities.Beyond.TvSeries>,
          IEnumerable<Entities.Beyond.TvSeriesSeason>,
          IEnumerable<Entities.Beyond.TvSeriesEpisode>,
          IEnumerable<int>, CDContent_[]> RenderInfoTvSeries = (IEnumerable<Entities.Beyond.TvSeries> tvSeries,
                                                      IEnumerable<Entities.Beyond.TvSeriesSeason> tvSeriesSeasons,
                                                      IEnumerable<Entities.Beyond.TvSeriesEpisode> tvSeriesEpisodes,
                                                      IEnumerable<int> tvSeriesEpisodesSetOnOtherCD) =>
          {
              List<RenderInfoTvSeriesMap_> FinalContents = new();

              var selectedTvSeries = !(tvSeries == null || !tvSeries.Any());
              var selectedTvSeriesSeasons = !(tvSeriesSeasons == null || !tvSeriesSeasons.Any());
              var selectedTvSeriesEpisodes = !(tvSeriesEpisodes == null || !tvSeriesEpisodes.Any());

              if (!selectedTvSeries && !selectedTvSeriesSeasons && !selectedTvSeriesEpisodes) return [];

              #region [ ProcessEpisodes ]
              var ProcessEpisodes = (
                IEnumerable<Entities.Core.TvSeries> series,
                IEnumerable<Entities.Core.TvSeriesSeason> seasons,
                IEnumerable<Entities.Core.TvSeriesEpisode> episodes) =>
              {
                  try
                  {
                      var GetEpisodeIdsToInsert = () => episodes.Select(n => n.IdTvSerieEpisode).Except(FinalContents.Select(n => n.idTvSerieEpisode).Union(tvSeriesEpisodesSetOnOtherCD));
                      var GetEpisodesToInsert = () => from e1 in episodes
                                                      join i in GetEpisodeIdsToInsert() on e1.IdTvSerieEpisode equals i
                                                      select e1;

                      var BeyondEpisodes = BeyondContext.TvSeriesEpisodes
                        .Include(n => n.TvSeriesEpisodeSpecsByLanguages)
                        .Where(n => episodes.Select(n => n.IdTvSerieEpisode).Contains(n.IdTvSerieEpisode)).ToDictionary(n => n.IdTvSerieEpisode);

                      var CoreEpisodes = CoreContext.TvSeriesEpisodes
                        .Include(n => n.TvSeriesEpisodeSpecsByLanguages)
                        .Where(n => episodes.Select(n => n.IdTvSerieEpisode).Contains(n.IdTvSerieEpisode)).ToDictionary(n => n.IdTvSerieEpisode);

                      #region [ GetTitle ]
                      var GetTitle = (int id) =>
                      {
                          if (language == Languages.en) return episodes.First(n => n.IdTvSerieEpisode == id).Title;
                          {
                              if (BeyondEpisodes.TryGetValue(id, out var e))
                              {
                                  var specs = e.TvSeriesEpisodeSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language);
                                  if (!string.IsNullOrEmpty(specs?.Title))
                                  {
                                      return specs.Title;
                                  }
                                  else if (!string.IsNullOrEmpty(e.Title))
                                  {
                                      return e.Title;
                                  }
                              }
                          }

                          {
                              var e = CoreEpisodes[id];
                              var specs = e.TvSeriesEpisodeSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language);
                              if (!string.IsNullOrEmpty(specs?.Title))
                              {
                                  return specs.Title;
                              }

                              return e.Title;
                          }
                      };
                      #endregion

                      #region [ GetIdCD ]
                      var GetIdCD = (int id) =>
                      {
                          if (BeyondEpisodes.TryGetValue(id, out var e))
                          {
                              if (e.IdCd.HasValue) return e.IdCd;
                          }

                          return null;
                      };
                      #endregion

                      #region [ GetIdDirectory ]
                      var GetIdDirectory = (int id) =>
                      {
                          if (BeyondEpisodes.TryGetValue(id, out var e))
                          {
                              if (e.IdDirectory.HasValue) return e.IdDirectory;
                          }

                          return null;
                      };
                      #endregion

                      var EpisodesToInsert = from e in GetEpisodesToInsert()
                                             join s in seasons on e.IdTvSerieSeason equals s.IdTvSerieSeason
                                             join tv in series on s.IdTvSerie equals tv.IdTvSerie
                                             select new RenderInfoTvSeriesMap_(
                                               s.IdTvSerie,
                                               s.IdTvSerieSeason,
                                               e.IdTvSerieEpisode,
                                               s.Season,
                                               e.Episode,
                                               GetTitle(e.IdTvSerieEpisode),
                                               s.PosterImg ? s.GetUrlImg : tv.GetUrlImg,
                                               GetIdDirectory(e.IdTvSerieEpisode),
                                               GetIdCD(e.IdTvSerieEpisode),
                                               e.AirDate.asInt());

                      FinalContents.AddRange(EpisodesToInsert);
                  }

                  finally
                  {
                      var TvSerieIds = FinalContents.Select(n => n.idTvSerie).Distinct();
                      var TvSerieSeasonIds = FinalContents.Select(n => n.idTvSerieSeason).Distinct();
                      var RecordsByIdSeasonToIgnore = BeyondContext.TvSeriesSeasons
                        .Where(n => TvSerieIds.Contains(n.IdTvSerie)
                            && n.IdCd != null
                            && n.IdCd != idCD)
                        .Select(n => n.IdTvSerieSeason)
                        .ToArray();

                      var RecordsByIdEpisodeToIgnore = BeyondContext.TvSeriesEpisodes
                        .Where(n => TvSerieSeasonIds.Contains(n.IdTvSerieSeason)
                           && n.IdCd != null
                           && n.IdCd != idCD)
                        .Select(n => n.IdTvSerieEpisode)
                        .ToArray();

                      FinalContents = FinalContents.Where(n => (
                        !RecordsByIdSeasonToIgnore.Contains(n.idTvSerieSeason) && !RecordsByIdEpisodeToIgnore.Contains(n.idTvSerieEpisode))
                        || (n.idCd ?? 0) == idCD).ToList();
                  }

                  return 1;
              };
              #endregion

              if (selectedTvSeries)
              {
                  var tv = CoreContext.TvSeries.Where(n0 => tvSeries!.Select(n => n.IdTvSerie).Contains(n0.IdTvSerie)).ToArray();
                  var tvSeasons = CoreContext.TvSeriesSeasons.Where(n0 => tv.Select(n => n.IdTvSerie).Contains(n0.IdTvSerie)).ToArray();
                  var tvEpisodes = CoreContext.TvSeriesEpisodes.Where(n0 => tvSeasons.Select(n => n.IdTvSerieSeason).Contains(n0.IdTvSerieSeason)).ToArray();
                  ProcessEpisodes(tv, tvSeasons, tvEpisodes);
              }

              if (selectedTvSeriesSeasons)
              {
                  var tv = CoreContext.TvSeries.Where(n0 => tvSeriesSeasons!.Select(n => n.IdTvSerie).Contains(n0.IdTvSerie)).ToArray();
                  var tvSeasons = CoreContext.TvSeriesSeasons.Where(n0 => tvSeriesSeasons!.Select(n => n.IdTvSerieSeason).Contains(n0.IdTvSerieSeason)).ToArray();
                  var tvEpisodes = CoreContext.TvSeriesEpisodes.Where(n0 => tvSeasons.Select(n => n.IdTvSerieSeason).Contains(n0.IdTvSerieSeason)).ToArray();
                  ProcessEpisodes(tv, tvSeasons, tvEpisodes);
              }

              if (selectedTvSeriesEpisodes)
              {
                  var tvEpisodes = CoreContext.TvSeriesEpisodes.Where(n0 => tvSeriesEpisodes!.Select(n => n.IdTvSerieEpisode).Contains(n0.IdTvSerieEpisode)).ToArray();
                  var tvSeasons = CoreContext.TvSeriesSeasons.Where(n0 => tvEpisodes.Select(n => n.IdTvSerieSeason).Contains(n0.IdTvSerieSeason)).ToArray();
                  var tv = CoreContext.TvSeries.Where(n0 => tvSeasons.Select(n => n.IdTvSerie).Contains(n0.IdTvSerie)).ToArray();
                  ProcessEpisodes(tv, tvSeasons, tvEpisodes);
              }

              return FinalContents.Select(n => new CDContent_(
                n.Title,
                EntityToAddCDType.tvEpisode,
                n.idTvSerieEpisode,
                n.url,
                n.idTvSerie,
                n.title,
                n.idTvSerieSeason,
                n.season,
                n.episode,
                n.order))
              .OrderBy(n => n.order)
              .ToArray();
          };
        #endregion

        var n = await BeyondContext.Cds
          .Include(n => n.Movies)
          .Include(n => n.TvSeries)
          .Include(n => n.TvSeriesSeasons)
          .Include(n => n.TvSeriesEpisodes)
          .Where(n => n.IdCd == idCD)
          .AsNoTracking()
          .Select(n => new
          {
              n.Movies,
              n.TvSeries,
              n.TvSeriesSeasons,
              n.TvSeriesEpisodes
          }).FirstAsync();

        var SeasonIds = n.TvSeriesSeasons.Select(n => n.IdTvSerieSeason).ToArray();
        var tvSeriesEpisodesSetOnOtherCD = (await BeyondContext.TvSeriesEpisodes
          .Where(n => SeasonIds.Contains(n.IdTvSerieSeason) && (n.IdCd != null && n.IdCd != idCD))
          .AsNoTracking()
          .ToArrayAsync())
          .Select(n => n.IdTvSerieEpisode);

        var Contents0 = RenderInfoMovies(n.Movies)
          .Union(RenderInfoTvSeries(n.TvSeries, n.TvSeriesSeasons, n.TvSeriesEpisodes, tvSeriesEpisodesSetOnOtherCD));

        List<CDContent_> Contents = new();
        if (Contents0.Count() > 0) Contents.AddRange(Contents0);

        return Contents.OrderBy(n => n.order).ToArray();
    }

    /// <summary>
    /// Internal Use...
    /// </summary>
    private record GetCDsResponse_(int idCd, string title);

    private async Task<IEnumerable<GetCDsResponse_>?> GetCDs_(int? idCd)
    {
        if (idCd.HasValue) return (await BeyondContext.Cds.ToArrayAsync()).Where(n => n.IdCd == idCd.Value).OrderBy(n => n.Letter).ThenBy(n => n.Number).Select(n => new GetCDsResponse_(n.IdCd, n.Title));
        return (await BeyondContext.Cds.ToArrayAsync()).OrderBy(n => n.Letter).ThenBy(n => n.Number).Select(n => new GetCDsResponse_(n.IdCd, n.Title));
    }

    private async Task<SearchPayload_> GetCDContentsSummary(int idCD, Languages language = Languages.en)
    {
        var directoryData = await BeyondContext.Cds
          .Include(n => n.Movies)
          .Include(n => n.TvSeries)
          .Include(n => n.TvSeriesSeasons)
          .Include(n => n.TvSeriesEpisodes)
          .Where(n => n.IdCd == idCD)
          .AsNoTracking()
          .AsSplitQuery()
          .Select(n => new
          {
              Movies = n.Movies.Select(n => new EntitiesAddToDirectory_(n.IdMovie, EntityToAddDirectoryType.movie)),
              TvSeries = n.TvSeries.Select(n => new EntitiesAddToDirectory_(n.IdTvSerie, EntityToAddDirectoryType.tv)),
              TvSeasons = n.TvSeriesSeasons.Select(n => new EntitiesAddToDirectory_(n.IdTvSerieSeason, EntityToAddDirectoryType.tvSeason)),
              TvEpisodes = n.TvSeriesEpisodes.Select(n => new EntitiesAddToDirectory_(n.IdTvSerieEpisode, EntityToAddDirectoryType.tvEpisode))
          })
          .FirstOrDefaultAsync();

        var defaultValue = () => new SearchPayload_ { Result = SearchResult.Success, Payload = [] };
        if (directoryData == null)
        {
            return defaultValue();
        }

        var items = directoryData.Movies
          .Concat(directoryData.TvSeries)
          .Concat(directoryData.TvSeasons)
          .Concat(directoryData.TvEpisodes).ToArray();

        if (items.Length == 0)
        {
            return defaultValue();
        }

        return await Search_(criteria: null, language: language, page: 1000, pageSize: 20, allPages: true, items: items);
    }

    private async Task<EntityAddRemoveToCDPayload_> EntityAddToCD(short idCD, int idEntity, EntityToAddCDType type, Languages language)
    {
        try
        {
            var d = await BeyondContext.Cds.FindAsync(idCD);
            if (d == null) return new EntityAddRemoveToCDPayload_(CDResults.NotExist);

            var setValues = (IEntityToAddDirectoryCD obj) =>
            {
                obj.Id = idEntity;
                obj.IdCd = idCD;
            };

            switch (type)
            {
                case EntityToAddCDType.movie:
                    {
                        if (!await CoreContext.Movies.AnyAsync(n => n.IdMovie == idEntity)) return new EntityAddRemoveToCDPayload_(CDResults.NotExist);
                        var MyMovie = await BeyondContext.Movies.FindAsync(idEntity);
                        if (MyMovie == null)
                        {
                            Entities.Beyond.Movie m = new();
                            setValues(m);
                            BeyondContext.Movies.Add(m);
                        }
                        else
                        {
                            setValues(MyMovie);
                        }
                    }
                    break;

                case EntityToAddCDType.tv:
                    {
                        if (!await CoreContext.TvSeries.AnyAsync(n => n.IdTvSerie == idEntity)) return new EntityAddRemoveToCDPayload_(CDResults.NotExist);
                        var MyTvSerie = await BeyondContext.TvSeries.FindAsync(idEntity);
                        if (MyTvSerie == null)
                        {
                            Entities.Beyond.TvSeries m = new();
                            setValues(m);
                            BeyondContext.TvSeries.Add(m);
                        }
                        else
                        {
                            setValues(MyTvSerie);
                        }
                    }
                    break;

                case EntityToAddCDType.tvSeason:
                    {
                        if (!await CoreContext.TvSeriesSeasons.AnyAsync(n => n.IdTvSerieSeason == idEntity)) return new EntityAddRemoveToCDPayload_(CDResults.NotExist);
                        var MyTvSeason = await BeyondContext.TvSeriesSeasons.FindAsync(idEntity);
                        var MyCore = await CoreContext.TvSeriesSeasons.FindAsync(idEntity);
                        if (MyTvSeason == null)
                        {
                            Entities.Beyond.TvSeriesSeason m = new();
                            setValues(m);
                            m.IdTvSerie = MyCore!.IdTvSerie;
                            m.IdTvSerieSeason = MyCore.IdTvSerieSeason;
                            m.Season = MyCore.Season;
                            BeyondContext.TvSeriesSeasons.Add(m);
                        }
                        else
                        {
                            setValues(MyTvSeason);
                        }
                    }
                    break;

                case EntityToAddCDType.tvEpisode:
                    {
                        if (!await CoreContext.TvSeriesEpisodes.AnyAsync(n => n.IdTvSerieEpisode == idEntity)) return new EntityAddRemoveToCDPayload_(CDResults.NotExist);
                        var MyTvEpisode = await BeyondContext.TvSeriesEpisodes.FindAsync(idEntity);
                        var MyCore = await CoreContext.TvSeriesEpisodes.FindAsync(idEntity);
                        if (MyTvEpisode == null)
                        {
                            Entities.Beyond.TvSeriesEpisode m = new();
                            setValues(m);
                            m.IdTvSerieSeason = MyCore!.IdTvSerieSeason;
                            m.Episode = MyCore!.Episode;
                            BeyondContext.TvSeriesEpisodes.Add(m);
                        }
                        else
                        {
                            setValues(MyTvEpisode);
                        }
                    }
                    break;
            }

            await BeyondContext.SaveChangesAsync();
            return new EntityAddRemoveToCDPayload_(CDResults.Success, (await GetCDContents(idCD, language)));
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { idCD, idEntity, type });
        }

        return new EntityAddRemoveToCDPayload_(CDResults.Error);
    }

    private async Task<EntityAddRemoveToCDPayload_> EntitiesRemoveFromCD(short idCd, EntitiesAddToCD_[] items, Languages language = Languages.en)
    {
        try
        {
            var GetItemsBy = (EntityToAddCDType type) =>
            {
                if (items.Where(n => n.type == type).Select(n => n.idEntity).ToArray() is var ids && ids.Length > 0) return ids;
                return new int[0];
            };

            var MovieIds = GetItemsBy(EntityToAddCDType.movie);
            var TvIds = GetItemsBy(EntityToAddCDType.tv);
            var SeasonIds = GetItemsBy(EntityToAddCDType.tvSeason);
            var EpisodeIds = GetItemsBy(EntityToAddCDType.tvEpisode);

            var MoviesFound = MovieIds.Length > 0 ? await BeyondContext.Movies.Where(n => MovieIds.Contains(n.IdMovie)).ToListAsync() : new List<Entities.Beyond.Movie>();
            var TvsFound = TvIds.Length > 0 ? await BeyondContext.TvSeries.Where(n => TvIds.Contains(n.IdTvSerie)).ToListAsync() : new List<Entities.Beyond.TvSeries>();
            var TvSeasonFound = SeasonIds.Length > 0 ? await BeyondContext.TvSeriesSeasons.Where(n => SeasonIds.Contains(n.IdTvSerieSeason)).ToListAsync() : new List<Entities.Beyond.TvSeriesSeason>();
            var TvEpisodeFound = EpisodeIds.Length > 0 ? await BeyondContext.TvSeriesEpisodes.Where(n => EpisodeIds.Contains(n.IdTvSerieEpisode)).ToListAsync() : new List<Entities.Beyond.TvSeriesEpisode>();

            List<IEntityToAddDirectoryCD> recordsToUpdate =
            [
              ..MoviesFound,
        ..TvsFound,
        ..TvSeasonFound,
        ..TvEpisodeFound,
      ];
            recordsToUpdate.ForEach(record => record.IdCd = null);

            await BeyondContext.SaveChangesAsync();
            return new EntityAddRemoveToCDPayload_(CDResults.Success, await GetCDContents(idCd, language));
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { idCd, items, language });
        }

        return new EntityAddRemoveToCDPayload_(CDResults.Error);
    }
    #endregion
    #endregion

    #region [ Search ]
    public enum SearchResult
    {
        Success,
        CriteriaCannotBeEmpty,
        CriteriaMustBe4CharsLong,
        Error
    }

    public class SearchPayload : SearchPayloadBase<SearchResults> { }

    public class SearchPayload_ : SearchPayloadBase<SearchResults_> { }

    public class SearchPayloadBase<T>
    {
        public SearchResult Result { get; set; }
        public IEnumerable<T>? Payload { get; set; }
    }

    /// <summary>
    /// Searches local media and cast/crew records by text criteria, bookmark filters, or explicit item lists, returning localized and paginated results.
    /// </summary>
    public async Task<SearchPayload> Search(string? criteria, Languages language, int page, int pageSize, string[]? bookmarks = null, bool allPages = false, SearchMediaType filterBy = SearchMediaType.All)
    {
        try
        {
            var x = await Search_(criteria, language, page, pageSize, bookmarks != null ? bookmarks!.Select(n => (short)n.DecodeNumber()!.Value).ToArray() : null, allPages, filterBy);
            return new()
            {
                Result = x.Result,
                Payload = x.Payload == null ? null : x.Payload!.Select(n => new SearchResults(
                n.Id.EncodeNumber(),
                n.ReleaseDate,
                n.ImgUrl,
                n.Type,
                n.MediaType,
                n.Title,
                n.Overview,
                n.Cd,
                n.IdCd.EncodeNumber(),
                n.Directory,
                n.IdDirectory.EncodeNumber(),
                n.Serie,
                n.IdSerie.HasValue ? n.IdSerie.Value.EncodeNumber() : null,
                n.Season,
                n.IdSeason.HasValue ? n.IdSeason.Value.EncodeNumber() : null,
                n.Episode,
                n.bookmarks))
            };
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { criteria, language, page, pageSize, bookmarks, allPages, filterBy = filterBy.ToString() });
            return new() { Result = SearchResult.Error };
        }
    }

    private async Task<SearchPayload_> Search_(string? criteria, Languages language, int page, int pageSize, short[]? bookmarks = null, bool allPages = false, SearchMediaType filterBy = SearchMediaType.All, EntitiesAddToDirectory_[]? items = null)
    {
        var SimplePayload = (SearchResult result) => new SearchPayload_() { Result = result };

        var bookmarksSet = !(bookmarks == null || bookmarks.Length == 0);
        if (!bookmarksSet && (items == null || items.Length == 0))
        {
            if (criteria.IsNullOrEmpty()) { return SimplePayload(SearchResult.CriteriaCannotBeEmpty); }
            if (criteria!.Length < 3) { return SimplePayload(SearchResult.CriteriaMustBe4CharsLong); }
        }

        var FilterByMovies = filterBy.HasFlag(SearchMediaType.movie);
        var FilterByTv = filterBy.HasFlag(SearchMediaType.tv);
        var FilterByTvSeason = filterBy.HasFlag(SearchMediaType.tvSeason);
        var FilterByTvEpisode = filterBy.HasFlag(SearchMediaType.tvEpisode);
        var FilterByCastAndCrew = filterBy.HasFlag(SearchMediaType.castAndCrew);

        var results = new List<SearchResults_>();

        #region [ FilterByCommongroundProcess ]
        var FilterByCommongroundProcess = async (
            List<int> IdMovies,
            List<int> IdTvSeries,
            List<int> IdTvSeriesSeason,
            List<int> IdTvSeriesEpisode,
            List<int> IdCastAndCrew) =>
        {
            var distinctEpisodeIds = IdTvSeriesEpisode.Distinct().ToArray();
            List<Entities.Core.TvSeriesEpisode> coreDataTvSeriesEpisode = distinctEpisodeIds.Length > 0
              ? await CoreContext.TvSeriesEpisodes.Where(n => distinctEpisodeIds.Contains(n.IdTvSerieEpisode)).AsNoTracking().ToListAsync()
              : new();


            var distinctSeasonIds = IdTvSeriesSeason.Union(coreDataTvSeriesEpisode.Select(n => n.IdTvSerieSeason)).Distinct().ToArray();
            Dictionary<int, Entities.Core.TvSeriesSeason> coreDataTvSerieSeasons = new();
            if (distinctSeasonIds.Length > 0)
            {
                var x = await CoreContext.TvSeriesSeasons.Where(n => distinctSeasonIds.Contains(n.IdTvSerieSeason)).Include(n => n.TvSeriesSeasonSpecsByLanguages).AsNoTracking().ToArrayAsync();
                coreDataTvSerieSeasons = x.ToDictionary(n => n.IdTvSerieSeason);
            }

            Dictionary<int, Entities.Beyond.TvSeriesSeason> beyondDataTvSerieSeasons = new();
            if (distinctSeasonIds.Length > 0)
            {
                var x = await BeyondContext.TvSeriesSeasons
                  .Include(n => n.IdDirectoryNavigation)
                  .Include(n => n.IdCdNavigation)
                  .Where(n => distinctSeasonIds
                  .Contains(n.IdTvSerieSeason))
                  .Include(n => n.TvSeriesSeasonSpecsByLanguages)
                  .Include(n => n.TvSeriesSeasonBookmarksTags)
                    .ThenInclude(n => n.IdBookmarkNavigation)
                      .ThenInclude(n => n.BookmarksSpecsByLanguages)
                  .AsNoTracking()
                  .AsSplitQuery()
                  .ToArrayAsync();

                beyondDataTvSerieSeasons = x.ToDictionary(n => n.IdTvSerieSeason);
            }

            var distinctTvIds = IdTvSeries.Union(coreDataTvSerieSeasons.Select(n => n.Value.IdTvSerie)).Distinct().ToArray();
            Dictionary<int, Entities.Core.TvSeries> coreDataTvSeries = new();
            if (distinctTvIds.Length > 0)
            {
                var x = await CoreContext.TvSeries.Where(n => distinctTvIds.Contains(n.IdTvSerie)).Include(n => n.TvSeriesSpecsByLanguages).AsNoTracking().ToArrayAsync();
                coreDataTvSeries = x.ToDictionary(n => n.IdTvSerie);
            }

            Dictionary<int, Entities.Beyond.TvSeries> beyondDataTvSeries = new();
            if (distinctTvIds.Length > 0)
            {
                var x = await BeyondContext.TvSeries
                  .Include(n => n.IdDirectoryNavigation)
                  .Include(n => n.IdCdNavigation)
                  .Where(n => distinctTvIds.Contains(n.IdTvSerie))
                  .Include(n => n.TvSeriesSpecsByLanguages)
                  .Include(n => n.TvSeriesBookmarksTags)
                    .ThenInclude(n => n.IdBookmarkNavigation)
                      .ThenInclude(n => n.BookmarksSpecsByLanguages)
                  .AsNoTracking()
                  .AsSplitQuery()
                  .ToArrayAsync();

                beyondDataTvSeries = x.ToDictionary(n => n.IdTvSerie);
            }

            if (language != Languages.en)
            {
                #region [ resolvedSerieTitle ]
                var resolvedSerieTitle = (int idTvSerie) =>
                {
                    if (beyondDataTvSeries.ContainsKey(idTvSerie))
                    {
                        var x = beyondDataTvSeries[idTvSerie];
                        if (x.TvSeriesSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language) is var l && l != null && !l.Title.IsNullOrEmpty())
                        {
                            return l.Title;
                        }
                    }

                    {
                        var x = coreDataTvSeries[idTvSerie];
                        if (x.TvSeriesSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language) is var l && l != null && !l.Title.IsNullOrEmpty())
                        {
                            return l.Title;
                        }

                        return x.Title;
                    }
                };
                #endregion


                #region [ Movies ]
                {
                    if (FilterByMovies && IdMovies.Distinct().ToArray() is var ids && ids.Length > 0)
                    {
                        var beyondData = BeyondContext.Movies
                          .Include(n => n.MoviesSpecsByLanguages)
                          .Include(n => n.IdDirectoryNavigation)
                          .Include(n => n.IdCdNavigation)
                          .Include(n => n.MoviesBookmarksTags)
                            .ThenInclude(n => n.IdBookmarkNavigation)
                              .ThenInclude(n => n.BookmarksSpecsByLanguages)
                          .Where(n => ids.Contains(n.IdMovie))
                          .AsNoTracking()
                          .AsSplitQuery()
                          .ToDictionary(n => n.IdMovie);

                        var coreData = CoreContext.Movies
                          .Include(n => n.MoviesSpecsByLanguages)
                          .Where(n => ids.Contains(n.IdMovie))
                          .AsNoTracking()
                          .ToDictionary(n => n.IdMovie);

                        results.AddRange(coreData.Select(n =>
                        {
                            Entities.Beyond.MoviesSpecsByLanguage? specs = null;
                            var containsKey = beyondData.ContainsKey(n.Key);
                            if (containsKey)
                            {
                                specs = beyondData[n.Key].MoviesSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language);
                            }

                            #region [ resolvedTitle ]
                            var resolvedTitle = () =>
                            {
                                if (specs != null && !specs.Title.IsNullOrEmpty()) return specs.Title;
                                {
                                    var x = n.Value.MoviesSpecsByLanguages.FirstOrDefault(l => l.IdLanguage == (byte)language);
                                    if (x != null && !x.Title.IsNullOrEmpty()) return x.Title;
                                }

                                return n.Value.Title;
                            };
                            #endregion

                            #region [ resolvedOverview ]
                            var resolvedOverview = () =>
                            {
                                if (specs != null && !specs.Overview.IsNullOrEmpty()) return specs.Overview;
                                {
                                    var x = n.Value.MoviesSpecsByLanguages.FirstOrDefault(l => l.IdLanguage == (byte)language);
                                    if (x != null && !x.Overview.IsNullOrEmpty()) return x.Overview;
                                }

                                return n.Value.Overview;
                            };
                            #endregion

                            return new SearchResults_(
                n.Key,
                n.Value.ReleaseDate,
                n.Value.PosterImg ? n.Value.GetUrlImg : null,
                SearchResultsType.Local,
                SearchResultsMediaType.movie,
                containsKey ? GetBookmarks(beyondData[n.Key].MoviesBookmarksTags.Select(n1 => n1.IdBookmarkNavigation), language) : null)
                            {
                                Title = resolvedTitle(),
                                Overview = resolvedOverview(),
                                IdCd = beyondData.ContainsKey(n.Key) ? beyondData[n.Key].IdCd : null,
                                Cd = beyondData.ContainsKey(n.Key) && beyondData[n.Key].IdCdNavigation != null ? beyondData[n.Key].IdCdNavigation!.Title : null,
                                IdDirectory = beyondData.ContainsKey(n.Key) ? beyondData[n.Key].IdDirectory : null,
                                Directory = beyondData.ContainsKey(n.Key) && beyondData[n.Key].IdDirectoryNavigation != null ? beyondData[n.Key].IdDirectoryNavigation.FullPath(BeyondContext) : null
                            };
                        }));
                    }
                }
                #endregion

                #region [ TvSeries ]
                {
                    if (FilterByTv && IdTvSeries.Distinct().ToArray() is var ids && ids.Length > 0)
                    {
                        var beyondData = beyondDataTvSeries;

                        var coreData = CoreContext.TvSeries
                          .Include(n => n.TvSeriesSpecsByLanguages)
                          .Where(n => ids.Contains(n.IdTvSerie))
                          .AsNoTracking()
                          .ToDictionary(n => n.IdTvSerie);

                        results.AddRange(coreData.Select(n =>
                        {
                            Entities.Beyond.TvSeriesSpecsByLanguage? specs = null;
                            var containsKey = beyondData.ContainsKey(n.Key);
                            if (containsKey)
                            {
                                specs = beyondData[n.Key].TvSeriesSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language);
                            }

                            #region [ resolvedTitle ]
                            var resolvedTitle = () =>
                            {
                                if (specs != null && !specs.Title.IsNullOrEmpty()) return specs.Title;
                                {
                                    var x = n.Value.TvSeriesSpecsByLanguages.FirstOrDefault(l => l.IdLanguage == (byte)language);
                                    if (x != null && !x.Title.IsNullOrEmpty()) return x.Title;
                                }

                                return n.Value.Title;
                            };
                            #endregion

                            #region [ resolvedOverview ]
                            var resolvedOverview = () =>
                            {
                                if (specs != null && !specs.Overview.IsNullOrEmpty()) return specs.Overview;
                                {
                                    var x = n.Value.TvSeriesSpecsByLanguages.FirstOrDefault(l => l.IdLanguage == (byte)language);
                                    if (x != null && !x.Overview.IsNullOrEmpty()) return x.Overview;
                                }

                                return n.Value.Overview;
                            };
                            #endregion

                            return new SearchResults_(
                n.Key,
                n.Value.FirstAirDate,
                n.Value.PosterImg ? n.Value.GetUrlImg : null,
                SearchResultsType.Local,
                SearchResultsMediaType.tv,
                containsKey ? GetBookmarks(beyondData[n.Key].TvSeriesBookmarksTags.Select(n1 => n1.IdBookmarkNavigation), language) : null)
                            {
                                Title = resolvedTitle(),
                                Overview = resolvedOverview(),
                                IdCd = beyondData.ContainsKey(n.Key) ? beyondData[n.Key].IdCd : null,
                                Cd = beyondData.ContainsKey(n.Key) && beyondData[n.Key].IdCdNavigation != null ? beyondData[n.Key].IdCdNavigation!.Title : null,
                                IdDirectory = beyondData.ContainsKey(n.Key) ? beyondData[n.Key].IdDirectory : null,
                                Directory = beyondData.ContainsKey(n.Key) && beyondData[n.Key].IdDirectoryNavigation != null ? beyondData[n.Key].IdDirectoryNavigation.FullPath(BeyondContext) : null
                            };
                        }));
                    }
                }
                #endregion

                #region [ TvSeriesSeason ]
                {
                    if (FilterByTvSeason && IdTvSeriesSeason.Distinct().ToArray() is var ids && ids.Length > 0)
                    {
                        var beyondData = beyondDataTvSerieSeasons;

                        var coreData = CoreContext.TvSeriesSeasons
                          .Include(n => n.TvSeriesSeasonSpecsByLanguages)
                          .Include(n => n.IdTvSerieNavigation)
                          .Where(n => ids.Contains(n.IdTvSerieSeason))
                          .AsNoTracking()
                          .AsSplitQuery()
                          .ToDictionary(n => n.IdTvSerieSeason);

                        results.AddRange(coreData.Select(n =>
                        {
                            Entities.Beyond.TvSeriesSeasonSpecsByLanguage? specs = null;
                            var containsKey = beyondData.ContainsKey(n.Key);
                            if (containsKey)
                            {
                                specs = beyondData[n.Key].TvSeriesSeasonSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language);
                            }

                            #region [ resolvedTitle ]
                            var resolvedTitle = () =>
                            {
                                if (specs != null && !specs.Title.IsNullOrEmpty()) return specs.Title;
                                {
                                    var x = n.Value.TvSeriesSeasonSpecsByLanguages.FirstOrDefault(l => l.IdLanguage == (byte)language);
                                    if (x != null && !x.Title.IsNullOrEmpty()) return x.Title;
                                }

                                return n.Value.Title;
                            };
                            #endregion

                            #region [ resolvedOverview ]
                            var resolvedOverview = () =>
                            {
                                if (specs != null && !specs.Overview.IsNullOrEmpty()) return specs.Overview;
                                {
                                    var x = n.Value.TvSeriesSeasonSpecsByLanguages.FirstOrDefault(l => l.IdLanguage == (byte)language);
                                    if (x != null && !x.Overview.IsNullOrEmpty()) return x.Overview;
                                }

                                return n.Value.Overview;
                            };
                            #endregion

                            #region [ resolveCD ]
                            var resolveCD = (int idTvSerie, int idTvSeason) =>
                            {
                                if (beyondDataTvSerieSeasons.ContainsKey(idTvSeason) && beyondDataTvSerieSeasons[idTvSeason].IdCd.HasValue) return beyondDataTvSerieSeasons[idTvSeason].IdCdNavigation;
                                if (beyondDataTvSeries.ContainsKey(idTvSerie) && beyondDataTvSeries[idTvSerie].IdCd.HasValue) return beyondDataTvSeries[idTvSerie].IdCdNavigation;
                                return null;
                            };
                            #endregion

                            #region [ resolveDirectory ]
                            var resolveDirectory = (int idTvSerie, int idTvSeason) =>
                            {
                                if (beyondDataTvSerieSeasons.ContainsKey(idTvSeason) && beyondDataTvSerieSeasons[idTvSeason].IdDirectory.HasValue) return beyondDataTvSerieSeasons[idTvSeason].IdDirectoryNavigation;
                                if (beyondDataTvSeries.ContainsKey(idTvSerie) && beyondDataTvSeries[idTvSerie].IdDirectory.HasValue) return beyondDataTvSeries[idTvSerie].IdDirectoryNavigation;
                                return null;
                            };
                            #endregion

                            var cd = resolveCD(n.Value.IdTvSerie, n.Value.IdTvSerieSeason);
                            var directory = resolveDirectory(n.Value.IdTvSerie, n.Value.IdTvSerieSeason);

                            return new SearchResults_(
                              n.Key,
                              n.Value.AirDate,
                              n.Value.PosterImg ? n.Value.GetUrlImg : n.Value.IdTvSerieNavigation.GetUrlImg,
                              SearchResultsType.Local,
                              SearchResultsMediaType.tvSeason,
                              containsKey ? GetBookmarks(beyondData[n.Key].TvSeriesSeasonBookmarksTags.Select(n1 => n1.IdBookmarkNavigation), language) : null)
                            {
                                Title = resolvedTitle(),
                                Overview = resolvedOverview(),
                                IdCd = cd != null ? cd.IdCd : null,
                                Cd = cd != null ? cd.Title : null,
                                IdDirectory = directory != null ? directory.IdDirectory : null,
                                Directory = directory != null ? directory.FullPath(BeyondContext) : null,
                                Serie = resolvedSerieTitle(n.Value.IdTvSerie),
                                IdSerie = n.Value.IdTvSerie,
                                Season = coreDataTvSerieSeasons[n.Key].Season
                            };
                        }));
                    }
                }
                #endregion

                #region [ TvSeriesEpisode ]
                {
                    if (FilterByTvEpisode && IdTvSeriesEpisode.Distinct().ToArray() is var ids && ids.Length > 0)
                    {
                        var beyondData = BeyondContext.TvSeriesEpisodes
                          .Include(n => n.IdDirectoryNavigation)
                          .Include(n => n.IdCdNavigation)
                          .Include(n => n.TvSeriesEpisodeSpecsByLanguages)
                          .Include(n => n.TvSeriesEpisodeBookmarksTags)
                            .ThenInclude(n => n.IdBookmarkNavigation)
                              .ThenInclude(n => n.BookmarksSpecsByLanguages)
                          .Where(n => ids.Contains(n.IdTvSerieEpisode))
                          .AsSplitQuery()
                          .AsNoTracking()
                          .ToDictionary(n => n.IdTvSerieEpisode);

                        var coreData = CoreContext.TvSeriesEpisodes
                          .Include(n => n.TvSeriesEpisodeSpecsByLanguages)
                          .Include(n => n.IdTvSerieSeasonNavigation)
                            .ThenInclude(n => n.IdTvSerieNavigation)
                          .Where(n => ids.Contains(n.IdTvSerieEpisode))
                          .AsNoTracking()
                          .AsSplitQuery()
                          .ToDictionary(n => n.IdTvSerieEpisode);

                        var IdTvSerieByIdSeason = (await CoreContext.TvSeriesSeasons
                          .Where(n => coreData.Select(n1 => n1.Value.IdTvSerieSeason).Contains(n.IdTvSerieSeason)).ToArrayAsync())
                          .ToDictionary(n => n.IdTvSerieSeason, n => n.IdTvSerie);

                        results.AddRange(coreData.Select(n =>
                        {
                            var IdTvSerie = IdTvSerieByIdSeason[n.Value.IdTvSerieSeason];
                            Entities.Beyond.TvSeriesEpisodeSpecsByLanguage? specs = null;
                            var containsKey = beyondData.ContainsKey(n.Key);
                            if (containsKey)
                            {
                                specs = beyondData[n.Key].TvSeriesEpisodeSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language);
                            }

                            #region [ resolvedTitle ]
                            var resolvedTitle = () =>
                            {
                                if (specs != null && !specs.Title.IsNullOrEmpty()) return specs.Title;
                                {
                                    var x = n.Value.TvSeriesEpisodeSpecsByLanguages.FirstOrDefault(l => l.IdLanguage == (byte)language);
                                    if (x != null && !x.Title.IsNullOrEmpty()) return x.Title;
                                }

                                return n.Value.Title;
                            };
                            #endregion

                            #region [ resolvedOverview ]
                            var resolvedOverview = () =>
                            {
                                if (specs != null && !specs.Overview.IsNullOrEmpty()) return specs.Overview;
                                {
                                    var x = n.Value.TvSeriesEpisodeSpecsByLanguages.FirstOrDefault(l => l.IdLanguage == (byte)language);
                                    if (x != null && !x.Overview.IsNullOrEmpty()) return x.Overview;
                                }

                                return n.Value.Overview;
                            };
                            #endregion

                            #region [ resolveCD ]
                            var resolveCD = (int idEpisode, int idTvSerie, int idTvSeason) =>
                            {
                                if (beyondData.ContainsKey(idEpisode) && beyondData[idEpisode].IdCd.HasValue) return beyondData[idEpisode].IdCdNavigation;
                                if (beyondDataTvSerieSeasons.ContainsKey(idTvSeason) && beyondDataTvSerieSeasons[idTvSeason].IdCd.HasValue) return beyondDataTvSerieSeasons[idTvSeason].IdCdNavigation;
                                if (beyondDataTvSeries.ContainsKey(idTvSerie) && beyondDataTvSeries[idTvSerie].IdCd.HasValue) return beyondDataTvSeries[idTvSerie].IdCdNavigation;
                                return null;
                            };
                            #endregion

                            #region [ resolveDirectory ]
                            var resolveDirectory = (int idEpisode, int idTvSerie, int idTvSeason) =>
                            {
                                if (beyondData.ContainsKey(idEpisode) && beyondData[idEpisode].IdDirectory.HasValue) return beyondData[idEpisode].IdDirectoryNavigation;
                                if (beyondDataTvSerieSeasons.ContainsKey(idTvSeason) && beyondDataTvSerieSeasons[idTvSeason].IdDirectory.HasValue) return beyondDataTvSerieSeasons[idTvSeason].IdDirectoryNavigation;
                                if (beyondDataTvSeries.ContainsKey(idTvSerie) && beyondDataTvSeries[idTvSerie].IdDirectory.HasValue) return beyondDataTvSeries[idTvSerie].IdDirectoryNavigation;
                                return null;
                            };
                            #endregion

                            var cd = resolveCD(n.Key, IdTvSerie, n.Value.IdTvSerieSeason);
                            var directory = resolveDirectory(n.Key, n.Value.IdTvSerieSeason, IdTvSerie);

                            return new SearchResults_(
                              n.Key,
                              n.Value.AirDate,
                              n.Value.EpisodeImg ? n.Value.GetUrlImg : (n.Value.IdTvSerieSeasonNavigation.PosterImg ? n.Value.IdTvSerieSeasonNavigation.GetUrlImg : n.Value.IdTvSerieSeasonNavigation.IdTvSerieNavigation.GetUrlImg),
                              SearchResultsType.Local,
                              SearchResultsMediaType.tvEpisode,
                              containsKey ? GetBookmarks(beyondData[n.Key].TvSeriesEpisodeBookmarksTags.Select(n1 => n1.IdBookmarkNavigation), language) : null)
                            {
                                Title = resolvedTitle(),
                                Overview = resolvedOverview(),
                                IdCd = cd != null ? cd.IdCd : null,
                                Cd = cd != null ? cd.Title : null,
                                IdDirectory = directory != null ? directory.IdDirectory : null,
                                Directory = directory != null ? directory.FullPath(BeyondContext) : null,
                                Serie = resolvedSerieTitle(IdTvSerie),
                                IdSerie = IdTvSerie,
                                Season = coreDataTvSerieSeasons[n.Value.IdTvSerieSeason].Season,
                                IdSeason = n.Value.IdTvSerieSeason,
                                Episode = n.Value.Episode
                            };
                        }));
                    }
                }
                #endregion

                #region [ Cast ]
                {
                    if (FilterByCastAndCrew && IdCastAndCrew.Distinct().ToArray() is var ids && ids.Length > 0)
                    {
                        var coreData = CoreContext.CastAndCrews
                          .Include(n => n.CastAndCrewSpecsByLanguages)
                          .Where(n => ids.Contains(n.IdCastAndCrew))
                          .AsNoTracking()
                          .ToDictionary(n => n.IdCastAndCrew);

                        results.AddRange(coreData.Select(n =>
                        {
                            #region [ resolvedTitle ]
                            var resolvedTitle = () => n.Value.Name;
                            #endregion

                            #region [ resolvedOverview ]
                            var resolvedOverview = () =>
                            {
                                var x = n.Value.CastAndCrewSpecsByLanguages.FirstOrDefault(l => l.IdLanguage == (byte)language);
                                if (x != null && !x.Biography.IsNullOrEmpty()) return x.Biography;

                                return n.Value.Biography;
                            };
                            #endregion

                            return new SearchResults_(n.Key, n.Value.Birthday, n.Value.ProfileImg ? n.Value.GetUrlImg : null, SearchResultsType.Local, SearchResultsMediaType.castAndCrew)
                            {
                                Title = resolvedTitle(),
                                Overview = resolvedOverview()
                            };
                        }));
                    }
                }
                #endregion
            }
            else
            {
                #region [ resolvedSerieTitle ]
                var resolvedSerieTitle = (int idTvSerie) => coreDataTvSeries[idTvSerie].Title;
                #endregion


                #region [ Movies ]
                if (FilterByMovies && IdMovies.Distinct().ToArray() is var IdMovies2 && IdMovies2.Length > 0)
                {
                    var beyondData2 = BeyondContext.Movies
                      .Where(n => IdMovies2.Contains(n.IdMovie))
                      .Include(n => n.IdDirectoryNavigation)
                      .Include(n => n.IdCdNavigation)
                      .Include(n => n.MoviesBookmarksTags)
                        .ThenInclude(n => n.IdBookmarkNavigation)
                          .ThenInclude(n => n.BookmarksSpecsByLanguages)
                      .AsSplitQuery()
                      .AsNoTracking()
                      .ToDictionary(n => n.IdMovie);

                    var coreMovies = CoreContext.Movies
                        .Where(n => IdMovies2.Contains(n.IdMovie))
                        .ToList();

                    results.AddRange(coreMovies.Select(n =>
                      new SearchResults_(
                        n.IdMovie,
                        n.ReleaseDate,
                        n.PosterImg ? n.GetUrlImg : null,
                        SearchResultsType.Local,
                        SearchResultsMediaType.movie,
                        beyondData2.ContainsKey(n.IdMovie) ? GetBookmarks(beyondData2[n.IdMovie].MoviesBookmarksTags.Select(n1 => n1.IdBookmarkNavigation), language) : null)
                      {
                          Title = n.Title,
                          Overview = n.Overview,
                          IdCd = beyondData2.ContainsKey(n.IdMovie) ? beyondData2[n.IdMovie].IdCd : null,
                          Cd = beyondData2.ContainsKey(n.IdMovie) && beyondData2[n.IdMovie].IdCdNavigation != null ? beyondData2[n.IdMovie].IdCdNavigation!.Title : null,
                          IdDirectory = beyondData2.ContainsKey(n.IdMovie) ? beyondData2[n.IdMovie].IdDirectory : null,
                          Directory = beyondData2.ContainsKey(n.IdMovie) && beyondData2[n.IdMovie].IdDirectoryNavigation != null ? beyondData2[n.IdMovie].IdDirectoryNavigation.FullPath(BeyondContext) : null
                      }));
                }
                #endregion

                #region [ TvSeries ]
                if (FilterByTv && IdTvSeries.Distinct().ToArray() is var IdTvSeries2 && IdTvSeries2.Length > 0)
                {
                    results.AddRange(CoreContext.TvSeries.Where(n => IdTvSeries2.Contains(n.IdTvSerie)).ToList().Select(n =>
                      new SearchResults_(
                        n.IdTvSerie,
                        n.FirstAirDate,
                        n.PosterImg ? n.GetUrlImg : null,
                        SearchResultsType.Local,
                        SearchResultsMediaType.tv,
                        beyondDataTvSeries.ContainsKey(n.IdTvSerie) ? GetBookmarks(beyondDataTvSeries[n.IdTvSerie].TvSeriesBookmarksTags.Select(n1 => n1.IdBookmarkNavigation), language) : null)
                      {
                          Title = n.Title,
                          Overview = n.Overview,
                          IdCd = beyondDataTvSeries.ContainsKey(n.IdTvSerie) ? beyondDataTvSeries[n.IdTvSerie].IdCd : null,
                          Cd = beyondDataTvSeries.ContainsKey(n.IdTvSerie) && beyondDataTvSeries[n.IdTvSerie].IdCdNavigation != null ? beyondDataTvSeries[n.IdTvSerie].IdCdNavigation!.Title : null,
                          IdDirectory = beyondDataTvSeries.ContainsKey(n.IdTvSerie) ? beyondDataTvSeries[n.IdTvSerie].IdDirectory : null,
                          Directory = beyondDataTvSeries.ContainsKey(n.IdTvSerie) && beyondDataTvSeries[n.IdTvSerie].IdDirectoryNavigation != null ? beyondDataTvSeries[n.IdTvSerie].IdDirectoryNavigation.FullPath(BeyondContext) : null
                      }));
                }
                #endregion

                #region [ TvSeriesSeason ]
                if (FilterByTvSeason && IdTvSeriesSeason.Distinct().ToArray() is var IdTvSeriesSeason2 && IdTvSeriesSeason2.Length > 0)
                {
                    #region [ resolveCD ]
                    var resolveCD = (int idTvSerie, int idTvSeason) =>
                    {
                        if (beyondDataTvSerieSeasons.ContainsKey(idTvSeason) && beyondDataTvSerieSeasons[idTvSeason].IdCd.HasValue) return beyondDataTvSerieSeasons[idTvSeason].IdCdNavigation;
                        if (beyondDataTvSeries.ContainsKey(idTvSerie) && beyondDataTvSeries[idTvSerie].IdCd.HasValue) return beyondDataTvSeries[idTvSerie].IdCdNavigation;
                        return null;
                    };
                    #endregion

                    #region [ resolveDirectory ]
                    var resolveDirectory = (int idTvSerie, int idTvSeason) =>
                    {
                        if (beyondDataTvSerieSeasons.ContainsKey(idTvSeason) && beyondDataTvSerieSeasons[idTvSeason].IdDirectory.HasValue) return beyondDataTvSerieSeasons[idTvSeason].IdDirectoryNavigation;
                        if (beyondDataTvSeries.ContainsKey(idTvSerie) && beyondDataTvSeries[idTvSerie].IdDirectory.HasValue) return beyondDataTvSeries[idTvSerie].IdDirectoryNavigation;
                        return null;
                    };
                    #endregion


                    results.AddRange(CoreContext.TvSeriesSeasons.Where(n => IdTvSeriesSeason2.Contains(n.IdTvSerieSeason)).ToList().Select(n => {
                        var cd = resolveCD(n.IdTvSerie, n.IdTvSerieSeason);
                        var directory = resolveDirectory(n.IdTvSerie, n.IdTvSerieSeason);

                        return new SearchResults_(
                          n.IdTvSerieSeason,
                          n.AirDate,
                          n.PosterImg ? n.GetUrlImg : null,
                          SearchResultsType.Local,
                          SearchResultsMediaType.tvSeason,
                          beyondDataTvSerieSeasons.ContainsKey(n.IdTvSerieSeason) ? GetBookmarks(beyondDataTvSerieSeasons[n.IdTvSerieSeason].TvSeriesSeasonBookmarksTags.Select(n1 => n1.IdBookmarkNavigation), language) : null)
                        {
                            Title = n.Title,
                            Overview = n.Overview,
                            IdCd = cd != null ? cd.IdCd : null,
                            Cd = cd != null ? cd.Title : null,
                            IdDirectory = directory != null ? directory.IdDirectory : null,
                            Directory = directory != null ? directory.FullPath(BeyondContext) : null,
                            Serie = resolvedSerieTitle(n.IdTvSerie),
                            IdSerie = n.IdTvSerie,
                            Season = n.Season
                        };
                    }));
                }
                #endregion

                #region [ TvSeriesEpisode ]
                if (FilterByTvEpisode && IdTvSeriesEpisode.Distinct().ToArray() is var IdTvSeriesEpisode2 && IdTvSeriesEpisode2.Length > 0)
                {
                    var beyondData = BeyondContext.TvSeriesEpisodes
                      .Include(n => n.IdDirectoryNavigation)
                      .Include(n => n.IdCdNavigation)
                      .Include(n => n.TvSeriesEpisodeBookmarksTags)
                        .ThenInclude(n => n.IdBookmarkNavigation)
                      .Where(n => IdTvSeriesEpisode2.Contains(n.IdTvSerieEpisode))
                      .AsSplitQuery()
                      .AsNoTracking()
                      .ToDictionary(n => n.IdTvSerieEpisode);

                    var IdSeasons = (await CoreContext.TvSeriesEpisodes
                      .Include(n => n.IdTvSerieSeasonNavigation)
                        .ThenInclude(n => n.IdTvSerieNavigation)
                      .Where(n => IdTvSeriesEpisode2.Contains(n.IdTvSerieEpisode)).ToArrayAsync())
                      .Select(n => n.IdTvSerieSeason);

                    var IdTvSerieByIdSeason = (await CoreContext.TvSeriesSeasons
                      .Where(n => IdSeasons.Contains(n.IdTvSerieSeason)).ToArrayAsync())
                      .ToDictionary(n => n.IdTvSerieSeason, n => n.IdTvSerie);

                    #region [ resolveCD ]
                    var resolveCD = (int idEpisode, int idTvSerie, int idTvSeason) =>
                    {
                        if (beyondData.ContainsKey(idEpisode) && beyondData[idEpisode].IdCd.HasValue) return beyondData[idEpisode].IdCdNavigation;
                        if (beyondDataTvSerieSeasons.ContainsKey(idTvSeason) && beyondDataTvSerieSeasons[idTvSeason].IdCd.HasValue) return beyondDataTvSerieSeasons[idTvSeason].IdCdNavigation;
                        if (beyondDataTvSeries.ContainsKey(idTvSerie) && beyondDataTvSeries[idTvSerie].IdCd.HasValue) return beyondDataTvSeries[idTvSerie].IdCdNavigation;
                        return null;
                    };
                    #endregion

                    #region [ resolveDirectory ]
                    var resolveDirectory = (int idEpisode, int idTvSerie, int idTvSeason) =>
                    {
                        if (beyondData.ContainsKey(idEpisode) && beyondData[idEpisode].IdDirectory.HasValue) return beyondData[idEpisode].IdDirectoryNavigation;
                        if (beyondDataTvSerieSeasons.ContainsKey(idTvSeason) && beyondDataTvSerieSeasons[idTvSeason].IdDirectory.HasValue) return beyondDataTvSerieSeasons[idTvSeason].IdDirectoryNavigation;
                        if (beyondDataTvSeries.ContainsKey(idTvSerie) && beyondDataTvSeries[idTvSerie].IdDirectory.HasValue) return beyondDataTvSeries[idTvSerie].IdDirectoryNavigation;
                        return null;
                    };
                    #endregion

                    results.AddRange(CoreContext.TvSeriesEpisodes.Where(n => IdTvSeriesEpisode2.Contains(n.IdTvSerieEpisode)).ToList().Select(n =>
                    {
                        var cd = resolveCD(n.IdTvSerieEpisode, IdTvSerieByIdSeason[n.IdTvSerieSeason], n.IdTvSerieSeason);
                        var directory = resolveDirectory(n.IdTvSerieEpisode, IdTvSerieByIdSeason[n.IdTvSerieSeason], n.IdTvSerieSeason);

                        return new SearchResults_(
                        n.IdTvSerieEpisode,
                        n.AirDate,
                        n.EpisodeImg ? n.GetUrlImg : (n.IdTvSerieSeasonNavigation.PosterImg ? n.IdTvSerieSeasonNavigation.GetUrlImg : n.IdTvSerieSeasonNavigation.IdTvSerieNavigation.GetUrlImg),
                        SearchResultsType.Local,
                        SearchResultsMediaType.tvEpisode,
                        beyondData.ContainsKey(n.IdTvSerieEpisode) ? GetBookmarks(beyondData[n.IdTvSerieEpisode].TvSeriesEpisodeBookmarksTags.Select(n1 => n1.IdBookmarkNavigation), language) : null)
                        {
                            Title = n.Title,
                            Overview = n.Overview,
                            IdCd = cd != null ? cd.IdCd : null,
                            Cd = cd != null ? cd.Title : null,
                            IdDirectory = directory != null ? directory.IdDirectory : null,
                            Directory = directory != null ? directory.FullPath(BeyondContext) : null,
                            Serie = resolvedSerieTitle(coreDataTvSerieSeasons[n.IdTvSerieSeason].IdTvSerie),
                            IdSerie = n.IdTvSerieSeasonNavigation.IdTvSerie,
                            Season = coreDataTvSerieSeasons[n.IdTvSerieSeason].Season,
                            IdSeason = n.IdTvSerieSeason,
                            Episode = n.Episode
                        };
                    }));
                }
                #endregion

                #region [ Cast ]
                if (FilterByCastAndCrew && IdCastAndCrew.Distinct().ToArray() is var IdCastAndCrew2 && IdCastAndCrew2.Length > 0)
                {
                    results.AddRange(CoreContext.CastAndCrews.Where(n => IdCastAndCrew2.Contains(n.IdCastAndCrew)).ToList().Select(n =>
                      new SearchResults_(n.IdCastAndCrew, n.Birthday, n.ProfileImg ? n.GetUrlImg : null, SearchResultsType.Local, SearchResultsMediaType.castAndCrew, null)
                      {
                          Title = n.Name,
                          Overview = n.Biography
                      }));
                }
                #endregion
            }
        };
        #endregion

        #region [ FilterByCriteria ]
        var FilterByCriteria = async () =>
        {
            List<int> IdMovies = FilterByMovies ? await CoreContext.Movies.Where(n => n.Title.Contains(criteria!)).AsNoTracking().Select(n => n.IdMovie).ToListAsync() : new();
            List<int> IdTvSeries = FilterByTv ? await CoreContext.TvSeries.Where(n => n.Title.Contains(criteria!)).AsNoTracking().Select(n => n.IdTvSerie).ToListAsync() : new();
            #region [ GetTvSeasons ]
            var GetTvSeasons = async () =>
            {
                if (FilterByTvSeason)
                {
                    var IdTvSeries0 = IdTvSeries;
                    if (!FilterByTv)
                    {
                        IdTvSeries0 = await CoreContext.TvSeries.Where(n => n.Title.Contains(criteria!)).AsNoTracking().Select(n => n.IdTvSerie).ToListAsync();
                    }

                    if (language != Languages.en)
                    {
                        var IdTvSeries01 = await CoreContext.TvSeriesSpecsByLanguages.Where(n => n.Title != null && n.Title.Contains(criteria!) && n.IdLanguage == (byte)language).AsNoTracking().Select(n => n.IdTvSerie).ToListAsync();
                        IdTvSeries0.AddRange(IdTvSeries01);
                    }

                    return await CoreContext.TvSeriesSeasons.Where(n => n.Title.Contains(criteria!) || IdTvSeries0.Contains(n.IdTvSerie)).AsNoTracking().Select(n => n.IdTvSerieSeason).ToListAsync();
                }

                return new List<int>();
            };
            #endregion
            List<int> IdTvSeriesSeason = await GetTvSeasons();
            #region [ GetTvEpisodes ]
            var GetTvEpisodes = async () =>
            {
                if (FilterByTvEpisode)
                {
                    var IdTvSeries0 = IdTvSeries;
                    if (!FilterByTv)
                    {
                        IdTvSeries0 = await CoreContext.TvSeries.Where(n => n.Title.Contains(criteria!)).AsNoTracking().Select(n => n.IdTvSerie).ToListAsync();
                    }

                    if (language != Languages.en)
                    {
                        var IdTvSeries01 = await CoreContext.TvSeriesSpecsByLanguages.Where(n => n.Title != null && n.Title.Contains(criteria!) && n.IdLanguage == (byte)language).AsNoTracking().Select(n => n.IdTvSerie).ToListAsync();
                        IdTvSeries0.AddRange(IdTvSeries01);
                    }

                    var IdTvSeasons = await CoreContext.TvSeriesSeasons.Where(n => IdTvSeries0.Contains(n.IdTvSerie)).AsNoTracking().Select(n => n.IdTvSerieSeason).ToListAsync();
                    return await CoreContext.TvSeriesEpisodes.Where(n => n.Title.Contains(criteria!) || IdTvSeasons.Contains(n.IdTvSerieSeason)).AsNoTracking().Select(n => n.IdTvSerieEpisode).ToListAsync();
                }

                return new List<int>();
            };
            #endregion
            List<int> IdTvSeriesEpisode = await GetTvEpisodes();
            List<int> IdCastAndCrew = FilterByCastAndCrew ? await CoreContext.CastAndCrews.Where(n => n.Name.Contains(criteria!)).AsNoTracking().Select(n => n.IdCastAndCrew).ToListAsync() : new();


            // Lookup on all other languages may be...
            {
                #region [ Movies ]
                if (FilterByMovies)
                {
                    {
                        var x = await BeyondContext.MoviesSpecsByLanguages.Where(n =>
                          (n.Title != null && n.Title.Contains(criteria!))).AsNoTracking().Select(n => n.IdMovie).ToArrayAsync();

                        if (x.Length > 0) IdMovies.AddRange(x);
                    }

                    {
                        var x = await CoreContext.MoviesSpecsByLanguages.Where(n =>
                        (n.Title != null && n.Title.Contains(criteria!))).AsNoTracking().Select(n => n.IdMovie).ToArrayAsync();

                        if (x.Length > 0) IdMovies.AddRange(x);
                    }
                }
                #endregion

                #region [ TvSeries ]
                if (FilterByTv)
                {
                    {
                        var x = await BeyondContext.TvSeriesSpecsByLanguages.Where(n => n.IdLanguage == (byte)language
                          && ((n.Title != null && n.Title.Contains(criteria!)))).AsNoTracking().Select(n => n.IdTvSerie).ToArrayAsync();

                        if (x.Length > 0) IdTvSeries.AddRange(x);
                    }

                    {
                        var x = await CoreContext.TvSeriesSpecsByLanguages.Where(n =>
                          (n.Title != null && n.Title.Contains(criteria!))).AsNoTracking().Select(n => n.IdTvSerie).ToArrayAsync();

                        if (x.Length > 0) IdTvSeries.AddRange(x);
                    }
                }
                #endregion

                #region [ TvSeriesSeason ]
                if (FilterByTvSeason)
                {
                    {
                        var x = await BeyondContext.TvSeriesSeasonSpecsByLanguages.Where(n => n.IdLanguage == (byte)language
                          && ((n.Title != null && n.Title.Contains(criteria!)))).AsNoTracking().Select(n => n.IdTvSerieSeason).ToArrayAsync();

                        if (x.Length > 0) IdTvSeriesSeason.AddRange(x);
                    }

                    {
                        var x = await CoreContext.TvSeriesSeasonSpecsByLanguages.Where(n =>
                          (n.Title != null && n.Title.Contains(criteria!))).AsNoTracking().Select(n => n.IdTvSerieSeason).ToArrayAsync();

                        if (x.Length > 0) IdTvSeriesSeason.AddRange(x);
                    }
                }
                #endregion

                #region [ TvSeriesEpisode ]
                if (FilterByTvEpisode)
                {
                    {
                        var x = await BeyondContext.TvSeriesEpisodeSpecsByLanguages.Where(n => n.IdLanguage == (byte)language
                          && ((n.Title != null && n.Title.Contains(criteria!)))).AsNoTracking().Select(n => n.IdTvSerieEpisode).ToArrayAsync();

                        if (x.Length > 0) IdTvSeriesEpisode.AddRange(x);
                    }

                    {
                        var x = await CoreContext.TvSeriesEpisodeSpecsByLanguages.Where(n =>
                        (n.Title != null && n.Title.Contains(criteria!))).AsNoTracking().Select(n => n.IdTvSerieEpisode).ToArrayAsync();

                        if (x.Length > 0) IdTvSeriesEpisode.AddRange(x);
                    }
                }
                #endregion

                #region [ Cast ]
                //if (FilterByCastAndCrew)
                //{
                //    {
                //        var x = await CoreContext.CastAndCrewSpecsByLanguages.Where(n => n.IdLanguage == (byte)language
                //            && ((n.Biography != null && n.Biography.Contains(criteria)))).Select(n => n.IdCastAndCrew).ToArrayAsync();

                //        if (x.Length > 0) IdCastAndCrew.AddRange(x);
                //    }
                //}
                #endregion
            }

            await FilterByCommongroundProcess(IdMovies, IdTvSeries, IdTvSeriesSeason, IdTvSeriesEpisode, IdCastAndCrew);
        };
        #endregion

        #region [ FilterByBookmarks ]
        var FilterByBookmarks = async () =>
        {
            var bookmarkCount = bookmarks!.Length;
            if (bookmarkCount == 1)
            {
                var singleBookmark = bookmarks[0];

                List<int> IdMovies = FilterByMovies
                  ? await BeyondContext.MoviesBookmarksTags.Where(n => n.IdBookmark == singleBookmark).AsNoTracking().Select(n => n.IdMovie).Distinct().ToListAsync()
                  : new();

                List<int> IdTvSeries = FilterByTv
                  ? await BeyondContext.TvSeriesBookmarksTags.Where(n => n.IdBookmark == singleBookmark).AsNoTracking().Select(n => n.IdTvSerie).Distinct().ToListAsync()
                  : new();

                List<int> IdTvSeriesSeason = FilterByTvSeason
                  ? await BeyondContext.TvSeriesSeasonBookmarksTags.Where(n => n.IdBookmark == singleBookmark).AsNoTracking().Select(n => n.IdTvSerieSeason).Distinct().ToListAsync()
                  : new();

                List<int> IdTvSeriesEpisode = FilterByTvEpisode
                  ? await BeyondContext.TvSeriesEpisodeBookmarksTags.Where(n => n.IdBookmark == singleBookmark).AsNoTracking().Select(n => n.IdTvSerieEpisode).Distinct().ToListAsync()
                  : new();

                await FilterByCommongroundProcess(IdMovies, IdTvSeries, IdTvSeriesSeason, IdTvSeriesEpisode, new());
                return;
            }

            List<int> IdMoviesMult = FilterByMovies
              ? await BeyondContext.MoviesBookmarksTags
                .Where(n => bookmarks.Contains(n.IdBookmark))
                .GroupBy(n => n.IdMovie)
                .Where(n => n.Select(x => x.IdBookmark).Distinct().Count() == bookmarkCount)
                .AsNoTracking()
                .Select(n => n.Key)
                .ToListAsync()
              : new();

            List<int> IdTvSeriesMult = FilterByTv
              ? await BeyondContext.TvSeriesBookmarksTags
                .Where(n => bookmarks.Contains(n.IdBookmark))
                .GroupBy(n => n.IdTvSerie)
                .Where(n => n.Select(x => x.IdBookmark).Distinct().Count() == bookmarkCount)
                .AsNoTracking()
                .Select(n => n.Key)
                .ToListAsync()
              : new();

            List<int> IdTvSeriesSeasonMult = FilterByTvSeason
              ? await BeyondContext.TvSeriesSeasonBookmarksTags
                .Where(n => bookmarks.Contains(n.IdBookmark))
                .GroupBy(n => n.IdTvSerieSeason)
                .Where(n => n.Select(x => x.IdBookmark).Distinct().Count() == bookmarkCount)
                .AsNoTracking()
                .Select(n => n.Key)
                .ToListAsync()
              : new();

            List<int> IdTvSeriesEpisodeMult = FilterByTvEpisode
              ? await BeyondContext.TvSeriesEpisodeBookmarksTags
                .Where(n => bookmarks.Contains(n.IdBookmark))
                .GroupBy(n => n.IdTvSerieEpisode)
                .Where(n => n.Select(x => x.IdBookmark).Distinct().Count() == bookmarkCount)
                .AsNoTracking()
                .Select(n => n.Key)
                .ToListAsync()
              : new();

            await FilterByCommongroundProcess(IdMoviesMult, IdTvSeriesMult, IdTvSeriesSeasonMult, IdTvSeriesEpisodeMult, new());
        };
        #endregion

        if (items != null && items.Length > 0)
        {
            await FilterByCommongroundProcess(
              items.Where(n => n.type == EntityToAddDirectoryType.movie).Select(n => n.idEntity).ToList(),
              items.Where(n => n.type == EntityToAddDirectoryType.tv).Select(n => n.idEntity).ToList(),
              items.Where(n => n.type == EntityToAddDirectoryType.tvSeason).Select(n => n.idEntity).ToList(),
              items.Where(n => n.type == EntityToAddDirectoryType.tvEpisode).Select(n => n.idEntity).ToList(),
              []);
        }
        else if (!bookmarksSet)
        {
            await FilterByCriteria();
        }
        else
        {
            await FilterByBookmarks();
        }

        if (allPages)
        {
            return new SearchPayload_()
            {
                Result = SearchResult.Success,
                Payload = results
                  .OrderBy(n => n.ReleaseDate)
                  .Take(page * pageSize)
            };
        }

        return new SearchPayload_()
        {
            Result = SearchResult.Success,
            Payload = results
                .OrderBy(n => n.ReleaseDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
        };
    }
    #endregion

    #region [ SearchToCrawl ]
    /// <summary>
    /// Queries the external metadata provider API (e.g., TMDB) and cross-references results against existing local database IDs.
    /// </summary>
    public async Task<SearchCrawl> SearchToCrawl(string criteria, int page, MediaTypes filterBy, Languages language)
    {
        var SimplePayload = (SearchCrawlType type) => new SearchCrawl(type);
        if (criteria.IsNullOrEmpty()) return SimplePayload(SearchCrawlType.EmptyCriteriaInput);
        if (criteria.Trim().Length < 3) return SimplePayload(SearchCrawlType.ShortCriteriaLength);

        try
        {
            #region [ GetApiItems ]
            var GetApiItems = async () =>
            {
                switch (filterBy)
                {
                    case MediaTypes.NotSet: return await ApiProvider.Search(criteria, page, language);
                    case MediaTypes.movie: return await ApiProvider.SearchByMovie(criteria, page, language);
                    case MediaTypes.tv: return await ApiProvider.SearchByTv(criteria, page, language);
                    default: return await ApiProvider.SearchByCastAndCrew(criteria, page, language);
                }

            };
            #endregion

            var FoundItems = await GetApiItems();
            if (FoundItems == null || FoundItems.Results.Count() == 0) { return SimplePayload(SearchCrawlType.NoItems); }

            var GetItemsFromApiBasedOn = (MediaTypes type) => FoundItems.Results.Where(n => n.GetMediaTypeFallbackValue(filterBy) == type).Select(n => n.Id).ToArray();

            #region [ Movie Local DB Ref... ]
            Dictionary<string, string> ItemsOnDB_MovieRefs = new();
            {
                if (GetItemsFromApiBasedOn(MediaTypes.movie) is var Ids && Ids.Length > 0)
                {
                    ItemsOnDB_MovieRefs = (await CoreContext.Movies.Where(ApiProvider.GetCriteria(Ids))
                      .Select(n => new
                      {
                          key = ApiProvider.GetExternalId(n)!,
                          value = ((Entities.Core.Movie)n).IdMovie.EncodeNumber()
                      })
                      .AsNoTracking()
                      .ToArrayAsync())
                      .ToDictionary(n => n.key, n => n.value);

                }
            }
            #endregion

            #region [ Tv Local DB Ref... ]
            Dictionary<string, string> ItemsOnDB_TvSerieRefs = new();
            {
                if (GetItemsFromApiBasedOn(MediaTypes.tv) is var Ids && Ids.Length > 0)
                {
                    ItemsOnDB_TvSerieRefs = (await CoreContext.TvSeries.Where(ApiProvider.GetCriteria(Ids))
                      .Select(n => new
                      {
                          key = ApiProvider.GetExternalId(n)!,
                          value = ((Entities.Core.TvSeries)n).IdTvSerie.EncodeNumber()
                      })
                      .AsNoTracking()
                      .ToArrayAsync())
                      .ToDictionary(n => n.key, n => n.value);

                }
            }
            #endregion

            #region [ CastAndCrew Local DB Ref... ]
            Dictionary<string, string> ItemsOnDB_CastAndCrewRefs = new();
            {
                if (GetItemsFromApiBasedOn(MediaTypes.person) is var Ids && Ids.Length > 0)
                {
                    ItemsOnDB_CastAndCrewRefs = (await CoreContext.CastAndCrews.Where(ApiProvider.GetCriteria(Ids))
                      .Select(n => new
                      {
                          key = ApiProvider.GetExternalId(n)!,
                          value = ((Entities.Core.CastAndCrew)n).IdCastAndCrew.EncodeNumber()
                      })
                      .AsNoTracking()
                      .ToArrayAsync())
                      .ToDictionary(n => n.key, n => n.value);

                }
            }
            #endregion

            #region [ GetIdBasedOn ]
            var GetIdBasedOn = (ISearchItem item) =>
            {
                switch (item.GetMediaTypeFallbackValue(filterBy))
                {
                    case MediaTypes.movie:
                        if (ItemsOnDB_MovieRefs.ContainsKey(item.Id)) return ItemsOnDB_MovieRefs[item.Id];
                        break;

                    case MediaTypes.tv:
                        if (ItemsOnDB_TvSerieRefs.ContainsKey(item.Id)) return ItemsOnDB_TvSerieRefs[item.Id];
                        break;

                    case MediaTypes.person:
                        if (ItemsOnDB_CastAndCrewRefs.ContainsKey(item.Id)) return ItemsOnDB_CastAndCrewRefs[item.Id];
                        break;
                }

                return null;
            };
            #endregion

            var Items = FoundItems.Results
        .Select(n => new SearchCrawlItem(
          n.Id,
          GetIdBasedOn(n),
          n.GetMediaTypeFallbackValue(filterBy),
          n.Title ?? n.DisplayTitle,
          n.Overview,
          n.Poster?.Small,
          ApiProvider.GetUrlBasedOn(n.Id, n.GetMediaTypeFallbackValue(filterBy), language),
          n.ReleaseDate ?? n.FirstAirDate))
        .OrderByDescending(n => n.ReleaseDate ?? new DateOnly(1870, 1, 1));

            return new SearchCrawl(SearchCrawlType.Success, FoundItems.PageSize, Items);
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { criteria, page, language });
            return SimplePayload(SearchCrawlType.Error);
        }
    }
    #endregion

    #region [ Updates ]
    public enum UpdateType
    {
        movie,
        tv,
        tvSeason,
        tvEpisode
    }

    public class UpdatePayloadBase<T>
    {
        public DirectoryResults result { get; set; }
        public T id { get; set; }
        public UpdateType type { get; set; }
        public string? Title { get; set; }
        public string? Overview { get; set; }
    }

    public class BulkUpdatePayloadBase<T>
    {
        public bool result { get; set; } = false;
        public IEnumerable<T>? payload;
    }

    #region [ Public Methods ]
    public class UpdatePayload : UpdatePayloadBase<string> { }
    public class BulkUpdateResponse : BulkUpdatePayloadBase<UpdatePayload> { }

    /// <summary>
    /// Applies localized title and overview updates across multiple media entities atomically inside a transaction.
    /// </summary>
    public async Task<BulkUpdateResponse> BulkUpdates(BulkMediaUpdate[] bulks, Languages language)
    {
        try
        {
            var x = await BulkUpdates(bulks.Select(n => new BulkMediaUpdate_(n.idEntity.DecodeNumber()!.Value, n.type, n.title, n.overview)).ToArray(), language);
            return new BulkUpdateResponse()
            {
                result = x.result,
                payload = !x.result ? null : x.payload!.Select(n => new UpdatePayload
                {
                    id = n.id.EncodeNumber(),
                    result = n.result,
                    type = n.type,
                    Title = n.Title,
                    Overview = n.Overview
                })
            };
        }

        catch
        {
            return new() { result = false };
        }
    }

    /// <summary>
    /// Creates, updates, or removes localized title and overview overrides in BeyondContext for a non-English language.
    /// </summary>
    public async Task<UpdatePayload> MovieUpdate(string idMovie, string? title, string? overview, Languages language, bool insideATransaction = false)
    {
        try
        {
            var x = await MovieUpdate(idMovie.DecodeNumber()!.Value, title, overview, language, insideATransaction);
            var s = x.result == DirectoryResults.Success;
            return new UpdatePayload
            {
                id = idMovie,
                result = x.result,
                type = UpdateType.movie,
                Title = s ? x.Title : null,
                Overview = s ? x.Overview : null
            };
        }

        catch
        {
            return new()
            {
                id = idMovie,
                result = DirectoryResults.Error,
                type = UpdateType.movie
            };
        }
    }

    /// <summary>
    /// Creates, updates, or removes localized title and overview overrides in BeyondContext for a non-English language.
    /// </summary>
    public async Task<UpdatePayload> TvSeriesUpdate(string idTvSerie, string? title, string? overview, Languages language, bool insideATransaction = false)
    {
        try
        {
            var x = await TvSeriesUpdate(idTvSerie.DecodeNumber()!.Value, title, overview, language, insideATransaction);
            var s = x.result == DirectoryResults.Success;
            return new UpdatePayload
            {
                id = idTvSerie,
                result = x.result,
                type = UpdateType.tv,
                Title = s ? x.Title : null,
                Overview = s ? x.Overview : null
            };
        }

        catch
        {
            return new()
            {
                id = idTvSerie,
                result = DirectoryResults.Error,
                type = UpdateType.tv
            };
        }
    }

    /// <summary>
    /// Creates, updates, or removes localized title and overview overrides in BeyondContext for a non-English language.
    /// </summary>
    public async Task<UpdatePayload> TvSeasonUpdate(string idTvSerieSeason, string? title, string? overview, Languages language, bool insideATransaction = false)
    {
        try
        {
            var x = await TvSeasonUpdate(idTvSerieSeason.DecodeNumber()!.Value, title, overview, language, insideATransaction);
            var s = x.result == DirectoryResults.Success;
            return new UpdatePayload
            {
                id = idTvSerieSeason,
                result = x.result,
                type = UpdateType.tvSeason,
                Title = s ? x.Title : null,
                Overview = s ? x.Overview : null
            };
        }

        catch
        {
            return new()
            {
                id = idTvSerieSeason,
                result = DirectoryResults.Error,
                type = UpdateType.tvSeason
            };
        }
    }

    /// <summary>
    /// Creates, updates, or removes localized title and overview overrides in BeyondContext for a non-English language.
    /// </summary>
    public async Task<UpdatePayload> TvEpisodeUpdate(string idTvSerieEpisode, string? title, string? overview, Languages language, bool insideATransaction = false)
    {
        try
        {
            var x = await TvEpisodeUpdate(idTvSerieEpisode.DecodeNumber()!.Value, title, overview, language, insideATransaction);
            var s = x.result == DirectoryResults.Success;
            return new UpdatePayload
            {
                id = idTvSerieEpisode,
                result = x.result,
                type = UpdateType.tvEpisode,
                Title = s ? x.Title : null,
                Overview = s ? x.Overview : null
            };
        }

        catch
        {
            return new()
            {
                id = idTvSerieEpisode,
                result = DirectoryResults.Error,
                type = UpdateType.tvEpisode
            };
        }
    }
    #endregion

    #region [ Private Methods ]
    public class _UpdatePayload : UpdatePayloadBase<int> { }

    public class _BulkUpdatePayload : BulkUpdatePayloadBase<_UpdatePayload> { }

    private async Task<_BulkUpdatePayload> BulkUpdates(BulkMediaUpdate_[] bulks, Languages language)
    {
        try
        {
            var x = await ExecuteCodeInsideTransaction(p => p.result == true, async () =>
            {
                List<_UpdatePayload> Pointers = new();
                var ErrorPayload = () => new _BulkUpdatePayload() { result = false };
                foreach (var b in bulks)
                {
                    switch (b.type)
                    {
                        case EntityToAddDirectoryType.movie:
                            {
                                var x = await MovieUpdate(b.idEntity, b.title, b.overview, language, true);
                                if (x.result != DirectoryResults.Success)
                                {
                                    BeyondContext.ChangeTracker.Clear();
                                    return ErrorPayload();
                                }
                                else
                                {
                                    Pointers.Add(x);
                                }
                            }
                            break;

                        case EntityToAddDirectoryType.tv:
                            {
                                var x = await TvSeriesUpdate(b.idEntity, b.title, b.overview, language, true);
                                if (x.result != DirectoryResults.Success)
                                {
                                    BeyondContext.ChangeTracker.Clear();
                                    return ErrorPayload();
                                }
                                else
                                {
                                    Pointers.Add(x);
                                }
                            }
                            break;

                        case EntityToAddDirectoryType.tvSeason:
                            {
                                var x = await TvSeasonUpdate(b.idEntity, b.title, b.overview, language, true);
                                if (x.result != DirectoryResults.Success)
                                {
                                    BeyondContext.ChangeTracker.Clear();
                                    return ErrorPayload();
                                }
                                else
                                {
                                    Pointers.Add(x);
                                }
                            }
                            break;

                        case EntityToAddDirectoryType.tvEpisode:
                            {
                                var x = await TvEpisodeUpdate(b.idEntity, b.title, b.overview, language, true);
                                if (x.result != DirectoryResults.Success)
                                {
                                    BeyondContext.ChangeTracker.Clear();
                                    return ErrorPayload();
                                }
                                else
                                {
                                    Pointers.Add(x);
                                }
                            }
                            break;
                    }
                }

                return new _BulkUpdatePayload()
                {
                    result = true,
                    payload = Pointers
                };
            });

            if (x.result)
            {
                await BeyondContext.SaveChangesAsync();
                return x;
            }

            return new _BulkUpdatePayload() { result = false };
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { bulks, language });
            return new _BulkUpdatePayload() { result = false };
        }

        finally
        {
            BeyondContext.ChangeTracker.Clear();
        }
    }

    private async Task<_UpdatePayload> MovieUpdate(int idMovie, string? title, string? overview, Languages language, bool insideATransaction = false)
    {
        var SimplePayload = (DirectoryResults result) => new _UpdatePayload() { result = result };
        var SuccessPayload = async () =>
        {
            var c = await CoreContext.Movies
              .Include(n => n.MoviesSpecsByLanguages.Where(n => n.IdLanguage == (byte)language))
              .Where(n => n.IdMovie == idMovie)
              .FirstAsync();

            var cleanTitle = title.IsNullOrEmpty() ? null : title!.Trim();
            var cleanOverview = overview.IsNullOrEmpty() ? null : overview!.Trim();

            return new _UpdatePayload()
            {
                id = idMovie,
                result = DirectoryResults.Success,
                type = UpdateType.movie,
                Title = cleanTitle ?? c.MoviesSpecsByLanguages.FirstOrDefault()?.Title ?? c.Title,
                Overview = cleanOverview ?? c.MoviesSpecsByLanguages.FirstOrDefault()?.Overview ?? c.Overview
            };
        };

        try
        {
            if (language == Languages.en) return SimplePayload(DirectoryResults.InvalidOperation);
            if (!await CoreContext.Movies.AnyAsync(n => n.IdMovie == idMovie)) return SimplePayload(DirectoryResults.NotExist);
            var movie = await BeyondContext.MoviesSpecsByLanguages.FirstOrDefaultAsync(n => n.IdMovie == idMovie && n.IdLanguage == (byte)language);
            var fieldsAreNil = () => title.IsNullOrEmpty() && overview.IsNullOrEmpty();
            var setFields = (Entities.Beyond.MoviesSpecsByLanguage x) =>
            {
                x.Title = title.IsNullOrEmpty() ? null : title?.Trim();
                x.Overview = overview.IsNullOrEmpty() ? null : overview?.Trim();
            };

            if (movie == null)
            {
                if (!fieldsAreNil())
                {
                    movie = new Entities.Beyond.MoviesSpecsByLanguage { IdMovie = idMovie, IdLanguage = (byte)language };
                    setFields(movie);
                    if (!await BeyondContext.Movies.AnyAsync(n => n.IdMovie == idMovie))
                    {
                        BeyondContext.Movies.Add(new() { IdMovie = idMovie });
                    }
                    BeyondContext.MoviesSpecsByLanguages.Add(movie);
                }
                else
                {
                    return await SuccessPayload();
                }
            }
            else
            {
                if (fieldsAreNil())
                {
                    BeyondContext.MoviesSpecsByLanguages.Remove(movie);
                }
                else
                {
                    setFields(movie);
                }
            }

            if (!insideATransaction) await BeyondContext.SaveChangesAsync();
            return await SuccessPayload();
        }
        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { idMovie, title, overview, language, insideATransaction });
            return SimplePayload(DirectoryResults.Error);
        }
    }

    private async Task<_UpdatePayload> TvSeriesUpdate(int idTvSerie, string? title, string? overview, Languages language, bool insideATransaction = false)
    {
        var SimplePayload = (DirectoryResults result) => new _UpdatePayload() { result = result };
        var SuccessPayload = async () =>
        {
            var c = await CoreContext.TvSeries
              .Include(n => n.TvSeriesSpecsByLanguages.Where(n => n.IdLanguage == (byte)language))
              .Where(n => idTvSerie == n.IdTvSerie)
              .FirstAsync();

            var cleanTitle = title.IsNullOrEmpty() ? null : title!.Trim();
            var cleanOverview = overview.IsNullOrEmpty() ? null : overview!.Trim();

            return new _UpdatePayload()
            {
                id = idTvSerie,
                result = DirectoryResults.Success,
                type = UpdateType.tv,
                Title = cleanTitle ?? c.TvSeriesSpecsByLanguages.FirstOrDefault()?.Title ?? c.Title,
                Overview = cleanOverview ?? c.TvSeriesSpecsByLanguages.FirstOrDefault()?.Overview ?? c.Overview
            };
        };

        try
        {
            if (language == Languages.en) return SimplePayload(DirectoryResults.InvalidOperation);
            if (!await CoreContext.TvSeries.AnyAsync(n => n.IdTvSerie == idTvSerie)) return SimplePayload(DirectoryResults.NotExist);
            var tv = await BeyondContext.TvSeriesSpecsByLanguages.FirstOrDefaultAsync(n => n.IdTvSerie == idTvSerie && n.IdLanguage == (byte)language);
            var fieldsAreNil = () => title.IsNullOrEmpty() && overview.IsNullOrEmpty();
            var setFields = (Entities.Beyond.TvSeriesSpecsByLanguage x) =>
            {
                x.Title = title.IsNullOrEmpty() ? null : title?.Trim();
                x.Overview = overview.IsNullOrEmpty() ? null : overview?.Trim();
            };

            if (tv == null)
            {
                if (!fieldsAreNil())
                {
                    tv = new Entities.Beyond.TvSeriesSpecsByLanguage { IdTvSerie = idTvSerie, IdLanguage = (byte)language };
                    setFields(tv);
                    if (!await BeyondContext.TvSeries.AnyAsync(n => n.IdTvSerie == idTvSerie))
                    {
                        BeyondContext.TvSeries.Add(new() { IdTvSerie = idTvSerie });
                    }
                    BeyondContext.TvSeriesSpecsByLanguages.Add(tv);
                }
                else
                {
                    return await SuccessPayload();
                }
            }
            else
            {
                if (fieldsAreNil())
                {
                    BeyondContext.TvSeriesSpecsByLanguages.Remove(tv);
                }
                else
                {
                    setFields(tv);
                }
            }

            if (!insideATransaction) await BeyondContext.SaveChangesAsync();
            return await SuccessPayload();
        }
        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { idTvSerie, title, overview, language, insideATransaction });
            return SimplePayload(DirectoryResults.Error);
        }
    }

    private async Task<_UpdatePayload> TvSeasonUpdate(int idTvSerieSeason, string? title, string? overview, Languages language, bool insideATransaction = false)
    {
        var SimplePayload = (DirectoryResults result) => new _UpdatePayload() { result = result };
        var SuccessPayload = async () =>
        {
            var c = await CoreContext.TvSeriesSeasons
              .Include(n => n.TvSeriesSeasonSpecsByLanguages.Where(n => n.IdLanguage == (byte)language))
              .Where(n => idTvSerieSeason == n.IdTvSerieSeason)
              .FirstAsync();

            var cleanTitle = title.IsNullOrEmpty() ? null : title!.Trim();
            var cleanOverview = overview.IsNullOrEmpty() ? null : overview!.Trim();

            return new _UpdatePayload()
            {
                id = idTvSerieSeason,
                result = DirectoryResults.Success,
                type = UpdateType.tvSeason,
                Title = cleanTitle ?? c.TvSeriesSeasonSpecsByLanguages.FirstOrDefault()?.Title ?? c.Title,
                Overview = cleanOverview ?? c.TvSeriesSeasonSpecsByLanguages.FirstOrDefault()?.Overview ?? c.Overview
            };
        };

        try
        {
            if (language == Languages.en) return SimplePayload(DirectoryResults.InvalidOperation);
            if (!await CoreContext.TvSeriesSeasons.AnyAsync(n => n.IdTvSerieSeason == idTvSerieSeason)) return SimplePayload(DirectoryResults.NotExist);
            var season = await BeyondContext.TvSeriesSeasonSpecsByLanguages.FirstOrDefaultAsync(n => n.IdTvSerieSeason == idTvSerieSeason && n.IdLanguage == (byte)language);
            var fieldsAreNil = () => title.IsNullOrEmpty() && overview.IsNullOrEmpty();
            var setFields = (Entities.Beyond.TvSeriesSeasonSpecsByLanguage x) =>
            {
                x.Title = title.IsNullOrEmpty() ? null : title?.Trim();
                x.Overview = overview.IsNullOrEmpty() ? null : overview?.Trim();
            };

            if (season == null)
            {
                if (!fieldsAreNil())
                {
                    season = new Entities.Beyond.TvSeriesSeasonSpecsByLanguage { IdTvSerieSeason = idTvSerieSeason, IdLanguage = (byte)language };
                    setFields(season);
                    if (!await BeyondContext.TvSeriesSeasons.AnyAsync(n => n.IdTvSerieSeason == idTvSerieSeason))
                    {
                        var MyCore = await CoreContext.TvSeriesSeasons.FindAsync(idTvSerieSeason);
                        BeyondContext.TvSeriesSeasons.Add(new() { 
                            IdTvSerieSeason = idTvSerieSeason,
                            IdTvSerie = MyCore!.IdTvSerie,
                            Season = MyCore.Season,
                        });
                    }
                    BeyondContext.TvSeriesSeasonSpecsByLanguages.Add(season);
                }
                else
                {
                    return await SuccessPayload();
                }
            }
            else
            {
                if (fieldsAreNil())
                {
                    BeyondContext.TvSeriesSeasonSpecsByLanguages.Remove(season);
                }
                else
                {
                    setFields(season);
                }
            }

            if (!insideATransaction) await BeyondContext.SaveChangesAsync();
            return await SuccessPayload();
        }
        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { idTvSerieSeason, title, overview, language, insideATransaction });
            return SimplePayload(DirectoryResults.Error);
        }
    }

    private async Task<_UpdatePayload> TvEpisodeUpdate(int idTvSerieEpisode, string? title, string? overview, Languages language, bool insideATransaction = false)
    {
        var SimplePayload = (DirectoryResults result) => new _UpdatePayload() { result = result };
        var SuccessPayload = async () =>
        {
            var c = await CoreContext.TvSeriesEpisodes
              .Include(n => n.TvSeriesEpisodeSpecsByLanguages.Where(n => n.IdLanguage == (byte)language))
              .Where(n => idTvSerieEpisode == n.IdTvSerieEpisode)
              .FirstAsync();

            var cleanTitle = title.IsNullOrEmpty() ? null : title!.Trim();
            var cleanOverview = overview.IsNullOrEmpty() ? null : overview!.Trim();

            return new _UpdatePayload()
            {
                id = idTvSerieEpisode,
                result = DirectoryResults.Success,
                type = UpdateType.tvEpisode,
                Title = cleanTitle ?? c.TvSeriesEpisodeSpecsByLanguages.FirstOrDefault()?.Title ?? c.Title,
                Overview = cleanOverview ?? c.TvSeriesEpisodeSpecsByLanguages.FirstOrDefault()?.Overview ?? c.Overview
            };
        };

        try
        {
            if (language == Languages.en) return SimplePayload(DirectoryResults.InvalidOperation);
            if (!await CoreContext.TvSeriesEpisodes.AnyAsync(n => n.IdTvSerieEpisode == idTvSerieEpisode)) return SimplePayload(DirectoryResults.NotExist);
            var episode = await BeyondContext.TvSeriesEpisodeSpecsByLanguages.FirstOrDefaultAsync(n => n.IdTvSerieEpisode == idTvSerieEpisode && n.IdLanguage == (byte)language);
            var fieldsAreNil = () => title.IsNullOrEmpty() && overview.IsNullOrEmpty();
            var setFields = (Entities.Beyond.TvSeriesEpisodeSpecsByLanguage x) =>
            {
                x.Title = title.IsNullOrEmpty() ? null : title?.Trim();
                x.Overview = overview.IsNullOrEmpty() ? null : overview?.Trim();
            };

            if (episode == null)
            {
                if (!fieldsAreNil())
                {
                    episode = new Entities.Beyond.TvSeriesEpisodeSpecsByLanguage { IdTvSerieEpisode = idTvSerieEpisode, IdLanguage = (byte)language };
                    setFields(episode);
                    if (!await BeyondContext.TvSeriesEpisodes.AnyAsync(n => n.IdTvSerieEpisode == idTvSerieEpisode))
                    {
                        var MyCore = await CoreContext.TvSeriesEpisodes.FindAsync(idTvSerieEpisode);
                        BeyondContext.TvSeriesEpisodes.Add(new() { 
                            IdTvSerieEpisode = idTvSerieEpisode,
                            IdTvSerieSeason = MyCore!.IdTvSerieSeason,
                            Episode = MyCore.Episode,
                        });
                    }
                    BeyondContext.TvSeriesEpisodeSpecsByLanguages.Add(episode);
                }
                else
                {
                    return await SuccessPayload();
                }
            }
            else
            {
                if (fieldsAreNil())
                {
                    BeyondContext.TvSeriesEpisodeSpecsByLanguages.Remove(episode);
                }
                else
                {
                    setFields(episode);
                }
            }

            if (!insideATransaction) await BeyondContext.SaveChangesAsync();
            return await SuccessPayload();
        }
        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { idTvSerieEpisode, title, overview, language, insideATransaction });
            return SimplePayload(DirectoryResults.Error);
        }
    }
    #endregion
    #endregion

    #region [ GetMediaFieldsUpdatable ]
    public enum GetMediaFieldsResult
    {
        Success,
        Error,
        Empty,
        InvalidOperation
    };

    #region [ Public Methods ]
    public record GetMediaFieldsUpdatablePayload(GetMediaFieldsResult result, IEnumerable<MediaUpdatableFieldsPayload>? items = null);
    public record GetMediaFieldsUpdatableItem(string id, EntityToAddDirectoryType type);
    public record MediaUpdatableFieldsPayload(EntityToAddDirectoryType type, string id, string? title, string titlePlaceholder, string? overview, string? overviewPlaceholder, string Url = "");

    /// <summary>
    /// Retrieves current localized overrides alongside fallback placeholder titles and overviews for editing media metadata.
    /// </summary>
    public async Task<GetMediaFieldsUpdatablePayload> GetMediaFieldsUpdatable(IEnumerable<GetMediaFieldsUpdatableItem> ids, Languages language)
    {
        try
        {
            var x = await GetMediaFieldsUpdatable(ids.Select(n => new GetMediaFieldsUpdatableItem_(n.id.DecodeNumber()!.Value, n.type)), language);
            return new(x.result, x.items == null ? null :
              x.items.Select(n => new MediaUpdatableFieldsPayload(
                n.type,
                n.id.EncodeNumber(),
                n.title,
                n.titlePlaceholder,
                n.overview,
                n.overviewPlaceholder,
                n.Url)));
        }

        catch
        {
            return new(GetMediaFieldsResult.Error);
        }
    }
    #endregion

    #region [ Private Methods ]
    private record GetMediaFieldsUpdatablePayload_(GetMediaFieldsResult result, IEnumerable<MediaUpdatableFieldsPayload_>? items = null);
    private record GetMediaFieldsUpdatableItem_(int id, EntityToAddDirectoryType type);
    private record MediaUpdatableFieldsPayload_(EntityToAddDirectoryType type, int id, string? title, string titlePlaceholder, string? overview, string? overviewPlaceholder, string Url = "");
    private async Task<GetMediaFieldsUpdatablePayload_> GetMediaFieldsUpdatable(IEnumerable<GetMediaFieldsUpdatableItem_> ids, Languages language)
    {
        try
        {
            if (ids == null || !ids.Any())
            {
                return new GetMediaFieldsUpdatablePayload_(GetMediaFieldsResult.Empty);
            }

            if (language == Languages.en)
            {
                return new GetMediaFieldsUpdatablePayload_(GetMediaFieldsResult.InvalidOperation);
            }

            List<MediaUpdatableFieldsPayload_> results = new();

            #region [ Movies ]
            if (ids.Where(n => n.type == EntityToAddDirectoryType.movie).Select(n => n.id).ToArray() is var movieIds && movieIds.Length > 0)
            {
                var beyondData = (await BeyondContext.MoviesSpecsByLanguages
                  .Where(n => movieIds.Contains(n.IdMovie) && n.IdLanguage == (byte)language)
                  .AsNoTracking()
                  .ToListAsync())
                  .ToDictionary(n => n.IdMovie);

                var coreData = (await CoreContext.Movies
                  .Include(n => n.MoviesSpecsByLanguages)
                  .Where(n => movieIds.Contains(n.IdMovie))
                  .AsNoTracking()
                  .ToListAsync())
                  .ToDictionary(n => n.IdMovie);

                results.AddRange(coreData.Select(n =>
                {
                    #region [ resolvePlaceholderTitle  ]
                    var resolvePlaceholderTitle = () =>
                    {
                        var x = n.Value.MoviesSpecsByLanguages.FirstOrDefault(l => l.IdLanguage == (byte)language);
                        if (x != null && !x.Title.IsNullOrEmpty()) return x.Title;
                        return n.Value.Title;
                    };
                    #endregion

                    #region [ resolvePlaceholderOverview  ]
                    var resolvePlaceholderOverview = () =>
                    {
                        var x = n.Value.MoviesSpecsByLanguages.FirstOrDefault(l => l.IdLanguage == (byte)language);
                        if (x != null && !x.Overview.IsNullOrEmpty()) return x.Overview.Truncate(500);
                        return n.Value.Overview.Truncate(500);
                    };
                    #endregion

                    var title = beyondData.ContainsKey(n.Key) && !beyondData[n.Key].Title.IsNullOrEmpty() ? beyondData[n.Key].Title : null;
                    var overview = beyondData.ContainsKey(n.Key) && !beyondData[n.Key].Overview.IsNullOrEmpty() ? beyondData[n.Key].Overview : null;
                    return new MediaUpdatableFieldsPayload_(
                      EntityToAddDirectoryType.movie,
                      n.Key,
                      title, resolvePlaceholderTitle(),
                      overview, resolvePlaceholderOverview(),
                      n.Value.GetUrlImg);
                }));
            }
            #endregion

            #region [ TvSeries ]
            if (ids.Where(n => n.type == EntityToAddDirectoryType.tv).Select(n => n.id).ToArray() is var tvIds && tvIds.Length > 0)
            {
                var beyondData = (await BeyondContext.TvSeriesSpecsByLanguages
                  .Where(n => tvIds.Contains(n.IdTvSerie) && n.IdLanguage == (byte)language)
                  .AsNoTracking()
                  .ToListAsync())
                  .ToDictionary(n => n.IdTvSerie);

                var coreData = (await CoreContext.TvSeries
                  .Include(n => n.TvSeriesSpecsByLanguages)
                  .Where(n => tvIds.Contains(n.IdTvSerie))
                  .AsNoTracking()
                  .ToListAsync())
                  .ToDictionary(n => n.IdTvSerie);

                results.AddRange(coreData.Select(n =>
                {
                    #region [ resolvePlaceholderTitle ]
                    var resolvePlaceholderTitle = () =>
                    {
                        var x = n.Value.TvSeriesSpecsByLanguages.FirstOrDefault(l => l.IdLanguage == (byte)language);
                        if (x != null && !x.Title.IsNullOrEmpty()) return x.Title;
                        return n.Value.Title;
                    };
                    #endregion

                    #region [ resolvePlaceholderOverview ]
                    var resolvePlaceholderOverview = () =>
                    {
                        var x = n.Value.TvSeriesSpecsByLanguages.FirstOrDefault(l => l.IdLanguage == (byte)language);
                        if (x != null && !x.Overview.IsNullOrEmpty()) return x.Overview.Truncate(500);
                        return n.Value.Overview.Truncate(500);
                    };
                    #endregion

                    var title = beyondData.ContainsKey(n.Key) && !beyondData[n.Key].Title.IsNullOrEmpty() ? beyondData[n.Key].Title : null;
                    var overview = beyondData.ContainsKey(n.Key) && !beyondData[n.Key].Overview.IsNullOrEmpty() ? beyondData[n.Key].Overview : null;

                    return new MediaUpdatableFieldsPayload_(
                      EntityToAddDirectoryType.tv,
                      n.Key,
                      title, resolvePlaceholderTitle(),
                      overview, resolvePlaceholderOverview(),
                      n.Value.GetUrlImg);
                }));
            }
            #endregion

            #region [ TvSeriesSeason ]
            if (ids.Where(n => n.type == EntityToAddDirectoryType.tvSeason).Select(n => n.id).ToArray() is var seasonIds && seasonIds.Length > 0)
            {
                var beyondData = (await BeyondContext.TvSeriesSeasonSpecsByLanguages
                  .Where(n => seasonIds.Contains(n.IdTvSerieSeason) && n.IdLanguage == (byte)language)
                  .AsNoTracking()
                  .ToListAsync())
                  .ToDictionary(n => n.IdTvSerieSeason);

                var coreData = (await CoreContext.TvSeriesSeasons
                  .Include(n => n.TvSeriesSeasonSpecsByLanguages)
                  .Where(n => seasonIds.Contains(n.IdTvSerieSeason))
                  .AsNoTracking()
                  .ToListAsync())
                  .ToDictionary(n => n.IdTvSerieSeason);

                results.AddRange(coreData.Select(n =>
                {
                    #region [ resolvePlaceholderTitle ]
                    var resolvePlaceholderTitle = () =>
                    {
                        var x = n.Value.TvSeriesSeasonSpecsByLanguages.FirstOrDefault(l => l.IdLanguage == (byte)language);
                        if (x != null && !x.Title.IsNullOrEmpty()) return x.Title;
                        return n.Value.Title;
                    };
                    #endregion

                    #region [ resolvePlaceholderOverview ]
                    var resolvePlaceholderOverview = () =>
                    {
                        var x = n.Value.TvSeriesSeasonSpecsByLanguages.FirstOrDefault(l => l.IdLanguage == (byte)language);
                        if (x != null && !x.Overview.IsNullOrEmpty()) return x.Overview.Truncate(500);
                        return n.Value.Overview.Truncate(500);
                    };
                    #endregion

                    var title = beyondData.ContainsKey(n.Key) && !beyondData[n.Key].Title.IsNullOrEmpty() ? beyondData[n.Key].Title : null;
                    var overview = beyondData.ContainsKey(n.Key) && !beyondData[n.Key].Overview.IsNullOrEmpty() ? beyondData[n.Key].Overview : null;

                    return new MediaUpdatableFieldsPayload_(
                      EntityToAddDirectoryType.tvSeason,
                      n.Key,
                      title, resolvePlaceholderTitle(),
                      overview, resolvePlaceholderOverview(),
                      n.Value.GetUrlImg);
                }));
            }
            #endregion

            #region [ TvSeriesEpisode ]
            if (ids.Where(n => n.type == EntityToAddDirectoryType.tvEpisode).Select(n => n.id).ToArray() is var episodeIds && episodeIds.Length > 0)
            {
                var beyondData = (await BeyondContext.TvSeriesEpisodeSpecsByLanguages
                  .Where(n => episodeIds.Contains(n.IdTvSerieEpisode) && n.IdLanguage == (byte)language)
                  .AsNoTracking()
                  .ToListAsync())
                  .ToDictionary(n => n.IdTvSerieEpisode);

                var coreData = (await CoreContext.TvSeriesEpisodes
                  .Include(n => n.TvSeriesEpisodeSpecsByLanguages)
                  .Where(n => episodeIds.Contains(n.IdTvSerieEpisode))
                  .AsNoTracking()
                  .ToListAsync())
                  .ToDictionary(n => n.IdTvSerieEpisode);

                results.AddRange(coreData.Select(n =>
                {
                    #region [ resolvePlaceholderTitle ]
                    var resolvePlaceholderTitle = () =>
                    {
                        var x = n.Value.TvSeriesEpisodeSpecsByLanguages.FirstOrDefault(l => l.IdLanguage == (byte)language);
                        if (x != null && !x.Title.IsNullOrEmpty()) return x.Title;
                        return n.Value.Title;
                    };
                    #endregion

                    #region [ resolvePlaceholderOverview ]
                    var resolvePlaceholderOverview = () =>
                    {
                        var x = n.Value.TvSeriesEpisodeSpecsByLanguages.FirstOrDefault(l => l.IdLanguage == (byte)language);
                        if (x != null && !x.Overview.IsNullOrEmpty()) return x.Overview.Truncate(500);
                        return n.Value.Overview.Truncate(500);
                    };
                    #endregion

                    var title = beyondData.ContainsKey(n.Key) && !beyondData[n.Key].Title.IsNullOrEmpty() ? beyondData[n.Key].Title : null;
                    var overview = beyondData.ContainsKey(n.Key) && !beyondData[n.Key].Overview.IsNullOrEmpty() ? beyondData[n.Key].Overview : null;

                    return new MediaUpdatableFieldsPayload_(
                      EntityToAddDirectoryType.tvEpisode,
                      n.Key,
                      title, resolvePlaceholderTitle(),
                      overview, resolvePlaceholderOverview(),
                      n.Value.GetUrlImg);
                }));
            }
            #endregion

            return new(GetMediaFieldsResult.Success, results);
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { ids, language });
            return new GetMediaFieldsUpdatablePayload_(GetMediaFieldsResult.Error);
        }
    }
    #endregion
    #endregion

    #region [ GetXXXDetails ]
    public enum GetDetailsResult
    {
        Success,
        Error,
        NotExist
    }

    public class GetDetailPayload<T>
    {
        public GetDetailsResult result { get; set; }
        public T? payload { get; set; }
    }

    #region [ GetMovieDetails ]
    /// <summary>
    /// Retrieves full localized metadata, cast/crew credits, directory/CD assignments, and bookmarks for the specified entity.
    /// </summary>
    public async Task<GetDetailPayload<MoviesPayload>> GetMovieDetails(string id, Languages language)
    {
        var SimplePayload = (GetDetailsResult result_) => new GetDetailPayload<MoviesPayload>() { result = result_ };

        try
        {
            var IdMovie = id.DecodeNumber();
            if (!IdMovie.HasValue) return SimplePayload(GetDetailsResult.NotExist);
            var Movie = await CoreContext.Movies
              .Include(n => n.IdCountries)
              .Include(n => n.MoviesCasts)
                .ThenInclude(n => n.IdCastAndCrewNavigation)
              .Include(n => n.MoviesSpecsByLanguages)
              .Include(n => n.MoviesCrews)
                .ThenInclude(n => n.IdDepartmentNavigation)
              .Include(n => n.MoviesCrews)
                .ThenInclude(n => n.IdCastAndCrewNavigation)
              .Where(n => n.IdMovie == IdMovie.Value)
              .AsNoTracking()
              .AsSplitQuery()
              .FirstOrDefaultAsync();
            if (Movie == null) return SimplePayload(GetDetailsResult.NotExist);
            var BeyondMovie = await BeyondContext.Movies
              .Include(n => n.IdCdNavigation)
              .Include(n => n.IdDirectoryNavigation)
              .Include(n => n.MoviesBookmarksTags)
                .ThenInclude(n => n.IdBookmarkNavigation)
                  .ThenInclude(n => n.BookmarksSpecsByLanguages)
              .AsNoTracking()
              .FirstOrDefaultAsync(n => n.IdMovie == IdMovie);

            #region [ GetCastAndCrewPointers ]
            var GetCastAndCrewPointers = async () =>
            {
                var Ids = Movie.MoviesCasts.Select(n => n.IdCastAndCrew)
                  .Concat(Movie.MoviesCrews.Select(n => n.IdCastAndCrew))
                  .Distinct()
                  .ToList();

                var CastAndCrewRefs = (await CoreContext.CastAndCrews
                  .Include(n => n.CastAndCrewSpecsByLanguages)
                  .Where(n => Ids.Contains(n.IdCastAndCrew))
                  .AsNoTracking()
                  .ToListAsync());

                return CastAndCrewRefs
                  .Select(n =>
                  {
                      var l = n.CastAndCrewSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language);
                      if (l != null && !l.Biography.IsNullOrEmpty())
                      {
                          n.Biography = l.Biography;
                      }

                      return n;
                  })
                  .ToDictionary(n => n.IdCastAndCrew);
            };
            #endregion

            var CastAndCrewRefs = await GetCastAndCrewPointers();
            var CrewDepartments = Movie.MoviesCrews.GroupBy(n => n.IdCastAndCrew).Select(n => new {
                n.Key,
                Department = string.Join(", ", n.Select(x => x.IdDepartmentNavigation.Department1).Distinct())
            }).ToDictionary(n => n.Key);

            #region [ GetMovie ]
            var GetMovie = (Func<string> resolveTitle, Func<string> resolveOverview) =>
            {
                #region [ mapAsPersonDetailPayload ]
                var mapAsPersonDetailPayload = (int id, float? popularity) =>
                {
                    var cast = CastAndCrewRefs[id];
                    return new PersonDetailPayload(
                      id.EncodeNumber(),
                      cast.Name,
                      cast.Biography,
                      cast.Birthday,
                      cast.Deathday,
                      cast.IdGender,
                      cast.PlaceOfBirth,
                      cast.GetUrlImg,
                      cast.ImdbUrl,
                      cast.TmdbUrl,
                      popularity,
                      null
                    );
                };
                #endregion

                Entities.Beyond.Payloads.DirectoryPayload? directory = null;
                if (BeyondMovie?.IdDirectoryNavigation != null)
                {
                    var FullPath = BeyondMovie!.IdDirectoryNavigation.FullPath(BeyondContext);
                    directory = new(BeyondMovie!.IdDirectoryNavigation.IdDirectory.EncodeNumber(), FullPath);
                }

                return new MoviesPayload(
                  id,
                  resolveTitle(),
                  resolveOverview(),
                  Movie.GetUrlImgBasedOn(ImageType.MovieBackdrop),
                  Movie.GetUrlImg,
                  Movie.Budget,
                  Movie.Revenue,
                  Movie.Runtime,
                  Movie.ReleaseDate,
                  Movie.TmdbUrl,
                  Movie.ImdbUrl,
                  Movie.IdCountries.Select(c => c.Country1),
                  Movie.MoviesCasts.OrderByDescending(n => n.IdCastAndCrewNavigation.Popularity ?? 0).Select(c =>
                  {
                      var person = mapAsPersonDetailPayload(c.IdCastAndCrew, c.IdCastAndCrewNavigation.Popularity);
                      return new CastMemberPayload(person, c.Character);
                  }),
                  Movie.MoviesCrews.OrderByDescending(n => n.IdCastAndCrewNavigation.Popularity ?? 0).DistinctBy(n => n.IdCastAndCrew).Select(c =>
                  {
                      var person = mapAsPersonDetailPayload(c.IdCastAndCrew, c.IdCastAndCrewNavigation.Popularity);
                      return new CrewMemberPayload(person, CrewDepartments[c.IdCastAndCrew].Department);
                  }),
                  BeyondMovie?.IdCdNavigation != null ? new Entities.Beyond.Payloads.CDPayload(BeyondMovie.IdCdNavigation!.IdCd.EncodeNumber(), BeyondMovie.IdCdNavigation!.Title) : null,
                  directory,
                  BeyondMovie != null ? GetBookmarks(BeyondMovie.MoviesBookmarksTags.Select(n1 => n1.IdBookmarkNavigation), language) : null
                );
            };
            #endregion

            if (language == Languages.en)
            {
                return new GetDetailPayload<MoviesPayload>() { payload = GetMovie(() => Movie.Title, () => Movie.Overview), result = GetDetailsResult.Success };
            }

            var beyondData = await BeyondContext.MoviesSpecsByLanguages
              .Where(n => IdMovie == n.IdMovie && n.IdLanguage == (byte)language)
              .AsNoTracking()
              .FirstOrDefaultAsync();

            var coreData = Movie.MoviesSpecsByLanguages
              .Where(n => IdMovie == n.IdMovie && n.IdLanguage == (byte)language)
              .FirstOrDefault();

            #region [ resolvedTitle ]
            var resolvedTitle = () =>
            {
                if (!string.IsNullOrEmpty(beyondData?.Title)) return beyondData.Title;
                if (!string.IsNullOrEmpty(coreData?.Title)) return coreData.Title;
                return Movie.Title;
            };
            #endregion

            #region [ resolvedOverview ]
            var resolvedOverview = () =>
            {
                if (!string.IsNullOrEmpty(beyondData?.Overview)) return beyondData.Overview;
                if (!string.IsNullOrEmpty(coreData?.Overview)) return coreData.Overview;
                return Movie.Overview;
            };
            #endregion

            return new() { payload = GetMovie(resolvedTitle, resolvedOverview), result = GetDetailsResult.Success };
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { id, language });
            return SimplePayload(GetDetailsResult.Error);
        }
    }
    #endregion

    #region [ GetTvSerieDetails ]
    /// <summary>
    /// Retrieves full localized metadata, cast/crew credits, directory/CD assignments, and bookmarks for the specified entity.
    /// </summary>
    public async Task<GetDetailPayload<TvSeriesPayload>> GetTvSerieDetails(string id, Languages language)
    {
        var SimplePayload = (GetDetailsResult result_) => new GetDetailPayload<TvSeriesPayload>() { result = result_ };

        try
        {
            var IdTvSerie = id.DecodeNumber();
            if (!IdTvSerie.HasValue) return SimplePayload(GetDetailsResult.NotExist);
            var TvSerie = await CoreContext.TvSeries
              .Include(n => n.TvSeriesSeasons)
                .ThenInclude(n => n.TvSeriesSeasonSpecsByLanguages)
              .Include(n => n.TvSeriesSpecsByLanguages)
              .Include(n => n.IdGenres)
              .Include(n => n.IdTvSerieStatusNavigation)
              .Include(n => n.TvSeriesCasts)
                .ThenInclude(n => n.IdCastAndCrewNavigation)
              .Include(n => n.TvSeriesCrews)
                .ThenInclude(n => n.IdDepartmentNavigation)
              .Include(n => n.TvSeriesCrews)
                .ThenInclude(n => n.IdCastAndCrewNavigation)
              .Where(n => n.IdTvSerie == IdTvSerie.Value)
              .AsNoTracking()
              .AsSplitQuery()
              .FirstOrDefaultAsync();
            if (TvSerie == null) return SimplePayload(GetDetailsResult.NotExist);

            #region [ GetCastAndCrewPointers ]
            var GetCastAndCrewPointers = async () =>
            {
                var Ids = TvSerie.TvSeriesCasts.Select(n => n.IdCastAndCrew)
                  .Concat(TvSerie.TvSeriesCrews.Select(n => n.IdCastAndCrew))
                  .Distinct()
                  .ToList();

                var CastAndCrewRefs = (await CoreContext.CastAndCrews
                  .Include(n => n.CastAndCrewSpecsByLanguages)
                  .Where(n => Ids.Contains(n.IdCastAndCrew))
                  .AsNoTracking()
                  .ToListAsync());

                return CastAndCrewRefs
                  .Select(n =>
                  {
                      var l = n.CastAndCrewSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language);
                      if (l != null && !l.Biography.IsNullOrEmpty())
                      {
                          n.Biography = l.Biography;
                      }

                      return n;
                  })
                  .ToDictionary(n => n.IdCastAndCrew);
            };
            #endregion

            var CastAndCrewRefs = await GetCastAndCrewPointers();
            var BeyondSerie = await BeyondContext.TvSeries
              .Include(n => n.IdDirectoryNavigation)
              .Include(n => n.IdCdNavigation)
              .Include(n => n.TvSeriesBookmarksTags)
                .ThenInclude(n => n.IdBookmarkNavigation)
                  .ThenInclude(n => n.BookmarksSpecsByLanguages)
              .AsSplitQuery()
              .AsNoTracking()
              .FirstOrDefaultAsync(n => n.IdTvSerie == IdTvSerie);
            var CrewDepartments = TvSerie.TvSeriesCrews.GroupBy(n => n.IdCastAndCrew).Select(n => new {
                n.Key,
                Department = n.Select(x => x.IdDepartmentNavigation.Department1).Aggregate((a, b) => string.Concat(a, ", ", b))
            }).ToDictionary(n => n.Key);

            Dictionary<int, Entities.Beyond.TvSeriesSeason> beyondDataSeasons = new();
            if (language != Languages.en)
            {
                beyondDataSeasons = (await BeyondContext.TvSeriesSeasons
                  .Include(n => n.IdDirectoryNavigation)
                  .Include(n => n.IdCdNavigation)
                  .Include(n => n.TvSeriesSeasonSpecsByLanguages)
                  .Where(n => TvSerie.TvSeriesSeasons.Select(n => n.IdTvSerieSeason).Contains(n.IdTvSerieSeason))
                  .AsNoTracking().ToArrayAsync())
                  .ToDictionary(n => n.IdTvSerieSeason);
            }

            #region [ GetTvSerie ]
            var GetTvSerie = (Func<string> resolveTitle, Func<string> resolveOverview) =>
            {
                Entities.Beyond.Payloads.DirectoryPayload? directory = BeyondSerie?.IdDirectoryNavigation.GetDirectoryPayload(BeyondContext);
                Entities.Beyond.Payloads.CDPayload? cd = BeyondSerie?.IdCdNavigation.GetCdPayload();

                #region [ mapAsPersonDetailPayload ]
                var mapAsPersonDetailPayload = (int id, float? popularity) =>
                {
                    var cast = CastAndCrewRefs[id];
                    return new PersonDetailPayload(
                      id.EncodeNumber(),
                      cast.Name,
                      cast.Biography,
                      cast.Birthday,
                      cast.Deathday,
                      cast.IdGender,
                      cast.PlaceOfBirth,
                      cast.GetUrlImg,
                      cast.ImdbUrl,
                      cast.TmdbUrl,
                      popularity,
                      null
                    );
                };
                #endregion

                var xx = TvSerie.TvSeriesCasts.Where(n => n.MainCast.HasValue).OrderBy(n => n.MainCast).Select(c =>
                {
                    var person = mapAsPersonDetailPayload(c.IdCastAndCrew, c.IdCastAndCrewNavigation.Popularity);
                    return new CastMemberPayload(person, c.Character, true);
                }).Union(TvSerie.TvSeriesCasts.Where(n => !n.MainCast.HasValue).OrderByDescending(n => n.IdCastAndCrewNavigation.Popularity ?? 0).Select(c =>
                {
                    var person = mapAsPersonDetailPayload(c.IdCastAndCrew, c.IdCastAndCrewNavigation.Popularity);
                    return new CastMemberPayload(person, c.Character, true);
                })).ToArray();


                return new TvSeriesPayload(
                    id,
                    resolveTitle(),
                    resolveOverview(),
                    TvSerie.GetUrlImgBasedOn(ImageType.TvSerieBackdrop),
                    TvSerie.GetUrlImg,
                    TvSerie.IdTvSerieStatusNavigation.TvSerieStatus,
                    TvSerie.NumberOfEpisodes,
                    TvSerie.NumberOfSeasons,
                    TvSerie.FirstAirDate,
                    TvSerie.LastAirDate,
                    TvSerie.ImdbUrl,
                    TvSerie.TmdbUrl,
                    TvSerie.TvSeriesCasts.Where(n => n.MainCast.HasValue).OrderBy(n => n.MainCast).Select(c =>
                    {
                        var person = mapAsPersonDetailPayload(c.IdCastAndCrew, c.IdCastAndCrewNavigation.Popularity);
                        return new CastMemberPayload(person, c.Character, true);
                    }).Union(TvSerie.TvSeriesCasts.Where(n => !n.MainCast.HasValue).OrderByDescending(n => n.IdCastAndCrewNavigation.Popularity ?? 0).Select(c =>
                    {
                        var person = mapAsPersonDetailPayload(c.IdCastAndCrew, c.IdCastAndCrewNavigation.Popularity);
                        return new CastMemberPayload(person, c.Character, true);
                    })),
                    TvSerie.TvSeriesCrews.OrderByDescending(n => n.IdCastAndCrewNavigation.Popularity ?? 0).DistinctBy(n => n.IdCastAndCrew).Select(c =>
                    {
                        var person = mapAsPersonDetailPayload(c.IdCastAndCrew, c.IdCastAndCrewNavigation.Popularity);
                        return new CrewMemberPayload(person, CrewDepartments[c.IdCastAndCrew].Department);
                    }),
                    TvSerie.TvSeriesSeasons.OrderBy(n => n.Season).Select(n =>
                    {
                        var Title = n.Title;
                        var Overview = n.Overview;
                        Entities.Beyond.Payloads.DirectoryPayload? directory0 = directory;
                        Entities.Beyond.Payloads.CDPayload? cd0 = cd;

                        if (language != Languages.en)
                        {
                            var specs = beyondDataSeasons.ContainsKey(n.IdTvSerieSeason) && beyondDataSeasons[n.IdTvSerieSeason].TvSeriesSeasonSpecsByLanguages != null
                            ? beyondDataSeasons[n.IdTvSerieSeason].TvSeriesSeasonSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language)
                            : null;
                            var l = n.TvSeriesSeasonSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language);

                            if (!string.IsNullOrEmpty(specs?.Title))
                            {
                                Title = specs?.Title!;
                            }
                            else if (!string.IsNullOrEmpty(l?.Title))
                            {
                                Title = l?.Title!;
                            }

                            if (!string.IsNullOrEmpty(specs?.Overview))
                            {
                                Overview = specs?.Overview!;
                            }
                            else if (!string.IsNullOrEmpty(l?.Overview))
                            {
                                Overview = l?.Overview!;
                            }
                        }

                        if (beyondDataSeasons.ContainsKey(n.IdTvSerieSeason))
                        {
                            directory0 = beyondDataSeasons[n.IdTvSerieSeason].IdDirectoryNavigation.GetDirectoryPayload(BeyondContext, directory);
                            cd0 = beyondDataSeasons[n.IdTvSerieSeason].IdCdNavigation.GetCdPayload(cd);
                        }

                        return new TvSeasonBasicPayload(
                            n.IdTvSerieSeason.EncodeNumber(),
                            n.Season,
                            Title,
                            Overview,
                            !n.PosterImg ? TvSerie.GetUrlImg : n.GetUrlImg,
                            n.AirDate,
                            cd0,
                            directory0
                            );
                    }),
                    cd,
                    directory,
                    BeyondSerie != null ? GetBookmarks(BeyondSerie.TvSeriesBookmarksTags.Select(n1 => n1.IdBookmarkNavigation), language) : null
                );
            };
            #endregion

            if (language == Languages.en)
            {
                return new() { payload = GetTvSerie(() => TvSerie.Title, () => TvSerie.Overview), result = GetDetailsResult.Success };
            }

            var beyondData = await BeyondContext.TvSeriesSpecsByLanguages
              .Where(n => IdTvSerie == n.IdTvSerie && n.IdLanguage == (byte)language)
              .AsNoTracking()
              .FirstOrDefaultAsync();

            var coreData = TvSerie.TvSeriesSpecsByLanguages
              .Where(n => IdTvSerie == n.IdTvSerie && n.IdLanguage == (byte)language)
              .FirstOrDefault();

            #region [ resolvedTitle ]
            var resolvedTitle = () =>
            {
                if (!string.IsNullOrEmpty(beyondData?.Title)) return beyondData.Title;
                if (!string.IsNullOrEmpty(coreData?.Title)) return coreData.Title;
                return TvSerie.Title;
            };
            #endregion

            #region [ resolvedOverview ]
            var resolvedOverview = () =>
            {
                if (!string.IsNullOrEmpty(beyondData?.Overview)) return beyondData.Overview;
                if (!string.IsNullOrEmpty(coreData?.Overview)) return coreData.Overview;
                return TvSerie.Overview;
            };
            #endregion

            return new() { payload = GetTvSerie(resolvedTitle, resolvedOverview), result = GetDetailsResult.Success };
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { id, language });
            return SimplePayload(GetDetailsResult.Error);
        }
    }
    #endregion

    #region [ GetTvSerieSeasonDetails ]
    /// <summary>
    /// Retrieves full localized metadata, cast/crew credits, directory/CD assignments, and bookmarks for the specified entity.
    /// </summary>
    public async Task<GetDetailPayload<TvSeriesSeasonPayload>> GetTvSerieSeasonDetails(string id, Languages language)
    {
        var SimplePayload = (GetDetailsResult result_) => new GetDetailPayload<TvSeriesSeasonPayload>() { result = result_ };

        try
        {
            var IdTvSerieSeason = id.DecodeNumber();
            if (!IdTvSerieSeason.HasValue) return SimplePayload(GetDetailsResult.NotExist);

            var TvSerieSeason = await CoreContext.TvSeriesSeasons
              .Include(n => n.IdTvSerieNavigation)
                .ThenInclude(n => n.TvSeriesSpecsByLanguages)
              .Include(n => n.TvSeriesSeasonSpecsByLanguages)
              .Include(n => n.TvSeriesEpisodes)
                .ThenInclude(n => n.TvSeriesEpisodeSpecsByLanguages)
              .Where(n => n.IdTvSerieSeason == IdTvSerieSeason.Value)
              .AsNoTracking()
              .AsSplitQuery()
              .FirstOrDefaultAsync();
            if (TvSerieSeason == null) return SimplePayload(GetDetailsResult.NotExist);

            var BeyondSeason = await BeyondContext.TvSeriesSeasons
              .Include(n => n.TvSeriesSeasonBookmarksTags)
                .ThenInclude(n => n.IdBookmarkNavigation)
                  .ThenInclude(n => n.BookmarksSpecsByLanguages)
              .Include(n => n.IdCdNavigation)
              .Include(n => n.IdDirectoryNavigation)
              .AsNoTracking()
              .FirstOrDefaultAsync(n => n.IdTvSerieSeason == IdTvSerieSeason);
            var BeyondEpisodes = await BeyondContext.TvSeriesEpisodes
                .Include(n => n.TvSeriesEpisodeBookmarksTags)
                    .ThenInclude(n => n.IdBookmarkNavigation)
                .AsNoTracking()
                .Where(n => n.IdTvSerieSeason == IdTvSerieSeason)
                .ToDictionaryAsync(n => n.IdTvSerieEpisode);
            var IdTvSerieEpisodes = TvSerieSeason.TvSeriesEpisodes.Select(n => n.IdTvSerieEpisode).ToList();

            Dictionary<int, Entities.Beyond.TvSeriesEpisodeSpecsByLanguage> beyondDataEpisodes = new();
            Entities.Beyond.TvSeriesSpecsByLanguage? BeyondDataSerie = null;
            if (language != Languages.en)
            {
                beyondDataEpisodes = (await BeyondContext.TvSeriesEpisodeSpecsByLanguages
                  .Where(n => IdTvSerieEpisodes.Contains(n.IdTvSerieEpisode) && n.IdLanguage == (byte)language)
                  .AsNoTracking().ToArrayAsync())
                  .ToDictionary(n => n.IdTvSerieEpisode);

                BeyondDataSerie = await BeyondContext.TvSeriesSpecsByLanguages.AsNoTracking().FirstOrDefaultAsync(n => n.IdTvSerie == TvSerieSeason.IdTvSerie && n.IdLanguage == (byte)language);
            }

            #region [ GetTvSerieSeason ]
            var GetTvSerieSeason = (Func<string> resolveTitle, Func<string> resolveOverview) =>
            {
                var Title = TvSerieSeason.IdTvSerieNavigation.Title;
                if (language != Languages.en)
                {
                    var specs = BeyondDataSerie;
                    var l = TvSerieSeason.IdTvSerieNavigation.TvSeriesSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language);
                    if (!string.IsNullOrEmpty(specs?.Title))
                    {
                        Title = specs?.Title!;
                    }
                    else if (!string.IsNullOrEmpty(l?.Title))
                    {
                        Title = l?.Title!;
                    }
                }

                var directory = BeyondSeason?.IdDirectoryNavigation.GetDirectoryPayload(BeyondContext);
                var cd = BeyondSeason?.IdCdNavigation.GetCdPayload();
                if ((directory == null || cd == null) && BeyondSeason != null)
                {
                    var BeyondSerie = BeyondContext.TvSeries
                        .Include(n => n.IdDirectoryNavigation)
                        .Include(n => n.IdCdNavigation)
                        .AsNoTracking()
                        .Where(n => n.IdTvSerie == BeyondSeason!.IdTvSerie)
                        .FirstOrDefault();

                    if (BeyondSerie != null)
                    {
                        if (directory == null && BeyondSerie.IdDirectoryNavigation != null)
                            directory = BeyondSerie.IdDirectoryNavigation.GetDirectoryPayload(BeyondContext);

                        if (cd == null && BeyondSerie.IdCdNavigation != null)
                            cd = BeyondSerie.IdCdNavigation.GetCdPayload();
                    }
                }

                return new TvSeriesSeasonPayload(
                  id,
                  TvSerieSeason.IdTvSerie.EncodeNumber(),
                  Title,
                  TvSerieSeason.Season,
                  resolveTitle(),
                  resolveOverview(),
                  TvSerieSeason.AirDate,
                  !TvSerieSeason.PosterImg ? TvSerieSeason.IdTvSerieNavigation.GetUrlImg : TvSerieSeason.GetUrlImg,
                  TvSerieSeason.TvSeriesEpisodes.OrderBy(n => n.Episode).Select(n =>
                  {
                      var Title = n.Title;
                      var Overview = n.Overview;

                      if (language != Languages.en)
                      {
                          var specs = beyondDataEpisodes.ContainsKey(n.IdTvSerieEpisode) ? beyondDataEpisodes[n.IdTvSerieEpisode] : null;
                          var l = n.TvSeriesEpisodeSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language);

                          if (!string.IsNullOrEmpty(specs?.Title))
                          {
                              Title = specs?.Title;
                          }
                          else if (!string.IsNullOrEmpty(l?.Title))
                          {
                              Title = l?.Title;
                          }

                          if (!string.IsNullOrEmpty(specs?.Overview))
                          {
                              Overview = specs?.Overview;
                          }
                          else if (!string.IsNullOrEmpty(l?.Overview))
                          {
                              Overview = l?.Overview;
                          }
                      }

                      Entities.Beyond.Payloads.DirectoryPayload? directory0 = directory;
                      Entities.Beyond.Payloads.CDPayload? cd0 = cd;

                      if (BeyondEpisodes.ContainsKey(n.IdTvSerieEpisode))
                      {
                          directory0 = BeyondEpisodes[n.IdTvSerieEpisode].IdDirectoryNavigation.GetDirectoryPayload(BeyondContext, directory);
                          cd0 = BeyondEpisodes[n.IdTvSerieEpisode].IdCdNavigation.GetCdPayload(cd);
                      }

                      IEnumerable<Entities.Beyond.Bookmark>? bookmarks = null;
                      if (BeyondEpisodes.ContainsKey(n.IdTvSerieEpisode))
                      {
                          bookmarks = BeyondEpisodes[n.IdTvSerieEpisode].TvSeriesEpisodeBookmarksTags.Select(b => b.IdBookmarkNavigation);
                      }
                      return new TvSeriesEpisodeBasicPayload(
                        n.IdTvSerieEpisode.EncodeNumber(),
                        n.Episode,
                        Title ?? string.Empty,
                        Overview ?? string.Empty,
                        n.AirDate,
                        !n.EpisodeImg ?
                            !n.IdTvSerieSeasonNavigation.PosterImg ?
                                n.IdTvSerieSeasonNavigation.IdTvSerieNavigation.GetUrlImg : n.IdTvSerieSeasonNavigation.GetUrlImg
                        : n.GetUrlImg,
                        n.RunTime,
                        cd0,
                        directory0,
                        bookmarks != null && bookmarks.Count() > 0 ? GetBookmarks(bookmarks, language) : null
                      );
                  }).ToArray(),
                  cd,
                  directory,
                  BeyondSeason != null ? GetBookmarks(BeyondSeason.TvSeriesSeasonBookmarksTags.Select(n1 => n1.IdBookmarkNavigation), language) : null);
            };
            #endregion

            if (language == Languages.en)
            {
                return new() { payload = GetTvSerieSeason(() => TvSerieSeason.Title, () => TvSerieSeason.Overview), result = GetDetailsResult.Success };
            }

            var beyondData = await BeyondContext.TvSeriesSeasonSpecsByLanguages
              .Where(n => IdTvSerieSeason == n.IdTvSerieSeason && n.IdLanguage == (byte)language)
              .AsNoTracking()
              .FirstOrDefaultAsync();

            var coreData = TvSerieSeason.TvSeriesSeasonSpecsByLanguages
              .Where(n => IdTvSerieSeason == n.IdTvSerieSeason && n.IdLanguage == (byte)language)
              .FirstOrDefault();

            #region [ resolvedTitle ]
            var resolvedTitle = () =>
            {
                if (!string.IsNullOrEmpty(beyondData?.Title)) return beyondData.Title;
                if (!string.IsNullOrEmpty(coreData?.Title)) return coreData.Title;
                return TvSerieSeason.Title;
            };
            #endregion

            #region [ resolvedOverview ]
            var resolvedOverview = () =>
            {
                if (!string.IsNullOrEmpty(beyondData?.Overview)) return beyondData.Overview;
                if (!string.IsNullOrEmpty(coreData?.Overview)) return coreData.Overview;
                return TvSerieSeason.Overview;
            };
            #endregion

            return new() { payload = GetTvSerieSeason(resolvedTitle, resolvedOverview), result = GetDetailsResult.Success };
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { id, language });
            return SimplePayload(GetDetailsResult.Error);
        }
    }
    #endregion

    #region [ GetTvSerieEpisodeDetails ]
    /// <summary>
    /// Retrieves full localized metadata, cast/crew credits, directory/CD assignments, and bookmarks for the specified entity.
    /// </summary>
    public async Task<GetDetailPayload<TvSeriesEpisodeDetailPayload>> GetTvSerieEpisodeDetails(string id, Languages language)
    {
        var SimplePayload = (GetDetailsResult result_) => new GetDetailPayload<TvSeriesEpisodeDetailPayload>() { result = result_ };

        try
        {
            var IdTvSerieEpisode = id.DecodeNumber();
            if (!IdTvSerieEpisode.HasValue) return SimplePayload(GetDetailsResult.NotExist);
            var TvSerieEpisode = await CoreContext.TvSeriesEpisodes
              .Include(n => n.IdTvSerieSeasonNavigation)
                .ThenInclude(n => n.IdTvSerieNavigation)
                  .ThenInclude(n => n.TvSeriesSpecsByLanguages.Where(n => n.IdLanguage == (byte)language))
              .Include(n => n.TvSeriesEpisodeSpecsByLanguages)
              .Include(n => n.IdTvSeriesCasts)
                .ThenInclude(n => n.IdCastAndCrewNavigation)
              .Include(n => n.IdTvSerieCrews)
                .ThenInclude(n => n.IdCastAndCrewNavigation)
              .Include(n => n.IdTvSerieCrews)
                .ThenInclude(n => n.IdDepartmentNavigation)
              .Where(n => n.IdTvSerieEpisode == IdTvSerieEpisode)
              .AsNoTracking()
              .AsSplitQuery()
              .FirstOrDefaultAsync();
            if (TvSerieEpisode == null) return SimplePayload(GetDetailsResult.NotExist);

            #region [ GetCastAndCrewPointers ]
            var GetCastAndCrewPointers = async () =>
            {
                var Ids = TvSerieEpisode.IdTvSeriesCasts.Select(n => n.IdCastAndCrew)
                  .Concat(TvSerieEpisode.IdTvSerieCrews.Select(n => n.IdCastAndCrew))
                  .Distinct()
                  .ToList();

                var CastAndCrewRefs = (await CoreContext.CastAndCrews
                  .Include(n => n.CastAndCrewSpecsByLanguages)
                  .Where(n => Ids.Contains(n.IdCastAndCrew))
                  .AsNoTracking()
                  .ToListAsync());

                return CastAndCrewRefs
                  .Select(n =>
                  {
                      var l = n.CastAndCrewSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language);
                      if (l != null && !l.Biography.IsNullOrEmpty())
                      {
                          n.Biography = l.Biography;
                      }

                      return n;
                  })
                  .ToDictionary(n => n.IdCastAndCrew);
            };
            #endregion

            var CastAndCrewRefs = await GetCastAndCrewPointers();
            var CrewDepartments = TvSerieEpisode.IdTvSerieCrews.GroupBy(n => n.IdCastAndCrew).Select(n => new {
                n.Key,
                Department = string.Join(", ", n.Select(x => x.IdDepartmentNavigation.Department1).Distinct())
            }).ToDictionary(n => n.Key);

            Entities.Beyond.TvSeriesSpecsByLanguage? BeyondDataSerie = null;
            if (language != Languages.en)
            {
                BeyondDataSerie = await BeyondContext.TvSeriesSpecsByLanguages.AsNoTracking().FirstOrDefaultAsync(n => n.IdTvSerie == TvSerieEpisode.IdTvSerieSeasonNavigation.IdTvSerie);
            }

            #region [ GetTvSerieEpisode ]
            var GetTvSerieEpisode = async (Func<string> resolveTitle, Func<string> resolveOverview) =>
            {
                #region [ mapAsPersonDetailPayload ]
                var mapAsPersonDetailPayload = (int id, float? popularity) =>
                {
                    var cast = CastAndCrewRefs[id];
                    return new PersonDetailPayload(
                      id.EncodeNumber(),
                      cast.Name,
                      cast.Biography,
                      cast.Birthday,
                      cast.Deathday,
                      cast.IdGender,
                      cast.PlaceOfBirth,
                      cast.GetUrlImg,
                      cast.ImdbUrl,
                      cast.TmdbUrl,
                      popularity,
                      null
                    );
                };
                #endregion

                var getCast = () => TvSerieEpisode.IdTvSeriesCasts.Where(n => n.MainCast.HasValue).OrderBy(n => n.MainCast.Value).Select(c =>
                {
                    var person = mapAsPersonDetailPayload(c.IdCastAndCrew, c.IdCastAndCrewNavigation.Popularity);
                    return new CastMemberPayload(person, c.Character, true);
                }).Union(TvSerieEpisode.IdTvSeriesCasts.Where(n => !n.MainCast.HasValue).OrderByDescending(n => n.IdCastAndCrewNavigation.Popularity ?? 0).Select(c =>
                {
                    var person = mapAsPersonDetailPayload(c.IdCastAndCrew, c.IdCastAndCrewNavigation.Popularity);
                    return new CastMemberPayload(person, c.Character, false);
                }));

                var BeyondDataTvSerieSeason = await BeyondContext.TvSeriesSeasons
                  .Include(n => n.IdDirectoryNavigation)
                  .Include(n => n.IdCdNavigation)
                  .Where(n => n.IdTvSerieSeason == TvSerieEpisode.IdTvSerieSeason)
                  .AsNoTracking()
                  .FirstOrDefaultAsync();
                var BeyondDataTvSerie = await BeyondContext.TvSeries
                  .Include(n => n.IdDirectoryNavigation)
                  .Include(n => n.IdCdNavigation)
                  .Where(n => n.IdTvSerie == TvSerieEpisode.IdTvSerieSeasonNavigation.IdTvSerie)
                  .AsNoTracking()
                  .FirstOrDefaultAsync();
                var BeyondDataTvSerieEpisode = await BeyondContext.TvSeriesEpisodes
                  .Include(n => n.IdDirectoryNavigation)
                  .Include(n => n.IdCdNavigation)
                  .Include(n => n.TvSeriesEpisodeBookmarksTags)
                    .ThenInclude(n => n.IdBookmarkNavigation)
                      .ThenInclude(n => n.BookmarksSpecsByLanguages)
                  .Where(n => n.IdTvSerieEpisode == IdTvSerieEpisode)
                  .AsNoTracking()
                  .FirstOrDefaultAsync();

                var GetDirectory = () =>
                {
                    var directory = BeyondDataTvSerie?.IdDirectoryNavigation.GetDirectoryPayload(BeyondContext);
                    directory = BeyondDataTvSerieSeason?.IdDirectoryNavigation.GetDirectoryPayload(BeyondContext, directory) ?? directory;
                    directory = BeyondDataTvSerieEpisode?.IdDirectoryNavigation.GetDirectoryPayload(BeyondContext, directory) ?? directory;
                    return directory;
                };

                var GetCd = () =>
                {
                    var Cd = BeyondDataTvSerie?.IdCdNavigation.GetCdPayload();
                    Cd = BeyondDataTvSerieSeason?.IdCdNavigation.GetCdPayload(Cd) ?? Cd;
                    Cd = BeyondDataTvSerieEpisode?.IdCdNavigation.GetCdPayload(Cd) ?? Cd;
                    return Cd;
                };

                var Title = TvSerieEpisode.IdTvSerieSeasonNavigation.IdTvSerieNavigation.Title;
                if (language != Languages.en)
                {
                    var specs = BeyondDataSerie;
                    var l = TvSerieEpisode.IdTvSerieSeasonNavigation.TvSeriesSeasonSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language);
                    if (!string.IsNullOrEmpty(specs?.Title))
                    {
                        Title = specs?.Title;
                    }
                    else if (!string.IsNullOrEmpty(l?.Title))
                    {
                        Title = l?.Title;
                    }
                }

                return new TvSeriesEpisodeDetailPayload(
                  id,
                  TvSerieEpisode.IdTvSerieSeason.EncodeNumber(),
                  TvSerieEpisode.IdTvSerieSeasonNavigation.IdTvSerie.EncodeNumber(),
                  TvSerieEpisode.IdTvSerieSeasonNavigation.Season,
                  TvSerieEpisode.Episode,
                  Title ?? string.Empty,
                  resolveTitle(),
                  resolveOverview(),
                  TvSerieEpisode.AirDate,
                  !TvSerieEpisode.EpisodeImg ?
                    !TvSerieEpisode.IdTvSerieSeasonNavigation.PosterImg ?
                        TvSerieEpisode.IdTvSerieSeasonNavigation.IdTvSerieNavigation.GetUrlImg : TvSerieEpisode.IdTvSerieSeasonNavigation.GetUrlImg
                    : TvSerieEpisode.GetUrlImg,
                  TvSerieEpisode.RunTime,
                  TvSerieEpisode.ImdbUrl,
                  TvSerieEpisode.TmdbUrl(TvSerieEpisode.IdTvSerieSeasonNavigation.Season),
                  getCast(),
                  [],
                  TvSerieEpisode.IdTvSerieCrews.OrderByDescending(n => n.IdCastAndCrewNavigation.Popularity ?? 0).DistinctBy(n => n.IdCastAndCrew).Select(c =>
                  {
                      var person = mapAsPersonDetailPayload(c.IdCastAndCrew, c.IdCastAndCrewNavigation.Popularity);
                      return new CrewMemberPayload(person, CrewDepartments[c.IdCastAndCrew].Department);
                  }),
                  GetCd(),
                  GetDirectory(),
                  BeyondDataTvSerieEpisode != null ? GetBookmarks(BeyondDataTvSerieEpisode.TvSeriesEpisodeBookmarksTags.Select(n1 => n1.IdBookmarkNavigation), language) : null
                );
            };
            #endregion

            if (language == Languages.en)
            {
                return new() { payload = await GetTvSerieEpisode(() => TvSerieEpisode.Title, () => TvSerieEpisode.Overview), result = GetDetailsResult.Success };
            }

            var beyondData = await BeyondContext.TvSeriesEpisodeSpecsByLanguages
              .Where(n => IdTvSerieEpisode == n.IdTvSerieEpisode && n.IdLanguage == (byte)language)
              .AsNoTracking()
              .FirstOrDefaultAsync();

            var coreData = TvSerieEpisode.TvSeriesEpisodeSpecsByLanguages
              .Where(n => IdTvSerieEpisode == n.IdTvSerieEpisode && n.IdLanguage == (byte)language)
              .FirstOrDefault();

            #region [ resolvedTitle ]
            var resolvedTitle = () =>
            {
                if (!string.IsNullOrEmpty(beyondData?.Title)) return beyondData.Title;
                if (!string.IsNullOrEmpty(coreData?.Title)) return coreData.Title;
                return TvSerieEpisode.Title;
            };
            #endregion

            #region [ resolvedOverview ]
            var resolvedOverview = () =>
            {
                if (!string.IsNullOrEmpty(beyondData?.Overview)) return beyondData.Overview;
                if (!string.IsNullOrEmpty(coreData?.Overview)) return coreData.Overview;
                return TvSerieEpisode.Overview;
            };
            #endregion

            return new() { payload = await GetTvSerieEpisode(resolvedTitle, resolvedOverview), result = GetDetailsResult.Success };
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { id, language });
            return SimplePayload(GetDetailsResult.Error);
        }
    }
    #endregion

    #region [ GetCastAndCrewDetails ]
    /// <summary>
    /// Retrieves full localized metadata, cast/crew credits, directory/CD assignments, and bookmarks for the specified entity.
    /// </summary>
    public async Task<GetDetailPayload<CastAndCrewPayload>> GetCastAndCrewDetails(string id, Languages language)
    {
        var SimplePayload = (GetDetailsResult result_) => new GetDetailPayload<CastAndCrewPayload>() { result = result_ };

        try
        {
            var IdCastAndCrew = id.DecodeNumber();
            if (!IdCastAndCrew.HasValue) return SimplePayload(GetDetailsResult.NotExist);
            var CastAndCrew = await CoreContext.CastAndCrews
              .Include(n => n.CastAndCrewSpecsByLanguages)
              .Include(n => n.MoviesCasts)
                .ThenInclude(n => n.IdMovieNavigation)
                  .ThenInclude(n => n.MoviesSpecsByLanguages)
              .Include(n => n.MoviesCrews)
                .ThenInclude(n => n.IdMovieNavigation)
                  .ThenInclude(n => n.MoviesSpecsByLanguages)
              .Include(n => n.MoviesCrews)
                .ThenInclude(n => n.IdDepartmentNavigation)
              .Include(n => n.TvSeriesCasts)
                .ThenInclude(n => n.IdTvSerieNavigation)
                  .ThenInclude(n => n.TvSeriesSpecsByLanguages)
              .Include(n => n.TvSeriesCasts)
                .ThenInclude(n => n.IdTvSerieEpisodes)
                  .ThenInclude(n => n.TvSeriesEpisodeSpecsByLanguages)
              .Include(n => n.TvSeriesCasts)
                .ThenInclude(n => n.IdTvSerieEpisodes)
                  .ThenInclude(n => n.IdTvSerieSeasonNavigation)
                    .ThenInclude(n => n.IdTvSerieNavigation)
              .Include(n => n.TvSeriesCrews)
                .ThenInclude(n => n.IdTvSerieEpisodes)
                  .ThenInclude(n => n.TvSeriesEpisodeSpecsByLanguages)
              .Include(n => n.TvSeriesCrews)
                .ThenInclude(n => n.IdTvSerieEpisodes)
                  .ThenInclude(n => n.IdTvSerieSeasonNavigation)
                    .ThenInclude(n => n.IdTvSerieNavigation)
              .Include(n => n.TvSeriesCrews)
                .ThenInclude(n => n.IdTvSerieNavigation)
                  .ThenInclude(n => n.TvSeriesSpecsByLanguages)
              .Include(n => n.TvSeriesCrews)
                .ThenInclude(n => n.IdDepartmentNavigation)
              .Where(n => n.IdCastAndCrew == IdCastAndCrew.Value)
              .AsNoTracking()
              .AsSplitQuery()
              .FirstOrDefaultAsync();
            if (CastAndCrew == null) return SimplePayload(GetDetailsResult.NotExist);


            #region [ Update Biography according to language ]
            if (language != Languages.en)
            {
                var l = CastAndCrew.CastAndCrewSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language);
                if (l != null && !l.Biography.IsNullOrEmpty())
                {
                    CastAndCrew.Biography = l.Biography;
                }
            }
            #endregion

            #region [ GetMoviesPointers ]
            var GetMoviesPointers = async () =>
            {
                var MoviesPointer = CastAndCrew.MoviesCasts.Select(n => n.IdMovieNavigation)
                  .Union(CastAndCrew.MoviesCrews.Select(n => n.IdMovieNavigation)).DistinctBy(n => n.IdMovie);

                Dictionary<int, Entities.Beyond.MoviesSpecsByLanguage> BeyondPointers = new();

                if (language != Languages.en)
                {
                    var Ids = MoviesPointer.Select(n1 => n1.IdMovie);
                    BeyondPointers = await BeyondContext.MoviesSpecsByLanguages.Where(n => Ids.Contains(n.IdMovie) && n.IdLanguage == (byte)language)
                      .AsNoTracking()
                      .ToDictionaryAsync(n => n.IdMovie);
                }

                return MoviesPointer.Select(n =>
                {
                    if (language != Languages.en)
                    {
                        var l = n.MoviesSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language);
                        var Specs = BeyondPointers.ContainsKey(n.IdMovie) ? BeyondPointers[n.IdMovie] : null;

                        if (!string.IsNullOrEmpty(Specs?.Title))
                        {
                            n.Title = Specs?.Title!;
                        }
                        else if (!string.IsNullOrEmpty(l?.Title))
                        {
                            n.Title = l?.Title!;
                        }

                        if (!string.IsNullOrEmpty(Specs?.Overview))
                        {
                            n.Overview = Specs?.Overview!;
                        }
                        else if (!string.IsNullOrEmpty(l?.Overview))
                        {
                            n.Overview = l?.Overview!;
                        }
                    }

                    return n;
                }).Select(n => new {
                    n.IdMovie,
                    n.Title,
                    n.Overview
                }).ToDictionary(n => n.IdMovie);
            };
            #endregion

            #region [ GetTvSeriesPointers ]
            var GetTvSeriesPointers = async () =>
            {
                var TvSeriePointer = CastAndCrew.TvSeriesCasts.Select(n => n.IdTvSerieNavigation)
                  .Union(CastAndCrew.TvSeriesCrews.Select(n => n.IdTvSerieNavigation)).DistinctBy(n => n.IdTvSerie);

                Dictionary<int, Entities.Beyond.TvSeriesSpecsByLanguage> BeyondPointers = new();

                if (language != Languages.en)
                {
                    var Ids = TvSeriePointer.Select(n1 => n1.IdTvSerie);
                    BeyondPointers = await BeyondContext.TvSeriesSpecsByLanguages.Where(n => Ids.Contains(n.IdTvSerie) && n.IdLanguage == (byte)language)
                      .AsNoTracking()
                      .ToDictionaryAsync(n => n.IdTvSerie);
                }

                return TvSeriePointer.Select(n =>
                {
                    if (language != Languages.en)
                    {
                        var l = n.TvSeriesSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language);
                        var Specs = BeyondPointers.ContainsKey(n.IdTvSerie) ? BeyondPointers[n.IdTvSerie] : null;

                        if (!string.IsNullOrEmpty(Specs?.Title))
                        {
                            n.Title = Specs?.Title!;
                        }
                        else if (!string.IsNullOrEmpty(l?.Title))
                        {
                            n.Title = l?.Title!;
                        }

                        if (!string.IsNullOrEmpty(Specs?.Overview))
                        {
                            n.Overview = Specs?.Overview!;
                        }
                        else if (!string.IsNullOrEmpty(l?.Overview))
                        {
                            n.Overview = l?.Overview!;
                        }
                    }

                    return n;
                }).ToDictionary(n => n.IdTvSerie);
            };
            #endregion

            #region [ GetTvSerieEpisodesPointers ]
            var GetTvSerieEpisodesPointers = async () =>
            {
                var TvSerieEpisodesPointer = CastAndCrew.TvSeriesCasts.SelectMany(n => n.IdTvSerieEpisodes)
                  .Union(CastAndCrew.TvSeriesCrews.SelectMany(n => n.IdTvSerieEpisodes)).DistinctBy(n => n.IdTvSerieEpisode);

                Dictionary<int, Entities.Beyond.TvSeriesEpisodeSpecsByLanguage> BeyondPointers = new();

                if (language != Languages.en)
                {
                    var Ids = TvSerieEpisodesPointer.Select(n1 => n1.IdTvSerieEpisode);
                    BeyondPointers = await BeyondContext.TvSeriesEpisodeSpecsByLanguages.Where(n => Ids.Contains(n.IdTvSerieEpisode) && n.IdLanguage == (byte)language)
                      .AsNoTracking()
                      .ToDictionaryAsync(n => n.IdTvSerieEpisode);
                }

                return TvSerieEpisodesPointer.Select(n =>
                {
                    if (language != Languages.en)
                    {
                        var l = n.TvSeriesEpisodeSpecsByLanguages.FirstOrDefault(n => n.IdLanguage == (byte)language);
                        var Specs = BeyondPointers.ContainsKey(n.IdTvSerieEpisode) ? BeyondPointers[n.IdTvSerieEpisode] : null;

                        if (!string.IsNullOrEmpty(Specs?.Title))
                        {
                            n.Title = Specs?.Title!;
                        }
                        else if (!string.IsNullOrEmpty(l?.Title))
                        {
                            n.Title = l?.Title!;
                        }

                        if (!string.IsNullOrEmpty(Specs?.Overview))
                        {
                            n.Overview = Specs?.Overview!;
                        }
                        else if (!string.IsNullOrEmpty(l?.Overview))
                        {
                            n.Overview = l?.Overview!;
                        }
                    }

                    return n;
                }).Select(n => new
                {
                    n.IdTvSerieEpisode,
                    n.Title,
                    n.GetUrlImg
                }).ToDictionary(n => n.IdTvSerieEpisode);
            };
            #endregion

            var MoviePointers = await GetMoviesPointers();
            var TvSeriePointers = await GetTvSeriesPointers();
            var TvSerieEpisodePointers = await GetTvSerieEpisodesPointers();

            var Payload = new CastAndCrewPayload(
              CastAndCrew.IdCastAndCrew.EncodeNumber(),
              CastAndCrew.Name,
              CastAndCrew.Biography,
              CastAndCrew.Birthday,
              CastAndCrew.Deathday,
              CastAndCrew.IdGender,
              CastAndCrew.PlaceOfBirth,
              CastAndCrew.GetUrlImg,
              CastAndCrew.ImdbUrl,
              CastAndCrew.TmdbUrl,
              CastAndCrew.Popularity,
              null,

                      // Acting: Explicit projection to CastAndCrewGroupPayload<int>
                      CastAndCrew.MoviesCasts.Select(n => new CastAndCrewTvMoviePayload(
                n.IdMovie.EncodeNumber(),
                CastAndCrewTvPayloadType.movie,
                n.IdMovieNavigation.ReleaseDate,
                MoviePointers[n.IdMovie].Title,
                null,
                null,
                null,
                n.Character,
                null,
                n.IdMovieNavigation.GetUrlImg
              ))
              .Union(CastAndCrew.TvSeriesCasts.SelectMany(n => n.IdTvSerieEpisodes.Select(n1 => new CastAndCrewTvMoviePayload(
                n1.IdTvSerieEpisode.EncodeNumber(),
                CastAndCrewTvPayloadType.tvEpisode,
                n1.AirDate,
                TvSerieEpisodePointers[n1.IdTvSerieEpisode].Title,
                TvSeriePointers[n1.IdTvSerieSeasonNavigation.IdTvSerie].Title,
                n1.IdTvSerieSeasonNavigation.Season,
                n1.Episode,
                n.Character,
                null,
                TvSeriePointers[n1.IdTvSerieSeasonNavigation.IdTvSerie].GetUrlImg
              ))))
              .OrderByDescending(n => n.date ?? DateOnly.MinValue)
              .GroupBy(n => n.date?.Year ?? 0)
              .Select(g => new CastAndCrewGroupPayload<int>(g.Key, g.ToList())),

                      // Departments: Explicit projection to CastAndCrewGroupPayload<string>
                      CastAndCrew.MoviesCrews.Select(n => new CastAndCrewTvMoviePayload(
                n.IdMovie.EncodeNumber(),
                CastAndCrewTvPayloadType.movie,
                n.IdMovieNavigation.ReleaseDate,
                MoviePointers[n.IdMovie].Title,
                null,
                null,
                null,
                null,
                n.IdDepartmentNavigation.Department1!,
                n.IdMovieNavigation.GetUrlImg
              ))
              .Union(CastAndCrew.TvSeriesCrews.SelectMany(n => n.IdTvSerieEpisodes.Select(n1 => new CastAndCrewTvMoviePayload(
                n1.IdTvSerieEpisode.EncodeNumber(),
                CastAndCrewTvPayloadType.tvEpisode,
                n1.AirDate,
                TvSerieEpisodePointers[n1.IdTvSerieEpisode].Title,
                TvSeriePointers[n1.IdTvSerieSeasonNavigation.IdTvSerie].Title,
                n1.IdTvSerieSeasonNavigation.Season,
                n1.Episode,
                null,
                n.IdDepartmentNavigation.Department1,
                TvSeriePointers[n1.IdTvSerieSeasonNavigation.IdTvSerie].GetUrlImg
              ))))
              .OrderByDescending(n => n.date ?? DateOnly.MinValue)
              .GroupBy(n => n.department!)
              .OrderBy(n => n.Key)
              .Select(g => new CastAndCrewGroupPayload<string>(g.Key, g.ToList()))
            );


            return new GetDetailPayload<CastAndCrewPayload>() { result = GetDetailsResult.Success, payload = Payload };
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { id, language });
            return SimplePayload(GetDetailsResult.Error);
        }
    }
    #endregion
    #endregion

    #region [ GetEpisodeGuideFromTV ]
    #region [ SanitizeSensitiveText ]
    private static readonly Dictionary<string, string> SensitiveTermsDictionary = new(StringComparer.OrdinalIgnoreCase)
    {
        //----------------------------------------------------------------------------------
        // 1. SEXUAL VIOLENCE, EXPLOITATION, AND ADULT CONTENT
        //----------------------------------------------------------------------------------
        { @"\brape\b", "assault" },
        { @"\braping\b", "assaulting" },
        { @"\brapist\b", "offender" },
        { @"\bprostitution\b", "illegal solicitation" },
        { @"\bprostitute\b", "sex worker" },
        { @"\bpornographic\b", "adult entertainment" },
        { @"\bporno\b", "adult media" },
        { @"\bporn\b", "adult content" },
        { @"\bmolest\b", "abuse" },
        { @"\bmolested\b", "abused" },
        { @"\bmolester\b", "abuser" },
        { @"\bpedophile\b", "offender" },
        { @"\bpedophilia\b", "illegal behavior" },
        { @"\bincest\b", "unlawful relation" },
        { @"\bstripper\b", "exotic dancer" },

        //----------------------------------------------------------------------------------
        // 2. HEAVY CRIME, HOMICIDE, AND GENERAL VIOLENCE
        //----------------------------------------------------------------------------------
        { @"\bmurderer\b", "perpetrator" },
        { @"\bmurdered\b", "killed" },
        { @"\bmurdering\b", "harming" },
        { @"\bmurder\b", "homicide" },
        { @"\bassassin\b", "hitman" },
        { @"\bassassinate\b", "eliminate" },
        { @"\bassassinated\b", "eliminated" },
        { @"\bassassination\b", "targeted attack" },
        { @"\baxe murderer\b", "armed attacker" },
        { @"\bslaughter\b", "mass casualty" },
        { @"\bslaughtered\b", "defeated" },
        { @"\bmassacre\b", "tragedy" },
        { @"\bdecapitation\b", "severe injury" },
        { @"\bdecapitate\b", "severely injure" },
        { @"\bdecapitated\b", "severely injured" },
        { @"\bbehead\b", "severely injure" },
        { @"\bbeheaded\b", "severely injured" },
        { @"\bstrangle\b", "subdue" },
        { @"\bstrangled\b", "subdued" },
        { @"\bstrangling\b", "subduing" },
        { @"\bsuffocate\b", "smother" },
        { @"\bsuffocated\b", "smothered" },
        { @"\blynch\b", "attack" },
        { @"\blynched\b", "attacked" },
        { @"\bgore\b", "violence" },

        //----------------------------------------------------------------------------------
        // 3. WEAPONRY, ATTACKS, AND FIREARMS
        //----------------------------------------------------------------------------------
        { @"\bshot to death\b", "fatally injured" },
        { @"\bgunned down\b", "subdued" },
        { @"\bheadshot\b", "critical hit" },
        { @"\bsuicide\b", "self-harm" },
        { @"\bsuicidal\b", "distressed" },
        { @"\bterrorist\b", "extremist" },
        { @"\bterrorism\b", "extremism" },
        { @"\bbombing\b", "explosion" },
        { @"\bkamikaze\b", "tactical impact" },

        //----------------------------------------------------------------------------------
        // 4. DRUGS, SUBSTANCES, AND ILLEGAL TRAFFICKING
        //----------------------------------------------------------------------------------
        { @"\bcocaine\b", "illicit substances" },
        { @"\bheroin\b", "illegal narcotics" },
        { @"\bmethamphetamine\b", "illicit chemical" },
        { @"\bmeth\b", "contraband" },
        { @"\bcartel\b", "syndicate" },
        { @"\bdrug lord\b", "syndicate leader" },
        { @"\bdrug dealer\b", "supplier" },
        { @"\boverdose\b", "medical emergency" },
        { @"\boverdosed\b", "suffered an emergency" },

        //----------------------------------------------------------------------------------
        // 5. OCCULTISM, GORE, AND RECURRING SCI-FI/HORROR TROPES
        //----------------------------------------------------------------------------------
        { @"\bmaggots\b", "larvae" },
        { @"\bexorcism\b", "religious ritual" },
        { @"\bdemonic possession\b", "spiritual event" },
        { @"\bcannibal\b", "extreme predator" },
        { @"\bcannibalism\b", "extreme survival" },
        { @"\btorture\b", "interrogation" },
        { @"\btortured\b", "interrogated" },
        { @"\btorturing\b", "interrogating" },
        { @"\bautopsy\b", "forensic examination" },
        { @"\bcorpse\b", "body" },
        { @"\bcorpses\b", "bodies" },
        { @"\bdismember\b", "separate" },
        { @"\bdismembered\b", "separated" },

        //----------------------------------------------------------------------------------
        // 6. ADDITIONAL: HATE SPEECH, EXECUTIONS, AND SENSITIVE PHRASES
        //----------------------------------------------------------------------------------
        { @"\bstay of execution\b", "legal delay" },
        { @"\bsex symbol\b", "famous celebrity" },
        { @"\bracist\b", "biased" },
        { @"\bracism\b", "bias" },
        { @"\bbrutal beating\b", "severe altercation" },
        { @"\belevated\b", "raised" },
        { @"\bsucked\b", "kissed" },
        { @"\bsucks\b", "kisses" },
        { @"\bkiller\b", "suspect" },
        { @"\bkillers\b", "suspects" },
        { @"\bkilled\b", "harmed" },
        { @"\bmistress\b", "companion" },
        { @"\bthreatened\b", "endangered" },
        { @"\bthreat\b", "risk" }
    };

    /// <summary>
    /// Replaces sensitive or explicit words in episode descriptions with neutral equivalents to avoid external AI safety filters.
    /// </summary>
    public static string SanitizeSensitiveText(string rawText)
    {
        if (string.IsNullOrWhiteSpace(rawText)) return string.Empty;

        string sanitized = rawText;

        foreach (var entry in SensitiveTermsDictionary)
        {
            sanitized = System.Text.RegularExpressions.Regex.Replace(
                sanitized,
                entry.Key,
                entry.Value,
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
            );
        }

        return sanitized;
    }
    #endregion

    public record GetEpisodeGuideFromTVPayload(bool success, string? episodeGuide = null);

    /// <summary>
    /// Builds a season-grouped plain-text list of episode titles for a TV series in the requested language.
    /// </summary>
    public async Task<GetEpisodeGuideFromTVPayload> GetEpisodeGuideFromTV(string idTvSerie, Languages language)
    {
        try
        {
            var x = await GetEpisodeGuideFromTV(idTvSerie.DecodeNumber()!.Value, language);
            return x;
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { idTvSerie });
        }

        return new(false);
    }

    private async Task<GetEpisodeGuideFromTVPayload> GetEpisodeGuideFromTV(int idTvSerie, Languages language, byte? season = null)
    {
        var SimplePayload = (bool success) => new GetEpisodeGuideFromTVPayload(false);

        try
        {
            var TvSeasons = await CoreContext.TvSeriesSeasons
                .Include(n => n.TvSeriesEpisodes.OrderBy(n => n.Episode))
                  .ThenInclude(n => n.TvSeriesEpisodeSpecsByLanguages.Where(n1 => language == Languages.en ? false : n1.IdLanguage == (byte)language && n1.Title != null && n1.Title != ""))
              .Where(n => n.IdTvSerie == idTvSerie)
              .AsSplitQuery()
              .AsNoTracking()
              .ToListAsync();

            TvSeasons = TvSeasons.Where(n => n.TvSeriesEpisodes.Count() > 0).ToList();
            if (season.HasValue)
            {
                TvSeasons = TvSeasons.Where(n => n.Season == season.Value).ToList();
            }

            var nl = Environment.NewLine;
            if (language == Languages.en)
            {
                return new(true, TvSeasons.GroupBy(n => n.Season).Select(n => $"{n.Key}{nl}{n.SelectMany(n1 => n1.TvSeriesEpisodes.Select(n2 => n2.Title)).Aggregate((a, b) => $"{a}{nl}{b}")}").Aggregate((a, b) => $"{a}{nl + nl}{b}"));
            }

            var EpisodesId = TvSeasons.SelectMany(n => n.TvSeriesEpisodes).Select(n => n.IdTvSerieEpisode).ToArray();
            var Beyond = await BeyondContext.TvSeriesEpisodeSpecsByLanguages
                    .Where(n => EpisodesId.Contains(n.IdTvSerieEpisode) && n.Title != null && n.Title != "")
                    .ToDictionaryAsync(n => n.IdTvSerieEpisode, n => n.Title);
            var GetTitle = (Entities.Core.TvSeriesEpisode ep) =>
            {
                if (Beyond.ContainsKey(ep.IdTvSerieEpisode)) return Beyond[ep.IdTvSerieEpisode];
                var specs = ep.TvSeriesEpisodeSpecsByLanguages.FirstOrDefault();
                if (!string.IsNullOrEmpty(specs?.Title)) return specs.Title;
                return ep.Title;
            };

            return new(true, TvSeasons.GroupBy(n => n.Season).Select(n => $"{n.Key}{nl}{n.SelectMany(n1 => n1.TvSeriesEpisodes.Select(n2 => GetTitle(n2))).Aggregate((a, b) => $"{a}{nl}{b}")}").Aggregate((a, b) => $"{a}{nl + nl}{b}"));
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { idTvSerie });
        }

        return SimplePayload(false);
    }

    /// <summary>
    /// Builds a season-grouped plain-text list of sanitized single-line episode overviews for batch AI translation.
    /// </summary>
    public async Task<GetEpisodeGuideFromTVPayload> GetEpisodeOverviewGuideFromTV(int idTvSerie, byte? season = null)
    {
        var SimplePayload = (bool success) => new GetEpisodeGuideFromTVPayload(false);

        try
        {
            var TvSeasons = await CoreContext.TvSeriesSeasons
                .Include(n => n.TvSeriesEpisodes.OrderBy(n => n.Episode))
              .Where(n => n.IdTvSerie == idTvSerie)
              .AsSplitQuery()
              .AsNoTracking()
              .ToListAsync();

            if (season.HasValue)
            {
                TvSeasons = TvSeasons.Where(n => n.Season == season.Value).ToList();
            }

            var nl = Environment.NewLine;

            #region [ CleanOverview ]
            string CleanOverview(string? rawOverview)
            {
                if (string.IsNullOrWhiteSpace(rawOverview)) return "-";
                var sanitized = rawOverview
                    .Replace("\r\n", " ")
                    .Replace("\r", " ")
                    .Replace("\n", " ")
                    .Trim();

                sanitized = SanitizeSensitiveText(sanitized);

                while (sanitized.Contains("  "))
                {
                    sanitized = sanitized.Replace("  ", " ");
                }

                return string.IsNullOrEmpty(sanitized) ? "-" : sanitized;
            }
            ;
            #endregion

            return new(true, TvSeasons.GroupBy(n => n.Season).Select(n => $"{n.Key}{nl}{n.SelectMany(n1 => n1.TvSeriesEpisodes.Select(n2 => string.IsNullOrEmpty(CleanOverview(n2.Overview)) ? "-" : CleanOverview(n2.Overview))).Aggregate((a, b) => $"{a}{nl}{b}")}").Aggregate((a, b) => $"{a}{nl + nl}{b}"));
        }

        catch (Exception ex)
        {
            _logger.LogExceptionWithContext(ex, new { idTvSerie });
        }

        return SimplePayload(false);
    }
    #endregion

    #region [ AutomaticTranslation ]
    public enum AutomaticTranslationResponse
    {
        Success,
        ModelDeprecatedOrNotFound,
        ServiceUnavailable,
        Error,
        CantTranslateFromEn
    }

    private record GetBulkUpdateResponse(
        AutomaticTranslationResponse Status,
        BulkMediaUpdate_[]? Bulk = null);

    /// <summary>
    /// Translates single media items or batch TV season/series episodes from English into the target language using Gemini and persists the updates.
    /// </summary>
    public async Task<AutomaticTranslationResponse> AutomaticTranslation(string id, AutomaticTranslationType type, Languages language)
    {
        try
        {
            return await AutomaticTranslation(id.DecodeNumber()!.Value, type, language);
        }

        catch (Exception ex)
        {
            return AutomaticTranslationResponse.Error;
        }
    }

    private async Task<AutomaticTranslationResponse> AutomaticTranslation(int id, AutomaticTranslationType type, Languages language)
    {
        if (language == Languages.en) return AutomaticTranslationResponse.CantTranslateFromEn;

        #region [ GetInfo ]
        var GetInfo = async () =>
        {
            if (type == AutomaticTranslationType.movie)
            {
                var data = await CoreContext.Movies.FindAsync(id);
                if (data != null) return new { data.Title, data.Overview };
            }
            else
            {
                switch (type)
                {
                    case AutomaticTranslationType.tv:
                        {
                            var data = await CoreContext.TvSeries.FindAsync(id);
                            if (data != null) return new { data.Title, data.Overview };
                        }
                        break;

                    case AutomaticTranslationType.tvSeason:
                        {
                            var data = await CoreContext.TvSeriesSeasons.FindAsync(id);
                            if (data != null) return new { data.Title, data.Overview };
                        }
                        break;

                    case AutomaticTranslationType.tvEpisode:
                        {
                            var data = await CoreContext.TvSeriesEpisodes.FindAsync(id);
                            if (data != null) return new { data.Title, data.Overview };
                        }
                        break;
                }
            }

            return null;
        };
        #endregion

        #region [ GetBulkUpdates ]
        Func<Task<GetBulkUpdateResponse>> GetBulkUpdates = async () =>
        {
            if (type == AutomaticTranslationType.tvEpisodesOfSeason || type == AutomaticTranslationType.tvEpisodesOfTv)
            {
                #region [ GetSeasons ]
                var GetSeasons = async () =>
                {
                    if (type == AutomaticTranslationType.tvEpisodesOfSeason)
                    {
                        var Season = await CoreContext.TvSeriesSeasons
                            .Include(n => n.TvSeriesEpisodes)
                            .Where(n => n.IdTvSerieSeason == id)
                            .AsNoTracking()
                            .FirstAsync();
                        return [Season];
                    }

                    var Seasons = await CoreContext.TvSeriesSeasons
                        .Include(n => n.TvSeriesEpisodes)
                        .Where(n => n.IdTvSerie == id)
                        .AsNoTracking()
                        .ToArrayAsync();

                    return Seasons;
                };
                #endregion

                var MySeasons = await GetSeasons();
                var SeasonSelected = MySeasons.Count() <= 1 ? MySeasons[0].Season : new Nullable<byte>();
                var RawTitles = await this.GetEpisodeGuideFromTV(MySeasons[0].IdTvSerie, Languages.en, SeasonSelected);
                var RawOverviews = await this.GetEpisodeOverviewGuideFromTV(MySeasons[0].IdTvSerie, SeasonSelected);

                if (RawTitles.success && RawOverviews.success)
                {
                    var TitleTranslated = await GeminiService.TranslateGroupedBySeasonAsync(RawTitles.episodeGuide!, language);
                    var OverviewTranslated = await GeminiService.TranslateGroupedBySeasonAsync(RawOverviews.episodeGuide!, language);

                    if (TitleTranslated.Status != GeminiTranslationStatus.Success) return new GetBulkUpdateResponse((AutomaticTranslationResponse)(int)TitleTranslated.Status);
                    if (OverviewTranslated.Status != GeminiTranslationStatus.Success) return new GetBulkUpdateResponse((AutomaticTranslationResponse)(int)OverviewTranslated.Status);

                    List<BulkMediaUpdate_> BulkUpdates = new();
                    var groupedInfo = (from t in TitleTranslated.Translations
                                       join o in OverviewTranslated.Translations on t.Key equals o.Key
                                       join c in MySeasons on o.Key equals c.Season
                                       select new
                                       {
                                           titles = t.Value.ToArray(),
                                           overviews = o.Value.ToArray(),
                                           core = c
                                       }).ToArray();

                    for (int i = 0; i < groupedInfo.Length; i++)
                    {
                        BulkUpdates.AddRange(groupedInfo[i].core.TvSeriesEpisodes.Select(n =>
                        {
                            return new BulkMediaUpdate_(
                                n.IdTvSerieEpisode,
                                EntityToAddDirectoryType.tvEpisode,
                                groupedInfo[i].titles[n.Episode - 1],
                                groupedInfo[i].overviews[n.Episode - 1]
                            );
                        }));
                    }

                    return new GetBulkUpdateResponse(AutomaticTranslationResponse.Success, BulkUpdates.ToArray());
                }

                return new GetBulkUpdateResponse(AutomaticTranslationResponse.Error);
            }
            else
            {
                var info = await GetInfo();
                if (info == null) return new GetBulkUpdateResponse(AutomaticTranslationResponse.Error);
                var TitleTranslated = await GeminiService.TranslateSingleTextAsync(info.Title, language);
                var OverviewTranslated = await GeminiService.TranslateSingleTextAsync(info.Overview, language);

                if (TitleTranslated.Status == GeminiTranslationStatus.Success && OverviewTranslated.Status == GeminiTranslationStatus.Success)
                {
                    #region [ GetType ]
                    var GetType = () =>
                    {
                        switch (type)
                        {
                            case AutomaticTranslationType.movie: return EntityToAddDirectoryType.movie;
                            case AutomaticTranslationType.tv: return EntityToAddDirectoryType.tv;
                            case AutomaticTranslationType.tvSeason: return EntityToAddDirectoryType.tvSeason;
                            default: return EntityToAddDirectoryType.tvEpisode;
                        }
                    };
                    #endregion

                    return new GetBulkUpdateResponse(AutomaticTranslationResponse.Success, [new BulkMediaUpdate_(id, GetType(), TitleTranslated.TranslatedText, OverviewTranslated.TranslatedText)]);
                }

                if (TitleTranslated.Status != GeminiTranslationStatus.Success) return new GetBulkUpdateResponse((AutomaticTranslationResponse)(int)TitleTranslated.Status);
                if (OverviewTranslated.Status != GeminiTranslationStatus.Success) return new GetBulkUpdateResponse((AutomaticTranslationResponse)(int)OverviewTranslated.Status);
            }

            return new GetBulkUpdateResponse(AutomaticTranslationResponse.Error);
        };
        #endregion

        var BulksResponse = await GetBulkUpdates();
        if (BulksResponse.Status != AutomaticTranslationResponse.Success) return BulksResponse.Status;
        var response = await BulkUpdates(BulksResponse.Bulk!, language);
        if (!response.result)
        {
            return AutomaticTranslationResponse.Error;
        }

        return AutomaticTranslationResponse.Success;
    }
    #endregion
}