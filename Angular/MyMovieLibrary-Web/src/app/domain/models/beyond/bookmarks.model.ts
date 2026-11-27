import { BaseModel } from "../base-model";

export type BookmarkResults =
  | 'Success'
  | 'Error'
  | 'Empty'
  | 'NotExist'
  | 'AlreadyExist'
  | 'NeedsConfirmation';

export interface BookmarkSelectResponse {
  idBookmark: string;
  bookmark: string;
  notes?: string | null;
}

export interface BookmarkPayload {
  idBookmark: string;
  bookmark: string;
}

export interface BookmarkCreateResponse {
  result: BookmarkResults;
  entity?: BookmarkPayload | null;
}

export interface CreateUpdateBookmarkRequest {
  bookmark: string;
  notes?: string | null;
}

export class BookmarksModel extends BaseModel<BookmarksModel> implements BookmarksInterface {
  idBookmark: string = '';
  bookmark: string = '';
  notes?: string | null;
}

export interface BookmarksInterface {
  idBookmark: string;
  bookmark: string;
  notes?: string | null;
}

export type EntityToAddBookmarkType = 'movie' | 'tv' | 'tvSeason' | 'tvEpisode';

export interface AddBookmarkEntityRequest {
  idEntity: string;
  type: EntityToAddBookmarkType;
}

export interface RemoveBookmarkEntityRequest {
  idEntity: string;
  type: EntityToAddBookmarkType;
}
