// core/services/cookie.service.ts

import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';

/**
 * Opciones para la configuración de cookies según estándares de navegadores
 */
export interface CookieOptions {
  /** Días de vida de la cookie (si no se define, es de sesión) */
  expires?: number | Date;
  /** Ruta donde aplica la cookie (por defecto '/') */
  path?: string;
  /** Dominio autorizado */
  domain?: string;
  /** Requiere HTTPS (recomendado true en producción) */
  secure?: boolean;
  /** Política de SameSite para seguridad CORS/CSRF */
  sameSite?: 'Lax' | 'Strict' | 'None';
}

export const optionExpiresNever = { expires: 36500 };

export class CookieHandler<T> {
  private subject: BehaviorSubject<T | null>;
  public value$: Observable<T | null>;

  constructor(
    private key: string,
    private cookieService: CookieService,
    initialValue: T | null
  ) {
    this.subject = new BehaviorSubject<T | null>(initialValue);
    this.value$ = this.subject.asObservable();
  }

  get value(): T | null {
    return this.subject.getValue();
  }
  set(value: T, options?: CookieOptions): void {
    this.cookieService.set(this.key, value, options);
    this.subject.next(value);
  }

  delete(path?: string, domain?: string): void {
    this.cookieService.delete(this.key, path, domain);
    this.subject.next(null);
  }
}

@Injectable({
  providedIn: 'root'
})
export class CookieService {
  private static handlers: { [key: string]: CookieHandler<any> } = {};

  public getHandler<T>(key: string): CookieHandler<T> {
    if (!CookieService.handlers[key]) {
      const initialValue = this.get<T>(key);
      CookieService.handlers[key] = new CookieHandler<T>(key, this, initialValue);
    }
    return CookieService.handlers[key];
  }

  public get<T>(key: string): T | null {
    if (!this.isBrowser) return null;

    const nameEQ = encodeURIComponent(key) + '=';
    const ca = document.cookie.split(';');

    for (let i = 0; i < ca.length; i++) {
      let c = ca[i].trim();
      if (c.indexOf(nameEQ) === 0) {
        const rawValue = decodeURIComponent(c.substring(nameEQ.length, c.length));
        try {
          return JSON.parse(rawValue) as T;
        } catch {
          return rawValue as unknown as T;
        }
      }
    }
    return null;
  }

  public set(key: string, value: any, options: CookieOptions = {}): void {
    if (!this.isBrowser) return;

    let cookieString = `${encodeURIComponent(key)}=${encodeURIComponent(
      typeof value === 'object' ? JSON.stringify(value) : String(value)
    )}`;

    // Configuración de Expiración
    if (options.expires) {
      if (typeof options.expires === 'number') {
        const date = new Date();
        date.setTime(date.getTime() + options.expires * 24 * 60 * 60 * 1000);
        cookieString += `; expires=${date.toUTCString()}`;
      } else if (options.expires instanceof Date) {
        cookieString += `; expires=${options.expires.toUTCString()}`;
      }
    }

    cookieString += `; path=${options.path || '/'}`;

    if (options.domain) {
      cookieString += `; domain=${options.domain}`;
    }

    if (options.secure) {
      cookieString += '; secure';
    }

    const sameSite = options.sameSite || 'Lax';
    cookieString += `; samesite=${sameSite}`;

    document.cookie = cookieString;

    if (CookieService.handlers[key]) {
      CookieService.handlers[key]['subject'].next(value);
    }
  }

  public exists(key: string): boolean {
    return this.get(key) !== null;
  }

  public delete(key: string, path: string = '/', domain?: string): void {
    if (!this.isBrowser) return;

    this.set(key, '', {
      expires: -1, // Fecha pasada para forzar expiración inmediata
      path,
      domain
    });

    if (CookieService.handlers[key]) {
      CookieService.handlers[key]['subject'].next(null);
    }
  }

  public clear(path: string = '/'): void {
    if (!this.isBrowser) return;

    const cookies = document.cookie.split(';');
    for (let i = 0; i < cookies.length; i++) {
      const cookie = cookies[i];
      const eqPos = cookie.indexOf('=');
      const name = eqPos > -1 ? cookie.substr(0, eqPos).trim() : cookie.trim();
      this.delete(name, path);
    }

    Object.keys(CookieService.handlers).forEach(key => {
      CookieService.handlers[key]['subject'].next(null);
    });
    CookieService.handlers = {};
  }

  private get isBrowser(): boolean {
    return typeof window !== 'undefined' && typeof document !== 'undefined';
  }
}
