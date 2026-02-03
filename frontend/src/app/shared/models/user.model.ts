export interface User {
  id: number;
  usuario: string;
  rol: 'Administrador' | 'Cliente';
  token: string;
}
