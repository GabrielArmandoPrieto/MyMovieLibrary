export type CastAndCrewTvPayloadType = 'movie' | 'tv' | 'tvSeason' | 'tvEpisode';

export const CastAndCrewTvMoviePayload = 'CastAndCrewTvMoviePayload';
export interface CastAndCrewTvMoviePayload {
  id: string;
  iType: 'CastAndCrewTvMoviePayload';
  type: CastAndCrewTvPayloadType;
  date?: string | null;
  title: string;
  serie?: string | null;
  season?: number | null;
  episode?: number | null;
  character?: string | null;
  department?: string | null;
  imgUrl?: string | null;
}

// Estructura adaptada para recibir los IGrouping del backend C#
export interface LinqGroupPayload<TKey, TItem> {
  key?: TKey;
  Key?: TKey;
  items?: TItem[];
  Value?: TItem[];
}

export interface CastAndCrewPayload {
  idCastAndCrew: string;
  name: string;
  biography?: string | null;
  birthday?: string | null;
  deathday?: string | null;
  idGender: number;
  placeOfBirth?: string | null;
  profileImgUrl?: string | null;
  imdbUrl?: string | null;
  tmdbUrl?: string | null;
  popularity?: number | null;
  department?: string | null;
  acting?: LinqGroupPayload<number, CastAndCrewTvMoviePayload>[] | null;
  departments?: LinqGroupPayload<string, CastAndCrewTvMoviePayload>[] | null;
}

export interface NormalizedActingGroup {
  year: number;
  items: CastAndCrewTvMoviePayload[];
}

export interface NormalizedDepartmentGroup {
  department: string;
  items: CastAndCrewTvMoviePayload[];
}
