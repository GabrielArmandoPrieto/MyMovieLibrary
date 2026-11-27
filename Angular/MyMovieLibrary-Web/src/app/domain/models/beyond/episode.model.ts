import { CDPayload } from './cd.model';
import { CastMemberPayload, CrewMemberPayload, DirectoryPayload } from './movie.model';
import { Bookmark } from './search.model';

export interface TvSeriesEpisodeDetailPayload {
  idTvSerieEpisode: string;
  idTvSerieSeason: string;
  idTvSerie: string;
  tvSerie: string;
  season: number;
  episode: number;
  title: string;
  overview: string;
  airDate?: string | null;
  episodeImgUrl?: string | null;
  runTime?: number | null;
  cast?: CastMemberPayload[] | null;
  crew?: CrewMemberPayload[] | null;
  cd?: CDPayload | null;
  directory?: DirectoryPayload | null;
  bookmarks?: Bookmark[] | null;
}
