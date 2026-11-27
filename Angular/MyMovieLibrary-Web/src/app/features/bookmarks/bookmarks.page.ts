import { Component, computed, effect, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { IonContent, IonHeader, IonIcon } from '@ionic/angular/standalone';
import { addIcons } from 'ionicons';
import {
  bookmarkOutline,
  addOutline,
  saveOutline,
  trashOutline
} from 'ionicons/icons';
import { TranslocoDirective } from '@jsverse/transloco';
import { EditModeService } from 'src/app/core/services/edit-mode.service';
import { LoadingService } from 'src/app/core/services/loading.service';
import { BookmarksService } from 'src/app/core/services/bookmarks.service';
import { BookmarksDropdownComponent } from 'src/app/shared/components/bookmarks-dropdown/bookmarks-dropdown.component';
import { AlertService } from 'src/app/core/services/alert.service';
import { BookmarksInterface } from 'src/app/domain/models/beyond/bookmarks.model';

@Component({
  selector: 'app-bookmarks',
  templateUrl: './bookmarks.page.html',
  styleUrls: ['./bookmarks.page.scss'],
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    IonContent,
    IonIcon,
    TranslocoDirective,
    BookmarksDropdownComponent
  ],
  providers: [
    BookmarksService
  ]
})
export class BookmarksPage {
  public editModeS = inject(EditModeService);
  private loadingS = inject(LoadingService);
  public bookmarksS = inject(BookmarksService);
  private alertS = inject(AlertService);

  public selectedBookmarkId = signal<string | null>(null);

  public formBookmark = signal<string>('');
  public formNotes = signal<string>('');

  public submitting = computed(() => this.loadingS.isLoading());

  // Propiedad computada para validar si se permite crear
  public isEnglish = computed(() => this.bookmarksS.currentLanguage() === 'en');
  public isCreating = computed(() => !this.selectedBookmarkId());
  public canSave = computed(() => {
    if (this.submitting() || !this.formBookmark().trim()) return false;
    // Si es creación, exigimos idioma inglés
    if (this.isCreating() && !this.isEnglish()) return false;
    return true;
  });

  constructor() {
    addIcons({
      'bookmark-outline': bookmarkOutline,
      'add-outline': addOutline,
      'save-outline': saveOutline,
      'trash-outline': trashOutline
    });

    effect(() => {
      const items = this.bookmarksS.items();
      const id = this.selectedBookmarkId();
      if (id) {
        const item = items.find(b => b.idBookmark === id);
        if (item) {
          this.formBookmark.set(item.bookmark || '');
          this.formNotes.set(item.notes || '');
        }
      }
    });
  }

  public onBookmarkSelected(bookmarks: BookmarksInterface[]) {
    const item = bookmarks?.[0];

    if (item?.idBookmark) {
      this.selectedBookmarkId.set(item.idBookmark);
      this.formBookmark.set(item.bookmark || '');
      this.formNotes.set(item.notes || '');
    } else {
      this.clearForm();
    }
  }

  public clearForm() {
    this.selectedBookmarkId.set(null);
    this.formBookmark.set('');
    this.formNotes.set('');
  }

  public async saveBookmark() {
    const name = this.formBookmark().trim();
    const notes = this.formNotes().trim();
    const id = this.selectedBookmarkId();

    if (!name) return;

    if (!id && !this.isEnglish()) {
      this.alertS.showError('alerts.BookmarkResults.canCreateOnlyOnEN');
      return;
    }

    if (id) {
      await this.bookmarksS.update(id, name, notes);
    } else {
      const created = await this.bookmarksS.create(name, notes);
      if (created) {
        this.selectedBookmarkId.set(created.idBookmark);
      }
    }
  }

  public async deleteBookmark() {
    const id = this.selectedBookmarkId();
    if (!id) return;

    this.bookmarksS.delete(id, () => this.clearForm());
  }
}
