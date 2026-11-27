import { Component, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { IonicModule } from '@ionic/angular';
import { TranslocoModule } from '@jsverse/transloco';
import { EpisodeService } from 'src/app/core/services/episode.service';
import { EditModeService } from 'src/app/core/services/edit-mode.service';
import { NavigationService } from 'src/app/core/services/navigation.service';
import { LanguageService } from 'src/app/core/services/language.service';
import { BookmarksService } from 'src/app/core/services/bookmarks.service';
import { MediaCastCrewComponent } from 'src/app/shared/components/media-cast-crew/media-cast-crew.component';
import { MediaFullCastComponent } from 'src/app/shared/components/media-full-cast/media-full-cast.component';
import { BookmarksDropdownComponent } from 'src/app/shared/components/bookmarks-dropdown/bookmarks-dropdown.component';
import { BookmarkItemComponent } from 'src/app/shared/components/bookmark-item/bookmark-item.component';
import { Bookmark } from 'src/app/domain/models/beyond/search.model';
import { addIcons } from 'ionicons';
import { discOutline, folderOutline, languageOutline, tvOutline } from 'ionicons/icons';

@Component({
  selector: 'app-episode',
  templateUrl: './episode.page.html',
  styleUrls: ['./episode.page.scss'],
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    IonicModule,
    TranslocoModule,
    MediaCastCrewComponent,
    MediaFullCastComponent,
    BookmarksDropdownComponent,
    BookmarkItemComponent
  ],
  providers: [
    EpisodeService,
    BookmarksService
  ]
})
export class EpisodePage {
  public episodeS = inject(EpisodeService);
  public editModeS = inject(EditModeService);
  public languageS = inject(LanguageService);
  private navigationS = inject(NavigationService);

  public showFullCast = signal<boolean>(false);

  public episode = computed(() => this.episodeS.episode());
  public isOnEditMode = computed(() => this.editModeS.isOnEditMode());
  public isTranslating = computed(() => this.episodeS.isTranslating());

  constructor() {
    addIcons({
      'folder-outline': folderOutline,
      'disc-outline': discOutline,
      'tv-outline': tvOutline,
      'language-outline': languageOutline,
    });
  }

  public toggleFullCast(show: boolean): void {
    this.showFullCast.set(show);
  }

  public onNavigateToSeries(idTvSerie: string): void {
    if (idTvSerie) {
      this.navigationS.navigateToSeries(idTvSerie);
    }
  }

  public onNavigateToSeason(idTvSerieSeason: string): void {
    if (idTvSerieSeason) {
      this.navigationS.navigateToSeason(idTvSerieSeason);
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
    await this.episodeS.toggleBookmark(selectedBookmarks);
  }

  public onImgError(event: Event): void {
    const target = event.target as HTMLImageElement;
    if (target) {
      target.style.display = 'none';
    }
  }

  public onTranslate(): void {
    this.episodeS.translate();
  }
}
