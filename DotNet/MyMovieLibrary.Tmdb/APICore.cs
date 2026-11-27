using MyMovieLibrary.Common;
using MyMovieLibrary.Common.DTOs;
using MyMovieLibrary.Tmdb.DTOs;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Text.Json.Serialization;

namespace MyMovieLibrary.Tmdb;

/// <summary>
/// Implements <see cref="IApiProvider"/> to query TMDB endpoints for movies, TV shows, people, credits, and lookup tables.
/// </summary>
public class APICore : IApiProvider
{
    private readonly string domain = "https://api.themoviedb.org/3/";
    private readonly Http httpClient;

    /// <summary>
    /// Gets the provider identifier for TMDB.
    /// </summary>
    public Providers Provider => Providers.TMDB;

    /// <summary>
    /// Builds an expression matching external reference entities whose TMDB IDs are in the provided set.
    /// </summary>
    public Expression<Func<IExternalRef, bool>> GetCriteria(string[] ids)
    {
        var idsInt = ids.Select(int.Parse).ToList();
        return x => x.Tmdbid.HasValue && idsInt.Contains(x.Tmdbid.Value);
    }

    /// <summary>
    /// Builds an expression matching an external reference entity for a single TMDB ID.
    /// </summary>
    public Expression<Func<IExternalRef, bool>> GetCriteria(string id)
    {
        var idInt = int.Parse(id);
        return x => x.Tmdbid.HasValue && x.Tmdbid.Value == idInt;
    }

    /// <summary>
    /// Gets the string representation of the entity's TMDB identifier, if set.
    /// </summary>
    public string? GetExternalId(IExternalRef externalObj) => externalObj.Tmdbid.HasValue ? externalObj.Tmdbid.ToString() : null;

    /// <summary>
    /// Sets the entity's TMDB identifier from its string representation.
    /// </summary>
    public void SetExternalId(IExternalRef externalObj, string idExternal) => externalObj.Tmdbid = int.Parse(idExternal);

    /// <summary>
    /// Populates external cross-reference IDs (such as IMDb ID) onto the target entity when available.
    /// </summary>
    public void SetExternalIds(IExternalRef externalObj, IExternalLinks externalLinks)
    {
        if (externalLinks.ImdbId != null)
        {
            externalObj.ImdbId = externalLinks.ImdbId;
        }
    }

    #region [ Constructor ]
    /// <summary>
    /// Initializes a new instance of the <see cref="APICore"/> class with a TMDB bearer token.
    /// </summary>
    public APICore(string bearer)
    {
        this.httpClient = new Http(domain, bearer);
    }
    #endregion

    #region [ API Methods ]
    //----------------------------------------------------------------------------------
    // Tables... 
    //----------------------------------------------------------------------------------
    /// <summary>
    /// Fetches available crew job definitions from TMDB.
    /// </summary>
    public async Task<IJob[]?> Jobs(Languages language = Languages.en) => await Get<Job[]>("configuration/jobs", language);

    /// <summary>
    /// Fetches movie genre definitions from TMDB.
    /// </summary>
    public async Task<IGenres?> MovieGenres(Languages language = Languages.en) => await Get<Genres>("genre/movie/list", language);

    /// <summary>
    /// Fetches TV show genre definitions from TMDB.
    /// </summary>
    public async Task<IGenres?> TvGenres(Languages language = Languages.en) => await Get<Genres>("genre/tv/list", language);

    /// <summary>
    /// Fetches country configuration entries from TMDB.
    /// </summary>
    public async Task<ICountry[]?> Countries(Languages language = Languages.en) => await Get<CountryConfiguration[]>("configuration/countries", language);

    /// <summary>
    /// Fetches supported language configuration entries from TMDB.
    /// </summary>
    public async Task<ILanguage[]?> GetLanguages(Languages language = Languages.en) => await Get<Language[]>("configuration/languages", language);

    //----------------------------------------------------------------------------------
    // Info Related... 
    //----------------------------------------------------------------------------------
    /// <summary>
    /// Searches across movies, TV shows, and people on TMDB.
    /// </summary>
    public async Task<ISearch?> Search(string query, int page, Languages language = Languages.en) => await Get<SearchMulti>("search/multi", language, new() { { "query", query }, { "page", page.ToString() } });

    /// <summary>
    /// Searches movies on TMDB matching the query.
    /// </summary>
    public async Task<ISearch?> SearchByMovie(string query, int page, Languages language = Languages.en) => await Get<SearchMulti>("search/movie", language, new() { { "query", query }, { "page", page.ToString() } });

    /// <summary>
    /// Searches TV shows on TMDB matching the query.
    /// </summary>
    public async Task<ISearch?> SearchByTv(string query, int page, Languages language = Languages.en) => await Get<SearchMulti>("search/tv", language, new() { { "query", query }, { "page", page.ToString() } });

    /// <summary>
    /// Searches people (cast and crew) on TMDB matching the query.
    /// </summary>
    public async Task<ISearch?> SearchByCastAndCrew(string query, int page, Languages language = Languages.en) => await Get<SearchMulti>("search/person", language, new() { { "query", query }, { "page", page.ToString() } });

    /// <summary>
    /// Fetches cast and crew credits for a movie.
    /// </summary>
    public async Task<ICrew?> MovieCredits(string movieId, Languages language = Languages.en) => await Get<Crew>($"movie/{movieId}/credits", language);

    /// <summary>
    /// Fetches detailed metadata for a movie.
    /// </summary>
    public async Task<IMovieDetails?> MovieDetails(string movieId, Languages language = Languages.en) => await Get<MovieDetails>($"movie/{movieId}", language);

    /// <summary>
    /// Fetches external IDs (such as IMDb) for a movie.
    /// </summary>
    public async Task<IExternalLinks?> MovieExternalLinks(string movieId) => await Get<ExternalLinks>($"movie/{movieId}/external_ids", Languages.en);

    /// <summary>
    /// Fetches aggregate TV credits, formats character and job summaries within length limits, and identifies main cast members.
    /// </summary>
    public async Task<ICrew?> TvShowCredits(string tvId, Languages language = Languages.en)
    {
        var aggregateData = await Get<AggregateCrew>($"tv/{tvId}/aggregate_credits", language);

        if (aggregateData == null)
        {
            return null;
        }

        var castList = aggregateData.Cast?.Select(item =>
        {
            bool isMain = IsMainCastMember(item);
            var orderedRoles = item.Roles?
                .Where(r => !string.IsNullOrWhiteSpace(r.Character))
                .OrderByDescending(r => r.EpisodeCount)
                .Select(r => r.Character.Trim())
                .Distinct();

            string characterNames = FormatAndFit(orderedRoles, maxLength: 300);

            return new CrewItem(
                _Id: item.Id,
                Name: item.Name,
                OriginalName: item.OriginalName,
                Character: characterNames,
                KnownForDepartment: item.KnownForDepartment,
                Department: item.Department ?? "Acting",
                Gender: item.Gender,
                ProfilePath: item.ProfilePath,
                Popularity: item.Popularity,
                Order: isMain ? item.Order : null
            );
        }).ToList() ?? new List<CrewItem>();

        var crewList = aggregateData.Crew?.Select(item =>
        {
            string mainDepartment = item.Department ?? item.KnownForDepartment;

            var orderedJobs = item.Jobs?
                .Where(j => !string.IsNullOrWhiteSpace(j.Job))
                .OrderByDescending(j => j.EpisodeCount)
                .Select(j => j.Job.Trim())
                .Distinct();

            string jobTitles = FormatAndFit(orderedJobs, maxLength: 300);

            return new CrewItem(
                _Id: item.Id,
                Name: item.Name,
                OriginalName: item.OriginalName,
                Character: jobTitles,
                KnownForDepartment: item.KnownForDepartment,
                Department: mainDepartment,
                Gender: item.Gender,
                ProfilePath: item.ProfilePath,
                Popularity: item.Popularity,
                Order: null
            );
        }).ToList() ?? new List<CrewItem>();

        return new Crew(castList, crewList);

        static bool IsMainCastMember(AggregateCrewItem item)
        {
            if (item.Roles == null || !item.Roles.Any())
            {
                return false;
            }

            int totalEpisodes = item.Roles.Sum(r => r.EpisodeCount);
            int maxEpisodesInSingleRole = item.Roles.Max(r => r.EpisodeCount);
            if (item.Order.HasValue && item.Order.Value <= 10 && maxEpisodesInSingleRole >= 3)
            {
                return true;
            }

            if (item.TotalEpisodeCount >= 30 || totalEpisodes >= 30)
            {
                return true;
            }

            if (totalEpisodes >= 5 && (!item.Order.HasValue || item.Order.Value < 100))
            {
                return true;
            }

            return false;
        }

        static string FormatAndFit(IEnumerable<string>? items, int maxLength)
        {
            if (items == null || !items.Any())
                return string.Empty;

            const string separator = " / ";
            var selectedItems = new List<string>();
            int currentLength = 0;

            foreach (var item in items)
            {
                int addedLength = (selectedItems.Count > 0 ? separator.Length : 0) + item.Length;

                if (currentLength + addedLength > maxLength)
                {
                    if (selectedItems.Count == 0)
                    {
                        return item.Length > maxLength
                            ? string.Concat(item.AsSpan(0, maxLength - 3), "...")
                            : item;
                    }

                    break;
                }

                selectedItems.Add(item);
                currentLength += addedLength;
            }

            return string.Join(separator, selectedItems);
        }
    }

    /// <summary>
    /// Fetches credits for a specific TV show episode.
    /// </summary>
    public async Task<ICrew?> TvShowEpisodeCredits(string tvId, int season, int episode, Languages language = Languages.en) => await Get<Crew>($"tv/{tvId}/season/{season}/episode/{episode}/credits", language);

    /// <summary>
    /// Fetches external IDs for a specific TV show episode.
    /// </summary>
    public async Task<IExternalLinks?> TvShowEpisodeExternalLinks(string tvId, int season, int episode, Languages language = Languages.en) => await Get<ExternalLinks>($"tv/{tvId}/season/{season}/episode/{episode}/external_ids", language);

    /// <summary>
    /// Fetches detailed metadata for a TV show.
    /// </summary>
    public async Task<ITvShowDetails?> TvShowDetails(string tvId, Languages language = Languages.en) => await Get<TvShowDetails>($"tv/{tvId}", language);

    /// <summary>
    /// Fetches detailed metadata for a TV show season.
    /// </summary>
    public async Task<ITvSeasonDetails?> TvShowSeasonDetails(string tvId, int season, Languages language = Languages.en) => await Get<TvSeasonDetails>($"tv/{tvId}/season/{season}", language);

    /// <summary>
    /// Fetches external IDs for a TV show.
    /// </summary>
    public async Task<IExternalLinks?> TvShowExternalLinks(string tvId) => await Get<ExternalLinks>($"tv/{tvId}/external_ids", Languages.en);

    /// <summary>
    /// Fetches biographical and profile details for a person on TMDB.
    /// </summary>
    public async Task<IPersonDetails?> PersonDetails(string personId, Languages language = Languages.en) => await Get<PersonDetails>($"person/{personId}", language);

    /// <summary>
    /// Fetches external IDs for a person on TMDB.
    /// </summary>
    public async Task<IExternalLinks?> PersonDetailsExternalLinks(string personId, Languages language = Languages.en) => await Get<ExternalLinks>($"person/{personId}/external_ids", language);

    /// <summary>
    /// Retrieves changed person IDs within a date range, filters them against local records, and returns deathday updates for matching people.
    /// </summary>
    public async Task<IPersonChanges[]> PersonChanges(
        DateOnly startDate,
        DateOnly endDate,
        Func<List<int>, Task<IEnumerable<int>>> filterLocalIdsCallback)
    {
        var page = 0;
        var pages = 1;
        List<int> tmdbPersonIds = new();

        try
        {
            while (page < pages)
            {
                var chunk = await Get<PersonChangesSummary>("person/changes", new()
            {
                { "start_date", startDate.ToString("yyyy-MM-dd") },
                { "end_date", endDate.ToString("yyyy-MM-dd") },
                { "page", (++page).ToString() }
            });

                if (chunk != null)
                {
                    tmdbPersonIds.AddRange(chunk.Results.Select(n => n.Id));
                    pages = chunk.TotalPages;
                    Console.WriteLine(page);
                    await Task.Delay(200); // Avoid hitting TMDB rate limits
                }
                else
                {
                    break;
                }
            }

            if (!tmdbPersonIds.Any()) return [];
            List<int> idsToFetch = (await filterLocalIdsCallback(tmdbPersonIds)).ToList();

            if (!idsToFetch.Any()) return [];
            List<IPersonChanges> payload = new();

            foreach (var personId in idsToFetch)
            {
                try
                {
                    var p = await PersonDetails(personId.ToString());
                    if (p?.Deathday != null)
                    {
                        payload.Add(new PersonChanges(p.Id, p.DeathdayStr));
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error fetching details for ID {personId}: {ex.Message}");
                }
                finally
                {
                    await Task.Delay(250);
                }
            }

            return payload.ToArray();
        }
        catch
        {
            return [];
        }
    }
    #endregion

    #region [ Get ]
    /// <summary>
    /// Sends a GET request with a language query parameter and optional additional parameters, deserializing the JSON response.
    /// </summary>
    private async Task<T?> Get<T>(string url, Languages language, Dictionary<string, string>? queryParams = null) where T : class
    {
        Dictionary<string, string> p = new() { { "language", language.ToString() } };
        if (queryParams != null && queryParams.Count > 0)
        {
            queryParams.ToList().ForEach(n => p.Add(n.Key, n.Value));
        }

        return await httpClient.Get<T>(url, p);
    }

    /// <summary>
    /// Sends a GET request with optional query parameters and deserializes the JSON response.
    /// </summary>
    private async Task<T?> Get<T>(string url, Dictionary<string, string>? queryParams = null) where T : class
    {
        Dictionary<string, string> p = new();
        if (queryParams != null && queryParams.Count > 0)
        {
            queryParams.ToList().ForEach(n => p.Add(n.Key, n.Value));
        }

        return await httpClient.Get<T>(url, p);
    }
    #endregion

    #region [ GetUrlBasedOn ]
    /// <summary>
    /// Builds a public TMDB web URL for a movie, TV show, or person using the specified language.
    /// </summary>
    public string GetUrlBasedOn(string id, MediaTypes type, Languages language)
    {
        switch (type)
        {
            case MediaTypes.NotSet: return string.Empty;
            case MediaTypes.movie: return $"https://www.themoviedb.org/movie/{id}?language={language}";
            case MediaTypes.tv: return $"https://www.themoviedb.org/tv/{id}?language={language}";
        }

        return $"https://www.themoviedb.org/person/{id}?language={language}";
    }
    #endregion

    #region [ TvShowCredits - Private Members ]
    /// <summary>
    /// Represents a character role and its episode count in aggregate TV credits.
    /// </summary>
    public record AggregateRole(
        [property: JsonPropertyName("credit_id")] string CreditId,
        [property: JsonPropertyName("character")] string Character,
        [property: JsonPropertyName("episode_count")] int EpisodeCount
    );

    /// <summary>
    /// Represents a crew job and its episode count in aggregate TV credits.
    /// </summary>
    public record AggregateJob(
        [property: JsonPropertyName("credit_id")] string CreditId,
        [property: JsonPropertyName("job")] string Job,
        [property: JsonPropertyName("episode_count")] int EpisodeCount
    );

    /// <summary>
    /// Represents a cast or crew entry returned by TMDB's aggregate TV credits endpoint.
    /// </summary>
    public record AggregateCrewItem(
        [property: JsonPropertyName("id")] int Id,
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("original_name")] string OriginalName,
        [property: JsonPropertyName("known_for_department")] string KnownForDepartment,
        [property: JsonPropertyName("department")] string? Department,
        [property: JsonPropertyName("gender")] Gender Gender,
        [property: JsonPropertyName("profile_path")] string? ProfilePath,
        [property: JsonPropertyName("popularity")] float? Popularity,
        [property: JsonPropertyName("order")] short? Order,
        [property: JsonPropertyName("total_episode_count")] int TotalEpisodeCount,
        [property: JsonPropertyName("roles")] List<AggregateRole>? Roles,
        [property: JsonPropertyName("jobs")] List<AggregateJob>? Jobs
    );

    /// <summary>
    /// Represents the root cast and crew collections returned by TMDB's aggregate TV credits endpoint.
    /// </summary>
    public record AggregateCrew(
        [property: JsonPropertyName("cast")] List<AggregateCrewItem>? Cast,
        [property: JsonPropertyName("crew")] List<AggregateCrewItem>? Crew
    );
    #endregion
}
