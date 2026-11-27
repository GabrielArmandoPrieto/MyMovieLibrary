import { Component, computed, effect, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IonContent, IonButton, IonIcon, IonHeader } from '@ionic/angular/standalone';
import { addIcons } from 'ionicons';
import {
  arrowBackOutline,
  arrowForwardOutline,
  folderOpenOutline,
  folder,
  documentText,
  addOutline,
  addCircleOutline,
  removeCircleOutline,
  filmOutline,
  videocamOutline,
  createOutline,
  cutOutline,
  clipboardOutline,
  listOutline,
  gridOutline
} from 'ionicons/icons';
import { EditModeService } from 'src/app/core/services/edit-mode.service';
import { BookmarksDropdownComponent } from 'src/app/shared/components/bookmarks-dropdown/bookmarks-dropdown.component';
import { LoadingService } from 'src/app/core/services/loading.service';
import { BookmarksInterface, BookmarksModel } from 'src/app/domain/models/beyond/bookmarks.model';
import { FormsModule } from '@angular/forms';
import { BookmarkItemComponent } from 'src/app/shared/components/bookmark-item/bookmark-item.component';
import { DirectoryService } from 'src/app/core/services/directory.service';
import { TranslocoDirective } from '@jsverse/transloco';
import { DirectoryContentItem, DirectoryItem, GetDirectoriesMap } from 'src/app/domain/models/beyond/directory.model';
import { NavigationService, ViewMode } from 'src/app/core/services/navigation.service';
import { InputService } from 'src/app/core/services/input.service';
import { BookmarksService } from 'src/app/core/services/bookmarks.service';

@Component({
  selector: 'app-directories',
  templateUrl: './directories.page.html',
  styleUrls: ['./directories.page.scss'],
  standalone: true,
  imports: [
    CommonModule,
    IonHeader,
    IonContent,
    IonIcon,
    BookmarksDropdownComponent,
    FormsModule,
    TranslocoDirective,
    BookmarkItemComponent,
  ],
  providers: [
    DirectoryService,
    BookmarksService
  ]
})
export class DirectoriesPage {
  public editModeS = inject(EditModeService);
  private loadingS = inject(LoadingService);
  public directoryS = inject(DirectoryService);
  public navigationS = inject(NavigationService);
  private inputS = inject(InputService);
  private MAX_LENGTH = 500;

  public crumbs = computed(() => this.directoryS.directoryInfo()?.crumbs);
  public currentItems = computed(() => this.directoryS.directoryInfo()?.contents);
  public currentItemsContainMedia = computed(() => this.directoryS.directoryInfo()?.contents.some(n => ['movie', 'tvEpisode'].includes(n.type)));
  public submitting = computed(() => this.loadingS.isLoading());
  public canPaste = computed(() => {
    if (!this.editModeS.selectedDirectory()) return false;
    return this.editModeS.selectedDirectory()!.id !== this.directoryS.directoryId!;
  });

  public bookmarks = signal<BookmarksInterface[]>([]);
  public selectedDirectoryId = signal<string | null>(null);
  public selectedDirectory = computed(() => {
    if (this.selectedDirectoryId()) {
      if (!this.directoryS.displayRootDirectory()) {
        return this.currentItems()!.find(n => n.type === 'directory' && n.id === this.selectedDirectoryId())
      }

      const x = this.directoryS.rootDirectories()?.find(n => n.idDirectory === this.selectedDirectoryId());
      if (!x) return null;

      const r: DirectoryContentItem = {
        iType: 'DirectoryContentItem',
        title: x.directory,
        type: 'directory',
        id: x.idDirectory
      };

      return r;
    }

    return null;
  });

  constructor() {
    addIcons({
      'arrow-back-outline': arrowBackOutline,
      'arrow-forward-outline': arrowForwardOutline,
      'folder-open-outline': folderOpenOutline,
      'folder': folder,
      'document-text': documentText,
      'add-outline': addOutline,
      'add-circle-outline': addCircleOutline,
      'remove-circle-outline': removeCircleOutline,
      'film-outline': filmOutline,
      'videocam-outline': videocamOutline,
      'cut-outline': cutOutline,
      'clipboard-outline': clipboardOutline,
      'list-outline': listOutline,
      'grid-outline': gridOutline
    });

    effect(() => {
      const a = this.currentItems();
      const b = this.directoryS.rootDirectories();
      this.selectedDirectoryId.set(null);
      this.bookmarks.set(this.directoryS.directoryInfo()?.bookmarks ?? []);
    });
  }

  goToDetail(item: DirectoryContentItem | GetDirectoriesMap | DirectoryItem) {
    this.navigationS.navigateToMediaDetail(item);
  }

  goToRoot() {
    this.navigationS.navigateTo('/directories');
  }

  public selectDirectory(id: string, event: Event) {
    event.stopPropagation();

    if (this.selectedDirectoryId() === id) {
      this.selectedDirectoryId.set(null);
    } else {
      this.selectedDirectoryId.set(id);
    }
  }

  public getItemIcon(item: DirectoryContentItem): string {
    if (item.type === 'directory') return 'folder';
    if (item.type === 'movie') return 'film-outline';
    return 'videocam-outline';
  }

  public isFolder(item: DirectoryContentItem) {
    return item.type === 'directory';
  }

  public isMovie(item: DirectoryContentItem) {
    return item.type === 'movie';
  }

  public isEpisode(item: DirectoryContentItem) {
    return item.type === 'tvEpisode';
  }

  public setBookmark(bookmarks: string[]) {
    this.directoryS.syncBookmarks(bookmarks);
  }

  public async addNewFolder() {
    const folderName = await this.inputS.showInput({
        titleKey: 'inputs.new_folder_title',
        placeholderKey: 'inputs.new_folder_placeholder',
        maxLength: this.MAX_LENGTH
      });

      if (folderName) {
        this.directoryS.create(folderName, this.directoryS.directoryId!)
      }
  }

  public async editFolder() {
    const selected = this.selectedDirectory();
    if (!selected) return;

    const newFolderName = await this.inputS.showInput({
      titleKey: 'inputs.edit_folder_title',
      placeholderKey: 'inputs.edit_folder_placeholder',
      initialValue: selected.title,
      maxLength: this.MAX_LENGTH
    });

    if (newFolderName) {
      this.directoryS.update(selected.id, newFolderName, this.directoryS.directoryId!);
    }
  }

  public async deleteFolder() {
    const selected = this.selectedDirectory();
    if (!selected) return;

    this.directoryS.delete(selected.id, this.directoryS.directoryId!);
  }

  public cutFolder() {
    const selected = this.selectedDirectory();
    if (!selected) return;

    this.editModeS.selectedDirectory.set(selected);
  }

  public async pasteFolder() {
    const selected = this.editModeS.selectedDirectory();
    if (!selected) return;

    await this.directoryS.update(selected.id, selected.title, this.directoryS.directoryId!);
    this.editModeS.selectedDirectory.set(null);
  }

  removeItems() {
    this.directoryS.summary();
  }

  addItems() {
    this.directoryS.addItems();
  }

  public setViewMode(mode: ViewMode): void {
    this.navigationS.viewModeDirectory.set(mode);
  }
}
