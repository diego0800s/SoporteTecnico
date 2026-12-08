# SoporteTecnico

Sistema de escritorio para un negocio de soporte técnico de computadoras y laptops.
Proyecto final de C# (Windows Forms, .NET 10, SQL Server con ADO.NET).

## Módulos

- Clientes y equipos (laptops y computadoras de escritorio)
- Órdenes de servicio con detalle, técnico asignado y totales con impuesto
- Catálogo de servicios y refacciones, con importación desde CSV
- Tablero con indicadores del negocio
- Configuración (nombre del negocio, impuesto, horario, moneda) e idioma español / inglés

## Estructura

| Carpeta | Contenido |
| --- | --- |
| `SoporteTecnico/SoporteTecnico/Modelos` | Clases del dominio (Cliente, Equipo, Orden, ...) |
| `SoporteTecnico/SoporteTecnico/Datos` | Repositorios con consultas parametrizadas a SQL Server |
| `SoporteTecnico/SoporteTecnico/Servicios` | Reglas de negocio, CSV, configuración e idioma |
| `SoporteTecnico/SoporteTecnico/Formularios` | Pantallas de Windows Forms |
| `SoporteTecnicoDB.sql` | Script de la base de datos |
| `catalogo_prueba.csv` | Archivo de prueba para importar el catálogo (casos válidos e inválidos) |

## Cómo ejecutarlo

1. Ejecutar `SoporteTecnicoDB.sql` en SQL Server Management Studio.
2. Revisar la `CadenaConexion` en `SoporteTecnico/SoporteTecnico/appsettings.json` (nombre de tu instancia de SQL Server).
3. Abrir `SoporteTecnico/SoporteTecnico.slnx` en Visual Studio 2026 y presionar F5.

## Equipo

| Integrante | Responsabilidad |
| --- | --- |
| Diego | Estructura del proyecto, menú principal, configuración e idioma |
| Luis | Modelos, base de datos y módulo de clientes |
| Angel | Módulo de equipos y tablero |
| Brandon | Módulo de órdenes de servicio |
| Sebastian | Módulo de catálogo e importación CSV |
