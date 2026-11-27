import { BookmarksInterface } from 'src/app/domain/models/beyond/bookmarks.model';
import { MediaUpdatableFieldsPayload } from './update.model';

/* Enums & Types */
export type SearchResultsType = 'ExternalProvider' | 'Local';

export type SearchResultsMediaType =
  | 'movie'
  | 'tv'
  | 'tvSeason'
  | 'tvEpisode'
  | 'castAndCrew';

export type SearchResultType =
  | 'Success'
  | 'CriteriaCannotBeEmpty'
  | 'CriteriaMustBe4CharsLong'
  | 'Error';

export type SearchCrawlType =
  | 'Success'
  | 'ShortCriteriaLength'
  | 'EmptyCriteriaInput'
  | 'Error'
  | 'NoItems';

export type CrawlMediaTypes = 'NotSet' | 'movie' | 'tv' | 'person';

/* Models / Interfaces */
export interface Bookmark {
  idBookmark: string;
  bookmark: string;
}

export const SearchResultsModelType = 'SearchResultsModel';
export interface SearchResultsModel {
  iType: 'SearchResultsModel';
  id: string;
  releaseDate?: string | null;
  imgUrl?: string | null;
  type: SearchResultsType;
  mediaType: SearchResultsMediaType;
  title?: string | null;
  overview?: string | null;
  cd?: string | null;
  idCd?: string | null;
  directory?: string | null;
  idDirectory?: string | null;
  serie?: string | null;
  idSerie?: string | null;
  season?: number | null;
  idSeason?: string | null;
  episode?: number | null;
  bookmarks?: BookmarksInterface[] | null;
  updateFields?: MediaUpdatableFieldsPayload;
}

export interface SearchPayloadModel {
  result: SearchResultType;
  payload?: SearchResultsModel[] | null;
}

export const SearchCrawlItemModel = 'SearchCrawlItemModel';
export interface SearchCrawlItemModel {
  iType: 'SearchCrawlItemModel';
  id: string;
  idItemOnDB?: string | null;
  mediaType: CrawlMediaTypes;
  title: string;
  overview?: string | null;
  posterPath?: string | null;
  providerUrl?: string | null;
  releaseDate?: string | null;
}

export interface SearchCrawlModel {
  type: SearchCrawlType;
  pageSize?: number | null;
  items?: SearchCrawlItemModel[] | null;
}
