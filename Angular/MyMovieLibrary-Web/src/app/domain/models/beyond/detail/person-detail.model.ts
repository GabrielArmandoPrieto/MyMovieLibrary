import { BaseModel } from "../../base-model";

export class PersonDetailModel extends BaseModel<PersonDetailModel> {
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

  get isDeceased(): boolean {
    return !!this.deathday;
  }
}

export class CastMemberModel extends BaseModel<CastMemberModel> {
  person!: PersonDetailModel;
  character!: string;
  mainCast?: boolean;

  constructor(data?: Partial<CastMemberModel>) {
    super(data);
    if (data?.person) {
      this.person = new PersonDetailModel(data.person);
    }
  }
}

export class CrewMemberModel extends BaseModel<CrewMemberModel> {
  person!: PersonDetailModel;
  department!: string;

  constructor(data?: Partial<CrewMemberModel>) {
    super(data);
    if (data?.person) {
      this.person = new PersonDetailModel(data.person);
    }
  }
}
