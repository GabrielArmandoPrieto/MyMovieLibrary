import { BaseModel } from '../../base-model';

export class CastAndCrewCreditModel extends BaseModel<CastAndCrewCreditModel> {
  id!: string;
  type!: 'movie' | 'tvEpisode';
  date?: string;
  title!: string;
  serieTitle?: string;
  season?: number;
  episode?: number;
  character?: string;
  department?: string;
  imageUrl?: string;

  get year(): string {
    return this.date ? new Date(this.date).getFullYear().toString() : '—';
  }
}

export class CastAndCrewDetailModel extends BaseModel<CastAndCrewDetailModel> {
  id!: string;
  name!: string;
  biography?: string;
  birthday?: string;
  deathday?: string;
  idGender?: number;
  placeOfBirth?: string;
  urlImg?: string;
  imdbUrl?: string;
  tmdbUrl?: string;
  popularity?: number;

  castCredits: CastAndCrewCreditModel[] = [];
  crewCredits: CastAndCrewCreditModel[] = [];

  constructor(data?: Partial<CastAndCrewDetailModel>) {
    super(data);
    if (data?.castCredits) this.castCredits = CastAndCrewCreditModel.fromJsonList(data.castCredits);
    if (data?.crewCredits) this.crewCredits = CastAndCrewCreditModel.fromJsonList(data.crewCredits);
  }
}
