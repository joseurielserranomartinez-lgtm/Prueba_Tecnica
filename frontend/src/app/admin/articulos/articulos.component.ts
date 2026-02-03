import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ArticuloService } from '../../core/services/articulo.service';
import { TiendaService } from '../../core/services/tienda.service';
import { Articulo } from '../../shared/models/articulo.model';
import { Tienda } from '../../shared/models/tienda.model';

@Component({
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './articulos.component.html'
})
export class ArticulosComponent implements OnInit {

  articulos: Articulo[] = [];
  tiendas: Tienda[] = [];

  articulo: Articulo = {
      iD_ARTICULO: 0,
      codigo: '',
      descripcion: '',
      precio: 0,
      imagen: '',
      stock: 0,
      iD_TIENDA: 0,
      tienda:''
  };

  error = '';
  success = '';

  constructor(private articuloService: ArticuloService, private tiendaService: TiendaService) {}

  // Carga inicial
  ngOnInit() {
    this.load();
    this.loadTiendas();
  }

  //Obtiene registros de articulos  
  load() {
    this.articuloService.getAll().subscribe({
      next: data => this.articulos = data,
      error: err => this.handleError(err)
    });
  }

  //Obtiene registros de tiendas
  loadTiendas() {
    this.tiendaService.getAll().subscribe({
      next: data => this.tiendas = data,
      error: err => this.handleError(err)
    });
  }

  save() {
    this.clearMessages();

    //Valida campos
    if (!this.isValid()) {
      this.error = 'Todos los campos son obligatorios.';
      return;
    }

    //Valida tamaño de la URL
    if(this.validTamaño()){
       this.error = 'La URL no puede ser mayor a 100 caracteres.';
      return;
    }

    //Valida URL
    if(!this.isValidUrl(this.articulo.imagen)){
      this.error = 'La imagen debe ser una URL valida.';
      return;
    }

    const request =
      this.articulo.iD_ARTICULO === 0
        ? this.articuloService.create(this.articulo)
        : this.articuloService.update(this.articulo.iD_ARTICULO, this.articulo);

    request.subscribe({
      next: () => {
        this.load();
        this.reset();
        this.success = 'Artículo guardado correctamente';
      },
      error: err => this.handleError(err)
    });
  }

  edit(a: Articulo) {
    this.articulo = { ...a };
    this.clearMessages();
  }

  delete(id: number) {
    this.clearMessages();
    this.articuloService.delete(id).subscribe({
      next: () => {
        this.load();
        this.success = 'Artículo eliminado correctamente';
      },
      error: err => this.handleError(err)
    });
  }

  //Limpia los campos
  reset() {
    this.articulo = {
        iD_ARTICULO: 0,
        codigo: '',
        descripcion: '',
        precio: 0,
        imagen: '',
        stock: 0,
        iD_TIENDA: 0,
        tienda:''
    };
  }

  // Validaciones
  private isValid(): boolean {
    return (
      this.articulo.codigo.trim() !== '' &&
      this.articulo.descripcion.trim() !== '' &&
      this.articulo.precio >= 0 &&
      this.articulo.stock >= 0 &&
      this.articulo.iD_TIENDA > 0  &&
      this.articulo.imagen.trim() !== ''
    );
  }

  private validTamaño(): Boolean{
    return (this.articulo.imagen.length > 100);
  }

  //Validación URL imagen
  private isValidUrl(url: string): boolean {
      try {
        new URL(url);
        return true;
      } catch {
        return false;
      }
  }

  //Muestra errores de la peticion
  private handleError(err: any) {
    this.error =
      typeof err?.error.message === 'string'
        ? err.error.message
        : 'Ocurrió un error al procesar el artículo';
  }

  private clearMessages() {
    this.error = '';
    this.success = '';
  }
}
