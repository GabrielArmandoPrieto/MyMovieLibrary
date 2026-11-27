import { Component, computed, effect, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IonContent, IonHeader, IonIcon } from '@ionic/angular/standalone';
import { addIcons } from 'ionicons';
import {
  discOutline,
  addOutline,
  addCircleOutline,
  removeCircleOutline,
  createOutline,
  listOutline,
  gridOutline,
  filmOutline,
  videocamOutline
} from 'ionicons/icons';
import { EditModeService } from 'src/app/core/services/edit-mode.service';
import { LoadingService } from 'src/app/core/services/loading.service';
import { TranslocoDirective } from '@jsverse/transloco';
import { CdService } from 'src/app/core/services/cd.service';
import { NavigationService, ViewMode } from 'src/app/core/services/navigation.service';
import { InputService } from 'src/app/core/services/input.service';
import { CDContent, GetCDsResponse } from 'src/app/domain/models/beyond/cd.model';
import { BookmarksService } from 'src/app/core/services/bookmarks.service';

@Component({
  selector: 'app-cds',
  templateUrl: './cds.page.html',
  styleUrls: ['./cds.page.scss'],
  standalone: true,
  imports: [
    CommonModule,
    IonHeader,
    IonContent,
    IonIcon,
    TranslocoDirective
  ],
  providers: [
    CdService,
    BookmarksService
  ]
})
export class CdsPage {
  public editModeS = inject(EditModeService);
  private loadingS = inject(LoadingService);
  public cdS = inject(CdService);
  public navigationS = inject(NavigationService);
  private inputS = inject(InputService);

  public isRoot = computed(() => this.cdS.cdInfo() === null);
  public currentItems = computed(() => this.cdS.cdInfo());
  public currentItemsContainMedia = computed(() =>
    this.cdS.cdInfo()?.some(n => ['movie', 'tvEpisode', 'tv'].includes(n.type)) ?? false
  );
  public submitting = computed(() => this.loadingS.isLoading());

  public selectedCdId = signal<string | null>(null);
  public selectedCd = computed(() => {
    if (this.selectedCdId() && this.isRoot()) {
      return this.cdS.rootCDs().find(n => n.idCd === this.selectedCdId()) ?? null;
    }
    return null;
  });

  constructor() {
    addIcons({
      'disc-outline': discOutline,
      'add-outline': addOutline,
      'add-circle-outline': addCircleOutline,
      'remove-circle-outline': removeCircleOutline,
      'create-outline': createOutline,
      'list-outline': listOutline,
      'grid-outline': gridOutline,
      'film-outline': filmOutline,
      'videocam-outline': videocamOutline
    });

    effect(() => {
      this.currentItems();
      this.cdS.rootCDs();
      this.selectedCdId.set(null);
    });
  }

  public goToDetail(item: CDContent | GetCDsResponse) {
    this.navigationS.navigateToMediaDetail(item);
  }

  public goToRoot() {
    this.navigationS.navigateTo('/cds');
  }

  public selectCd(id: string, event: Event) {
    event.stopPropagation();
    if (this.selectedCdId() === id) {
      this.selectedCdId.set(null);
    } else {
      this.selectedCdId.set(id);
    }
  }

  public getItemIcon(item: CDContent): string {
    if (item.type === 'movie') return 'film-outline';
    return 'videocam-outline';
  }

  public isMovie(item: CDContent) {
    return item.type === 'movie';
  }

  public isEpisode(item: CDContent) {
    return item.type === 'tvEpisode';
  }

  public async addCd() {
    const titleStr = await this.inputS.showInput({
      titleKey: 'inputs.new_cd_title',
      placeholderKey: 'inputs.new_cd_placeholder',
      maxLength: 10
    });

    if (titleStr) {
      const letter = titleStr.charAt(0);
      const number = parseInt(titleStr.substring(1), 10);
      if (letter && !isNaN(number)) {
        this.cdS.create(letter, number);
      }
    }
  }

  public async editCd() {
    const cdToEdit = this.isRoot() ? this.selectedCd() : this.cdS.cd();
    if (!cdToEdit) return;

    const newTitleStr = await this.inputS.showInput({
      titleKey: 'inputs.edit_cd_title',
      placeholderKey: 'inputs.edit_cd_placeholder',
      initialValue: cdToEdit.title,
      maxLength: 10
    });

    if (newTitleStr) {
      const letter = newTitleStr.charAt(0);
      const number = parseInt(newTitleStr.substring(1), 10);
      if (letter && !isNaN(number)) {
        this.cdS.update(letter, number);
      }
    }
  }

  public deleteSelectedCd() {
    if (!this.selectedCdId()) return;
    this.cdS.delete(this.selectedCdId());
  }

  public deleteCurrentCd() {
    this.cdS.delete();
  }

  public removeItems() {
    this.cdS.summary();
  }

  public addItems() {
    this.cdS.addItems();
  }

  public setViewMode(mode: ViewMode): void {
    this.navigationS.viewModeCD.set(mode);
  }
}
