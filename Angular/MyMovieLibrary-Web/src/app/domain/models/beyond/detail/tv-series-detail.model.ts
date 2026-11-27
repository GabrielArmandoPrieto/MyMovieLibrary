import { BaseModel } from "../../base-model";
import { CastMemberModel, CrewMemberModel } from "./person-detail.model";

export class TvSeasonBasicModel extends BaseModel<TvSeasonBasicModel> {
  idTvSerieSeason!: string;
  season!: number;
  title?: string;
  overview?: string;
  posterImgUrl?: string;
  airDate?: string;
  cd?: { idCd: string; title: string };
  directory?: { idDirectory: string; fullPath: string };

  get seasonLabel(): string {
    return `Temporada ${this.season.toString().padStart(2, '0')}`;
  }
}

export class TvSeriesDetailModel extends BaseModel<TvSeriesDetailModel> {
  id!: string;
  title!: string;
  overview?: string;
  backdropImgUrl?: string;
  posterImgUrl?: string;
  status?: string;
  numberOfEpisodes?: number;
  numberOfSeasons?: number;
  firstAirDate?: string;
  lastAirDate?: string;
  imdbUrl?: string;
  tmdbUrl?: string;
  cast: CastMemberModel[] = [];
  crew: CrewMemberModel[] = [];
  seasons: TvSeasonBasicModel[] = [];

  cd?: { idCd: string; title: string };
  directory?: { idDirectory: string; fullPath: string };

  constructor(data?: Partial<TvSeriesDetailModel>) {
    super(data);
    if (data?.cast) this.cast = CastMemberModel.fromJsonList(data.cast);
    if (data?.crew) this.crew = CrewMemberModel.fromJsonList(data.crew);
    if (data?.seasons) this.seasons = TvSeasonBasicModel.fromJsonList(data.seasons);
  }

  get firstAirYear(): string {
    return this.firstAirDate ? new Date(this.firstAirDate).getFullYear().toString() : 'N/A';
  }
}
