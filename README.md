# SmartMarket Distributed

Proyecto educativo incremental para la Certificación 4 de arquitectura y desarrollo de sistemas distribuidos con .NET.

## Tecnologías base

- .NET SDK 10.0.300.
- ASP.NET Core 10.
- C# 14.
- Entity Framework Core 10.0.15.
- Npgsql Entity Framework Core 10.0.4.
- PostgreSQL 17.12.
- Docker Compose.
- Git.
- Visual Studio Code.

## Microservicios

| Servicio | Puerto | Base de datos |
|---|---:|---|
| Catalog.Api | 5001 | catalog_db |
| Orders.Api | 5002 | orders_db |
| Inventory.Api | 5003 | inventory_db |

## Preparación inicial

1. Instalar las herramientas requeridas.
2. Crear el archivo .env a partir de .env.example.
3. Configurar las cadenas de conexión mediante User Secrets.
4. Iniciar PostgreSQL mediante Docker Compose.
5. Restaurar las herramientas y dependencias.
6. Aplicar las migraciones de cada microservicio.
7. Compilar la solución.

## Operación del entorno

- Iniciar: `.\scripts\start.ps1`
- Validar: `.\scripts\validate.ps1`
- Detener: `.\scripts\stop.ps1`
- Detener todo: `.\scripts\stop.ps1 -StopDatabase`
- Reiniciar: `.\scripts\reset.ps1`

## Health Checks

Cada microservicio dispone de:

- GET /health
- GET /health/live
- GET /health/ready

## Datos iniciales

- Cinco productos registrados.
- Cinco registros de inventario.
- 245 unidades disponibles.
- Cero unidades reservadas.
- Cero pedidos registrados.

## Checkpoints

| Tag | Descripción |
|---|---|
| session-00-solution | Solución base |
| session-00-postgres | Infraestructura PostgreSQL |
| session-00-catalog | Persistencia de catálogo |
| session-00-inventory | Persistencia de inventario |
| session-00-orders | Persistencia de pedidos |
| session-00-end | Preparación técnica completada |

## Estado arquitectónico inicial

Los microservicios funcionan de manera independiente y utilizan bases de datos lógicamente aisladas dentro de una instancia PostgreSQL.

La comunicación REST, gRPC, mensajería asíncrona, consistencia distribuida, modernización de sistemas legacy, serverless, Blazor, SignalR y seguridad serán incorporadas progresivamente durante la certificación.

## Seguridad

Las credenciales no deben almacenarse en el repositorio.

Los endpoints actuales son exclusivamente educativos y no deben exponerse públicamente sin implementar autenticación, autorización y las validaciones distribuidas correspondientes.