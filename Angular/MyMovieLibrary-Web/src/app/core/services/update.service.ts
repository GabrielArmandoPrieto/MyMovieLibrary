import { inject, Injectable } from '@angular/core';
import { LanguageService } from './language.service';
import { SearchResultsModel } from 'src/app/domain/models/beyond/search.model';
import { BulkMediaUpdate, BulkUpdateResponse, GetMediaFieldsUpdatableItem, GetMediaFieldsUpdatablePayload, MediaUpdatableFieldsPayload, MediaUpdatableFieldsPayloadType, UpdateFieldsPayload, UpdatePayloadBase } from 'src/app/domain/models/beyond/update.model';
import { firstValueFrom, map } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { environment } from 'src/environments/environment';
import { AlertService } from './alert.service';
import { Title } from '@angular/platform-browser';

@Injectable({
  providedIn: 'root',
})
export class UpdateService {
  private http = inject(HttpClient);
  private languageS = inject(LanguageService);
  private alertS = inject(AlertService);

  public async update(item: MediaUpdatableFieldsPayload) {
    let endPoint = '';

    // TODO: Falta aplicar el otro caso, cuando el llamado venga con un objeto de tipo "detail"...
    const getPayload = (): UpdateFieldsPayload => {
      // if (item.iType === 'SearchResultsModel') {
      //   const x = item as SearchResultsModel;
      //   return {
      //     id: x.id,
      //     language: this.languageS.getCurrentLanguage(),
      //     title: x.title,
      //     overview: x.overview
      //   };
      // }
      const x = item as MediaUpdatableFieldsPayload;
      switch(x.type) {
        case 'movie': {
          endPoint = 'movie';
          break;
        }
        case 'tv': {
          endPoint = 'tv';
          break;
        }
        case 'tvSeason': {
          endPoint = 'tv-season';
          break;
        }
        case 'tvEpisode': {
          endPoint = 'tv-episode';
          break;
        }
      }

      return {
        id: x.id,
        language: this.languageS.getCurrentLanguage(),
        title: x.title,
        overview: x.overview
      };
    };

    const body = getPayload();
    const response = await firstValueFrom(
      this.http.put<UpdatePayloadBase>(`${environment.apiUrl}/media/${endPoint}/${item.id}`, body, { params: this.languageS.getHttpParams() })
    )

    if (response.result !== 'Success') {
      this.alertS.showError(`alerts.DirectoryResults.${response.result}`);
    }

    return response;
  }

  public async bulkUpdate(items: MediaUpdatableFieldsPayload[]) {
    const getPayload = () => {
      return items.map(n => ({
        idEntity: n.id,
        type: n.type,
        title: n.title,
        overview: n.overview
      } as BulkMediaUpdate));
    };

    const body = getPayload();
    const response = await firstValueFrom(
      this.http.put<BulkUpdateResponse>(`${environment.apiUrl}/media/bulk-update`, body, { params: this.languageS.getHttpParams() })
    )

    if (!response.result) {
      this.alertS.showError('alerts.DirectoryResults.bulk_update_error');
    }

    return response;
  }

  public eUpdatableFields(payload: GetMediaFieldsUpdatableItem[]) {
    return this.http.post<GetMediaFieldsUpdatablePayload>(`${environment.apiUrl}/media/updatable-fields`, payload, { params: this.languageS.getHttpParams() }).pipe(
      map(r => {
        const x: GetMediaFieldsUpdatablePayload = { result: r.result, items: r.items?.map(n => ({ ...n, iType: MediaUpdatableFieldsPayloadType as typeof MediaUpdatableFieldsPayloadType })) };
        return x;
      })
    );
  }
}
