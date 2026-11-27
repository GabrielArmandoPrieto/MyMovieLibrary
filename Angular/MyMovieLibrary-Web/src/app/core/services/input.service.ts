import { computed, Injectable, signal } from '@angular/core';

export interface InputOptions {
  titleKey?: string;
  messageKey?: string;
  placeholderKey?: string;
  confirmTextKey?: string;
  cancelTextKey?: string;
  initialValue?: string;
  maxLength?: number; // <--- Nueva propiedad
}

@Injectable({
  providedIn: 'root',
})
export class InputService {
  public isOpen = signal(false);
  public options = signal<InputOptions>({});
  public inputValue = signal<string>('');

  private initialRawValue = signal<string>('');

  public isModified = computed(() => {
    const current = this.inputValue().trim();
    const initial = this.initialRawValue().trim();
    const maxLen = this.options().maxLength || 100;

    return current.length > 0 && current.length <= maxLen && current !== initial;
  });

  private resolvePromise?: (value: string | null) => void;

  public showInput(options: InputOptions = {}): Promise<string | null> {
    const initial = options.initialValue || '';

    // Por defecto asignamos un maxLength razonable (100) si no viene especificado
    this.options.set({
      maxLength: 100,
      ...options
    });

    this.initialRawValue.set(initial);
    this.inputValue.set(initial);
    this.isOpen.set(true);

    return new Promise<string | null>((resolve) => {
      this.resolvePromise = resolve;
    });
  }

  public confirm(value: string) {
    if (!this.isModified()) return;

    this.isOpen.set(false);
    this.resolvePromise?.(value.trim());
    this.resolvePromise = undefined;
  }

  public cancel() {
    this.isOpen.set(false);
    this.resolvePromise?.(null);
    this.resolvePromise = undefined;
  }
}
