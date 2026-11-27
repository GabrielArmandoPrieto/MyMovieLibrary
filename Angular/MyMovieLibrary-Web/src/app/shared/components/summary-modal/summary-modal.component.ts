import { Component, inject, computed, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IonModal, IonHeader, IonToolbar, IonTitle, IonButtons, IonButton, IonIcon, IonContent } from '@ionic/angular/standalone';
import { TranslocoDirective, TranslocoPipe } from '@jsverse/transloco';
import { addIcons } from 'ionicons';
import { closeOutline } from 'ionicons/icons';
import { NavigationService } from 'src/app/core/services/navigation.service';
import { SearchLocalItemComponent } from 'src/app/shared/components/search-local-item/search-local-item.component';
import { SearchResultsModel } from 'src/app/domain/models/beyond/search.model';

@Component({
  selector: 'app-summary-modal',
  standalone: true,
  imports: [
    CommonModule,
    IonModal,
    IonHeader,
    IonToolbar,
    IonTitle,
    IonButtons,
    IonButton,
    IonIcon,
    IonContent,
    TranslocoDirective,
    SearchLocalItemComponent
  ],
  templateUrl: './summary-modal.component.html',
  styleUrls: ['./summary-modal.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class SummaryModalComponent {
  public navigationS = inject(NavigationService);

  public isOpen = computed(() => this.navigationS.summaryItems().length > 0);
  public translocoTitle = computed(() => this.navigationS.summaryType() === 'directory' ? 'directory.summary_title' : 'cd.summary_title');

  constructor() {
    addIcons({ 'close-outline': closeOutline });
  }

  public closeModal(): void {
    this.navigationS.clearSummary();
  }

  public async onRemoveItem(item: SearchResultsModel): Promise<void> {
    const removeHandler = this.navigationS.summaryRemoveCallback();
    if (removeHandler) {
      await removeHandler(item);
    }
  }
}
