import { Injectable, inject, signal } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { CookieService, optionExpiresNever } from './cookie.service';
import { TranslocoService } from '@jsverse/transloco';
import { formatDateByLang, Language } from '../etc';
import { AlertInfo, AlertService } from './alert.service';
import { HttpParams } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class LanguageService {
  private transloco = inject(TranslocoService);
  private cookieService = inject(CookieService);
  private alertS = inject(AlertService);

  private readonly KEY = 'mymoviewlibrary_language';
  private currentLangSubject = new BehaviorSubject<Language>(this.getInitialValue());
  public currentLang$ = this.currentLangSubject.asObservable();
  private confirmMessageToDisplay = signal<AlertInfo | null>(null);

  constructor() {
    const initialLang = this.getInitialValue();
    this.transloco.setActiveLang(initialLang);
  }

  private getInitialValue(): Language {
    const savedLang = this.cookieService.get(this.KEY) as any;
    return savedLang || 'en';
  }

  public setLanguage(lang: Language) {
    if (this.currentLangSubject.value === lang) return;
    const finishProcess = () => {
      this.cookieService.set(this.KEY, lang, optionExpiresNever);
      this.transloco.load(lang).subscribe({
        next: () => {
          this.transloco.setActiveLang(lang);
          this.currentLangSubject.next(lang);
        }
      });
    };

    if (this.confirmMessageToDisplay()) {
      const alertInfo: AlertInfo = { ...this.confirmMessageToDisplay()!, onConfirm: finishProcess };
      this.alertS.show(alertInfo);
      return;
    }

    finishProcess();
  }

  public getCurrentLanguage(): Language {
    return this.currentLangSubject.value;
  }

  public setConfirmationBeforeChange(info: AlertInfo) {
    this.confirmMessageToDisplay.set({ ...info, type: 'confirm' });
  }

  public clearConfirmationBeforeChange() {
    this.confirmMessageToDisplay.set(null);
  }

  public getHttpParams() {
    let params = new HttpParams();
    return params.set('language', this.getCurrentLanguage()!);
  }

  public formatDate(dateStr?: string | null, style: 'short' | 'medium' | 'long' = 'short'): string {
    const lang = this.getCurrentLanguage();
    return formatDateByLang(dateStr, lang, style);
  }
}
