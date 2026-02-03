import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TiendaService } from '../../core/services/tienda.service';
import { Tienda } from '../../shared/models/tienda.model';

@Component({
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './tiendas.component.html'
})
export class TiendasComponent implements OnInit {

  tiendas: Tienda[] = [];
  tienda: Tienda = { iD_TIENDA: 0, sucursal: '', direccion: '' };

  error = '';
  success = '';

  constructor(private tiendaService: TiendaService) {}

  //Carga la tiendas
  ngOnInit() {
    this.load();
  }

  //Obtiene Tiendas
  load() {
    this.tiendaService.getAll().subscribe({
      next: data => this.tiendas = data,
      error: err => this.handleError(err)
    });
  }

  save() {
    this.clearMessages();

    //Valida campos
    if (!this.tienda.sucursal.trim() || !this.tienda.direccion.trim()) {
      this.error = 'Todos los campos son obligatorios';
      return;
    }

    const request =
      this.tienda.iD_TIENDA === 0
        ? this.tiendaService.create(this.tienda)
        : this.tiendaService.update(this.tienda.iD_TIENDA, this.tienda);

    request.subscribe({
      next: () => {
        this.load();
        this.reset();
        this.success = 'Tienda guardada correctamente';
      },
      error: err => this.handleError(err)
    });
  }

  edit(t: Tienda) {
    this.tienda = { ...t };
    this.clearMessages();
  }

  delete(id: number) {
    this.clearMessages();
    this.tiendaService.delete(id).subscribe({
      next: () => {
        this.load();
        this.success = 'Tienda eliminada correctamente';
      },
      error: err => this.handleError(err)
    });
  }

  //Limpia campos
  reset() {
    this.tienda = { iD_TIENDA: 0, sucursal: '', direccion: '' };
  }

  //Muestra errores
  private handleError(err: any) {
    this.error =
      typeof err?.error.message === 'string'
        ? err.error.message
        : 'Ocurrió un error al procesar la tienda';
  }

  private clearMessages() {
    this.error = '';
    this.success = '';
  }
}
