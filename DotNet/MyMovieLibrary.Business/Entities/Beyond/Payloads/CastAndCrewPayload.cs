using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Entities.Beyond.Payloads;

public enum CastAndCrewTvPayloadType
{
    movie,
    tv,
    tvSeason,
    tvEpisode
}

public record PersonDetailPayload(
    string idCastAndCrew,
    string name,
    string? biography,
    DateOnly? birthday,
    DateOnly? deathday,
    byte idGender,     
    string? placeOfBirth,
    string? profileImgUrl,
    string? imdbUrl,  
    string? tmdbUrl,
    float? popularity,
    string? department
);

public record CastAndCrewGroupPayload<TKey>(
    TKey Key,
    IEnumerable<CastAndCrewTvMoviePayload> Items
);

public record CastAndCrewPayload(
    string idCastAndCrew,
    string name,
    string? biography,
    DateOnly? birthday,
    DateOnly? deathday,
    byte idGender,
    string? placeOfBirth,
    string? profileImgUrl,
    string? imdbUrl,
    string? tmdbUrl,
    float? popularity,
    string? department,
    IEnumerable<CastAndCrewGroupPayload<int>>? Acting,
    IEnumerable<CastAndCrewGroupPayload<string>>? Departments

);

public record CastAndCrewTvMoviePayload(
    string id,
    CastAndCrewTvPayloadType type, 
    DateOnly? date,
    string title,
    string? serie,
    byte? season,
    short? episode,
    string? character,
    string? department,
    string? imgUrl
);

public record CastAndCrewTvPayload(
    string id,
    CastAndCrewTvPayloadType type,
    DateOnly date,
    string? serie,
    byte? season,
    byte? episode,
    string? imgUrl
);

public record CastMemberPayload(
    PersonDetailPayload person,
    string character,
    bool? mainCast = null
);

public record CrewMemberPayload(
    PersonDetailPayload person,
    string departmentName
);
