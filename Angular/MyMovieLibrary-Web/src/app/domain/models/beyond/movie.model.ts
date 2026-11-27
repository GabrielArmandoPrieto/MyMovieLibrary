import { CDPayload } from "./cd.model";
import { Bookmark } from "./search.model";

export interface DirectoryPayload {
  idDirectory: string;
  directory: string;
  bookmarks?: Bookmark[] | null;
}

export interface PersonDetailPayload {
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
}

export interface CastMemberPayload {
  person: PersonDetailPayload;
  character: string;
  mainCast?: boolean | null;
}

export interface CrewMemberPayload {
  person: PersonDetailPayload;
  departmentName: string;
}

export interface MoviesPayload {
  idMovie: string;
  title: string;
  overview: string;
  backdropImgUrl?: string | null;
  posterImgUrl?: string | null;
  budget?: number | null;
  revenue?: number | null;
  runtime?: number | null;
  releaseDate: string;
  tmdbUrl?: string | null;
  imdbUrl?: string | null;
  countries: string[];
  cast: CastMemberPayload[];
  crew: CrewMemberPayload[];
  cd?: CDPayload | null;
  directory?: DirectoryPayload | null;
  bookmarks?: Bookmark[] | null;
}
