import { Language } from "src/app/core/etc";

//** Update Fields... */
export type DirectoryResults =
  | 'Success'
  | 'Error'
  | 'Empty'
  | 'NotExist'
  | 'AlreadyExist'
  | 'NeedsConfirmation'
  | 'InvalidOperation';

export type UpdateType = 'movie' | 'tv' | 'tvSeason' | 'tvEpisode';

export interface UpdatePayloadBase {
  result: DirectoryResults;
  id: string;
  type: UpdateType;
  title?: string | null;
  overview?: string | null;
}

export interface BulkUpdateResponse {
  result: boolean;
  payload?: UpdatePayloadBase[] | null;
}

export interface BulkMediaUpdate {
  idEntity: string;
  type: UpdateType;
  title?: string | null;
  overview?: string | null;
}

/** Updatable Fields... */
export type GetMediaFieldsResult =
  | 'Success'
  | 'Error'
  | 'Empty'
  | 'InvalidOperation';

export type EntityToAddDirectoryType =
  | 'movie'
  | 'tv'
  | 'tvSeason'
  | 'tvEpisode'
  | 'directory';

export interface GetMediaFieldsUpdatableItem {
  id: string;
  type: EntityToAddDirectoryType;
}

export const MediaUpdatableFieldsPayloadType = 'MediaUpdatableFieldsPayload';
export interface MediaUpdatableFieldsPayload {
  iType: 'MediaUpdatableFieldsPayload';
  type: EntityToAddDirectoryType;
  id: string;
  title?: string | null;
  titlePlaceholder: string;
  overview?: string | null;
  overviewPlaceholder?: string | null;
  url?: string;
}

export interface GetMediaFieldsUpdatablePayload {
  result: GetMediaFieldsResult;
  items?: MediaUpdatableFieldsPayload[] | null;
}

export interface UpdateFieldsPayload {
  id: string;
  title?: string | null;
  overview?: string | null;
  language: Language;
}
