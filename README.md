# NutriSoftware

[![CI](https://github.com/Guidouib/nutrisoftware/actions/workflows/ci.yml/badge.svg)](https://github.com/Guidouib/nutrisoftware/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![React 19](https://img.shields.io/badge/React-19-61DAFB?logo=react&logoColor=black)
![TypeScript](https://img.shields.io/badge/TypeScript-6-3178C6?logo=typescript&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-4169E1?logo=postgresql&logoColor=white)

Aplicación web SaaS para nutricionistas: pacientes, agenda, evaluaciones
nutricionales, planes de dieta, registro de consumo, seguimiento y reportes en
PDF, en un solo lugar.

Nació para reemplazar una planilla Excel con macros (NutriCAP) que se usaba en
consulta real. Al portarla aparecieron cuatro bugs que invalidaban sus totales
—por ejemplo, sumaba los nutrientes sin dato como cero—, y este sistema los
corrige.

<!--
  Demo en vivo: poné acá la URL de Netlify.
  **Demo:** https://TU-SITIO.netlify.app · usuario `demo@nutrisoftware.com` · clave `Nutri2026`
  (el API corre en el plan gratuito de Render: la primera carga puede tardar ~1 min)
-->

![Dashboard](docs/screenshots/dashboard.png)

| Seguimiento y evolución | Agenda de citas |
|---|---|
| ![Seguimiento](docs/screenshots/seguimiento.png) | ![Citas](docs/screenshots/citas.png) |
| **Pacientes** | **Tabla de alimentos** |
| ![Pacientes](docs/screenshots/pacientes.png) | ![Alimentos](docs/screenshots/alimentos.png) |

<sub>Todas las capturas usan datos ficticios de la cuenta demo.</sub>

---

## Funcionalidades

| Módulo | Qué hace |
|---|---|
| **Pacientes** | Ficha clínica, metas, historial y límite de pacientes por plan |
| **Citas** | Calendario mensual y semanal, estados, presencial / virtual |
| **Evaluaciones** | Antropometría ISAK (IMC, % grasa Durnin-Womersley y Jackson-Pollock, somatotipo, ICC), bioquímica, clínica, y protocolos para niño, adolescente, adulto y embarazada |
| **Curvas OMS** | Z-scores P/E, T/E, P/T e IMC/E con el método LMS y gráficas de crecimiento |
| **Dietas** | Constructor semanal por tiempo de comida, requerimientos (Mifflin-St Jeor) y cobertura de macros con semáforo; autoguardado |
| **Consumo** | Recordatorio de 24 h contra la Tabla Peruana de Composición de Alimentos (1.870 alimentos, 22 nutrientes) |
| **Seguimiento** | Línea de tiempo de consultas y gráficas de evolución |
| **Reportes PDF** | Planes y reportes generados en el servidor con QuestPDF |
| **Cuentas** | Registro con verificación por correo, JWT + refresh token, suscripción con vencimiento |

## Arquitectura

```
┌──────────────┐  /api/*   ┌─────────────────────────────────────────┐      ┌────────────┐
│  React SPA   │ ────────► │  ASP.NET Core API                        │ ───► │ PostgreSQL │
│  (Netlify)   │  proxy    │  API → Application → Domain              │      │   (Neon)   │
└──────────────┘           │          ▲                               │      └────────────┘
                           │   Infrastructure (EF Core, PDF, SMTP)    │
                           └─────────────────────────────────────────┘
                                         (Render, Docker)
```

**Backend — Clean Architecture**

- `Domain` — entidades, enums e interfaces de repositorio. Sin dependencias.
- `Application` — casos de uso con **MediatR** (comandos y consultas), DTOs,
  reglas de negocio puras (cálculo de consumo, política de contraseñas).
- `Infrastructure` — **EF Core 10 + Npgsql**, repositorios, JWT, BCrypt,
  QuestPDF, SMTP, migraciones y siembra de la tabla de alimentos.
- `API` — controladores, middleware de errores, filtro de suscripción,
  rate limiting, Serilog y Swagger.

**Frontend**

React 19 + TypeScript + Vite, TailwindCSS v4, TanStack Query,
React Hook Form + Zod, Zustand, React Router 7 y Recharts. El design system es
propio (`frontend/src/components/ui/`) y los cálculos clínicos viven en
funciones puras y probadas en `frontend/src/lib/`.

### Decisiones que vale la pena mencionar

- **"Sin dato" no es cero.** En la tabla de composición hay 5.009 celdas
  vacías sobre 41.140. Un nutriente ausente no suma y además se cuenta, así la
  interfaz advierte cuándo un total está incompleto en vez de subestimarlo.
- **Una tabla para siete evaluaciones.** Las evaluaciones comparten una tabla
  discriminada por tipo, con las mediciones en una columna `jsonb`: cambiar un
  formulario no exige migrar la base.
- **Composición congelada.** Cada ítem de consumo guarda copia de la
  composición usada, así corregir la tabla no altera recordatorios ya tomados.
- **Multi-tenant por nutricionista.** Cada consulta se filtra por el usuario
  autenticado; el filtro de suscripción corta el acceso al vencer el plan.
- **Secretos fuera del repo.** En producción el API se niega a arrancar sin
  secreto JWT, y en cualquier entorno rechaza el que alguna vez quedó en el
  historial público.

## Ejecutar en local

Requisitos: .NET SDK 10, Node 22, Docker.

```bash
# 1. Base de datos
docker compose up -d

# 2. API  →  http://localhost:5044  (Swagger en /swagger)
cd backend/src/NutriSoftware.API
cp appsettings.Development.example.json appsettings.Development.json
#    completá la cadena de conexión y un Jwt:Secret de 32+ caracteres
dotnet run

# 3. Frontend  →  http://localhost:5173  (proxy de /api al puerto 5044)
cd frontend
npm install
npm run dev
```

Las migraciones se aplican solas al arrancar el API. Con
`SembrarDatosDemo=true` se crea la cuenta `demo@nutrisoftware.com` / `Nutri2026`
con pacientes de ejemplo.

## Pruebas y calidad

```bash
cd backend  && dotnet test        # xUnit: cálculo de consumo, contraseñas, conexión
cd frontend && npm test           # Vitest: IMC, requerimientos, semáforo
cd frontend && npm run lint
```

Cada push y pull request corre el pipeline de
[GitHub Actions](.github/workflows/ci.yml): compila y prueba backend y
frontend, audita dependencias vulnerables y construye la imagen Docker.
Dependabot propone las actualizaciones semanalmente.

## Despliegue

Neon (PostgreSQL) + Render (API en Docker) + Netlify (frontend), todo en
planes gratuitos. Paso a paso en [docs/DEPLOY.md](docs/DEPLOY.md); lo que hay
que cambiar para atender pacientes reales en
[docs/PRODUCCION.md](docs/PRODUCCION.md).

## Estado y limitaciones

- Las curvas OMS usan una **tabla LMS abreviada** (puntos ancla interpolados).
  La interfaz lo avisa; antes de uso clínico real hay que cargar las tablas
  oficiales mes a mes en `frontend/src/lib/oms.ts`.
- Pendiente: portal del paciente y cobro automático (hoy la suscripción se
  extiende a mano con `scripts/suscripciones.ps1`).

## Documentación

- [docs/PLAN_SISTEMA.md](docs/PLAN_SISTEMA.md) — plan original: módulos, modelo de datos y roadmap
- [docs/DEPLOY.md](docs/DEPLOY.md) — despliegue de la demo
- [docs/PRODUCCION.md](docs/PRODUCCION.md) — checklist para producción
- [frontend/ui-style-guide.md](frontend/ui-style-guide.md) — guía visual

## Autor

**Guido** — [github.com/Guidouib](https://github.com/Guidouib)
