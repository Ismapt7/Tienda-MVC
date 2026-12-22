# Tienda-MVC

Aplicación web sencilla para la gestión de una tienda pequeña. Permite administrar productos y categorías desde una interfaz web clara y fácil de usar.

## Funcionalidades

- **Inicio:** página principal con acceso rápido a los módulos del sistema.
- **Productos:** listar, crear, editar, ver detalle y eliminar productos.
- **Categorías:** listar, crear, editar, ver detalle y eliminar categorías.
- **Relación producto-categoría:** al registrar un producto se selecciona la categoría por nombre (sin escribir ID).
- **Validaciones:** campos obligatorios y validación de datos (por ejemplo, el stock no permite valores negativos), con mensajes en español.
- **Indicador de stock:** en el listado se resalta cuando un producto tiene stock bajo.

## Tecnologías utilizadas

- **C# / ASP.NET Core MVC** (.NET)
- **Entity Framework Core**
- **SQL Server**
- **Bootstrap 5** (diseño de interfaz)
- **Razor Views** (HTML + C#)

## Estructura del proyecto

- `WebApplication1/Controllers/` — controladores (lógica de la aplicación).
- `WebApplication1/Models/` — modelos (`Producto`, `Categoria`).
- `WebApplication1/Data/` — contexto de base de datos (`TiendaContext`).
- `WebApplication1/Views/` — vistas Razor (interfaz de usuario).
- `WebApplication1/wwwroot/` — archivos estáticos (CSS, JS, librerías).

## Cómo ejecutar

1. Abrir la solución/proyecto en Visual Studio.
2. Configurar la cadena de conexión `Tienda` en `WebApplication1/appsettings.json` apuntando a tu SQL Server.
3. Asegurarte de que la base de datos tenga las tablas `Categorias` y `Productos`.
4. Ejecutar el proyecto (F5 o `dotnet run`).
5. Abrir en el navegador: `https://localhost:<puerto>`.

## Objetivo del proyecto

Proyecto desarrollado como práctica para reforzar conceptos de desarrollo web con ASP.NET Core MVC, CRUD, conexión a base de datos con Entity Framework Core y diseño de interfaces con Bootstrap.
