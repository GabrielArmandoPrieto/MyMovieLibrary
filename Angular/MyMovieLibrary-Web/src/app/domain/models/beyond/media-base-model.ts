import { BaseModel } from "../base-model";

export abstract class MediaBaseModel<T> extends BaseModel<T> {
  id!: string;
  title!: string;
  url: string = '';

  idTvSerie?: string;
  idTvSerieSeason?: string;
  titleWithNoSE?: string;
  season?: number;
  episode?: number;

  constructor(data?: Partial<T>) {
    super(data);
  }
}
