import { Routes } from '@angular/router';
import { authGuard } from './guards/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'invoices', pathMatch: 'full' },
  {
    path: 'login',
    title: 'Login',
    loadComponent: () => import('./components/auth/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'register',
    title: 'Register',
    loadComponent: () => import('./components/auth/register/register.component').then(m => m.RegisterComponent)
  },
  {
    path: 'invoices',
    title: 'Invoices',
    canActivate: [authGuard],
    loadComponent: () => import('./components/invoice/invoice-list/invoice-list.component').then(m => m.InvoiceListComponent)
  },
  {
    path: 'invoices/create',
    title: 'Create Invoice',
    canActivate: [authGuard],
    loadComponent: () => import('./components/invoice/invoice-form/invoice-form.component').then(m => m.InvoiceFormComponent)
  },
  {
    path: 'invoices/edit/:id',
    title: 'Edit Invoice',
    canActivate: [authGuard],
    loadComponent: () => import('./components/invoice/invoice-form/invoice-form.component').then(m => m.InvoiceFormComponent)
  },
  {
    path: 'unauthorized',
    title: 'Unauthorized',
    loadComponent: () => import('./components/unauthorized/unauthorized.component').then(m => m.UnauthorizedComponent)
  },
  {
    path: '**',
    redirectTo: 'invoices'
  }
];
