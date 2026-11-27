import { BaseMediaContentModel } from "./base-media-content.model";

export abstract class BaseStorageContentModel<T, TType> extends BaseMediaContentModel<T> {
  type!: TType;

  get isTvContent(): boolean {
    const typeStr = String(this.type).toLowerCase();
    return typeStr.includes('tv');
  }

  abstract get ionIcon(): string;
}
