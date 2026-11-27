import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { CrawlMediaTypes } from 'src/app/domain/models/beyond/search.model';
import { EnqueueMediaRequest, EnqueueMediaResult } from 'src/app/domain/models/core/enqueue-media.model';
import { environment } from 'src/environments/environment';
import { AlertService } from './alert.service';
import { LoadingService } from './loading.service';

@Injectable({
  providedIn: 'root',
})
export class EnqueueMediaService {
  private http = inject(HttpClient);
  private alertS = inject(AlertService);
  private loadingS = inject(LoadingService);
  private setLoading = (value: boolean) => this.loadingS.setLoading(value);

  public async enqueueMedia(mediaId: string, mediaType: CrawlMediaTypes) {
    this.setLoading(true);
    const payload: EnqueueMediaRequest = {
      mediaId,
      mediaType
    };

    try {
      const response = await firstValueFrom(
        this.http.post<EnqueueMediaResult>(`${environment.apiUrl}/media/enqueue`, payload)
      );

      if (response !== 'Success') {
        this.alertS.showError(`alerts.enqueue.${response}`);
        return;
      }
    }
    catch(error) {
      this.alertS.showError('alerts.unknown_error');
      console.error('EnqueueMediaService.enqueueMedia()', payload);
      throw error;
    }
    finally {
      this.setLoading(false);
    }
  }
}
