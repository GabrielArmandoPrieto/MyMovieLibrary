import { Component, inject, OnDestroy, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { IonApp, IonIcon, IonRouterOutlet, IonProgressBar } from '@ionic/angular/standalone';
import { TranslocoDirective } from '@jsverse/transloco';
import { addIcons } from 'ionicons';
import {
  folderOutline,
  bookmarkOutline,
  discOutline,
  listOutline,
  searchOutline,
  create,
  createOutline
} from 'ionicons/icons';
import { EditModeService } from 'src/app/core/services/edit-mode.service';
import { LanguageService } from 'src/app/core/services/language.service';
import { LoadingService } from 'src/app/core/services/loading.service';
import { AuthService } from './core/services/auth-service';
import { CustomAlertComponent } from './shared/components/custom-alert/custom-alert.component';
import { QueueSocketService } from './core/services/queue-socket.service';
import { MediaQueueActiveTaskComponent } from './shared/components/media-queue-active-task/media-queue-active-task.component';
import { NavigationService } from './core/services/navigation.service';
import { InputModalComponent } from './shared/components/input-modal/input-modal.component';
import { SummaryModalComponent } from './shared/components/summary-modal/summary-modal.component';
import { AddMediaModalComponent } from './shared/components/add-media-modal/add-media-modal.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    CommonModule,
    IonApp,
    IonIcon,
    IonRouterOutlet,
    IonProgressBar,
    TranslocoDirective,
    CustomAlertComponent,
    MediaQueueActiveTaskComponent,
    InputModalComponent,
    SummaryModalComponent,
    AddMediaModalComponent,
  ],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent implements OnInit, OnDestroy {
  public editModeS = inject(EditModeService);
  public authS = inject(AuthService);
  public languageService = inject(LanguageService);
  public loadingService = inject(LoadingService);
  private queueSocketS = inject(QueueSocketService);
  private navigationS = inject(NavigationService);
  public router = inject(Router);

  private lastMobileTapTime = 0;

  constructor() {
    addIcons({
      'folder-outline': folderOutline,
      'bookmark-outline': bookmarkOutline,
      'disc-outline': discOutline,
      'list-outline': listOutline,
      'search-outline': searchOutline,
      'create': create,
      'create-outline': createOutline
    });
  }

  ngOnInit(): void {
    this.queueSocketS.startConnection();
  }

  ngOnDestroy(): void {
    this.queueSocketS.stopConnection();
  }

  get userName(): string {
    return this.authS.currentUser?.username || '';
  }

  public toggleEditMode(): void {
    if (!this.authS.isAuthenticated) return;
    this.editModeS.toggle();
  }

  public handleMobileTap(): void {
    if (!this.authS.isAuthenticated) return;

    const currentTime = new Date().getTime();
    const tapLength = currentTime - this.lastMobileTapTime;

    if (tapLength < 300 && tapLength > 0) {
      this.toggleEditMode();
      this.lastMobileTapTime = 0;
    } else {
      this.lastMobileTapTime = currentTime;
    }
  }

  public navigateTo(url: string, e: Event) {
    e.preventDefault();
    this.navigationS.navigateTo(url);
  }

  public navigateToLastDirectoryVisited(e: Event) {
    e.preventDefault();
    this.navigationS.navigateToLastDirectoryVisited();
  }

  public navigateToLastCDVisited(e: Event) {
    e.preventDefault();
    this.navigationS.navigateToLastCdVisited();
  }
}
