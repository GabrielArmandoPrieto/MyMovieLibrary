import { Component, inject, computed, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IonModal, IonHeader, IonToolbar, IonTitle, IonButtons, IonButton, IonIcon, IonContent } from '@ionic/angular/standalone';
import { TranslocoDirective, TranslocoPipe } from '@jsverse/transloco';
import { addIcons } from 'ionicons';
import { closeOutline } from 'ionicons/icons';
import { NavigationService } from 'src/app/core/services/navigation.service';
import { SearchCoreComponent } from 'src/app/shared/components/search-core/search-core.component';
import { SearchResultsModel } from 'src/app/domain/models/beyond/search.model';
import { RenderType } from 'src/app/core/services/search.service';

@Component({
  selector: 'app-add-media-modal',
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
    SearchCoreComponent
  ],
  templateUrl: './add-media-modal.component.html',
  styleUrls: ['./add-media-modal.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AddMediaModalComponent {
  public navigationS = inject(NavigationService);

  public isOpen = computed(() => !!this.navigationS.summaryAddCallback());
  public translocoTitle = computed(() => this.navigationS.summaryType() === 'directory' ? 'directory.add_media_title' : 'cd.add_media_title');
  public renderType = computed<RenderType>(() => this.navigationS.summaryType() === 'directory' ? 'search-directories' : 'search-cds');

  constructor() {
    addIcons({ 'close-outline': closeOutline });
  }

  public closeModal(): void {
    this.navigationS.clearSummary();
  }

  public async onAddMedia(item: SearchResultsModel): Promise<void> {
    const addHandler = this.navigationS.summaryAddCallback();
    if (addHandler) {
      await addHandler(item);
    }
  }
}
