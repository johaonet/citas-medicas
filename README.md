# Clinic Appointments API

API REST para administrar doctores y citas medicas, construida como respuesta a la prueba tecnica de API .NET.

## Arquitectura

La solucion sigue una mezcla de Clean Architecture + arquitectura hexagonal:

- `ClinicAppointments.Domain`: entidades y enums del negocio.
- `ClinicAppointments.Application`: casos de uso, contratos, puertos (`Interfaces`), validaciones y reglas de negocio.
- `ClinicAppointments.Infrastructure`: adaptadores de salida, EF Core, SQLite, repositorios, migraciones e integracion con servicios tecnicos.
- `ClinicAppointments.Api`: adaptador de entrada HTTP, controladores, middleware y configuracion de Swagger.

Regla de dependencias:

- `Api` depende de `Application` e `Infrastructure`.
- `Infrastructure` depende de `Application` y `Domain`.
- `Application` depende de `Domain`.
- `Domain` no depende de ninguna otra capa.

## Requisitos cubiertos

- CRUD completo de doctores.
- CRUD funcional de citas con endpoint especifico para cancelacion.
- Validaciones de campos obligatorios.
- Reglas de negocio:
  - no traslape de citas activas por doctor
  - citas canceladas no bloquean horarios
  - no agendar con doctor inactivo
  - no modificar citas completadas
  - no eliminar doctores con citas futuras activas
- Filtros en `GET /api/appointments`
- Ordenamiento por `appointmentDate` o `createdAt`
- Paginacion con `page` y `pageSize`
- Persistencia con SQLite + EF Core
- Migraciones versionadas
- Swagger habilitado
- Manejo consistente de errores
- Dockerfile

## Tecnologias

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core 8
- SQLite
- Swagger / OpenAPI

## Como ejecutar

### Opcion 1: local

1. Restaurar herramientas:

```bash
dotnet tool restore
```

2. Ejecutar la API:

```bash
dotnet run --project ClinicAppointments.Api
```

La aplicacion aplica migraciones automaticamente al iniciar.

### Opcion 2: usando migracion manual

```bash
dotnet tool restore
dotnet tool run dotnet-ef database update --project ClinicAppointments.Infrastructure/ClinicAppointments.Infrastructure.csproj --startup-project ClinicAppointments.Api/ClinicAppointments.Api.csproj
dotnet run --project ClinicAppointments.Api
```

## Swagger

Al ejecutar la API, abrir:

- `https://localhost:xxxx/swagger`
- o `http://localhost:xxxx/swagger`

El puerto exacto depende del perfil de lanzamiento local. Tambien puedes revisar `ClinicAppointments.Api/Properties/launchSettings.json`.

## Base de datos

- Desarrollo: `ClinicAppointments.Api/clinic-appointments-dev.db`
- Default: `ClinicAppointments.Api/clinic-appointments.db`

Las migraciones estan en:

- `ClinicAppointments.Infrastructure/Persistence/Migrations`

## Endpoints principales

### Doctors

- `POST /api/doctors`
- `GET /api/doctors`
- `GET /api/doctors/{id}`
- `PUT /api/doctors/{id}`
- `DELETE /api/doctors/{id}`

### Appointments

- `POST /api/appointments`
- `GET /api/appointments`
- `GET /api/appointments/{id}`
- `PUT /api/appointments/{id}`
- `PATCH /api/appointments/{id}/cancel`

## Filtros de citas

`GET /api/appointments` soporta:

- `doctorId`
- `status`
- `patientName`
- `appointmentDateFrom`
- `appointmentDateTo`
- `page`
- `pageSize`
- `sortBy`
- `sortOrder`

Ejemplo:

```http
GET /api/appointments?status=Scheduled&doctorId=1&page=1&pageSize=10&sortBy=appointmentDate&sortOrder=asc
```

## Respuesta paginada

```json
{
  "data": [],
  "total": 0,
  "page": 1,
  "pageSize": 10
}
```

## Manejo de errores

Formato consistente:

```json
{
  "statusCode": 400,
  "message": "One or more validation errors occurred.",
  "traceId": "0H....",
  "errors": {
    "patientName": [
      "PatientName is required."
    ]
  }
}
```

## Notas de diseno

- La logica de negocio no esta en controladores ni en EF.
- Los controladores dependen de interfaces de aplicacion.
- Los repositorios son adaptadores de salida, implementados en `Infrastructure`.
- El `DbContext` solo vive en infraestructura.
- Las excepciones de negocio salen desde `Application` y se traducen en HTTP en la API.