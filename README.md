# Logistics API (.NET 9)

API REST de gestion de envios y logistica, implementada con Clean Architecture (Hexagonal) + DDD.

## Instrucciones para ejecutar localmente

### Requisitos previos

- SDK .NET 9 instalado
- SQL Server disponible (local o remoto)

### Paso a paso

```bash
cd D:/jonathan/git/otros/prueba_tecnica
dotnet restore
dotnet run --project Logistics.API
```

Cuando la API inicie, puedes verla en:

- http://localhost:5267/swagger
- https://localhost:7151/swagger

### Ejecutar pruebas

```bash
dotnet test
```

## Arquitectura elegida y justificacion

La solucion esta separada por capas:

- Logistics.Domain: entidades, value objects, enums, reglas de negocio, interfaces y excepciones de dominio.
- Logistics.Application: casos de uso CQRS (commands/queries + handlers), DTOs, validaciones y orquestacion.
- Logistics.Infrastructure: EF Core, DbContext, repositorios, UnitOfWork y persistencia.
- Logistics.API: controladores REST, middleware de errores, versionado, Swagger y logging.
- Logistics.Tests.Unit y Logistics.Tests.Integration: validan reglas de negocio y comportamiento de endpoints.

Justificacion:

- Separa responsabilidades para mantener bajo acoplamiento entre dominio, infraestructura y transporte HTTP.
- Facilita pruebas unitarias e integracion al aislar reglas de negocio de la base de datos.
- Mejora mantenibilidad y escalabilidad cuando crecen endpoints, casos de uso y proveedores externos.

## Tecnologias utilizadas

- .NET 9
- ASP.NET Core Web API
- Entity Framework Core + SQL Server
- FluentValidation
- AutoMapper
- Serilog
- Swagger / OpenAPI
- xUnit + FluentAssertions + Moq

## Endpoints principales

- POST /api/v1/envios
- GET /api/v1/envios/{codigo}
- GET /api/v1/envios
- PUT /api/v1/envios/{id}/estado
- PUT /api/v1/envios/{id}/asignar
- GET /api/v1/envios/atrasados?from=2026-01-01&to=2026-12-31
- GET /api/v1/conductores
- GET /api/v1/conductores/{id}/metricas
- GET /api/v1/vehiculos
- GET /api/v1/vehiculos/disponibles

## Ejemplos de llamadas a la API (curl)

Crear envio:

```bash
curl -X POST "http://localhost:5267/api/v1/envios" \
  -H "Content-Type: application/json" \
  -d '{
    "nombreRemitente": "Ana",
    "telefonoRemitente": "3001234567",
    "direccionRemitente": "Calle 1",
    "nombreDestinatario": "Luis",
    "telefonoDestinatario": "3007654321",
    "direccionDestinatario": "Carrera 2",
    "pesoKg": 3,
    "largoCm": 20,
    "anchoCm": 20,
    "altoCm": 20,
    "tipoPaquete": 2,
    "tipoServicio": 1,
    "ciudadOrigen": "Bogota",
    "ciudadDestino": "Cali"
  }'
```

Listar conductores (para obtener conductorId):

```bash
curl "http://localhost:5267/api/v1/conductores"
```

Asignar envio a conductor:

```bash
curl -X PUT "http://localhost:5267/api/v1/envios/{envioId}/asignar" \
  -H "Content-Type: application/json" \
  -d '{
    "conductorId": "{conductorId}",
    "usuarioResponsable": "tester"
  }'
```

Cambiar estado de envio:

```bash
curl -X PUT "http://localhost:5267/api/v1/envios/{envioId}/estado" \
  -H "Content-Type: application/json" \
  -d '{
    "estadoNuevo": 5,
    "motivo": "Cliente cancela",
    "usuarioResponsable": "operador"
  }'
```

## Nota sobre Postman

Si prefieres Postman, puedes importar los ejemplos curl anteriores directamente desde la opcion Import > Raw text.

## Notas

- El seed inicial crea conductores y vehiculos para pruebas.
- La API usa validaciones de negocio para peso, dimensiones, estados y asignacion de recursos.
