import { computed, DestroyRef, effect, EffectRef, inject, Injectable, Injector, OnDestroy, OnInit, signal, untracked } from '@angular/core';
import { LanguageService } from './language.service';
import { LoadingService } from './loading.service';
import { isAControlledError } from '../etc';
import { AlertInfo, AlertService } from './alert.service';
import { ActivatedRoute } from '@angular/router';
import { firstValueFrom, map, Subscription } from 'rxjs';
import { AddRemoveBookmarkRequest, DirectoryContent, DirectoryContentItem, DirectoryCreateRequest, DirectoryCreateResponse, DirectoryItem, DirectoryResults, DirectoryUpdateRequest, EntitiesToAddDirectory, EntityAddRemoveToDirectoryResponse, EntityToAddDirectoryType, GetDirectoriesMap } from 'src/app/domain/models/beyond/directory.model';
import { environment } from 'src/environments/environment';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { HttpClient } from '@angular/common/http';
import { SearchPayloadModel, SearchResultsModel, SearchResultsModelType } from 'src/app/domain/models/beyond/search.model';
import { NavigationService } from './navigation.service';
import { CacheHandler, CacheViews, CacheViewService, VariableRef } from './cache-view.service';
import { BookmarksInterface } from 'src/app/domain/models/beyond/bookmarks.model';

@Injectable()
export class DirectoryService implements OnDestroy {
  private languageS = inject(LanguageService);
  private loadingS = inject(LoadingService);
  private alertS = inject(AlertService);
  private http = inject(HttpClient);
  private destroyRef = inject(DestroyRef);
  private injector = inject(Injector);
  private route = inject(ActivatedRoute);
  private paramsSignal = toSignal(this.route.paramMap, { injector: this.injector });
  private navigationS = inject(NavigationService);
  private cacheViewS = inject(CacheViewService);

  public directoryInfo = signal<DirectoryContent | null>(null);
  public rootDirectories = signal<GetDirectoriesMap[] | null>(null);
  private isInitialized = signal(false);
  private currentLanguage = toSignal(this.languageS.currentLang$, { injector: this.injector });

  public displayRootDirectory = computed(() => this.rootDirectories() !== null);
  public hideComponent = computed(() => !this.displayRootDirectory() && this.directoryInfo() === null);

  private setLoading = (value: boolean) => this.loadingS.setLoading(value);
  private coreEffect?: EffectRef;
  private viewModeEffect?: EffectRef;
  private subscription?: Subscription;

  private cacheParameters!: CacheHandler;

  constructor() {
    this.coreEffect = effect(() => {
      const ready = this.isInitialized();
      const lang = this.currentLanguage();
      const params = this.paramsSignal();
      if (!ready) {
        return;
      }

      const id = params?.get('id');

      untracked(() => {
        this.getContents(id);
      })
    }, { injector: this.injector });

    this.viewModeEffect = effect(() => {
      const ready = this.isInitialized();
      const viewMode = this.navigationS.viewModeDirectory();
      if (!ready) {
        return;
      }

      untracked(() => {
        this.cacheParameters.cache();
      })
    }, { injector: this.injector })
    this.initCache();
  }

  ngOnDestroy(): void {
    this.coreEffect?.destroy();
    this.viewModeEffect?.destroy();
    this.subscription?.unsubscribe();
  }

  get directoryId() {
    return this.paramsSignal()!.get('id');
  }

  private async initCache() {
    this.cacheParameters = this.cacheViewS.init(CacheViews.directories, {
      pointers: [
        new VariableRef(
          () => this.navigationS.viewModeDirectory(),
          (value: any) => this.navigationS.viewModeDirectory.set(value)
        ),
      ]
    });

    await this.cacheViewS.waitUntilReady();
    this.isInitialized.set(true);
  }

  public async getContents(parentId?: string | null) {
    let params = this.languageS.getHttpParams();
    if (parentId) {
      params = params.set('id', parentId);
    }
    this.setLoading(true);

    try {
      if (parentId) {
        const response = await firstValueFrom(
          this.http.get<DirectoryContent>(`${environment.apiUrl}/directories/${parentId}/contents`, { params }).pipe(
            map(r => {
              return { ...r, crumbs: r.crumbs.map(n => ({ ...n, iType: 'DirectoryItem' as typeof DirectoryItem })), contents: r.contents.map(n => ({ ...n, iType: 'DirectoryContentItem' as typeof DirectoryContentItem })) }
            }),
            takeUntilDestroyed(this.destroyRef)
          )
        );

        this.directoryInfo.set(response);
        this.rootDirectories.set(null);
        return;
      }

      {
        const response = await firstValueFrom(
          this.http.get<GetDirectoriesMap[]>(`${environment.apiUrl}/directories`).pipe(
            map(r => r.map(item => ({ ...item, iType: 'GetDirectoriesMap' as typeof GetDirectoriesMap }))),
            takeUntilDestroyed(this.destroyRef)
          )
        );

        this.rootDirectories.set(response);
        this.directoryInfo.set(null);
      }
    }
    catch(error: any) {
      if (isAControlledError(error)) {
        return;
      }

      this.directoryInfo.set(null);
      this.rootDirectories.set(null);
      this.alertS.showError('alerts.unknown_error');
      console.error('DirectoryService.getContents()', parentId);
      throw error;
    }
    finally {
      this.setLoading(false);
    }

    return null;
  }

  public async create(directory: string, parentId?: string) {
    const payload: DirectoryCreateRequest = {
      directory,
      parentId
    };

    this.setLoading(true);
    try {
      const response = await firstValueFrom(this.http.post<DirectoryCreateResponse>(`${environment.apiUrl}/directories`, payload));

      if (response.result === 'Success') {
        this.getContents(parentId);
        return;
      }

      this.alertS.showError(`alerts.DirectoryResults.${response.result}`);
    }
    catch(error) {
      if (isAControlledError(error)) {
        return;
      }

      this.alertS.showError('alerts.DirectoryResults.Error');
      console.error('DirectoryService.create()', { directory, parentId });
    }
    finally {
      this.setLoading(false);
    }
  }

  public async update(directoryId: string, directory: string, parentId?: string) {
    const payload: DirectoryUpdateRequest = {
      directory,
      parentId
    };

    this.setLoading(true);
    try {
      const response = await firstValueFrom(this.http.put<DirectoryResults>(`${environment.apiUrl}/directories/${directoryId}`, payload));

      if (response === 'Success') {
        this.getContents(parentId);
        return;
      }

      this.alertS.showError(`alerts.DirectoryResults.${response}`);
    }
    catch(error) {
      if (isAControlledError(error)) {
        return;
      }

      this.alertS.showError('alerts.DirectoryResults.Error');
      console.error('DirectoryService.update()', { directoryId, directory, parentId });
    }
    finally {
      this.setLoading(false);
    }
  }

  public async delete(directoryId: string, parentId: string, confirmation = false, ) {
    const finishProcess = async () => {
      this.setLoading(true);
      try {
        const response = await firstValueFrom(this.http.delete<DirectoryResults>(`${environment.apiUrl}/directories/${directoryId}?confirmation=${confirmation}`));

        if (response === 'Success') {
          this.getContents(parentId);
          return;
        }
        else if (response === 'NeedsConfirmation') {
          const alertInfo: AlertInfo = {
            type: 'confirm',
            translocoTitle: 'alerts.DirectoryResults.NeedsConfirmation_title',
            translocoMessage: 'alerts.DirectoryResults.NeedsConfirmation',
            onConfirm: () => this.delete(directoryId, parentId, true)
          };

          this.alertS.show(alertInfo);
          return;
        }

        this.alertS.showError(`alerts.DirectoryResults.${response}`);
      }
      catch(error) {
        if (isAControlledError(error)) {
          return;
        }

        this.alertS.showError('alerts.DirectoryResults.Error');
        console.error('DirectoryService.delete()', { directoryId, confirmation, parentId });
      }
      finally {
        this.setLoading(false);
      }
    };

    if (!confirmation) {
      this.alertS.show({
        type: 'confirm',
        translocoTitle: 'directory.delete_confirm_title',
        translocoMessage: 'directory.delete_confirm_message',
        onConfirm: finishProcess
      });
      return;
    }

    finishProcess();
  }

  public async syncBookmarks(selectedBookmarks: BookmarksInterface[] | string[]) {
    const currentDir = this.directoryInfo();
    const dirId = this.directoryId;

    if (!currentDir || !dirId) return;

    // Normalizamos la entrada a un arreglo de IDs string
    const selectedBookmarkIds = (selectedBookmarks || []).map(b =>
      typeof b === 'object' && b !== null ? b.idBookmark : b
    );

    const previousBookmarks = currentDir.bookmarks || [];
    const previousIds = new Set(previousBookmarks.map(b => b.idBookmark));
    const selectedIds = new Set(selectedBookmarkIds);
    const toAddIds = selectedBookmarkIds.filter(id => !previousIds.has(id));
    const toRemoveIds = previousBookmarks
      .map(b => b.idBookmark)
      .filter(id => !selectedIds.has(id));

    if (toAddIds.length === 0 && toRemoveIds.length === 0) return;

    this.setLoading(true);

    const payload: AddRemoveBookmarkRequest = {
      type: 'directory',
      idEntity: dirId
    };

    try {
      const requests: Promise<any>[] = [];
      toAddIds.forEach(idBookmark => {
        const req = firstValueFrom(
          this.http.post(`${environment.apiUrl}/Bookmarks/${idBookmark}/add-to`, payload)
        );
        requests.push(req);
      });

      toRemoveIds.forEach(idBookmark => {
        const req = firstValueFrom(
          this.http.post(`${environment.apiUrl}/Bookmarks/${idBookmark}/remove-from`, payload)
        );
        requests.push(req);
      });

      await Promise.all(requests);
      await this.getContents(dirId);
    }
    catch (error) {
      if (isAControlledError(error)) {
        return;
      }

      this.alertS.showError('alerts.unknown_error');
      console.error('DirectoryService.syncBookmarks()', { dirId, toAddIds, toRemoveIds, error });
    }
    finally {
      this.setLoading(false);
    }
  }

  public async summary() {
    const directoryId = this.directoryId;
    const removeItem = async (item: SearchResultsModel) => {
      this.setLoading(true);
      const payload: EntitiesToAddDirectory[] = [{
        type: item.mediaType as EntityToAddDirectoryType,
        idEntity: item.id
      }];

      try {
        const response = await firstValueFrom(
          this.http.post<EntityAddRemoveToDirectoryResponse>(`${environment.apiUrl}/directories/${directoryId}/remove-entities?language=${this.currentLanguage()}`, payload).pipe(
              map(r => {
                return { ...r, directoryContents: !r.directoryContents ? null : r.directoryContents.map(n => ({ ...n, iType: 'DirectoryContentItem' as typeof DirectoryContentItem })) }
              }),
              takeUntilDestroyed(this.destroyRef)
        ));

        if (response.result === 'Success') {
          {
            this.directoryInfo.update(info => {
              return { ...info!, contents: response.directoryContents ?? [] };
            });
          }

          this.navigationS.summaryItems.update(arr => [...arr.filter(n => !(n.id === item.id && n.mediaType === item.mediaType))]);
          return;
        }

        this.alertS.showError(`alerts.DirectoryResults.${response.result}`);
      }
      catch(error) {
        if (isAControlledError(error)) {
          return;
        }

        this.alertS.showError('alerts.DirectoryResults.Error');
        console.error('DirectoryService.summary.removeItem()', JSON.stringify(item));
      }
      finally {
        this.setLoading(false);
      }
    };
    this.setLoading(true);
    try {
      const response = await firstValueFrom(
        this.http.get<SearchPayloadModel>(`${environment.apiUrl}/directories/${directoryId}/summary?language=${this.currentLanguage()}`).pipe(
            map(r => {
              const x: SearchPayloadModel = { result: r.result, payload: r.payload?.map(n => ({ ...n, iType: SearchResultsModelType as typeof SearchResultsModelType })) };
              return x;
            }),
            takeUntilDestroyed(this.destroyRef)
      ));

      if (response.result !== 'Success') {
        this.alertS.showError(`alerts.search.${response.result}`);
        return;
      }

      this.navigationS.summaryType.set('directory');
      this.navigationS.summaryItems.set(response.payload ?? []);
      this.navigationS.summaryRemoveCallback.set(removeItem);
    }
    catch(error) {
      if (isAControlledError(error)) {
        return;
      }

      this.alertS.showError('alerts.DirectoryResults.Error');
      console.error('DirectoryService.summary()', { directoryId });
    }
    finally {
      this.setLoading(false);
    }
  }

  public addItems() {
    const directoryId = this.directoryId;
    const handler = async (item: SearchResultsModel) => {
      this.setLoading(true);
      const payload: EntitiesToAddDirectory = {
        type: item.mediaType as EntityToAddDirectoryType,
        idEntity: item.id
      };

      try {
        const response = await firstValueFrom(
          this.http.post<EntityAddRemoveToDirectoryResponse>(`${environment.apiUrl}/directories/${directoryId}/add-entity?language=${this.currentLanguage()}`, payload).pipe(
              map(r => {
                return { ...r, directoryContents: !r.directoryContents ? null : r.directoryContents.map(n => ({ ...n, iType: 'DirectoryContentItem' as typeof DirectoryContentItem })) }
              }),
              takeUntilDestroyed(this.destroyRef)
        ));

        if (response.result === 'Success') {
          {
            this.directoryInfo.update(info => {
              return { ...info!, contents: response.directoryContents ?? [] };
            });
          }
          return;
        }

        this.alertS.showError(`alerts.DirectoryResults.${response.result}`);
      }
      catch(error) {
        if (isAControlledError(error)) {
          return;
        }

        this.alertS.showError('alerts.DirectoryResults.Error');
        console.error('DirectoryService.summary.removeItem()', JSON.stringify(item));
      }
      finally {
        this.setLoading(false);
      }
    }

    this.navigationS.summaryType.set('directory');
    this.navigationS.summaryAddCallback.set(handler);
  }
}
