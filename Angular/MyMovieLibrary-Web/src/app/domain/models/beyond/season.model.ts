import { CDPayload } from './cd.model';
import { DirectoryPayload } from './movie.model';
import { Bookmark } from './search.model';

export interface TvSeriesEpisodeBasicPayload {
  idTvSerieEpisode: string;
  episode: number;
  title: string;
  overview: string;
  airDate?: string | null;
  episodeImgUrl?: string | null;
  runTime?: number | null;
  cd?: CDPayload | null;
  directory?: DirectoryPayload | null;
  bookmarks?: Bookmark[] | null;
}

export interface TvSeriesSeasonPayload {
  idTvSerieSeason: string;
  idTvSerie: string;
  tvSerie: string;
  season: number;
  title: string;
  overview: string;
  airDate: string;
  posterImgUrl?: string | null;
  episodes: TvSeriesEpisodeBasicPayload[];
  cd?: CDPayload | null;
  directory?: DirectoryPayload | null;
  bookmarks?: Bookmark[] | null;
}
