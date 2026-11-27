import { Component, computed, effect, Host, inject, Injector, input, output, untracked } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TranslocoDirective, TranslocoPipe } from '@jsverse/transloco';
import { BookmarksDropdownComponent } from '../bookmarks-dropdown/bookmarks-dropdown.component';
import { MediaType, RenderType, SEARCH_RENDER_TYPE_TOKEN, SearchScopeType, SearchService } from 'src/app/core/services/search.service';
import { BookmarksInterface } from 'src/app/domain/models/beyond/bookmarks.model';
import { LoadingService } from 'src/app/core/services/loading.service';
import { SearchLocalItemComponent } from '../search-local-item/search-local-item.component';
import { CrawlMediaTypes, SearchCrawlItemModel, SearchResultsModel } from 'src/app/domain/models/beyond/search.model';
import { IonContent, IonFab, IonFabButton, IonIcon, IonInfiniteScroll, IonInfiniteScrollContent } from '@ionic/angular/standalone';
import { EditModeService } from 'src/app/core/services/edit-mode.service';
import { AuthService } from 'src/app/core/services/auth-service';
import { toSignal } from '@angular/core/rxjs-interop';
import { AlertService } from 'src/app/core/services/alert.service';
import { addIcons } from 'ionicons';
import { arrowUpOutline } from 'ionicons/icons';
import { SearchCrawlItemComponent } from '../search-crawl-item/search-crawl-item.component';
import { NavigationService } from 'src/app/core/services/navigation.service';
import { BookmarksService } from 'src/app/core/services/bookmarks.service';

export type SearchModeType = 'default' | 'add-to-folder-cd';

export interface SearchScopeOption {
  id: SearchScopeType;
  labelKey: string;
  visible: () => boolean;
}

export interface MediaTypeOption {
  id: MediaType;
  labelKey: string;
  visible: () => boolean;
}

export interface CrawlMediaTypeOption {
  id: CrawlMediaTypes;
  labelKey: string;
}

export interface SearchFilterPayload {
  query: string;
  scope: SearchScopeType;
  mediaTypes: MediaType[];
}

@Component({
  selector: 'app-search-core',
  templateUrl: './search-core.component.html',
  styleUrl: './search-core.component.scss',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    TranslocoDirective,
    TranslocoPipe,
    BookmarksDropdownComponent,
    SearchLocalItemComponent,
    SearchCrawlItemComponent,
    IonInfiniteScroll,
    IonInfiniteScrollContent,
    IonFab,
    IonFabButton,
    IonIcon
  ],
  providers: [
    SearchService,
    BookmarksService
  ]
})
export class SearchCoreComponent {
  public renderType = input<RenderType>('search-home');

  private content = inject(IonContent, { optional: true });
  public searchS = inject(SearchService);
  private loadingS = inject(LoadingService);
  public editModeS = inject(EditModeService);
  private authS = inject(AuthService);
  private injector = inject(Injector);
  private alertS = inject(AlertService);
  private navigationS = inject(NavigationService);

  public currentUser = toSignal(this.authS.currentUser$, { injector: this.injector });

  public searchSubmitted = output<SearchFilterPayload>();
  public itemSelected = output<SearchResultsModel>();
  public openDirectory = output<string>();

  public computedRenderType = computed(() => this.renderType());
  public queryInput = computed(() => this.searchS.query());
  public submitting = computed(() => this.loadingS.isLoading());
  public searchScope = computed(() => {
    if (this.searchS.searchScope() === 'crawl' && this.currentUser()?.role !== 'Admin') {
      return 'library';
    }

    return this.searchS.searchScope();
  });
  public bookmarks = computed(() => this.searchS.bookmarks());
  public isCrawl = computed(() => this.searchScope() === 'crawl');
  public isBookmark = computed(() => this.searchScope() === 'bookmarks');
  public selectedMediaTypes = computed(() => this.searchS.selectedMediaTypes());
  public infiniteScrollDisabled = computed(() => !this.searchS.canRequestMoreRecords() || this.loadingS.isLoading());
  public displayAnchorTo = computed(() => (this.searchS.searchScope() === 'crawl' && this.searchS.localItemsToCrawl().length > 3) ||
    (this.searchScope() !== 'crawl' && this.searchS.localItems().length > 3));
  public getItemType = computed(() => {
    const type = this.renderType();
    if (type === 'search-home') return 'search';
    return 'add-media-to'
  });

  // Signals computados para renderizado en HTML
  public searchResults = computed<SearchResultsModel[]>(() => this.searchS.localItems() ?? []);
  public searchCrawlResults = computed<SearchCrawlItemModel[]>(() => this.searchS.localItemsToCrawl() ?? []);
  public hasResults = computed<boolean>(() => this.searchResults().length > 0);
  public isLocalScope = computed<boolean>(() => !this.isCrawl() && this.hasResults());

  public isSubmitDisable = computed(() => {
    if (this.loadingS.isLoading()) { return true; }
    if (this.isBookmark()) return !(this.bookmarks()?.length);
    return !this.queryInput().trim();
  });

  public readonly scopeOptions: SearchScopeOption[] = [
    { id: 'crawl', labelKey: 'scope_crawl', visible: () => this.currentUser()?.role === 'Admin' },
    { id: 'library', labelKey: 'scope_library', visible: () => true },
    { id: 'bookmarks', labelKey: 'scope_bookmarks', visible: () => true }
  ];

  public readonly mediaTypeOptions: MediaTypeOption[] = [
    { id: 'all', labelKey: 'media_all', visible: () => true },
    { id: 'movie', labelKey: 'media_movie', visible: () => true },
    { id: 'tv', labelKey: 'media_tv_series', visible: () => true },
    { id: 'tvSeason', labelKey: 'media_tv_season', visible: () => true },
    { id: 'tvEpisode', labelKey: 'media_tv_episode', visible: () => true },
    { id: 'castAndCrew', labelKey: 'media_cast_crew', visible: () => this.renderType() === 'search-home' }
  ];

  public readonly mediaTypeToCrawlOptions: CrawlMediaTypeOption[] = [
    { id: 'NotSet', labelKey: 'media_all' },
    { id: 'movie', labelKey: 'media_movie' },
    { id: 'tv', labelKey: 'media_tv_series' },
    { id: 'person', labelKey: 'media_cast_crew' }
  ];

  constructor() {
    addIcons({ arrowUpOutline });
    effect(() => {
      const type = this.renderType();
      untracked(() => {
        this.searchS.setRenderTypeAndInit(type);
      })
    });
  }

  public onQueryInput(event: Event): void {
    const value = (event.target as HTMLInputElement).value;
    this.setQuery(value);
  }

  public toggleMediaType(typeId: MediaType): void {
    const current = this.selectedMediaTypes();

    if (typeId === 'all') {
      this.setMediaType(['all']);
      return;
    }

    let updated = current.filter(id => id !== 'all');

    if (updated.includes(typeId)) {
      updated = updated.filter(id => id !== typeId);
    } else {
      updated.push(typeId);
    }

    if (updated.length === 0) {
      this.setMediaType(['all']);
    } else {
      this.setMediaType(updated);
    }
  }

  public isMediaTypeSelected(typeId: MediaType): boolean {
    return this.selectedMediaTypes().includes(typeId);
  }

  public onSearch(event: Event): void {
    event.preventDefault();
    if (this.isSubmitDisable()) { return; }

    const executeSearch = () => {
      this.searchS.query.set(this.queryInput().trim());
      this.searchS.search();
    };

    if (this.searchS.itemsWithUpdatableFields()) {
      this.alertS.show({
        type: 'confirm',
        translocoTitle: 'alerts.edit_mode.search_change_title',
        translocoMessage: 'alerts.edit_mode.search_change_message',
        onConfirm: executeSearch
      });

      return;
    }

    executeSearch();
  }

  public clearSearch(): void {
    this.setQuery('');
    this.searchS.query.set('');
  }

  public setScope(scope: SearchScopeType): void {
    this.searchS.searchScope.set(scope);
  }

  public setMediaType(mediaType: MediaType[]) {
    this.searchS.selectedMediaTypes.set(mediaType);
  }

  public setBookmark(bookmarks: BookmarksInterface[]) {
    this.searchS.bookmarks.set(bookmarks);
  }

  public setQuery(value: string) {
    this.searchS.query.set(value);
  }

  public onViewDetails(item: SearchResultsModel): void {
    this.itemSelected.emit(item);
  }

  public onOpenDirectory(idDirectory: string): void {
    this.openDirectory.emit(idDirectory);
  }

  public loadMore(ev: any) {
    ev.target.complete();
    this.searchS.loadMore();
  }

  getUpdatableFields() {
    this.searchS.requestUpdatableFields();
  }

  onCancelUpdatableFields() {
    this.searchS.clearUpdatableFields();
  }

  onUpdateAllTitles() {
    this.searchS.updateTitlesFrom();
  }

  scrollToTop(): void {
    if (this.content) {
      this.content.scrollToTop(500);
    } else {
      window.scrollTo({ top: 0, behavior: 'smooth' });
    }
  }

  public isCrawlMediaTypeSelected(typeId: CrawlMediaTypes): boolean {
    return this.searchS.selectedCrawlMediaType() === typeId;
  }

  public setCrawlMediaType(typeId: CrawlMediaTypes): void {
    this.searchS.selectedCrawlMediaType.set(typeId);
  }

  public async onItemSelected(item: SearchResultsModel) {
    if (this.renderType() !== 'search-home') {
      const summaryAddCallback = this.navigationS.summaryAddCallback();
      if (summaryAddCallback) {
        await summaryAddCallback(item);
      }
    }
  }
}
