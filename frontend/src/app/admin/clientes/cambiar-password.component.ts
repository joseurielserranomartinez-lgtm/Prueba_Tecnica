import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { UsuariosService } from '../../core/services/usuarios.service';

@Component({
  standalone: true,
  selector: 'app-cambiar-password',
  imports: [CommonModule, FormsModule],
  templateUrl: './cambiar-password.component.html'
})
export class CambiarPasswordComponent {

  @Input() usuarioId!: number;
  @Input() usuario!: string;

  password = '';
  confirmPassword = '';
  error = '';
  success = '';
  show = false;

  constructor(private usuariosService: UsuariosService) {}

  save() {
    this.error = '';
    this.success = '';

    if (!this.password || !this.confirmPassword) {
      this.error = 'La contraseña es obligatoria';
      return;
    }

    if (this.password !== this.confirmPassword) {
      this.error = 'Las contraseñas no coinciden';
      return;
    }

    //Actualiza contraseña
    this.usuariosService.updatePassword({
      iD_USUARIO: this.usuarioId,
      usuario: this.usuario,
      password: this.password,
      rol: 'Cliente'
    }).subscribe({
      next: () => {
        this.success = 'Contraseña actualizada correctamente';
        this.password = '';
        this.confirmPassword = '';
      },
      error: () => {
        this.error = 'Error al actualizar la contraseña';
      }
    });
  }
}
