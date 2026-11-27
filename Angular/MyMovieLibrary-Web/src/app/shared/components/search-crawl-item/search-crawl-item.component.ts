import { Component, input, output, signal, computed, ChangeDetectionStrategy, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IonIcon } from '@ionic/angular/standalone';
import { addIcons } from 'ionicons';
import { filmOutline, tvOutline, personOutline, imageOutline, openOutline, downloadOutline } from 'ionicons/icons';
import { TranslocoDirective } from '@jsverse/transloco';
import { SearchCrawlItemModel } from 'src/app/domain/models/beyond/search.model';
import { NavigationService } from 'src/app/core/services/navigation.service';
import { EnqueueMediaService } from 'src/app/core/services/enqueue-media.service';
import { LoadingService } from 'src/app/core/services/loading.service';

@Component({
  selector: 'app-search-crawl-item',
  standalone: true,
  imports: [CommonModule, IonIcon, TranslocoDirective],
  templateUrl: './search-crawl-item.component.html',
  styleUrls: ['./search-crawl-item.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class SearchCrawlItemComponent {
  private navigationS = inject(NavigationService);
  private enqueueS = inject(EnqueueMediaService);
  private loadingS = inject(LoadingService);

  public item = input.required<SearchCrawlItemModel>();
  public hasImageError = signal<boolean>(false);

  public year = computed(() => {
    const dateStr = this.item().releaseDate;
    if (!dateStr) return null;
    const yearStr = dateStr.substring(0, 4);
    return !isNaN(Number(yearStr)) ? yearStr : null;
  });
  public canCrawl = computed(() => !['NotSet'].includes(this.item().mediaType));
  public submitting = computed(() => this.loadingS.isLoading());

  constructor() {
    addIcons({
      'film-outline': filmOutline,
      'tv-outline': tvOutline,
      'person-outline': personOutline,
      'image-outline': imageOutline,
      'open-outline': openOutline,
      'download-outline': downloadOutline,
    });
  }

  public onImageError(): void {
    this.hasImageError.set(true);
  }

  public onCrawl(): void {
    this.enqueueS.enqueueMedia(this.item().id, this.item().mediaType);
  }

  public onDetail(): void {
    if (this.item().idItemOnDB) {
      this.navigationS.navigateToMediaDetail(this.item());
    }
    else if (this.item().providerUrl) {
      window.open(this.item().providerUrl! , '_blank');
    }
  }
}
