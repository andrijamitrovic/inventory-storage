import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AuthService } from './auth.service';

export const roleGuard: CanActivateFn = (route) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  const requiredRole = route.data['role'] as 'Admin' | 'Staff';

  if (authService.hasRole(requiredRole)) {
    return true;
  }

  const currentUser = authService.getCurrentUser();

  if (currentUser?.role === 'Admin') {
    return router.createUrlTree(['/admin']);
  }

  if (currentUser?.role === 'Staff') {
    return router.createUrlTree(['/staff']);
  }

  return router.createUrlTree(['/login']);
};