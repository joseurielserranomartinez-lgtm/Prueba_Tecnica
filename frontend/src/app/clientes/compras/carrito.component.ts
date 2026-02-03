import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ArticuloService } from '../../core/services/articulo.service';
import { ClientesArticulosService } from '../../core/services/clientes-articulos.service';
import { TiendaService } from '../../core/services/tienda.service';
import { Tienda } from '../../shared/models/tienda.model';
import { Articulo } from '../../shared/models/articulo.model';
import { ClienteArticulo } from '../../shared/models/cliente-articulo.model';

@Component({
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './carrito.component.html'
})
export class CarritoComponent implements OnInit {

  articulos: Articulo[] = [];
  carrito: ClienteArticulo[] = [];
  compras: ClienteArticulo[] = [];

  tiendas: Tienda[] = [];
  tiendaSeleccionada = 0;

  idCliente = 0; 

  error = '';
  success = '';

  constructor(
    private articulosService: ArticuloService,
    private clientesArticulosService: ClientesArticulosService,
    private tiendaService: TiendaService
  ) {}

  ngOnInit() {
    var ci_b = localStorage.getItem('ci_b');
    this.idCliente =  parseInt(ci_b!,10);
    this.loadArticulos();
    this.loadCarrito();
    this.loadCompras();
    this.loadTiendas();
  }

   


  loadArticulos() {
    this.articulosService.getAll().subscribe({
     next: data => {
        this.articulos = data ;             
    },
     error: (err) => {   
          this.error =
            err?.error?.message ||
            err?.error ||
            'Ocurrio un error';
    }
    });
  }

  //Obtiene registros de tiendas
  loadTiendas() {
    this.tiendaService.getAll().subscribe({
      next: data => this.tiendas = data,
      error: err => err
    });
  }

  get articulosFiltrados() {
    if (this.tiendaSeleccionada === 0) return this.articulos;
    return this.articulos.filter(a => a.iD_TIENDA === this.tiendaSeleccionada);
  }

  agregar(articulo: Articulo) {
    if (!articulo.stock || articulo.stock <= 0) {
      this.error = 'Cantidad inválida';
      return;
    }

    const model = {
      iD_CLIENTE_ARTICULO: 0,
      iD_CLIENTE: this.idCliente,
      iD_ARTICULO: articulo.iD_ARTICULO,
      cantidad: articulo.stock,
      fecha: new Date(),
      estatuS_VENTA: false
    };

    this.clientesArticulosService.add(model).subscribe({
      next: () => {
        this.loadCarrito();
        this.success = 'Artículo agregado al carrito';
      },
     error: (err) => {   
          this.error =
            err?.error?.message ||
            err?.error ||
            'Ocurrio un error';
    }
    });
  }

  loadCarrito() {
    this.clientesArticulosService.getByCliente(this.idCliente, false)
      .subscribe(data => this.carrito = data);
  }

  loadCompras() {
    this.clientesArticulosService.getByCliente(this.idCliente, true)
      .subscribe(data => this.compras = data);
  }

  comprar() {
    this.carrito.forEach(item => {
      item.estatuS_VENTA = true;
      this.clientesArticulosService.update(item.iD_ARTICULO,item).subscribe();
    });

    this.loadCarrito();
    this.loadCompras();
    this.success = 'Compra realizada con éxito';
    this.loadCarrito();
    this.loadCompras();
  }

  

}
