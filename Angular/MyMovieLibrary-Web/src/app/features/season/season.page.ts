import { AfterViewInit, Component, computed, inject, OnDestroy, signal, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { IonContent, IonicModule } from '@ionic/angular';
import { TranslocoModule } from '@jsverse/transloco';
import { SeasonService } from 'src/app/core/services/season.service';
import { EditModeService } from 'src/app/core/services/edit-mode.service';
import { NavigationService } from 'src/app/core/services/navigation.service';
import { LanguageService } from 'src/app/core/services/language.service';
import { BookmarksService } from 'src/app/core/services/bookmarks.service';
import { BookmarksDropdownComponent } from 'src/app/shared/components/bookmarks-dropdown/bookmarks-dropdown.component';
import { BookmarkItemComponent } from 'src/app/shared/components/bookmark-item/bookmark-item.component';
import { TvSeriesEpisodeBasicPayload } from 'src/app/domain/models/beyond/season.model';
import { Bookmark } from 'src/app/domain/models/beyond/search.model';
import { addIcons } from 'ionicons';
import { discOutline, folderOutline, filmOutline, tvOutline, languageOutline, arrowUpOutline, bookmarkOutline, bookmark } from 'ionicons/icons';

@Component({
  selector: 'app-season',
  templateUrl: './season.page.html',
  styleUrls: ['./season.page.scss'],
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    IonicModule,
    TranslocoModule,
    BookmarksDropdownComponent,
    BookmarkItemComponent
  ],
  providers: [
    SeasonService,
    BookmarksService
  ]
})
export class SeasonPage implements AfterViewInit, OnDestroy {
  @ViewChild(IonContent) content?: IonContent;

  public seasonS = inject(SeasonService);
  public editModeS = inject(EditModeService);
  public languageS = inject(LanguageService);
  private navigationS = inject(NavigationService);

  public showScrollTop = signal<boolean>(false);

  public season = computed(() => this.seasonS.season());
  public isOnEditMode = computed(() => this.editModeS.isOnEditMode());
  public isTranslating = computed(() => this.seasonS.isTranslating());

  private scrollElement?: HTMLElement;
  private scrollListener?: () => void;

  constructor() {
    addIcons({
      'folder-outline': folderOutline,
      'disc-outline': discOutline,
      'film-outline': filmOutline,
      'tv-outline': tvOutline,
      'language-outline': languageOutline,
      'arrow-up-outline': arrowUpOutline,
      'bookmark': bookmark
    });
  }

async ngAfterViewInit(): Promise<void> {
    if (this.content) {
      this.scrollElement = await this.content.getScrollElement();
      this.scrollListener = () => {
        const scrollTop = this.scrollElement?.scrollTop ?? 0;
        this.showScrollTop.set(scrollTop > 300);
      };
      this.scrollElement!.addEventListener('scroll', this.scrollListener);
    }
  }

  ngOnDestroy(): void {
    if (this.scrollElement && this.scrollListener) {
      this.scrollElement.removeEventListener('scroll', this.scrollListener);
    }
  }

  public onEpisodeClick(episode: TvSeriesEpisodeBasicPayload): void {
    if (episode.idTvSerieEpisode) {
      this.navigationS.navigateToEpisode(episode.idTvSerieEpisode);
    }
  }

  public onNavigateToSeries(idTvSerie: string): void {
    if (idTvSerie) {
      this.navigationS.navigateToSeries(idTvSerie);
    }
  }

  public onNavigateToDirectory(idDirectory: string): void {
    if (idDirectory) {
      this.navigationS.navigateToDirectory(idDirectory);
    }
  }

  public onNavigateToCd(idCd: string): void {
    if (idCd) {
      this.navigationS.navigateToCd(idCd);
    }
  }

  public async onBookmarksChanged(selectedBookmarks: Bookmark[]): Promise<void> {
    await this.seasonS.toggleBookmark(selectedBookmarks);
  }

  public onImgError(event: Event): void {
    const target = event.target as HTMLImageElement;
    if (target) {
      target.style.display = 'none';
    }
  }

  public onTranslate(): void {
    this.seasonS.translate();
  }

  public onTranslateEpisodes(): void {
    this.seasonS.translateEpisodes();
  }

  public scrollToTop(): void {
    this.content?.scrollToTop(400);
  }
}
