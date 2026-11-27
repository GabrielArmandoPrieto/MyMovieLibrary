import { Injectable, signal } from '@angular/core';

export type AlertInfoType = 'alert' | 'error' | 'info' | 'confirm';

export interface AlertInfo {
  type?: AlertInfoType;
  translocoTitle?: string;
  translocoMessage: string;
  positiveTranslocoLabel?: string;
  negativeTranslocoLabel?: string;
  onConfirm?: () => void;
}

@Injectable({
  providedIn: 'root',
})
export class AlertService {
  public currentAlert = signal<AlertInfo | null>(null);

  public show(alert: AlertInfo): void {
    this.currentAlert.set(alert);
  }

  public showError(translocoMessage: string): void {
    this.currentAlert.set({ type: 'error', translocoTitle: 'alerts.error_title', translocoMessage });
  }

  public confirm(): void {
    const alert = this.currentAlert();
    if (alert?.onConfirm) {
      alert.onConfirm();
    }
    this.close();
  }

  public close(): void {
    this.currentAlert.set(null);
  }
}
