import { BaseModel } from "../../base-model";
import { CastMemberModel, CrewMemberModel } from "./person-detail.model";

export class TvEpisodeDetailModel extends BaseModel<TvEpisodeDetailModel> {
  id!: string;
  idTvSerieSeason!: string;
  idTvSerie!: string;
  season!: number;
  episode!: number;
  serieTitle!: string;
  title!: string;
  overview?: string;
  airDate?: string;
  imageUrl?: string;
  runtime?: number;
  imdbUrl?: string;
  tmdbUrl?: string;
  mainCast: CastMemberModel[] = [];
  guestStars: CastMemberModel[] = [];
  crew: CrewMemberModel[] = [];

  cd?: { idCd: string; title: string };
  directory?: { idDirectory: string; fullPath: string };

  constructor(data?: Partial<TvEpisodeDetailModel>) {
    super(data);
    if (data?.mainCast) this.mainCast = CastMemberModel.fromJsonList(data.mainCast);
    if (data?.guestStars) this.guestStars = CastMemberModel.fromJsonList(data.guestStars);
    if (data?.crew) this.crew = CrewMemberModel.fromJsonList(data.crew);
  }

  get code(): string {
    const s = this.season.toString().padStart(2, '0');
    const e = this.episode.toString().padStart(2, '0');
    return `S${s}E${e}`;
  }
}
