import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ClientesService } from '../../core/services/clientes.service';
import { Cliente } from '../../shared/models/cliente.model';
import {CambiarPasswordComponent} from './cambiar-password.component';

@Component({
  standalone: true,
  imports: [CommonModule, FormsModule,CambiarPasswordComponent],
  templateUrl: './clientes.component.html'
})
export class ClientesComponent implements OnInit {

  clientes: Cliente[] = [];
  cliente: any = this.nuevoCliente();

  error = '';
  success = '';
  isEdit = false;

  showPassword = false;
  showConfirmPassword = false;

  showCambiarPassword = false; // controla si se muestra el cambio de contraseña
  selectedClienteId = 0;
  selectedUsuario = '';


  constructor(private clientesService: ClientesService) {}

  //Inicia carga
  ngOnInit() {
    this.load();
  }

  //Obtiene los clientes
  load() {
    this.clientesService.getAll().subscribe({
      next: data => this.clientes = data,
      error: err => this.handleError(err)
    });
  }

  // Método para abrir la vista de cambiar password
  abrirCambiarPassword(c: any) {
    this.selectedClienteId = c.iD_USUARIO; 
    this.selectedUsuario = c.usuario;
    this.showCambiarPassword = true;
  }

  cerrarCambiarPassword() {
    this.showCambiarPassword = false;
  }

  save() {
    this.clearMessages();

    if (!this.validarFormulario()) return;

    const request = this.isEdit
      ? this.clientesService.update(this.cliente.iD_CLIENTE, this.cliente)
      : this.clientesService.create(this.cliente);

    request.subscribe({
      next: () => {
        this.load();
        this.reset();
        this.success = this.isEdit
          ? 'Cliente actualizado correctamente'
          : 'Cliente registrado correctamente';
      },
      error: err => this.handleError(err)
    });
  }

  edit(c: any) {
    this.isEdit = true;
    this.cliente = { ...c };
    this.clearMessages();
  }

  delete(id: number) {
    this.clearMessages();
    this.clientesService.delete(id).subscribe({
      next: () => {
        this.load();
        this.success = 'Cliente eliminado correctamente';
      },
      error: err => this.handleError(err)
    });
  }

  reset() {
    this.cliente = this.nuevoCliente();
    this.isEdit = false;
    this.clearMessages();
  }

  validarFormulario(): boolean {
    //Valida campos
    if (!this.cliente.nombre || !this.cliente.apellidO_P || !this.cliente.direccion || !this.cliente.usuario) {
      this.error = 'Todos los campos son obligatorios';
      return false;
    }

    if (!this.isEdit) {
        //Valida contraseñas si no es edicion
      if (!this.cliente.password || !this.cliente.confirmPassword) {
        this.error = 'La contraseña es obligatoria';
        return false;
      }

      if (this.cliente.password !== this.cliente.confirmPassword) {
        this.error = 'Las contraseñas no coinciden';
        return false;
      }
    }

    return true;
  }

  nuevoCliente() {
    return {
        iD_CLIENTE: 0,
        nombre: '',
        apellidO_P: '',
        apellidO_M: '',
        direccion: '',
        iD_USUARIO: 0,
        usuario: '',

        password: '',
        confirmPassword: ''
    };
  }

  //Muestra errores de peticiones
  private handleError(err: any) {
    this.error =
      typeof err?.error.message === 'string'
        ? err.error.message
        : 'Ocurrió un error al procesar el cliente';
  }

  private clearMessages() {
    this.error = '';
    this.success = '';
  }
}
