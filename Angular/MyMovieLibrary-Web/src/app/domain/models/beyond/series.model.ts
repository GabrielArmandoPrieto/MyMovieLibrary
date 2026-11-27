import { CDPayload } from "./cd.model";
import { CastMemberPayload, CrewMemberPayload, DirectoryPayload } from "./movie.model";
import { Bookmark } from "./search.model";

export interface TvSeasonBasicPayload {
  idTvSerieSeason: string;
  season: number;
  title: string;
  overview?: string | null;
  posterImgUrl?: string | null;
  airDate: string; // ISO String 'YYYY-MM-DD'
  cd?: CDPayload | null;
  directory?: DirectoryPayload | null;
  bookmarks?: Bookmark[] | null;
}

export interface SeriesPayload {
  idTvSerie: string;
  title: string;
  overview: string;
  backdropImgUrl?: string | null;
  posterImgUrl?: string | null;
  statusName: string;
  numberOfEpisodes?: number | null;
  numberOfSeasons?: number | null;
  firstAirDate?: string | null;
  lastAirDate?: string | null;
  imdbUrl?: string | null;
  tmdbUrl?: string | null;
  cast: CastMemberPayload[];
  crew: CrewMemberPayload[];
  seasons: TvSeasonBasicPayload[];
  cd?: CDPayload | null;
  directory?: DirectoryPayload | null;
  bookmarks?: Bookmark[] | null;
}
