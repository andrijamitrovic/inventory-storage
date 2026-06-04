import { Routes } from '@angular/router';

import { AdminDashboard } from './admin/admin-dashboard';
import { Login } from './auth/login/login';
import { StaffDashboard } from './staff/staff-dashboard';

import { authGuard } from './auth/auth.guard';

export const routes: Routes = [
  {
    path: 'login',
    component: Login,
  },
  {
    path: 'admin',
    component: AdminDashboard,
    canActivate: [authGuard],
    data: { role: 'Admin' },
  },
  {
    path: 'staff',
    component: StaffDashboard,
    canActivate: [authGuard],
    data: { role: 'Staff' },
  },
  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full',
  },
  {
    path: '**',
    redirectTo: 'login',
  },
];
