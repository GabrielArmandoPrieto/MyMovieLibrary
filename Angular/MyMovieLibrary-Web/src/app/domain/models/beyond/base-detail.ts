export type GetDetailsResult = 'Success' | 'Error' | 'NotExist';

export interface GetDetailPayload<T> {
  result: GetDetailsResult;
  payload?: T | null;
}
