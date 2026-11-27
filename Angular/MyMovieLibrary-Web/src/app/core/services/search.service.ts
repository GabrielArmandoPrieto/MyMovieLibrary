import { computed, effect, inject, Injectable, InjectionToken, Injector, signal, untracked, EffectRef, OnDestroy, DestroyRef } from '@angular/core';
import { CacheHandler, CacheViewService, VariableRef } from './cache-view.service';
import { BookmarksInterface } from 'src/app/domain/models/beyond/bookmarks.model';
import { CrawlMediaTypes, SearchCrawlItemModel, SearchCrawlModel, SearchPayloadModel, SearchResultsModel, SearchResultsModelType } from 'src/app/domain/models/beyond/search.model';
import { LoadingService } from './loading.service';
import { firstValueFrom, map } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { environment } from 'src/environments/environment';
import { LanguageService } from './language.service';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { AlertService } from './alert.service';
import { EntityToAddDirectoryType, GetMediaFieldsUpdatableItem, GetMediaFieldsUpdatablePayload, MediaUpdatableFieldsPayload, MediaUpdatableFieldsPayloadType } from 'src/app/domain/models/beyond/update.model';
import { arrToDictionaryByFn, isAControlledError } from '../etc';
import { EditModeService } from './edit-mode.service';
import { AuthService } from './auth-service';
import { UpdateService } from './update.service';
import { N, P } from '@angular/cdk/keycodes';

export type SearchScopeType = 'crawl' | 'library' | 'bookmarks';
export type MediaType = 'all' | 'movie' | 'tv' | 'tvSeason' | 'tvEpisode' | 'castAndCrew';
export type RenderType = 'search-home' | 'search-directories' | 'search-cds';
export const SEARCH_RENDER_TYPE_TOKEN = new InjectionToken<RenderType>('SEARCH_RENDER_TYPE_TOKEN');
export type UpdateTitleMode = 'none' | 'update-button' | 'cancel-submit';

@Injectable()
export class SearchService implements OnDestroy {
  private cacheViewS = inject(CacheViewService);
  private renderType = inject(SEARCH_RENDER_TYPE_TOKEN, { optional: true }) ?? 'search-home';
  private loadingS = inject(LoadingService);
  private http = inject(HttpClient);
  private languageS = inject(LanguageService);
  private injector = inject(Injector);
  private alertS = inject(AlertService);
  private editModeS = inject(EditModeService);
  private authS = inject(AuthService);
  private updateS = inject(UpdateService);
  private destroyRef = inject(DestroyRef);

  public searchScope = signal<SearchScopeType>('library');
  public selectedMediaTypes = signal<MediaType[]>(['all']);
  public selectedCrawlMediaType = signal<CrawlMediaTypes>('NotSet');
  public bookmarks = signal<BookmarksInterface[]>([]);
  public query = signal<string>('');
  public localItems = signal<SearchResultsModel[]>([]);
  public localItemsToCrawl = signal<SearchCrawlItemModel[]>([]);
  public crawlResult = signal<SearchCrawlModel[]>([]);
  public canRequestMoreRecords = signal<boolean>(true);

  public itemsWithUpdatableFields = computed(() => this.localItems().some(n => !!n.updateFields));

  private page = signal<number>(1);
  public currentLanguage = toSignal(this.languageS.currentLang$, { injector: this.injector });
  private isInitialized = signal(false);

  private cacheParameters!: CacheHandler;
  private setLoading = (value: boolean) => this.loadingS.setLoading(value);
  private updatableFieldsFromBE: Record<string, MediaUpdatableFieldsPayload> = {};

  private editModeEffectRef!: EffectRef;
  private searchEffectRef!: EffectRef;

  private isCacheInitialized = false;

  public updateTitlesMode = computed((): UpdateTitleMode => {
    if (this.authS.isAdmin && this.currentLanguage() !== 'en' && this.editModeS.isOnEditMode()) {
      const localItems = this.localItems();
      if (localItems.length && localItems.length <= 60) {
        if (localItems.some(n => n.updateFields)) { return 'cancel-submit'; }
        return 'update-button';
      }
      else if (localItems.some(n => n.updateFields)) {
        return 'cancel-submit';
      }
    }

    return 'none';
  });

  public setRenderTypeAndInit(type: RenderType) {
    if (this.isCacheInitialized) return;

    this.renderType = type;
    this.isCacheInitialized = true;
    this.initCache();
  }

  private updatableFieldKeyFrom = (item: MediaUpdatableFieldsPayload | SearchResultsModel) => {
    switch (item.iType) {
      case 'MediaUpdatableFieldsPayload': return `${item.type}_${item.id}`;
      case 'SearchResultsModel': return `${item.mediaType}_${item.id}`;
    }
  };

  constructor() {
    this.editModeEffectRef = effect(() => {
      const onEditMode = this.editModeS.isOnEditMode();
      if (!onEditMode) {
        this.clearConfirmation();
        untracked(() => this.clearUpdatableFields());
      }
    }, { injector: this.injector });
  }

  ngOnDestroy(): void {
    if (this.editModeEffectRef) this.editModeEffectRef.destroy();
    if (this.searchEffectRef) this.searchEffectRef.destroy();
    this.updatableFieldsFromBE = {};
  }

  private async initCache() {
    this.cacheParameters = this.cacheViewS.init(this.renderType as any, {
      pointers: [
        new VariableRef(
          () => this.searchScope(),
          (value: any) => this.searchScope.set(value)
        ),
        new VariableRef(
          () => this.selectedMediaTypes(),
          (value: any) => this.selectedMediaTypes.set(value)
        ),
        new VariableRef(
          () => this.bookmarks(),
          (value: any) => this.bookmarks.set(value)
        ),
        new VariableRef(
          () => this.query(),
          (value: any) => this.query.set(value)
        ),
        new VariableRef(
          () => this.page(),
          (value: any) => this.page.set(value)
        ),
        new VariableRef(
          () => this.selectedCrawlMediaType(),
          (value: any) => this.selectedCrawlMediaType.set(value)
        )
      ]
    });

    this.searchEffectRef = effect(() => {
      const ready = this.isInitialized();
      const lang = this.currentLanguage();
      if (!ready) {
        return;
      }

      untracked(() => {
        this.clearConfirmation();
        this.search_(true);
      });
    }, { injector: this.injector });

    await this.cacheViewS.waitUntilReady();
    this.isInitialized.set(true);
  }

  async search() {
    this.page.set(0);
    this.localItems.set([]);
    this.localItemsToCrawl.set([]);
    this.updatableFieldsFromBE = {};
    if (this.searchScope() !== 'crawl') {
      return this.searchLocal_(false);
    }
    else {
      return this.searchToCrawl_(false);
    }
  }

  async loadMore() {
    return this.search_(false);
  }

  private async search_(allPages = false) {
    if (this.searchScope() !== 'crawl') {
      return this.searchLocal_(allPages);
    }

    if (allPages) { this.page.set(1); }
    return this.searchToCrawl_(allPages)
  }

  private async searchLocal_(allPages = false) {
    if (!allPages) {
      this.page.update(p => p + 1);
    }

    if (!(this.query().trim() || this.bookmarks().length)) { return; }

    this.setLoading(true);
    this.cacheParameters.cache();

    try {
      let params = this.languageS.getHttpParams();
      params = params.set('page', this.page()!);
      params = params.set('pageSize', 20);
      if (allPages) {
        params = params.set('allPages', allPages);
      }

      {
        const scope = this.searchScope();
        if (['library', 'bookmarks'].includes(scope)) {
          const selectedMediaTypes = this.selectedMediaTypes();
          if (selectedMediaTypes.length && selectedMediaTypes[0] !== 'all') {
            selectedMediaTypes.forEach(n => params = params.append('filterBy', n))
          }
          else {
            if (this.renderType !== 'search-home') {
              params = params.append('filterBy', 'movie');
              params = params.append('filterBy', 'tv');
              params = params.append('filterBy', 'tvSeason');
              params = params.append('filterBy', 'tvEpisode');
            }
          }

        }

        if (scope !== 'bookmarks') {
          if (this.query().trim()) {
            params = params.set('criteria', this.query().trim());
          }
        }
        else {
          const bookmarks = this.bookmarks();
          if (bookmarks.length) {
            bookmarks.forEach(n => params = params.append('bookmarks', n.idBookmark));
          }
        }
      }

      if (params['updates'].length) {
        const response = await firstValueFrom(
          this.http.get<SearchPayloadModel>(`${environment.apiUrl}/media/search`, { params }).pipe(
            map(r => {
              const x: SearchPayloadModel = { result: r.result, payload: r.payload?.map(n => ({ ...n, iType: SearchResultsModelType as typeof SearchResultsModelType })) };
              return x;
            }),
            takeUntilDestroyed(this.destroyRef)
          )
        );

        if (response.result !== 'Success') {
          this.alertS.showError(`alerts.search.${response.result}`);
          return;
        }

        this.canRequestMoreRecords.set(response.payload!.length > 19);
        if (!allPages) {
          this.localItems.update(items => items.concat(response.payload!));
        }
        else {
          this.localItems.set(response.payload!);
        }
      }
    }
    catch(error: any) {
      if (isAControlledError(error)) {
        return;
      }

      this.alertS.showError('alerts.unknown_error');
      console.error('SearchService.search_()', this.cacheParameters.cacheValues);
      throw error;
    }
    finally {
      this.setLoading(false);
    }
  }

  public async searchToCrawl() {
    this.page.set(0);
    this.localItemsToCrawl.set([]);
    return this.searchToCrawl_(false);
  }

  private async searchToCrawl_(allPages = false) {
    if (!allPages) {
      this.page.update(p => p + 1);
    }

    if (!(this.query().trim() || this.bookmarks().length)) { return; }

    this.setLoading(true);
    this.cacheParameters.cache();

    try {
      let params = this.languageS.getHttpParams();
      params = params.set('page', this.page()!);
      if (this.query().trim()) {
        params = params.set('query', this.query().trim());
      }

      const selectedMediaType = this.selectedCrawlMediaType();
      if (selectedMediaType !== 'NotSet') {
        params = params.append('filterBy', selectedMediaType);
      }

      if (params['updates'].length) {
        const response = await firstValueFrom(
          this.http.get<SearchCrawlModel>(`${environment.apiUrl}/media/search-to-crawl`, { params }).pipe(
            map(r => {
              const x: SearchCrawlModel = { type: r.type, items: r.items?.map(n => ({ ...n, iType: SearchCrawlItemModel as typeof SearchCrawlItemModel })) };
              return x;
            }),
            takeUntilDestroyed(this.destroyRef)
          )
        );

        if (response.type !== 'Success') {
          this.alertS.showError(`alerts.search_crawl.${response.type}`);
          return;
        }

        this.canRequestMoreRecords.set(response.items!.length > 19);
        if (!allPages) {
          this.localItemsToCrawl.update(items => items.concat(response.items!));
        }
        else {
          this.localItemsToCrawl.set(response.items!);
        }
      }
    }
    catch(error: any) {
      if (isAControlledError(error)) {
        return;
      }

      this.alertS.showError('alerts.unknown_error');
      console.error('SearchService.searchToCrawl_()', this.cacheParameters.cacheValues);
      throw error;
    }
    finally {
      this.setLoading(false);
    }
  }

  clearConfirmation() {
    this.editModeS.clearConfirmationBeforeChange();
    this.languageS.clearConfirmationBeforeChange();
  }

  private turnOnConfirmations() {
    const suffix = 'alerts.edit_mode.';
    this.editModeS.setConfirmationBeforeChange({
      translocoTitle: `${suffix}confirm_turn_off_title`,
      translocoMessage: `${suffix}confirm_turn_off_message`
    });

    this.languageS.setConfirmationBeforeChange({
      translocoTitle: `${suffix}confirm_lang_change_title`,
      translocoMessage: `${suffix}confirm_lang_change_message`
    });
  }

  public async requestUpdatableFields() {
    const items = this.localItems();
    if (this.itemsWithUpdatableFields()) { return; }
    if (!this.editModeS.isOnEditMode()) { return; }
    this.setLoading(true);

    try {
      const payload = items.filter(n => n.mediaType !== 'castAndCrew').map(n => {
        const x: GetMediaFieldsUpdatableItem = {
          id: n.id,
          type: n.mediaType as EntityToAddDirectoryType
        };

        return x;
      });

      const response = await firstValueFrom(
        this.updateS.eUpdatableFields(payload).pipe(
          takeUntilDestroyed(this.destroyRef)
        )
      );
      if (response.result !== 'Success') {
        this.alertS.showError(`alerts.updatable_fields.${response.result}`);
        return;
      }

      this.updatableFieldsFromBE = arrToDictionaryByFn(response.items!, item => {
        return this.updatableFieldKeyFrom(item);
      });

      this.localItems.update(items => {
        return items.map(n => ({
          ...n,
          updateFields: this.updatableFieldsFromBE[this.updatableFieldKeyFrom(n)]
            ? JSON.parse(JSON.stringify(this.updatableFieldsFromBE[this.updatableFieldKeyFrom(n)]))
            : null
        }));
      });

      this.turnOnConfirmations();
    }
    catch (error: any) {
      if (isAControlledError(error)) {
        return;
      }

      this.alertS.showError('alerts.unknown_error');
      console.error('SearchService.requestUpdatableFields()', error);
      throw error;
    }
    finally {
      this.setLoading(false);
    }
  }

  clearUpdatableFields() {
    this.clearConfirmation();
    this.updatableFieldsFromBE = {};
    if (this.localItems().length && this.localItems().some(n => n.updateFields)) {
      this.localItems.update(items => items.map(n => ({ ...n, updateFields: undefined })));
    }
  }

  removeUpdateFieldFrom(item: SearchResultsModel) {
    const key = this.updatableFieldKeyFrom(item);
    delete this.updatableFieldsFromBE[key];

    this.localItems.update(items => {
      return items.map(n => {
        if (n.id === item.id && n.mediaType === item.mediaType) {
          return {
            ...n,
            updateFields: undefined
          };
        }
        return n;
      });
    });

    if (!this.localItems().some(n => n.updateFields)) {
      this.clearConfirmation();
    }
  }

  async requestUpdateFieldsFrom(item: SearchResultsModel) {
    try {
      const payload = [item].map(n => {
        const x: GetMediaFieldsUpdatableItem = {
          id: n.id,
          type: n.mediaType as EntityToAddDirectoryType
        };

        return x;
      });

      const response = await firstValueFrom(
        this.http.post<GetMediaFieldsUpdatablePayload>(`${environment.apiUrl}/media/updatable-fields`, payload, { params: this.languageS.getHttpParams() }).pipe(
          map(r => {
            const x: GetMediaFieldsUpdatablePayload = {
              result: r.result,
              items: r.items?.map(n => ({ ...n, iType: MediaUpdatableFieldsPayloadType as typeof MediaUpdatableFieldsPayloadType }))
            };
            return x;
          }),
          takeUntilDestroyed(this.destroyRef)
        )
      );

      if (response.result !== 'Success') {
        this.alertS.showError(`alerts.updatable_fields.${response.result}`);
        return;
      }

      const key = this.updatableFieldKeyFrom(item);
      const itemsDict = arrToDictionaryByFn(response.items!, i => this.updatableFieldKeyFrom(i));
      this.updatableFieldsFromBE[key] = itemsDict[key];

      this.localItems.update(items => {
        return items.map(n => {
          if (n.id === item.id && n.mediaType === item.mediaType) {
            return {
              ...n,
              updateFields: JSON.parse(JSON.stringify(this.updatableFieldsFromBE[key]))
            };
          }
          return n;
        });
      });

      this.turnOnConfirmations();
    }
    catch (error: any) {
      if (isAControlledError(error)) {
        return;
      }

      this.alertS.showError('alerts.unknown_error');
      console.error('SearchService.requestUpdateFieldsFrom()', error);
      throw error;
    }
    finally {
      this.setLoading(false);
    }
  }

  async updateTitleFrom(item: SearchResultsModel) {
    this.setLoading(true);

    try {
      const u = item.updateFields!;
      const d = this.updatableFieldsFromBE[this.updatableFieldKeyFrom(item)];
      if (d && !(u.title === d.title && u.overview === d.overview)) {
        const response = await this.updateS.update(u);
        if (response.result === 'Success') {
          this.localItems.update(items => {
            return items.map(n => {
              if (n.id === item.id && n.mediaType === item.mediaType) {
                return {
                  ...n,
                  title: response.title,
                  overview: response.overview
                };
              }
              return n;
            });
          });
          this.removeUpdateFieldFrom(item);
        }
      }
      else {
        this.removeUpdateFieldFrom(item);
      }
    }
    catch (error) {
      this.alertS.showError('alerts.unknown_error');
      console.error('SearchService.updateTitleFrom()', JSON.stringify(item));
      throw error;
    }
    finally {
      this.setLoading(false);
    }
  }

  async updateTitlesFrom() {
    this.setLoading(true);
    const items = this.localItems();

    try {
      const payload = items
        .filter(item => {
          if (!item.updateFields) { return false; }
          const u = item.updateFields!;
          const d = this.updatableFieldsFromBE[this.updatableFieldKeyFrom(item)];
          return d ? !(u.title === d.title && u.overview === d.overview) : true;
        })
        .map(n => n.updateFields!);

      const removeAllUpdatable = () => {
        this.clearConfirmation();
        this.updatableFieldsFromBE = {};
        this.localItems.update(items => {
          return items.map(n => ({
            ...n,
            updateFields: undefined
          }));
        });
      };

      if (payload.length) {
        const response = await this.updateS.bulkUpdate(payload);
        if (response.result) {
          this.clearUpdatableFields();
          this.searchLocal_(true);
          return;
        }
      }
      else {
        removeAllUpdatable();
        this.setLoading(false);
      }
    }
    catch (error) {
      this.alertS.showError('alerts.unknown_error');
      this.setLoading(false);
      console.error('SearchService.updateTitlesFrom()', error);
      throw error;
    }
  }
}
