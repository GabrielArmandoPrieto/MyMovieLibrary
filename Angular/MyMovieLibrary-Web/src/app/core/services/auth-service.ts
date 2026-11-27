import { Injectable, inject } from '@angular/core';
import { BehaviorSubject, firstValueFrom, Observable } from 'rxjs';
import { UserModel, AuthResponse, ValidateCredentialsResult } from 'src/app/domain/models/system/user.model';
import { UserCredentialsModel } from 'src/app/domain/models/system/user.model';
import { CookieService } from './cookie.service';
import { HttpClient } from '@angular/common/http';
import { environment } from 'src/environments/environment';
import { LoadingService } from './loading.service';
import { defaultRoot } from '../etc';
import { CacheViewService } from './cache-view.service';
import { NavController } from '@ionic/angular';
import { EditModeService } from './edit-mode.service';
import { registerAppScopedDispatcher } from '@angular/core/primitives/event-dispatch';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private http = inject(HttpClient);
  private cookieService = inject(CookieService);
  private navigationController = inject(NavController);
  private loadingS = inject(LoadingService);
  private cacheViewS = inject(CacheViewService);

  private readonly AUTH_KEY = 'mymoviewlibrary_user_session';
  private currentUserSubject = new BehaviorSubject<UserModel | null>(null);

  public currentUser$: Observable<UserModel | null> = this.currentUserSubject.asObservable();

  constructor() {
    const loadInitialSession = () => {
      const savedUser = this.cookieService.get<any>(this.AUTH_KEY);
      if (savedUser) {
        this.currentUserSubject.next(new UserModel(savedUser));
      }
    };

    loadInitialSession();
  }

  public get currentUser(): UserModel | null {
    return this.currentUserSubject.value;
  }

  public get isAuthenticated(): boolean {
    return !!this.currentUser && !!this.currentUser.token;
  }

  public get isAdmin() {
    if (!this.isAuthenticated) { return false; }
    return this.currentUser?.role === 'Admin';
  }

  public get isUser() {
    if (!this.isAuthenticated) { return false; }
    return this.currentUser?.role === 'User';
  }

  public get token() {
    return this.currentUser?.token;
  }

  public get isGuest() {
    if (!this.isAuthenticated) { return false; }
    return this.currentUser?.role === 'Guest';
  }
  async login(credentials: UserCredentialsModel): Promise<ValidateCredentialsResult> {
    this.loadingS.show();

    try {
      const response = await firstValueFrom(
        this.http.post<AuthResponse>(`${environment.apiUrl}/auth/login`, credentials)
      );

      if (response.result === 'Success') {
        const userInstance = new UserModel({
          ...response
        });

        this.cookieService.set(this.AUTH_KEY, userInstance, { expires: 7, secure: true });
        this.currentUserSubject.next(userInstance);
        this.navigationController.navigateRoot(defaultRoot);
      }

      return response.result;
    }
    catch(error) {
      throw error;
    }
    finally {
      this.loadingS.hide();
    }
  }

  logout(): void {
    this.cacheViewS.dispose();
    this.cookieService.delete(this.AUTH_KEY);
    this.currentUserSubject.next(null);
    this.navigationController.navigateRoot(['/login']);
  }
}
