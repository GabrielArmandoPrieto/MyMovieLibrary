import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth-service';
import { catchError, throwError } from 'rxjs';
import { AlertService } from '../services/alert.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const alertS = inject(AlertService);
  const currentUser = authService.currentUser;

  let authReq = req;

  if (currentUser && currentUser.token) {
    authReq = req.clone({
      setHeaders: {
        Authorization: `Bearer ${currentUser.token.trim()}`
      }
    });
  }

  return next(authReq).pipe(catchError((error: HttpErrorResponse) => {
      if (error.status === 401) {
        alertS.show({
          type: 'info',
          translocoTitle: 'alerts.session_expired_title',
          translocoMessage: 'alerts.session_expired_message'
        });
        authService.logout();
      }
      return throwError(() => error);
    })
  );
};
