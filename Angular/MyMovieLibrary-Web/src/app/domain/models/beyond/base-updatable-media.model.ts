import { EntityToAddDirectoryType } from '../../enums/beyond.enums';
import { BaseModel } from '../base-model';

export abstract class BaseUpdatableMediaModel<T> extends BaseModel<T> {
  id!: string;
  type!: EntityToAddDirectoryType;
  title?: string;
  overview?: string;

  get hasChanges(): boolean {
    return !!(this.title?.trim() || this.overview?.trim());
  }
}
