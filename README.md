# WPF + EF Core (SQLite) — .NET 8

Basado en el tutorial de Microsoft *"Crear una aplicación de datos básica con WPF y Entity Framework 6"*, pero **adaptado a .NET 8** usando **Entity Framework Core 8** y **SQLite** (el tutorial original usa EF6 y .NET Framework).

## Requisitos
- Visual Studio 2022 (17.8+) con **.NET Desktop Development**
- Restaurar paquetes NuGet al abrir

## Ejecutar
1. Abrir `WpfEfCoreSimpleApp_NET8.csproj` en Visual Studio.
2. Compilar y ejecutar (**F5**). La BD `sample.db` se crea automáticamente y se carga con datos de ejemplo.

## Qué incluye
- **Master–detail**: `Customers` (DataGrid superior) y `Orders` (inferior).
- **CRUD** básico de clientes y pedidos (Agregar, Editar en la grilla, Eliminar, Guardar cambios).
- **EF Core + SQLite** con inicialización automática (`EnsureCreated` + seeding).

## Notas
- Puedes cambiar a SQL Server instalando `Microsoft.EntityFrameworkCore.SqlServer` y apuntando la conexión en `OnConfiguring`.
- Este ejemplo es compatible con MVVM moviendo `AppDbContext` a servicios y proyectando entidades a ViewModels (`ObservableCollection`, `ICommand`).

## Origen
Tutorial de referencia (usa EF6 y .NET Framework, **no** .NET 8): https://learn.microsoft.com/es-mx/visualstudio/data-tools/create-a-simple-data-application-with-wpf-and-entity-framework-6?view=vs-2022
