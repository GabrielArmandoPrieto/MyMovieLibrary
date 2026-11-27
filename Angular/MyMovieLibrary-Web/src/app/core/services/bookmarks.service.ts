import { HttpClient, HttpParams } from '@angular/common/http';
import { DestroyRef, effect, EffectRef, inject, Injectable, Injector, OnDestroy, signal, untracked } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { firstValueFrom } from 'rxjs';
import {
  BookmarkCreateResponse,
  BookmarkResults,
  BookmarksModel,
  CreateUpdateBookmarkRequest
} from 'src/app/domain/models/beyond/bookmarks.model';
import { environment } from 'src/environments/environment';
import { isAControlledError } from '../etc';
import { AlertInfo, AlertService } from './alert.service';
import { LanguageService } from './language.service';
import { LoadingService } from './loading.service';

@Injectable()
export class BookmarksService implements OnDestroy {
  private http = inject(HttpClient);
  private destroyRef = inject(DestroyRef);
  private languageS = inject(LanguageService);
  private loadingS = inject(LoadingService);
  private alertS = inject(AlertService);
  private injector = inject(Injector);

  public currentLanguage = toSignal(this.languageS.currentLang$);
  public loading = signal<boolean>(false);
  public items = signal<BookmarksModel[]>([]);

  private coreEffect?: EffectRef;

  constructor() {
    this.coreEffect = effect(() => {
      const lang = this.currentLanguage();

      if (lang) {
        untracked(() => {
          this.getAllItems();
        });
      }
    });
  }

  ngOnDestroy(): void {
    this.coreEffect?.destroy();
  }

  private setLoading(value: boolean) {
    this.loading.set(value);
    this.loadingS.setLoading(value);
  }

  async getAllItems(criteria?: string) {
    let params = this.languageS.getHttpParams();
    if (criteria) {
      params = params.set('criteria', criteria);
    }

    try {
      this.setLoading(true);
      const response = await firstValueFrom(
        this.http.get<BookmarksModel[]>(`${environment.apiUrl}/bookmarks/select`, { params }).pipe(
          takeUntilDestroyed(this.destroyRef)
        )
      );

      this.items.set(response ?? []);
    }
    catch (error: any) {
      if (isAControlledError(error)) {
        return;
      }

      this.items.set([]);
      this.alertS.showError('alerts.unknown_error');
      console.error('BookmarksService.getAllItems():', error);
      throw error;
    }
    finally {
      this.setLoading(false);
    }
  }

  public async create(bookmark: string, notes?: string | null) {
    const payload: CreateUpdateBookmarkRequest = { bookmark, notes };
    const params = new HttpParams().set('language', this.currentLanguage() ?? 'en');

    this.setLoading(true);
    try {
      const response = await firstValueFrom(
        this.http.post<BookmarkCreateResponse>(`${environment.apiUrl}/bookmarks`, payload, { params })
      );

      if (response.result === 'Success') {
        await this.getAllItems();
        return response.entity;
      }

      this.alertS.showError(`alerts.BookmarkResults.${response.result}`);
      return null;
    }
    catch (error: any) {
      if (isAControlledError(error)) {
        return null;
      }

      this.alertS.showError('alerts.BookmarkResults.Error');
      console.error('BookmarksService.create():', { bookmark, notes, error });
      throw error;
    }
    finally {
      this.setLoading(false);
    }
  }

  public async update(idBookmark: string, bookmark: string, notes?: string | null) {
    const payload: CreateUpdateBookmarkRequest = { bookmark, notes };
    const params = new HttpParams().set('language', this.currentLanguage() ?? 'en');

    this.setLoading(true);
    try {
      const response = await firstValueFrom(
        this.http.put<BookmarkResults>(`${environment.apiUrl}/bookmarks/${idBookmark}`, payload, { params })
      );

      if (response === 'Success') {
        await this.getAllItems();
        return true;
      }

      this.alertS.showError(`alerts.BookmarkResults.${response}`);
      return false;
    }
    catch (error: any) {
      if (isAControlledError(error)) {
        return false;
      }

      this.alertS.showError('alerts.BookmarkResults.Error');
      console.error('BookmarksService.update():', { idBookmark, bookmark, notes, error });
      throw error;
    }
    finally {
      this.setLoading(false);
    }
  }

  public async delete(idBookmark: string, callback: () => void, confirmation = false) {
    let params = new HttpParams();
    if (confirmation) {
      params = params.set('confirmation', true);
    }

    this.setLoading(true);
    try {
      const response = await firstValueFrom(
        this.http.delete<BookmarkResults>(`${environment.apiUrl}/bookmarks/${idBookmark}`, { params })
      );

      if (response === 'Success') {
        await this.getAllItems();
        callback();
        return;
      }
      else if (response === 'NeedsConfirmation') {
        const alertInfo: AlertInfo = {
          type: 'confirm',
          translocoTitle: 'alerts.BookmarkResults.NeedsConfirmation_title',
          translocoMessage: 'alerts.BookmarkResults.NeedsConfirmation',
          onConfirm: () => this.delete(idBookmark, callback, true)
        };

        this.alertS.show(alertInfo);
        return;
      }

      this.alertS.showError(`alerts.BookmarkResults.${response}`);
      return false;
    }
    catch (error: any) {
      if (isAControlledError(error)) {
        return false;
      }

      this.alertS.showError('alerts.BookmarkResults.Error');
      console.error('BookmarksService.delete():', { idBookmark, confirmation, error });
      throw error;
    }
    finally {
      this.setLoading(false);
    }
  }
}
