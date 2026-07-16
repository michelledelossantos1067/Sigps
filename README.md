## Entorno con Docker

### Requisitos previos
- Docker y Docker Compose instalados.
- Copiar `.env.example` a `.env` y definir una contraseña fuerte para `DB_SA_PASSWORD`
  (mínimo 8 caracteres, con mayúsculas, minúsculas, números y símbolos — requerido por SQL Server).

```bash
cp .env.example .env
```

### Levantar el entorno

```bash
docker-compose up --build
```

Esto levanta dos servicios:

| Servicio    | Descripción                                  | Puerto local |
|-------------|-----------------------------------------------|--------------|
| `api`       | API .NET 9 (SIGPS Backend)                    | `8080`       |
| `sqlserver` | SQL Server 2022                                | `1433`       |

La API queda disponible en `http://localhost:8080` y espera a que SQL Server
esté saludable (`healthcheck`) antes de iniciar.

### Aplicar migraciones de EF Core

La primera vez, con los contenedores corriendo, aplica las migraciones desde tu máquina host:

```bash
dotnet ef database update \
  --project sigps-backend.Infrastructure \
  --startup-project sigps-backend.Api \
  --connection "Server=localhost,1433;Database=SigpsDb;User Id=sa;Password=<tu-password>;TrustServerCertificate=True;"
```

### Detener y limpiar

```bash
docker-compose down
docker-compose down -v
```

### Ver logs

```bash
docker-compose logs -f api
```