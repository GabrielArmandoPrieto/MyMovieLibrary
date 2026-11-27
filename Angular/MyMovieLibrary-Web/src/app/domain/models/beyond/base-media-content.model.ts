import { BaseModel } from "../base-model";

export abstract class BaseMediaContentModel<T> extends BaseModel<T> {
  id!: string;
  title!: string;
  url: string = '';

  idTvSerie?: string;
  idTvSerieSeason?: string;
  titleWithNoSE?: string;
  season?: number;
  episode?: number;

  get episodeBadge(): string | null {
    if (this.season !== undefined && this.episode !== undefined) {
      const s = this.season.toString().padStart(2, '0');
      const e = this.episode.toString().padStart(2, '0');
      return `S${s}E${e}`;
    }
    return null;
  }
}
