export type EntityToAddCDType = 'movie' | 'tv' | 'tvSeason' | 'tvEpisode';
export type CDResults =
  | 'Success'
  | 'Error'
  | 'Empty'
  | 'NotExist'
  | 'AlreadyExist'
  | 'NeedsConfirmation'
  | 'InvalidOperation';

export const CDContent = 'CDContent';
export interface CDContent {
  iType?: 'CDContent';
  title: string;
  type: EntityToAddCDType;
  id: string;
  url: string;
  idTvSerie?: string | null;
  titleWithNoSE?: string | null;
  idTvSerieSeason?: string | null;
  season?: number | null;
  episode?: number | null;
}

export const GetCDsResponse = 'GetCDsResponse';
export interface GetCDsResponse {
  iType?: 'GetCDsResponse';
  idCd: string;
  title: string;
}

export interface EntityAddRemoveToCdResponse {
  result: CDResults;
  cdContents?: CDContent[] | null;
}

export interface EntitiesToAddCd {
  idEntity: string;
  type: EntityToAddCDType;
}

export interface CreateUpdateCdRequest {
  letter: string;
  number: number;
}

export interface CDPayload {
  idCd: string;
  cd: string;
}
