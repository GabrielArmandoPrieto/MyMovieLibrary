import { Component, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IonContent, IonIcon, IonSpinner } from '@ionic/angular/standalone';
import { TranslocoPipe } from '@jsverse/transloco';
import { MovieService } from 'src/app/core/services/movie.service';
import { EditModeService } from 'src/app/core/services/edit-mode.service';
import { NavigationService } from 'src/app/core/services/navigation.service';
import { MediaCastCrewComponent } from 'src/app/shared/components/media-cast-crew/media-cast-crew.component';
import { MediaFullCastComponent } from 'src/app/shared/components/media-full-cast/media-full-cast.component';
import { BookmarksDropdownComponent } from 'src/app/shared/components/bookmarks-dropdown/bookmarks-dropdown.component';
import { addIcons } from 'ionicons';
import { discOutline, folderOutline, languageOutline } from 'ionicons/icons';
import { Bookmark } from 'src/app/domain/models/beyond/search.model';
import { FormsModule } from '@angular/forms';
import { BookmarksService } from 'src/app/core/services/bookmarks.service';
import { BookmarkItemComponent } from 'src/app/shared/components/bookmark-item/bookmark-item.component';
import { LanguageService } from 'src/app/core/services/language.service';

@Component({
  selector: 'app-movie',
  templateUrl: './movie.page.html',
  styleUrls: ['./movie.page.scss'],
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    IonContent,
    TranslocoPipe,
    MediaCastCrewComponent,
    MediaFullCastComponent,
    BookmarksDropdownComponent,
    IonIcon,
    BookmarkItemComponent,
    IonSpinner,
  ],
  providers: [
    MovieService,
    BookmarksService
  ]
})
export class MoviePage {
  public movieS = inject(MovieService);
  public editModeS = inject(EditModeService);
  public languageS = inject(LanguageService);
  private navigationS = inject(NavigationService);
  public isTranslating = computed(() => this.movieS.isTranslating());

  public showFullCast = signal<boolean>(false);

  constructor() {
    addIcons({
      'folder-outline': folderOutline,
      'disc-outline': discOutline,
      'language-outline': languageOutline,
    });
  }

  public movie = computed(() => this.movieS.movie());
  public isOnEditMode = computed(() => this.editModeS.isOnEditMode());

  public formattedRuntime = computed(() => {
    const minutes = this.movie()?.runtime;
    if (!minutes) return null;
    const hrs = Math.floor(minutes / 60);
    const mins = minutes % 60;
    return hrs > 0 ? `${hrs}h ${mins}m` : `${mins}m`;
  });

  public releaseYear = computed(() => {
    const date = this.movie()?.releaseDate;
    return date ? new Date(date).getFullYear() : '';
  });

  public toggleFullCast(show: boolean): void {
    this.showFullCast.set(show);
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
    await this.movieS.toggleBookmark(selectedBookmarks);
  }

  public onTranslate(): void {
    this.movieS.translate();
  }
}
