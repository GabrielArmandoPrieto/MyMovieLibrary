import { BaseModel } from "../../base-model";
import { CastMemberModel, CrewMemberModel } from "./person-detail.model";

export class MovieDetailModel extends BaseModel<MovieDetailModel> {
  id!: string;
  title!: string;
  overview?: string;
  backdropImgUrl?: string;
  posterImgUrl?: string;
  budget?: number;
  revenue?: number;
  runtime?: number;
  releaseDate?: string;
  tmdbUrl?: string;
  imdbUrl?: string;
  countries: string[] = [];
  cast: CastMemberModel[] = [];
  crew: CrewMemberModel[] = [];

  // Ubicación física
  cd?: { idCd: string; title: string };
  directory?: { idDirectory: string; fullPath: string };

  constructor(data?: Partial<MovieDetailModel>) {
    super(data);
    if (data?.cast) {
      this.cast = CastMemberModel.fromJsonList(data.cast);
    }
    if (data?.crew) {
      this.crew = CrewMemberModel.fromJsonList(data.crew);
    }
  }

  // 🛠️ Helpers de UI

  get releaseYear(): string {
    return this.releaseDate ? new Date(this.releaseDate).getFullYear().toString() : 'N/A';
  }

  get formattedRuntime(): string {
    if (!this.runtime) return '';
    const hours = Math.floor(this.runtime / 60);
    const minutes = this.runtime % 60;
    return hours > 0 ? `${hours}h ${minutes}m` : `${minutes}m`;
  }

  get isStoredLocally(): boolean {
    return !!(this.cd || this.directory);
  }
}
