import { inject, Injectable, signal } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { firstValueFrom, Observable } from 'rxjs';
import { environment } from 'src/environments/environment';
import { LanguageService } from './language.service';
import { AlertService } from './alert.service';
import { LoadingService } from './loading.service';
import {
  AddBookmarkEntityRequest,
  BookmarkResults,
  EntityToAddBookmarkType,
  RemoveBookmarkEntityRequest
} from 'src/app/domain/models/beyond/bookmarks.model';
import { isAControlledError, Language } from '../etc';
import { Bookmark } from 'src/app/domain/models/beyond/search.model';

export type AutomaticTranslationResponse =
  | 'Success'
  | 'ModelDeprecatedOrNotFound'
  | 'ServiceUnavailable'
  | 'Error'
  | 'CantTranslateFromEn';

export type AutomaticTranslationType =
  | 'movie'
  | 'tv'
  | 'tvSeason'
  | 'tvEpisode'
  | 'tvEpisodesOfSeason'
  | 'tvEpisodesOfTv';

@Injectable({
  providedIn: 'root'
})
export class DetailService {
  private http = inject(HttpClient);
  private languageS = inject(LanguageService);
  private alertS = inject(AlertService);
  private loadingS = inject(LoadingService);

  public async syncBookmarks(
    idEntity: string,
    entityType: EntityToAddBookmarkType,
    currentBookmarks: Bookmark[],
    selectedBookmarks: Bookmark[]
  ): Promise<Bookmark[]> {
    const currentIds = new Set((currentBookmarks || []).map(b => b.idBookmark));
    const selectedIds = new Set((selectedBookmarks || []).map(b => b.idBookmark));

    const toAdd = selectedBookmarks.filter(b => !currentIds.has(b.idBookmark));
    const toRemove = (currentBookmarks || []).filter(b => !selectedIds.has(b.idBookmark));

    if (toAdd.length === 0 && toRemove.length === 0) {
      return selectedBookmarks;
    }

    this.loadingS.setLoading(true);

    try {
      const params = this.languageS.getHttpParams();

      for (const b of toAdd) {
        const payload: AddBookmarkEntityRequest = { idEntity, type: entityType };
        const res = await firstValueFrom(
          this.http.post<BookmarkResults>(
            `${environment.apiUrl}/bookmarks/${b.idBookmark}/add-to`,
            payload,
            { params }
          )
        );

        if (res !== 'Success') {
          this.alertS.showError(`alerts.BookmarkResults.${res}`);
        }
      }

      for (const b of toRemove) {
        const payload: RemoveBookmarkEntityRequest = { idEntity, type: entityType };
        const res = await firstValueFrom(
          this.http.post<BookmarkResults>(
            `${environment.apiUrl}/bookmarks/${b.idBookmark}/remove-from`,
            payload,
            { params }
          )
        );

        if (res !== 'Success') {
          this.alertS.showError(`alerts.BookmarkResults.${res}`);
        }
      }

      return selectedBookmarks;

    } catch (error) {
      if (!isAControlledError(error)) {
        this.alertS.showError('alerts.unknown_error');
        console.error('DetailService.syncBookmarks():', error);
      }
      return currentBookmarks;
    } finally {
      this.loadingS.setLoading(false);
    }
  }

  public async automaticTranslation(
    id: string,
    type: AutomaticTranslationType,
    language: Language
  ): Promise<boolean> {
    try {
      const params = new HttpParams()
        .set('id', id)
        .set('type', type)
        .set('language', language);

      const response = await firstValueFrom(
        this.http.post<AutomaticTranslationResponse>(`${environment.apiUrl}/media/automatic-translation`, null, { params })
      );

      if (response !== 'Success') {
        this.alertS.showError(`alerts.automaticTranslation.${response}`);
        return false;
      }

      return true;
    } catch (error) {
      if (!isAControlledError(error)) {
        this.alertS.showError('alerts.unknown_error');
        console.error('DetailService.automaticTranslation():', error);
      }

      return false;
    }
  }
}
