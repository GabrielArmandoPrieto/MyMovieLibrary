import { BookmarksModel } from './bookmarks.model'; // Ajusta la ruta según tu estructura

export type EntityToAddDirectoryType = 'movie'
  | 'tvSeries'
  | 'tvSeason'
  | 'tvEpisode'
  | 'directory';

export type DirectoryResults =
  | 'Success'
  | 'Error'
  | 'Empty'
  | 'NotExist'
  | 'AlreadyExist'
  | 'NeedsConfirmation'
  | 'InvalidOperation'
  | 'DestinationFolderIsASubfolder';

export const DirectoryItem = 'DirectoryItem';
export interface DirectoryItem {
  iType: 'DirectoryItem';
  idDirectory: string;
  directory: string;
}

export const DirectoryContentItem = 'DirectoryContentItem';
export interface DirectoryContentItem {
  iType: 'DirectoryContentItem';
  title: string;
  type: EntityToAddDirectoryType;
  id: string;
  url?: string;
  idTvSerie?: string | null;
  titleWithNoSE?: string | null;
  idTvSerieSeason?: string | null;
  season?: number | null;
  episode?: number | null;
  childrens?: boolean | null;
  order?: number
}

export interface DirectoryContent {
  crumbs: DirectoryItem[];
  contents: DirectoryContentItem[];
  bookmarks?: BookmarksModel[] | null;
}

export const GetDirectoriesMap = 'GetDirectoriesMap';
export interface GetDirectoriesMap {
  iType: 'GetDirectoriesMap';
  idDirectory: string;
  directory: string;
  childrens: boolean;
}

export interface DirectoryCreateRequest {
  directory: string;
  parentId?: string | null;
}

export interface DirectoryUpdateRequest extends DirectoryCreateRequest {

}

export interface DirectoryCreateResponse {
  result: DirectoryResults;
  entity?: GetDirectoriesMap | null;
}

export interface AddRemoveBookmarkRequest {
  type: 'directory';
  idEntity: string;
}

export interface EntitiesToAddDirectory {
  idEntity: string;
  type: EntityToAddDirectoryType;
}

export interface EntityAddRemoveToDirectoryResponse {
  result: DirectoryResults;
  directoryContents?: DirectoryContentItem[] | null;
}
