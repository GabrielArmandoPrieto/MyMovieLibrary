import { inject, Injectable, Injector, OnDestroy, signal, untracked, EffectRef, DestroyRef, effect } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ActivatedRoute } from '@angular/router';
import { toSignal, takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { firstValueFrom, map } from 'rxjs';
import { CastAndCrewPayload, CastAndCrewTvMoviePayload } from 'src/app/domain/models/beyond/person.model';
import { GetDetailPayload } from 'src/app/domain/models/beyond/base-detail';
import { environment } from 'src/environments/environment';
import { LanguageService } from './language.service';
import { LoadingService } from './loading.service';
import { AlertService } from './alert.service';
import { isAControlledError } from '../etc';

@Injectable()
export class PersonService implements OnDestroy {
  private http = inject(HttpClient);
  private languageS = inject(LanguageService);
  private loadingS = inject(LoadingService);
  private alertS = inject(AlertService);
  private route = inject(ActivatedRoute);
  private injector = inject(Injector);
  private destroyRef = inject(DestroyRef);

  private paramsSignal = toSignal(this.route.paramMap, { injector: this.injector });
  public currentLanguage = toSignal(this.languageS.currentLang$, { injector: this.injector });

  public person = signal<CastAndCrewPayload | null>(null);

  private coreEffectRef?: EffectRef;

  constructor() {
    this.coreEffectRef = effect(() => {
      const params = this.paramsSignal();
      const lang = this.currentLanguage();
      const id = params?.get('id');

      if (id && lang) {
        untracked(() => {
          this.getPersonDetail(id);
        });
      }
    }, { injector: this.injector });
  }

  ngOnDestroy(): void {
    if (this.coreEffectRef) {
      this.coreEffectRef.destroy();
    }
  }

  private setLoading(value: boolean) {
    this.loadingS.setLoading(value);
  }

  public async getPersonDetail(idCastAndCrew: string) {
    const params = this.languageS.getHttpParams();
    this.setLoading(true);

    try {
      const response = await firstValueFrom(
        this.http.get<GetDetailPayload<CastAndCrewPayload>>(`${environment.apiUrl}/media/castandcrew/${idCastAndCrew}`, { params }).pipe(
          map(res => {
            if (res.result !== 'Success' || !res.payload) {
              return res;
            }

            const payload = res.payload;

            const mapItemsIType = (groups: any[]) =>
              (groups ?? []).map(g => ({
                key: g.key,
                items: (g.items ?? []).map((item: any) => ({
                  ...item,
                  iType: 'CastAndCrewTvMoviePayload' as typeof CastAndCrewTvMoviePayload
                }))
              }));

            return {
              ...res,
              payload: {
                ...payload,
                iType: 'CastAndCrewTvMoviePayload' as typeof CastAndCrewTvMoviePayload,
                acting: mapItemsIType(payload.acting as any[]),
                departments: mapItemsIType(payload.departments as any[])
              }
            };
          }),
          takeUntilDestroyed(this.destroyRef)
        )
      );

      if (response.result === 'Success') {
        this.person.set(response.payload ?? null);
        return;
      }

      this.person.set(null);
      this.alertS.showError(`alerts.detailsResults.${response.result}`);
    } catch (error: any) {
      if (!isAControlledError(error)) {
        this.person.set(null);
        this.alertS.showError('alerts.unknown_error');
        console.error('PersonService.getPersonDetail():', error);
      }
    } finally {
      this.setLoading(false);
    }
  }
}
