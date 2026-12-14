# EnergyBill API — contexto del proyecto

## Objetivo
API de facturación eléctrica construida con .NET moderno: ASP.NET Core, EF Core, SQL Server, tests, Docker, CI/CD y despliegue en cloud.
Usa precios reales del mercado eléctrico europeo (ENTSO-E).

## Decisiones técnicas
- SDK .NET 10 (LTS), TargetFramework `net10.0`. `global.json` en la raíz.
- SQL Server Developer en Docker (`mcr.microsoft.com/mssql/server:2022-latest`), puerto 1433.
- EF Core code-first con migraciones (`dotnet ef`).
- Secretos (cadena de conexión, API keys) en `dotnet user-secrets`, nunca en el repo.
- Tests con xUnit.

## Estructura
```
EnergyBill/
├── global.json
├── EnergyBill.slnx
├── src/EnergyBill.Api/
└── tests/EnergyBill.Tests/
```
Por ahora entidades y DbContext viven en `EnergyBill.Api`. Más adelante: refactor a `EnergyBill.Domain` y `EnergyBill.Infrastructure`.

## Dominio
Entidades: `Customer`, `Tariff` (fija o indexada al precio de mercado), `MeterReading`, `Invoice` (Draft/Issued/Paid), `Payment`.
- Importar precios del mercado diario italiano desde la API de ENTSO-E con un BackgroundService diario.
- Calcular facturas: consumo × precio + cargos fijos + IVA. Lógica pura y testeable.
- Pagos idempotentes (un pago repetido no se cobra dos veces).
- Al emitir una factura, publicar evento `InvoiceIssued` (primero cola en memoria, luego Azure Service Bus).

## Plan de trabajo (una entidad a la vez, de punta a punta)
1. `Customer`: entidad → DbContext → migración → CRUD → tests. ← empezar aquí
2. `Tariff`, `MeterReading`, `Invoice`, `Payment` con el mismo ciclo.
3. Importador ENTSO-E.
4. Dockerfile + docker-compose (API + SQL Server).
5. GitHub Actions (build + tests) y despliegue en Azure App Service + Azure SQL.
6. Fase 2: frontend React + TypeScript y endpoint RAG ("¿por qué subió mi factura?").

## Convenciones
- Commits pequeños y frecuentes con mensajes claros.
- Antes de cambios grandes, proponer el plan y esperar confirmación.
- Explicar el porqué de las decisiones técnicas importantes.
