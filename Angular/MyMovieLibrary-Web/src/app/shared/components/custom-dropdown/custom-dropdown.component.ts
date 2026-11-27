import { Component, computed, forwardRef, inject, input, signal, TemplateRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { NgSelectModule } from '@ng-select/ng-select';
import { LoadingService } from 'src/app/core/services/loading.service';

@Component({
  selector: 'app-custom-dropdown',
  templateUrl: './custom-dropdown.component.html',
  styleUrl: './custom-dropdown.component.scss',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NgSelectModule
  ],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => CustomDropdownComponent),
      multi: true
    }
  ]
})
export class CustomDropdownComponent implements ControlValueAccessor {
  private loadingS = inject(LoadingService);

  public submitting = computed(() => this.loadingS.isLoading() || this.isDisabled());

  public header = input<string>('');
  public placeholder = input<string>('');
  public items = input<any[]>([]);
  public bindLabel = input<string>('name');
  public bindValue = input<string | undefined>(undefined);
  public multiple = input<boolean>(false);
  public loading = input<boolean>(false);

  public optionTemplate = input<TemplateRef<any> | null>(null);
  public labelTemplate = input<TemplateRef<any> | null>(null);

  public compareWith = input<(a: any, b: any) => boolean>((a, b) => {
    if (a === b) return true;
    if (!a || !b) return false;
    const idA = a.idBookmark ?? a.id ?? a;
    const idB = b.idBookmark ?? b.id ?? b;
    return idA === idB;
  });

  /* Internal... */
  public value = signal<any>(null);
  public isDisabled = signal<boolean>(false);

  private onChange: (value: any) => void = () => {};
  private onTouched: () => void = () => {};

  public writeValue(val: any): void {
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

  public onModelChange(selectedValue: any): void {
    this.value.set(selectedValue);
    this.onChange(selectedValue);
  }

  public onBlur(): void {
    this.onTouched();
  }
}
