import { inject, Injectable, Injector, OnDestroy, signal, untracked, EffectRef, DestroyRef, effect, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ActivatedRoute } from '@angular/router';
import { toSignal, takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { firstValueFrom } from 'rxjs';
import { TvSeriesSeasonPayload } from 'src/app/domain/models/beyond/season.model';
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
export class SeasonService implements OnDestroy {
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

  public season = signal<TvSeriesSeasonPayload | null>(null);

  private coreEffectRef?: EffectRef;

  public isTranslating = computed(() => this.signalRS.isTranslating());

  constructor() {
    this.coreEffectRef = effect(() => {
      const params = this.paramsSignal();
      const lang = this.currentLanguage();
      const id = params?.get('id');

      if (id && lang) {
        untracked(() => {
          this.getTvSeasonDetail(id);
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

  public async getTvSeasonDetail(idTvSerieSeason: string) {
    const params = this.languageS.getHttpParams();
    this.setLoading(true);

    try {
      const response = await firstValueFrom(
        this.http.get<GetDetailPayload<TvSeriesSeasonPayload>>(`${environment.apiUrl}/media/tv-season/${idTvSerieSeason}`, { params }).pipe(
          takeUntilDestroyed(this.destroyRef)
        )
      );

      if (response.result === 'Success') {
        this.season.set(response.payload ?? null);
        return;
      }

      this.season.set(null);
      this.alertS.showError(`alerts.detailsResults.${response.result}`);
    } catch (error: any) {
      if (!isAControlledError(error)) {
        this.season.set(null);
        this.alertS.showError('alerts.unknown_error');
        console.error('SeasonService.getTvSeasonDetail():', error);
      }
    } finally {
      this.setLoading(false);
    }
  }

  public async toggleBookmark(selectedBookmarks: Bookmark[]): Promise<void> {
    const currentSeason = this.season();
    if (!currentSeason) return;

    const updatedBookmarks = await this.detailS.syncBookmarks(
      currentSeason.idTvSerieSeason,
      'tvSeason',
      currentSeason.bookmarks ?? [],
      selectedBookmarks
    );

    this.season.set({
      ...currentSeason,
      bookmarks: updatedBookmarks
    });
  }

  private async baseTranslate(type: AutomaticTranslationType) {
    if (this.isTranslating()) return;
    const currentSeason = this.season();
    if (!currentSeason) return;
    const response = await this.detailS.automaticTranslation(currentSeason.idTvSerieSeason, type, this.currentLanguage()!);
    if (response) {
      const params = this.paramsSignal();
      const id = params?.get('id');
      if (id) {
        this.getTvSeasonDetail(id);
      }
    }
  }
  async translate() {
    await this.baseTranslate('tvSeason');
  }

  async translateEpisodes() {
    await this.baseTranslate('tvEpisodesOfSeason');
  }
}
