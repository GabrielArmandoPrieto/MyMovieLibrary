import { computed, inject, Injectable, Injector, signal } from '@angular/core';
import { CookieService, optionExpiresNever } from './cookie.service';
import { AuthService } from './auth-service';
import { toSignal } from '@angular/core/rxjs-interop';
import { AlertInfo, AlertService } from './alert.service';
import { DirectoryContentItem } from 'src/app/domain/models/beyond/directory.model';

@Injectable({
  providedIn: 'root',
})
export class EditModeService {
  private cookieService = inject(CookieService);
  private authS = inject(AuthService);
  private alertS = inject(AlertService);
  private injector = inject(Injector);

  private currentUser = toSignal(this.authS.currentUser$, { injector: this.injector });
  private readonly KEY = 'mymoviewlibrary_edit_mode';
  private isOnEditMode_ = signal<boolean>(this.getInitialValue());
  private confirmMessageToDisplay = signal<AlertInfo | null>(null);
  public selectedDirectory = signal<DirectoryContentItem | null>(null);

  public isOnEditMode = computed(() =>
    this.isOnEditMode_() &&
    !!this.currentUser() &&
    this.currentUser()?.role === 'Admin');

  private getInitialValue(): boolean {
    if (!this.authS.isAuthenticated) { return false; }
    const value = this.cookieService.get(this.KEY) as any;
    return value === true || value === 'true';
  }

  public visible() {
    return this.authS.isAuthenticated;
  }

  public toggle() {
    const finishProcess = () => {
      this.isOnEditMode_.update(value => !value);
      this.cookieService.set(this.KEY, this.isOnEditMode_(), optionExpiresNever);
    };

    if (this.confirmMessageToDisplay()) {
      const alertInfo: AlertInfo = { ...this.confirmMessageToDisplay()!, onConfirm: finishProcess };
      this.alertS.show(alertInfo);
      return;
    }

    finishProcess();
  }

  public setConfirmationBeforeChange(info: AlertInfo) {
    this.confirmMessageToDisplay.set({ ...info, type: 'confirm' });
  }

  public clearConfirmationBeforeChange() {
    this.confirmMessageToDisplay.set(null);
  }

  public existConfirmMessage(callback: () => void) {
    if (this.confirmMessageToDisplay()) {
      const alertInfo: AlertInfo = { ...this.confirmMessageToDisplay()!, onConfirm: () => {
        this.clearConfirmationBeforeChange();
        callback();
      }};
      this.alertS.show(alertInfo);
      return;
    }

    callback();
  }
}
