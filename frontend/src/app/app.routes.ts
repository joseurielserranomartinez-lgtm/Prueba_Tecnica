import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';

export const routes: Routes = [
  {
    path: 'login',
    loadComponent: () => import('./auth/login/login.component')
      .then(m => m.LoginComponent)
  },
  {
    path: 'admin',
    canActivate: [authGuard, roleGuard('Administrador')],
    loadComponent: () => import('./admin/dashboard/dashboard.component')
      .then(m => m.DashboardComponent)
  },
  {
    path: 'admin/tiendas',
    canActivate: [authGuard, roleGuard('Administrador')],
    loadComponent: () =>
        import('./admin/tiendas/tiendas.component')
        .then(m => m.TiendasComponent)
  },
  {
    path: 'admin/articulos',
    canActivate: [authGuard, roleGuard('Administrador')],
    loadComponent: () =>
        import('./admin/articulos/articulos.component')
        .then(m => m.ArticulosComponent)
  },
  {
    path: 'admin/clientes',
   canActivate: [authGuard, roleGuard('Administrador')],
    loadComponent: () =>
        import('./admin/clientes/clientes.component')
        .then(m => m.ClientesComponent)
  },
  {
    path: 'clientes/compras',
   canActivate: [authGuard, roleGuard('Cliente')],
    loadComponent: () =>
        import('./clientes/compras/carrito.component')
        .then(m => m.CarritoComponent)
  },

  { path: '', redirectTo: 'login', pathMatch: 'full' }
];
