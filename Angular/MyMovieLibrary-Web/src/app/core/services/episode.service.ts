import { inject, Injectable, Injector, OnDestroy, signal, untracked, EffectRef, DestroyRef, effect, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ActivatedRoute } from '@angular/router';
import { toSignal, takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { firstValueFrom } from 'rxjs';
import { TvSeriesEpisodeDetailPayload } from 'src/app/domain/models/beyond/episode.model';
import { GetDetailPayload } from 'src/app/domain/models/beyond/base-detail';
import { Bookmark } from 'src/app/domain/models/beyond/search.model';
import { environment } from 'src/environments/environment';
import { LanguageService } from './language.service';
import { LoadingService } from './loading.service';
import { AlertService } from './alert.service';
import { DetailService } from './detail.service';
import { isAControlledError } from '../etc';
import { TranslationSignalRService } from './translation-signal-r.service';

@Injectable()
export class EpisodeService implements OnDestroy {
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

  public episode = signal<TvSeriesEpisodeDetailPayload | null>(null);

  public isTranslating = computed(() => this.signalRS.isTranslating());

  private coreEffectRef?: EffectRef;

  constructor() {
    this.coreEffectRef = effect(() => {
      const params = this.paramsSignal();
      const lang = this.currentLanguage();
      const id = params?.get('id');

      if (id && lang) {
        untracked(() => {
          this.getTvEpisodeDetail(id);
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

  public async getTvEpisodeDetail(idTvSerieEpisode: string) {
    const params = this.languageS.getHttpParams();
    this.setLoading(true);

    try {
      const response = await firstValueFrom(
        this.http.get<GetDetailPayload<TvSeriesEpisodeDetailPayload>>(`${environment.apiUrl}/media/tv-episode/${idTvSerieEpisode}`, { params }).pipe(
          takeUntilDestroyed(this.destroyRef)
        )
      );

      if (response.result === 'Success') {
        this.episode.set(response.payload ?? null);
        return;
      }

      this.episode.set(null);
      this.alertS.showError(`alerts.detailsResults.${response.result}`);
    } catch (error: any) {
      if (!isAControlledError(error)) {
        this.episode.set(null);
        this.alertS.showError('alerts.unknown_error');
        console.error('EpisodeService.getTvEpisodeDetail():', error);
      }
    } finally {
      this.setLoading(false);
    }
  }

  public async toggleBookmark(selectedBookmarks: Bookmark[]): Promise<void> {
    const currentEpisode = this.episode();
    if (!currentEpisode) return;

    const updatedBookmarks = await this.detailS.syncBookmarks(
      currentEpisode.idTvSerieEpisode,
      'tvEpisode',
      currentEpisode.bookmarks ?? [],
      selectedBookmarks
    );

    this.episode.set({
      ...currentEpisode,
      bookmarks: updatedBookmarks
    });
  }

  async translate() {
    if (this.isTranslating()) return;
    const currentEpisode = this.episode();
    if (!currentEpisode) return;
    const response = await this.detailS.automaticTranslation(currentEpisode.idTvSerieEpisode, 'tvEpisode', this.currentLanguage()!);
    if (response) {
      const params = this.paramsSignal();
      const id = params?.get('id');
      if (id) {
        this.getTvEpisodeDetail(id);
      }
    }
  }
}
