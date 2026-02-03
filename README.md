# Prueba Tecnica

Proyecto desarrollado como prueba técnica utilizando **Angular** y **ASP.NET Core**, con autenticación por JWT, roles y arquitectura en capas.


## Tecnologías y versiones utilizadas

### Backend
- ASP.NET Core **.NET 8**
- Entity Framework Core **8**
- SQL Server
- JWT Authentication

### Frontend
- Angular **17**
- TypeScript
- Bootstrap **5**

## Base de datos

La base de datos **NO se incluye físicamente** en el repositorio.

Fue creada mediante **Entity Framework Core Migrations**.

### Comando para generar la base de datos

Desde la carpeta del proyecto backend:

dotnet ef database update

## Usuarios y roles

El sistema maneja autenticación mediante **JWT** y control de acceso basado en **roles**, lo que permite restringir las acciones disponibles según el tipo de usuario.

### Usuario Administrador (creado por defecto)

- **Usuario:** Administrador  
- **Contraseña:** Admin123!  
- **Rol:** Administrador  

El usuario administrador tiene acceso completo al sistema y puede realizar las siguientes acciones:

- CRUD de **Tiendas**
- CRUD de **Artículos**
- CRUD de **Clientes**

Este usuario se crea automáticamente para permitir la administración inicial del sistema.

---

### Usuario Cliente

El usuario con rol **Cliente** tiene acceso limitado únicamente a las funciones de compra. Puede:

- Ver artículos disponibles
- Agregar artículos a su carrito
- Realizar compras
- Ver sus compras realizadas

El usuario cliente **no tiene acceso** a módulos administrativos ni a operaciones de gestión (CRUD).

## Configuración de conexiones y URLs

### Backend (ASP.NET Core)

La conexión a la base de datos y la configuración principal del backend se encuentran en el archivo:

- `appsettings.json`

- Configuración requerida:
  - Cadena de conexión a la base de datos (`ConnectionStrings`)
  - URL y puertos del backend
 
## Frontend (Angular)

- Archivo de configuración:
  - `src/environments/environment.ts`

- Configuración requerida:
  - URL base de la API (`apiUrl`)

