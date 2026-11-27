import { Component, forwardRef, input, signal, ViewChild, TemplateRef, OnInit, computed, inject, Output, EventEmitter, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { CustomDropdownComponent } from '../custom-dropdown/custom-dropdown.component';
import { BookmarkItemComponent } from '../bookmark-item/bookmark-item.component';
import { TranslocoPipe } from '@jsverse/transloco';
import { BookmarksService } from 'src/app/core/services/bookmarks.service';
import { LoadingService } from 'src/app/core/services/loading.service';
import { Subject, Subscription } from 'rxjs';
import { debounceTime } from 'rxjs/operators';

export interface BookmarkOption {
  id: number | string;
  name: string;
}

@Component({
  selector: 'app-bookmarks-dropdown',
  templateUrl: './bookmarks-dropdown.component.html',
  styleUrl: './bookmarks-dropdown.component.scss',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    CustomDropdownComponent,
    BookmarkItemComponent,
    TranslocoPipe
  ],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => BookmarksDropdownComponent),
      multi: true,
    }
  ]
})
export class BookmarksDropdownComponent implements ControlValueAccessor, OnInit, OnDestroy {
  @ViewChild('bookmarkItemTpl', { static: true }) bookmarkItemTpl!: TemplateRef<any>;

  private bookmarkS = inject(BookmarksService);
  private loadingS = inject(LoadingService);

  public items = computed(() => this.bookmarkS.items());
  public loading = computed(() => this.bookmarkS.loading());
  public submitting = computed(() => this.loadingS.isLoading());

  public header = input<string>('');
  public multiple = input<boolean>(true);

  /** Emite los cambios tras 500ms de inactividad */
  @Output() debounceChange = new EventEmitter<any>();

  /* Internal... */
  public value = signal<any>(null);
  public isDisabled = signal<boolean>(false);

  private valueSubject = new Subject<any>();
  private subscription?: Subscription;
  public compareBookmarks = (a: any, b: any): boolean => {
    if (!a || !b) return false;
    const idA = typeof a === 'object' ? a.idBookmark : a;
    const idB = typeof b === 'object' ? b.idBookmark : b;
    return idA === idB;
  };

  ngOnInit(): void {
    // Configurar la ventana de inactividad de 0.5s
    this.subscription = this.valueSubject
      .pipe(debounceTime(this.multiple() ? 500 : 0))
      .subscribe((val) => {
        this.onChange(val);
        this.debounceChange.emit(val);
      });
  }

  ngOnDestroy(): void {
    this.subscription?.unsubscribe();
  }

  private onChange: (value: any) => void = () => {};
  private onTouched: () => void = () => {};

  public writeValue(val: any): void {
    if (Array.isArray(val)) {
      const uniqueVals = val.filter((item, index, self) =>
        index === self.findIndex((t) => (t.idBookmark || t) === (item.idBookmark || item))
      );
      this.value.set(uniqueVals);
      return;
    }
    this.value.set(val);
  }

  public registerOnChange(fn: any): void {
    this.onChange = fn;
  }

  public registerOnTouched(fn: any): void {
    this.onTouched = fn;
  }

  public setDisabledState(isDisabled: boolean): void {
    this.isDisabled.set(isDisabled);
  }

  public onValueChange(val: any): void {
    const getValue = () => {
      if (this.multiple()) {
        const selectedIds = (Array.isArray(val) ? val : [val]);
        return this.items().filter(n => selectedIds.includes(n.idBookmark));
      }

      const found = this.items().find(n => n.idBookmark === val);
      return found ? [found] : [];
    }

    const value = getValue();
    this.value.set(value);
    this.valueSubject.next(value);
  }

  public onBlur(): void {
    this.onTouched();
  }
}
