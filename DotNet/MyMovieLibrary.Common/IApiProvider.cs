using MyMovieLibrary.Common.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Common
{
    public interface IApiProvider
    {
        Providers Provider { get; }
        string? GetExternalId(IExternalRef externalObj);
        void SetExternalId(IExternalRef externalObj, string idExternal);
        void SetExternalIds(IExternalRef externalObj, IExternalLinks externalLinks);
        Expression<Func<IExternalRef, bool>> GetCriteria(string[] ids);
        Expression<Func<IExternalRef, bool>> GetCriteria(string id);

        Task<IJob[]?> Jobs(Languages language = Languages.en);
        Task<IGenres?> MovieGenres(Languages language = Languages.en);
        Task<IGenres?> TvGenres(Languages language = Languages.en);
        Task<ICountry[]?> Countries(Languages language = Languages.en);
        Task<ILanguage[]?> GetLanguages(Languages language = Languages.en);

        Task<ISearch?> Search(string query, int page, Languages language = Languages.en);
        Task<ISearch?> SearchByMovie(string query, int page, Languages language = Languages.en);
        Task<ISearch?> SearchByTv(string query, int page, Languages language = Languages.en);
        Task<ISearch?> SearchByCastAndCrew(string query, int page, Languages language = Languages.en);

        Task<ICrew?> MovieCredits(string moveId, Languages language = Languages.en);
        Task<IMovieDetails?> MovieDetails(string movieId, Languages language = Languages.en);
        Task<IExternalLinks?> MovieExternalLinks(string movieId);

        Task<ICrew?> TvShowCredits(string tvId, Languages language = Languages.en);
        Task<ICrew?> TvShowEpisodeCredits(string tvId, int season, int episode, Languages language = Languages.en);
        Task<IExternalLinks?> TvShowEpisodeExternalLinks(string tvId, int season, int episode, Languages language = Languages.en);
        Task<ITvShowDetails?> TvShowDetails(string tvId, Languages language = Languages.en);
        Task<ITvSeasonDetails?> TvShowSeasonDetails(string tvId, int season, Languages language = Languages.en);
        Task<IExternalLinks?> TvShowExternalLinks(string tvId);

        Task<IPersonDetails?> PersonDetails(string personId, Languages language = Languages.en);
        Task<IExternalLinks?> PersonDetailsExternalLinks(string personId, Languages language = Languages.en);
        Task<IPersonChanges[]> PersonChanges(DateOnly dateStart, DateOnly dateEnd, Func<List<int>, Task<IEnumerable<int>>> filterLocalIdsCallback);
        string GetUrlBasedOn(string id, MediaTypes type, Languages language);
    }
}
