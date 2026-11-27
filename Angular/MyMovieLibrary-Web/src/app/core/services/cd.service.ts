import { DestroyRef, effect, EffectRef, inject, Injectable, Injector, OnDestroy, signal, untracked } from '@angular/core';
import { CacheHandler, CacheViews, CacheViewService, VariableRef } from './cache-view.service';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute } from '@angular/router';
import { Subscription, firstValueFrom, forkJoin, map } from 'rxjs';
import { environment } from 'src/environments/environment';
import { isAControlledError } from '../etc';
import { AlertInfo, AlertService } from './alert.service';
import { LanguageService } from './language.service';
import { LoadingService } from './loading.service';
import { NavigationService } from './navigation.service';
import { CDContent, CDResults, CreateUpdateCdRequest, EntitiesToAddCd, EntityAddRemoveToCdResponse, EntityToAddCDType, GetCDsResponse } from 'src/app/domain/models/beyond/cd.model';
import { HttpClient, HttpParams } from '@angular/common/http';
import { SearchPayloadModel, SearchResultsModel, SearchResultsModelType } from 'src/app/domain/models/beyond/search.model';

@Injectable()
export class CdService implements OnDestroy {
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

  public cdInfo = signal<CDContent[] | null>(null);
  private isInitialized = signal(false);
  private currentLanguage = toSignal(this.languageS.currentLang$, { injector: this.injector });
  public cd = signal<GetCDsResponse | null>(null);
  public rootCDs = signal<GetCDsResponse[]>([]);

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
      });
    }, { injector: this.injector });

    this.viewModeEffect = effect(() => {
      const ready = this.isInitialized();
      const viewMode = this.navigationS.viewModeCD();
      if (!ready) {
        return;
      }

      untracked(() => {
        this.cacheParameters.cache();
      });
    }, { injector: this.injector });
    this.initCache();
  }

  ngOnDestroy(): void {
    this.coreEffect?.destroy();
    this.viewModeEffect?.destroy();
    this.subscription?.unsubscribe();
  }

  get cdId() {
    return this.paramsSignal()?.get('id');
  }

  private async initCache() {
    this.cacheParameters = this.cacheViewS.init(CacheViews.cds, {
      pointers: [
        new VariableRef(
          () => this.navigationS.viewModeCD(),
          (value: any) => this.navigationS.viewModeCD.set(value)
        ),
      ]
    });

    await this.cacheViewS.waitUntilReady();
    this.isInitialized.set(true);
  }

  public async getContents(parentId?: string | null) {
    let params = this.languageS.getHttpParams();
    this.setLoading(true);

    try {
      if (parentId) {
        const { contents, cd } = await firstValueFrom(
          forkJoin({
            contents: this.http.get<CDContent[]>(`${environment.apiUrl}/cds/${parentId}/contents`, { params }),
            cd: this.http.get<GetCDsResponse[]>(`${environment.apiUrl}/cds?id=${parentId}`)
          }).pipe(
            map(({ contents, cd }) => ({
              contents: contents.map(n => ({ ...n, iType: 'CDContent' as typeof CDContent })),
              cd: { ...cd[0], iType: 'GetCDsResponse' as typeof GetCDsResponse }
            })),
            takeUntilDestroyed(this.destroyRef)
          )
        );

        this.cdInfo.set(contents);
        this.cd.set(cd);
        this.rootCDs.set([]);
        return;
      }

      {
        const response = await firstValueFrom(
          this.http.get<GetCDsResponse[]>(`${environment.apiUrl}/cds`).pipe(
            map(r => r.map(item => ({ ...item, iType: 'GetCDsResponse' as typeof GetCDsResponse }))),
            takeUntilDestroyed(this.destroyRef)
          )
        );

        this.rootCDs.set(response);
        this.cdInfo.set(null);
        this.cd.set(null);
      }
    }
    catch (error: any) {
      if (isAControlledError(error)) {
        return;
      }

      this.cdInfo.set(null);
      this.cd.set(null);
      this.rootCDs.set([]);
      this.alertS.showError('alerts.unknown_error');
      console.error('CdService.getContents()', parentId);
      throw error;
    }
    finally {
      this.setLoading(false);
    }

    return null;
  }

  public async create(letter: string, number: number) {
    const payload: CreateUpdateCdRequest = {
      letter,
      number
    };

    this.setLoading(true);
    try {
      const response = await firstValueFrom(this.http.post<CDResults>(`${environment.apiUrl}/cds`, payload));

      if (response === 'Success') {
        const currentId = this.cdId;
        if (!currentId) {
          await this.getContents(null);
        } else {
          await this.getContents(currentId);
        }
        return;
      }

      this.alertS.showError(`alerts.CDResults.${response}`);
    }
    catch (error) {
      if (isAControlledError(error)) {
        return;
      }

      this.alertS.showError('alerts.CDResults.Error');
      console.error('CdService.create()', { letter, number });
    }
    finally {
      this.setLoading(false);
    }
  }

  public async update(letter: string, number: number) {
    const cdId = this.cdId;
    const payload: CreateUpdateCdRequest = {
      letter,
      number
    };

    this.setLoading(true);
    try {
      const response = await firstValueFrom(this.http.put<CDResults>(`${environment.apiUrl}/cds/${cdId}`, payload));

      if (response === 'Success') {
        this.getContents(this.cdId);
        return;
      }

      this.alertS.showError(`alerts.CDResults.${response}`);
    }
    catch (error) {
      if (isAControlledError(error)) {
        return;
      }

      this.alertS.showError('alerts.CDResults.Error');
      console.error('CdService.update()', { letter, number });
    }
    finally {
      this.setLoading(false);
    }
  }

  public async delete(cdId = this.cdId, confirmation = false) {
    let params = new HttpParams();
    if (!cdId) {
      this.alertS.showError('alerts.CDResults.Error');
      return;
    }

    if (confirmation) {
      params = params.set('confirmation', true);
    }
    this.setLoading(true);
    try {
      const response = await firstValueFrom(this.http.delete<CDResults>(`${environment.apiUrl}/cds/${cdId}`, { params }));

      if (response === 'Success') {
        this.cd.set(null);
        this.cdInfo.set(null);
        this.navigationS.navigateToCd();
        await this.getContents(null);
        return;
      }
      else if (response === 'NeedsConfirmation') {
        const alertInfo: AlertInfo = {
          type: 'confirm',
          translocoTitle: 'alerts.CDResults.NeedsConfirmation_title',
          translocoMessage: 'alerts.CDResults.NeedsConfirmation',
          onConfirm: () => this.delete(cdId, true)
        };

        this.alertS.show(alertInfo);
        return;
      }

      this.alertS.showError(`alerts.CDResults.${response}`);
    }
    catch (error) {
      if (isAControlledError(error)) {
        return;
      }

      this.alertS.showError('alerts.CDResults.Error');
      console.error('CdService.delete()', { cdId, confirmation });
    }
    finally {
      this.setLoading(false);
    }
  }

  public async summary() {
    const cdId = this.cdId;
    const removeItem = async (item: SearchResultsModel) => {
      this.setLoading(true);
      const payload: EntitiesToAddCd[] = [{
        type: item.mediaType as EntityToAddCDType,
        idEntity: item.id
      }];

      try {
        const response = await firstValueFrom(
          this.http.post<EntityAddRemoveToCdResponse>(`${environment.apiUrl}/cds/${cdId}/remove-entities?language=${this.currentLanguage()}`, payload).pipe(
            map(r => {
              return { ...r, cdContents: !r.cdContents ? null : r.cdContents.map(n => ({ ...n, iType: 'CDContent' as typeof CDContent })) };
            }),
            takeUntilDestroyed(this.destroyRef)
          ));

        if (response.result === 'Success') {
          this.cdInfo.update(info => {
            return [...(response.cdContents ?? [])];
          });

          this.navigationS.summaryItems.update(arr => [...arr.filter(n => !(n.id === item.id && n.mediaType === item.mediaType))]);
          return;
        }

        this.alertS.showError(`alerts.CDResults.${response.result}`);
      }
      catch (error) {
        if (isAControlledError(error)) {
          return;
        }

        this.alertS.showError('alerts.CDResults.Error');
        console.error('CdService.summary.removeItem()', JSON.stringify(item));
      }
      finally {
        this.setLoading(false);
      }
    };

    this.setLoading(true);
    try {
      const response = await firstValueFrom(
        this.http.get<SearchPayloadModel>(`${environment.apiUrl}/cds/${cdId}/summary?language=${this.currentLanguage()}`).pipe(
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

      this.navigationS.summaryType.set('cd');
      this.navigationS.summaryItems.set(response.payload ?? []);
      this.navigationS.summaryRemoveCallback.set(removeItem);
    }
    catch (error) {
      if (isAControlledError(error)) {
        return;
      }

      this.alertS.showError('alerts.CDResults.Error');
      console.error('DirectoryService.summary()', { cdId });
    }
    finally {
      this.setLoading(false);
    }
  }

  public addItems() {
    const cdId = this.cdId;
    const handler = async (item: SearchResultsModel) => {
      this.setLoading(true);
      const payload: EntitiesToAddCd = {
        type: item.mediaType as EntityToAddCDType,
        idEntity: item.id
      };

      try {
        const response = await firstValueFrom(
          this.http.post<EntityAddRemoveToCdResponse>(`${environment.apiUrl}/cds/${cdId}/add-entity?language=${this.currentLanguage()}`, payload).pipe(
            map(r => {
              return { ...r, cdContents: !r.cdContents ? null : r.cdContents.map(n => ({ ...n, iType: 'CDContent' as typeof CDContent })) };
            }),
            takeUntilDestroyed(this.destroyRef)
          ));

        if (response.result === 'Success') {
          this.cdInfo.update(info => {
            return [...(response.cdContents ?? [])];
          });
          return;
        }

        this.alertS.showError(`alerts.CDResults.${response.result}`);
      }
      catch (error) {
        if (isAControlledError(error)) {
          return;
        }

        this.alertS.showError('alerts.CDResults.Error');
        console.error('CdService.summary.removeItem()', JSON.stringify(item));
      }
      finally {
        this.setLoading(false);
      }
    };

    this.navigationS.summaryType.set('cd');
    this.navigationS.summaryAddCallback.set(handler);
  }
}
