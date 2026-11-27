import { CrawlMediaTypes } from "../beyond/search.model";

export type EnqueueMediaResult =
  | 'Success'
  | 'IdRequired'
  | 'Wait24HoursToTryAgain'
  | 'AlreadyPosted';

export type MediaType = 'Movie' | 'TvShow';

export type ProcessingTaskStatus =
  | 'Queued'
  | 'FetchingData'
  | 'Completed'
  | 'Failed'
  | 'SkipFromQueue';

export type ProcessingTaskMediaStep =
  | 'BasicInfo'
  | 'Images'
  | 'CastAndCrew'
  | 'Finalizing';

export type LanguageCode = 'es' | 'en';


export interface EnqueueMediaRequest {
  mediaId: string;
  mediaType: CrawlMediaTypes;
}

export interface EnqueueMediaResponse {
  result: EnqueueMediaResult;
  taskId?: string; // Guid generado al encolar
}

export interface ProcessingTaskMedia {
  id: string; // Guid
  mediaId?: string;
  title?: Record<LanguageCode, string>;
  mediaPosterUrl?: string;
  mediaType: MediaType;
  postedOn: string;
  progress: number;
  status: ProcessingTaskStatus;
  error?: string;
  finishedOn?: string;
  entityId?: number;
  step: ProcessingTaskMediaStep;
}
