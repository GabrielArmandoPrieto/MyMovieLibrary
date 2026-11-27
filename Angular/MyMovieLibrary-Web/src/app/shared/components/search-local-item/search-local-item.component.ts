import { Component, Input, Output, EventEmitter, inject, OnChanges, SimpleChanges, computed, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { IonIcon, IonButton, IonBadge } from '@ionic/angular/standalone';
import { TranslocoDirective, TranslocoPipe } from '@jsverse/transloco';
import { addIcons } from 'ionicons';
import {
  folderOutline,
  discOutline,
  bookmarkOutline,
  bookmark,
  filmOutline,
  tvOutline,
  openOutline,
  personOutline,
  closeOutline
} from 'ionicons/icons';
import { SearchResultsModel } from 'src/app/domain/models/beyond/search.model';
import { SearchService } from 'src/app/core/services/search.service';
import { EditModeService } from 'src/app/core/services/edit-mode.service';
import { LoadingService } from 'src/app/core/services/loading.service';
import { NavigationService } from 'src/app/core/services/navigation.service';
import { LanguageService } from 'src/app/core/services/language.service';

export type ItemType = 'search' | 'summary' | 'add-media-to';

@Component({
  selector: 'app-search-local-item',
  standalone: true,
  imports: [CommonModule, FormsModule, IonIcon, IonButton, IonBadge, TranslocoDirective, TranslocoPipe],
  templateUrl: './search-local-item.component.html',
  styleUrls: ['./search-local-item.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class SearchLocalItemComponent {
  @Input({ required: true }) item!: SearchResultsModel;
  @Input() type: ItemType = 'search';
  @Output() itemSelected = new EventEmitter<SearchResultsModel>();

  private searchS = inject(SearchService, { optional: true });
  public editModeS = inject(EditModeService);
  private loadingS = inject(LoadingService);
  private navigationS = inject(NavigationService);

  public canUpdateTitle = computed(() => {
    if (this.type !== 'search') { return false; }
    return this.editModeS.isOnEditMode()
      && this.item.mediaType !== 'castAndCrew'
      && (this.searchS && this.searchS.currentLanguage() !== 'en');
  });
  public submitting = computed(() => this.loadingS.isLoading());

  public hasImageError = false;

  constructor() {
    addIcons({
      'folder-outline': folderOutline,
      'disc-outline': discOutline,
      'bookmark-outline': bookmarkOutline,
      'bookmark': bookmark,
      'film-outline': filmOutline,
      'tv-outline': tvOutline,
      'open-outline': openOutline,
      'close-outline': closeOutline,
      'person-outline': personOutline
    });
  }

  public onImgError(): void {
    this.hasImageError = true;
  }

  get editedTitle() {
    return this.item.updateFields?.title || '';
  }
  set editedTitle(value: string) {
    if (this.item.updateFields) {
      this.item.updateFields.title = value;
    }
  }

  get titlePlaceholder() {
    return this.item.updateFields?.titlePlaceholder;
  }

  get fallbackIcon(): string {
    const type = this.item?.mediaType?.toLowerCase();

    switch (type) {
      case 'movie':
        return 'film-outline';

      case 'castandcrew':
      case 'cast_crew':
      case 'person':
        return 'person-outline';

      case 'tv':
      case 'tvseries':
      case 'tvseason':
      case 'season':
      case 'tvepisode':
      case 'episode':
      default:
        return 'tv-outline';
    }
  }

  get isMovie(): boolean {
    return this.item?.mediaType?.toLowerCase() === 'movie';
  }

  get releaseYear(): string | null {
    if (!this.item?.releaseDate) return null;
    return new Date(this.item.releaseDate).getFullYear().toString();
  }

  get hasSeason(): boolean {
    return this.item?.season !== null && this.item?.season !== undefined;
  }

  get hasEpisode(): boolean {
    return this.item?.episode !== null && this.item?.episode !== undefined;
  }

  get hasBookmarks(): boolean {
    return (this.item?.bookmarks?.length ?? 0) > 0;
  }

  get bookmarksCount(): number {
    return this.item?.bookmarks?.length ?? 0;
  }

  get translocoMediaType(): string {
    return `commons.media_types.${this.item?.mediaType}`;
  }

  get isEditMode() {
    return this.item.updateFields;
  }

  get displayDetailButton() {
    return !this.isEditMode && this.type === 'search';
  }

  get displayRemoveButton() {
    return this.type === 'summary';
  }

  get displayAddButton() {
    return this.type === 'add-media-to';
  }

  get canGoToDetail() {
    return !this.displayRemoveButton && !this.displayAddButton;
  }

  requestUpdateFields() {
    this.searchS?.requestUpdateFieldsFrom(this.item);
  }

  onCancel() {
    this.searchS?.removeUpdateFieldFrom(this.item);
  }

  onSubmit() {
    this.searchS?.updateTitleFrom(this.item);
  }

  onViewDetails() {
    if (!this.canGoToDetail) { return; }
    this.navigationS.navigateToMediaDetail(this.item);
  }

  onItemSelected() {
    this.itemSelected.emit(this.item);
  }

  goToDirectory() {
    if (!this.canGoToDetail) { return; }
    this.navigationS.navigateToDirectory(this.item.idDirectory);
  }

  goToCd() {
    if (!this.canGoToDetail) { return; }
    this.navigationS.navigateToCd(this.item.idCd);
  }

  goToSerieDetail() {
    if (!this.canGoToDetail) { return; }
    this.navigationS.navigateToSeries(this.item.idSerie);
  }

  goToSeasonDetail() {
    if (!this.canGoToDetail) { return; }
    this.navigationS.navigateToSeason(this.item.idSeason);
  }
}
