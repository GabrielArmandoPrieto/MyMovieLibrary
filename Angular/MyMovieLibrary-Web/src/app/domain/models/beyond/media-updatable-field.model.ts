import { BaseUpdatableMediaModel } from './base-updatable-media.model';

export class MediaUpdatableFieldModel extends BaseUpdatableMediaModel<MediaUpdatableFieldModel> {
  titlePlaceholder: string = '';
  overviewPlaceholder: string = '';
  url: string = '';

  get displayTitle(): string {
    return this.title || this.titlePlaceholder;
  }

  get displayOverview(): string {
    return this.overview || this.overviewPlaceholder;
  }
}
