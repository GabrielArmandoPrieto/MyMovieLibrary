import { Component, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { IonicModule } from '@ionic/angular';
import { TranslocoModule } from '@jsverse/transloco';
import { SeriesService } from 'src/app/core/services/series.service';
import { EditModeService } from 'src/app/core/services/edit-mode.service';
import { NavigationService } from 'src/app/core/services/navigation.service';
import { LanguageService } from 'src/app/core/services/language.service';
import { BookmarksService } from 'src/app/core/services/bookmarks.service';
import { MediaCastCrewComponent } from 'src/app/shared/components/media-cast-crew/media-cast-crew.component';
import { MediaFullCastComponent } from 'src/app/shared/components/media-full-cast/media-full-cast.component';
import { BookmarksDropdownComponent } from 'src/app/shared/components/bookmarks-dropdown/bookmarks-dropdown.component';
import { BookmarkItemComponent } from 'src/app/shared/components/bookmark-item/bookmark-item.component';
import { TvSeasonBasicPayload } from 'src/app/domain/models/beyond/series.model';
import { Bookmark } from 'src/app/domain/models/beyond/search.model';
import { addIcons } from 'ionicons';
import { discOutline, folderOutline, filmOutline, tvOutline, downloadOutline, languageOutline } from 'ionicons/icons';

@Component({
  selector: 'app-series',
  templateUrl: './series.page.html',
  styleUrls: ['./series.page.scss'],
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    IonicModule,
    TranslocoModule,
    MediaCastCrewComponent,
    MediaFullCastComponent,
    BookmarksDropdownComponent,
    BookmarkItemComponent,
  ],
  providers: [
    SeriesService,
    BookmarksService
  ]
})
export class SeriesPage {
  public seriesS = inject(SeriesService);
  public editModeS = inject(EditModeService);
  public languageS = inject(LanguageService);
  private navigationS = inject(NavigationService);

  public showFullCast = signal<boolean>(false);

  public series = computed(() => this.seriesS.series());
  public isOnEditMode = computed(() => this.editModeS.isOnEditMode());
  public isTranslating = computed(() => this.seriesS.isTranslating());

  public releaseYear = computed(() => {
    const date = this.series()?.firstAirDate;
    return date ? new Date(date).getFullYear() : '';
  });

  constructor() {
    addIcons({
      'folder-outline': folderOutline,
      'disc-outline': discOutline,
      'film-outline': filmOutline,
      'tv-outline': tvOutline,
      'download-outline': downloadOutline,
      'language-outline': languageOutline,
    });
  }

  public toggleFullCast(show: boolean): void {
    this.showFullCast.set(show);
  }

  public onSeasonClick(season: TvSeasonBasicPayload): void {
    if (season.idTvSerieSeason) {
      this.navigationS.navigateToSeason(season.idTvSerieSeason);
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
    await this.seriesS.toggleBookmark(selectedBookmarks);
  }

  public onImgError(event: Event): void {
    const target = event.target as HTMLImageElement;
    if (target) {
      target.style.display = 'none';
    }
  }

  public async onDownloadEpisodeGuide(): Promise<void> {
    await this.seriesS.downloadEpisodeGuide();
  }

  public onTranslate(): void {
    this.seriesS.translate();
  }

  public onTranslateEpisodes(): void {
    this.seriesS.translateEpisodes();
  }
}
