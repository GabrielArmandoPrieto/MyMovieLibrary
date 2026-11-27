import { EntityToAddDirectoryType } from '../../enums/beyond.enums';
import { BaseStorageContentModel } from './base-storage-content-model';

export class DirectoryContentModel extends BaseStorageContentModel<DirectoryContentModel, EntityToAddDirectoryType> {
  childrens = false;

  get ionIcon(): string {
    switch (this.type) {
      case EntityToAddDirectoryType.movie: return 'film-outline';
      case EntityToAddDirectoryType.tv: return 'tv-outline';
      case EntityToAddDirectoryType.tvSeason: return 'albums-outline';
      case EntityToAddDirectoryType.tvEpisode: return 'videocam-outline';
      case EntityToAddDirectoryType.directory: return 'folder-outline';
      default: return 'document-outline';
    }
  }

  get isFolder(): boolean {
    return this.type === EntityToAddDirectoryType.directory;
  }
}
