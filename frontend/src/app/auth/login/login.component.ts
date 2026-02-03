import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  standalone: true,
  selector: 'app-login',
  imports: [CommonModule, FormsModule],
  templateUrl: './login.component.html'
})
export class LoginComponent {

  usuario = '';
  password = '';
  error = '';

  constructor(private auth: AuthService, private router: Router) {}

  login() {
    //Realiza el LogIn
    this.auth.login(this.usuario, this.password).subscribe({
      next: (user) => {
        this.auth.setSession(user.token, user.rol, user.id);//Creamos la sesion              
        if (user.rol === 'Administrador') {//Redireccionamos en base al rol
          this.router.navigate(['/admin/clientes']);
        } else {
          this.router.navigate(['/clientes/compras']);
        }
      },
      error: (err) => {    //Enviamos el error que arrojo la peticion 
          this.error =
            err?.error?.message ||
            err?.error ||
            'Ocurrio un error';
    }
  });
  }
}
