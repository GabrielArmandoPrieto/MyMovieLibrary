import { inject, Injectable, Injector, OnDestroy, signal, untracked, EffectRef, DestroyRef, effect, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ActivatedRoute } from '@angular/router';
import { toSignal, takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { firstValueFrom } from 'rxjs';
import { SeriesPayload } from 'src/app/domain/models/beyond/series.model';
import { GetDetailPayload } from 'src/app/domain/models/beyond/base-detail';
import { Bookmark } from 'src/app/domain/models/beyond/search.model';
import { environment } from 'src/environments/environment';
import { LanguageService } from './language.service';
import { LoadingService } from './loading.service';
import { AlertService } from './alert.service';
import { AutomaticTranslationType, DetailService } from './detail.service';
import { isAControlledError } from '../etc';
import { TranslationSignalRService } from './translation-signal-r.service';

@Injectable()
export class SeriesService implements OnDestroy {
  private http = inject(HttpClient);
  private languageS = inject(LanguageService);
  private loadingS = inject(LoadingService);
  private alertS = inject(AlertService);
  private detailS = inject(DetailService);
  private route = inject(ActivatedRoute);
  private injector = inject(Injector);
  private destroyRef = inject(DestroyRef);
  private signalRS = inject(TranslationSignalRService);

  private paramsSignal = toSignal(this.route.paramMap, { injector: this.injector });
  public currentLanguage = toSignal(this.languageS.currentLang$, { injector: this.injector });

  public series = signal<SeriesPayload | null>(null);

  public isTranslating = computed(() => this.signalRS.isTranslating());

  private coreEffectRef?: EffectRef;

  constructor() {
    this.coreEffectRef = effect(() => {
      const params = this.paramsSignal();
      const lang = this.currentLanguage();
      const id = params?.get('id');

      if (id && lang) {
        untracked(() => {
          this.getTvSerieDetail(id);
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

  public async getTvSerieDetail(idTvSerie: string) {
    const params = this.languageS.getHttpParams();
    this.setLoading(true);

    try {
      const response = await firstValueFrom(
        this.http.get<GetDetailPayload<SeriesPayload>>(`${environment.apiUrl}/media/tv/${idTvSerie}`, { params }).pipe(
          takeUntilDestroyed(this.destroyRef)
        )
      );

      if (response.result === 'Success') {
        this.series.set(response.payload ?? null);
        return;
      }

      this.series.set(null);
      this.alertS.showError(`alerts.detailsResults.${response.result}`);
    } catch (error: any) {
      if (!isAControlledError(error)) {
        this.series.set(null);
        this.alertS.showError('alerts.unknown_error');
        console.error('SeriesService.getTvSerieDetail():', error);
      }
    } finally {
      this.setLoading(false);
    }
  }

  public async toggleBookmark(selectedBookmarks: Bookmark[]): Promise<void> {
    const currentSeries = this.series();
    if (!currentSeries) return;

    const updatedBookmarks = await this.detailS.syncBookmarks(
      currentSeries.idTvSerie,
      'tv',
      currentSeries.bookmarks ?? [],
      selectedBookmarks
    );

    this.series.set({
      ...currentSeries,
      bookmarks: updatedBookmarks
    });
  }

  public async downloadEpisodeGuide(): Promise<void> {
    const currentSeries = this.series();
    if (!currentSeries?.idTvSerie) return;
    const idTvSerie = currentSeries.idTvSerie;
    const seriesTitle = currentSeries.title;

    const params = this.languageS.getHttpParams();
    this.setLoading(true);

    try {
      const blob = await firstValueFrom(
        this.http.get(`${environment.apiUrl}/media/series/${idTvSerie}/download-episode-guide`, {
          params,
          responseType: 'blob'
        }).pipe(
          takeUntilDestroyed(this.destroyRef)
        )
      );

      const url = window.URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;

      const sanitizedTitle = seriesTitle.replace(/[^a-zA-Z0-9_-]/g, '_');
      a.download = `${sanitizedTitle}_Episode_Guide_${this.languageS.getCurrentLanguage()}.txt`;

      document.body.appendChild(a);
      a.click();
      document.body.removeChild(a);
      window.URL.revokeObjectURL(url);
    } catch (error: any) {
      if (!isAControlledError(error)) {
        this.alertS.showError('alerts.unknown_error');
        console.error('SeriesService.downloadEpisodeGuide():', error);
      }
    } finally {
      this.setLoading(false);
    }
  }

  private async baseTranslate(type: AutomaticTranslationType) {
    if (this.isTranslating()) return;
    const currentSerie = this.series();
    if (!currentSerie) return;
    const response = await this.detailS.automaticTranslation(currentSerie.idTvSerie, type, this.currentLanguage()!);
    if (response) {
      const params = this.paramsSignal();
      const id = params?.get('id');
      if (id) {
        this.getTvSerieDetail(id);
      }
    }
  }
  async translate() {
    await this.baseTranslate('tv');
  }

  async translateEpisodes() {
    await this.baseTranslate('tvEpisodesOfTv');
  }
}
