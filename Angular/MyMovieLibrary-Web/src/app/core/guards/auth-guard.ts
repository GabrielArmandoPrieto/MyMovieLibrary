// core/guards/auth.guard.ts

import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth-service';
import { Role } from '../../domain/models/system/user.model';

export const authGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (!authService.isAuthenticated) {
    return router.createUrlTree(['/login'], {
      queryParams: { returnUrl: state.url }
    });
  }

  const currentUser = authService.currentUser;
  const expectedRoles = route.data?.['roles'] as Role[] | undefined;

  if (expectedRoles && expectedRoles.length > 0) {
    const userRole = currentUser?.role;

    if (!userRole || !expectedRoles.includes(userRole)) {
      return router.createUrlTree(['/forbidden']);
    }
  }

  return true;
};
