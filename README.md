# VSAFE Monitor Cloud

Plataforma propia de VENTEKS/VSAFE para monitorear en tiempo real equipos VSAFE fabricados e
integrados internamente: cajas inteligentes, recicladores de efectivo, depositadores, kioscos y
equipos VSAFE Vault. **Demo funcional y navegable** — sin hardware real ni plataformas de
terceros como núcleo (equipos, telemetría y fallas son simulados).

> Propiedad intelectual 100% VSAFE: portal, agente simulador, protocolo de aplicación, motor de
> reglas, sistema de alarmas y experiencia de usuario son propios del proyecto.

## Flujo de demo cubierto

1. Se selecciona un equipo simulado (desde el **Panel de control del simulador** o dejando que el
   agente elija uno al azar cada ~60s).
2. Se activa el escenario de falla (ej. atasco de billete).
3. El simulador publica el evento por MQTT.
4. El backend recibe el evento (`MqttSubscriberService`) y lo guarda como `DeviceEvent`.
5. El **motor de reglas** (`AlarmEngineService`) evalúa las `AlarmRule` configurables que
   coinciden (alcance, condiciones, duración, repetición, cooldown, mantenimiento).
6. Se crea una **alarma** (`Alarm`, estado `NEW`) con código, severidad, prioridad y componente
   afectado inferido.
7. La alarma aparece en tiempo real en el **Centro de Alarmas** (SignalR, sin refresh).
8. Un **monitorista reconoce** la alarma (`NEW → ACKNOWLEDGED`), quedando auditado con usuario,
   fecha, comentario.
9. Se **asigna un responsable** al incidente.
10. Se crea el **incidente** (automático según la regla, o manual desde la alarma) con folio,
    diagnóstico, causa raíz y solución editables.
11. Se crea un **ticket** formal de atención (folio, tipo de servicio, técnico asignado).
12. Se ejecuta un **diagnóstico remoto simulado** (u otra acción) publicado por MQTT.
13. El equipo simulado **responde** al comando.
14. La falla se **normaliza** (automáticamente al vencer la duración configurada, o al instante si
    se ejecuta una acción remota).
15. La alarma se **resuelve** (`RESOLVED`) y el incidente pasa a `RESOLVED`.
16. El incidente se **cierra**; opcionalmente la alarma se cierra manualmente o mediante
    **cierre automático** (`AutoCloseAfterMinutes` por regla).
17. Se calcula el **tiempo de atención** y el **cumplimiento de SLA** (con soporte de pausas:
    espera de cliente, falta de acceso, espera de refacción, mantenimiento programado).
18. Toda la actividad queda en **auditoría** con línea de tiempo consultable, correlacionada por
    `CorrelationId` desde el evento técnico hasta el cierre del ticket.

## Arquitectura

```
vsafe-monitor-cloud/
├── backend/                 .NET 8 / ASP.NET Core Web API (Clean Architecture)
│   ├── src/VsafeMonitor.Domain          entidades, enums (sin dependencias)
│   ├── src/VsafeMonitor.Application     DTOs, interfaces, motor de reglas (contratos)
│   ├── src/VsafeMonitor.Infrastructure  EF Core + Npgsql, MQTTnet, motor de reglas, seed
│   ├── src/VsafeMonitor.Api             REST + SignalR hub + Swagger + JWT auth
│   └── tests/VsafeMonitor.Tests         xUnit (101 pruebas: reglas, alarmas, SLA, MQTT, flujo completo)
├── simulator/VsafeMonitor.Simulator     Worker Service .NET 8, SQLite local, agente MQTT
├── frontend/vsafe-monitor-web           Next.js 14 + TypeScript + Tailwind + SignalR client
├── infra/scripts                        scripts de inicialización (Windows)
├── docker-compose.yml
└── .env.example
```

**Flujo de datos:** Simulador → MQTT (EMQX) → `VsafeMonitor.Api` (suscriptor MQTT embebido) →
PostgreSQL (EF Core) → SignalR Hub (`/hubs/monitor`) → Frontend Next.js (actualización en vivo,
sin polling para equipos/alarmas/incidentes/tickets/acciones remotas).

**Separación conceptual respetada:** `DeviceEvent` (técnico crudo) → `Alarm` (generada por
`AlarmRule`) → `Alert` (notificación a persona) → `Incident` (afectación operativa, agrupa
alarmas) → `Ticket` (registro formal). Todo correlacionado por `CorrelationId` y visible en
`AuditLogEntry` (línea de tiempo).

### Motor de reglas configurable

`AlarmRule` soporta condiciones simples y compuestas evaluadas por `RuleConditionEvaluator`
(puro, sin dependencias de base de datos):

- **Comparación**: igualdad, diferente, mayor que, menor que, rango (`IN_RANGE`).
- **Compuestas**: `AND` / `OR` anidados.
- **Presencia de eventos recientes**: `RECENT_EVENT_EXISTS` (para reglas que combinan varios
  tipos de evento, ej. regla 13).
- **Duración sostenida**: `DurationMinutes` — la condición debe mantenerse sin interrupción por
  N minutos antes de disparar (ej. CPU > 90% durante 5 min), rastreado en `RuleRuntimeState`.
- **Repetición en ventana**: `RepetitionCount` + `RepetitionWindowMinutes` (ej. 5 atascos de
  billete en 24h).
- **Ausencia de heartbeat**: `HeartbeatAbsenceMinutes` (evaluado periódicamente, no por evento).
- **Cooldown**: `CooldownMinutes` evita alarmas duplicadas del mismo equipo/regla en ventanas
  cortas.
- **Cierre automático**: `AutoCloseAfterMinutes` cierra alarmas `RESOLVED` sin intervención tras
  N minutos (`AlarmAutoCloseWatcherService`).
- **Supresión durante mantenimiento**: si el equipo está en `MAINTENANCE` y la regla tiene
  `SuppressDuringMaintenance=true`, la alarma se crea silenciada (estado `MAINTENANCE`, sin
  incidente ni notificaciones).
- **Alcance**: por cliente, sucursal, modelo de equipo, equipo específico y/o tipo de componente
  (`RuleScopeMatcher`, aislamiento multi-tenant).

Las 14 reglas solicitadas (`R01`–`R14`) están sembradas junto con 6 reglas de continuidad
(`R15`–`R20`) en [`DbSeeder.cs`](backend/src/VsafeMonitor.Infrastructure/Persistence/Seed/DbSeeder.cs).

### Estados de alarma

`NEW → UNASSIGNED/ASSIGNED → ACKNOWLEDGED → DIAGNOSING → (REMOTE_ATTENTION | WAITING_FOR_CUSTOMER
| WAITING_FOR_PART → VISIT_SCHEDULED → TECHNICIAN_ON_SITE) → RESOLVED → CLOSED`, con
`REOPENED`, `FALSE_POSITIVE`, `DUPLICATE`, `SUPPRESSED` y `MAINTENANCE` como estados adicionales.
Las transiciones válidas están definidas en
[`AlarmStateMachine.cs`](backend/src/VsafeMonitor.Application/Rules/AlarmStateMachine.cs) y cada
cambio se audita en `AlarmStateTransition` (usuario, fecha, estado anterior/nuevo, comentario,
motivo, evidencia opcional).

### Panel de control del simulador

Pantalla `/simulator` (menú lateral) que permite **activar** o **normalizar** manualmente
cualquiera de los 16 escenarios de falla en cualquier equipo, con severidad y duración
configurables, más un botón de **escenario compuesto** (vibración → temperatura → pérdida de
energía en secuencia) para demostrar la regla 13. El backend publica el comando por MQTT
(`vsafe/v1/{serial}/simulate`); el simulador lo procesa igual que sus fallas automáticas.

### Por qué no hay Redis en este demo

El backend corre como una sola instancia de ASP.NET Core que hospeda SignalR, la ingesta MQTT y
la API REST en el mismo proceso — no hay necesidad de un backplane de SignalR ni caché
distribuida para esta escala de demo. Se documenta como decisión consciente (`Redis únicamente
cuando sea necesario`); agregarlo sería trivial (`AddStackExchangeRedis` + backplane) si se migra
a múltiples instancias del API.

## Prerrequisitos (Windows)

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) con WSL2 habilitado
- (Opcional, solo si vas a desarrollar sin Docker) [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) y [Node.js 20+](https://nodejs.org)

## Arranque rápido

```powershell
git clone <este-repositorio>
cd vsafe-monitor-cloud
copy .env.example .env
docker compose up --build
```

O usa el script de inicialización, que valida prerequisitos y espera a que la API esté saludable:

```powershell
powershell -ExecutionPolicy Bypass -File .\infra\scripts\init-windows.ps1
```

La primera vez tarda varios minutos (build de 3 imágenes + descarga de Postgres/EMQX). Al
terminar:

| Servicio | URL |
|---|---|
| Frontend | http://localhost:3000 |
| API (Swagger) | http://localhost:5080/swagger |
| API health check | http://localhost:5080/health |
| EMQX Dashboard | http://localhost:18083 (usuario `admin`, password `public`) |
| PostgreSQL | localhost:5432 (usuario/clave en `.env`) |

Las migraciones de EF Core y los datos de demostración se aplican **automáticamente** al iniciar
la API (no se requiere ningún paso manual).

### Reiniciar con datos frescos

```powershell
powershell -ExecutionPolicy Bypass -File .\infra\scripts\reset-demo-data.ps1
```

Esto borra los volúmenes de PostgreSQL y del simulador (SQLite) y vuelve a sembrar todo desde
cero.

### Detener el entorno

```bash
docker compose down       # detiene contenedores, conserva datos
docker compose down -v    # detiene y borra todos los datos (equivalente a reset)
```

## Credenciales demo

Contraseña para todos: **`Vsafe2026!`**

| Rol | Correo |
|---|---|
| Administrador | admin@vsafe.demo |
| Monitorista | monitorista@vsafe.demo |
| Soporte | soporte@vsafe.demo |
| Supervisor | supervisor@vsafe.demo |
| Dirección | direccion@vsafe.demo |
| Cliente (acceso restringido) | cliente@vsafe.demo |

## Cómo presentar la demo en vivo

### Opción A — Escenario dirigido (recomendado, atasco de billete)

1. Inicia sesión como **Monitorista** (`monitorista@vsafe.demo` / `Vsafe2026!`).
2. En **Dashboard** verás los 30 equipos en línea, KPIs y salud por cliente actualizándose solos.
3. Ve a **Simulador** (menú lateral). Selecciona un equipo `VSAFE Cash 400` (reciclador),
   escenario **Atasco de billete**, severidad **Crítico**, duración 300–600s, y pulsa
   **Activar falla**.
4. En **Alarmas** aparece de inmediato (sin refrescar) una alarma nueva con código
   `R07-BILL-JAM`, severidad crítica, componente "Módulo Reciclador" y SLA a 30 min.
5. Desde el menú de acciones de la fila (⋮): **Reconocer** → **Crear incidente** → en el
   incidente, **Asignar** un responsable → **Crear ticket**.
6. Desde **Equipos → [equipo] → Acciones remotas simuladas**, ejecuta **Diagnóstico remoto**.
   El comando se publica por MQTT; el equipo simulado responde en 2–5s y la falla se normaliza
   automáticamente (equivalente a volver al panel del simulador y pulsar **Normalizar falla**).
7. La alarma pasa a **Resuelta**; en el incidente, pulsa **Resolver** y luego **Cerrar** — se
   calcula el tiempo de atención y el cumplimiento de SLA.
8. Cierra el ticket. Revisa la **línea de tiempo** del incidente y la vista global de
   **Auditoría** para ver cada paso correlacionado.

### Opción B — Flujo espontáneo

El simulador también genera una falla aleatoria cada ~60 segundos en un equipo sano al azar (ver
logs: `docker compose logs -f simulator`, busca `FALLA INYECTADA`). Úsalo para mostrar que el
sistema reacciona sin intervención humana; luego sigue los pasos 5–8 de la Opción A sobre esa
alarma.

### Escenario compuesto (regla 13)

En **Simulador → Escenario compuesto**, pulsa **Iniciar ataque físico combinado** sobre un
equipo `VSAFE Vault FJ01`. El backend dispara vibración → temperatura → pérdida de energía en
secuencia (3s entre cada uno); al recibir el tercer evento, la regla `R13-ATTACK-COMBO` detecta
que los tres ocurrieron en la misma ventana y genera una alarma crítica de "Posible ataque físico
(combinado)".

> Nota: las alarmas/incidentes precargados como datos de demostración (histórico) pueden
> reconocerse/asignarse/cerrarse normalmente, pero las **acciones remotas** solo normalizan
> fallas que el simulador generó en vivo durante esta sesión (vía escenario automático o panel de
> control), ya que el agente no tiene conocimiento de fallas insertadas directamente en la base de
> datos como dato semilla. [VALIDAR CON DESARROLLO] si se requiere que el simulador lea su estado
> de fallas desde el backend en vez de mantenerlo solo localmente en SQLite.

## Variables de entorno (`.env`)

Ver [`.env.example`](.env.example) para la lista completa y valores por defecto. Los más
relevantes:

- `JWT_SIGNING_KEY`: cámbiala en cualquier despliegue que no sea tu demo local.
- `NEXT_PUBLIC_API_URL` / `NEXT_PUBLIC_HUB_URL`: deben ser URLs alcanzables desde el **navegador**
  del usuario (no nombres de servicio Docker), ya que se usan del lado del cliente.
- `SIMULATOR_FAULT_INTERVAL_SECONDS` / `SIMULATOR_FAULT_PROBABILITY`: controla qué tan seguido
  el simulador inyecta fallas (útil para acelerar/ralentizar la demo).

## Desarrollo local (sin Docker para un componente específico)

```powershell
# Backend
cd backend
dotnet run --project src/VsafeMonitor.Api
# requiere Postgres y EMQX corriendo (docker compose up postgres emqx)

# Simulador
cd simulator/VsafeMonitor.Simulator
dotnet run

# Frontend
cd frontend/vsafe-monitor-web
npm install
npm run dev
```

## Pruebas

```powershell
# Backend (xUnit) - 101 pruebas: reglas, alarmas, incidentes, SLA, MQTT, flujo completo
cd backend
dotnet test

# Frontend (build + type-check)
cd frontend/vsafe-monitor-web
npm run build

# Playwright (flujos principales) - requiere el entorno corriendo (docker compose up)
cd frontend/vsafe-monitor-web
npx playwright install chromium   # primera vez
npm run test:e2e
```

Las pruebas Playwright cubren login exitoso + carga del dashboard con KPIs, y el manejo de
credenciales inválidas (`e2e/login-and-dashboard.spec.ts`). Se ejecutan contra
`http://localhost:3000` por defecto (configurable con `E2E_BASE_URL`).

### Cobertura de las 101 pruebas de backend

| Área | Archivo | Qué valida |
|---|---|---|
| Evaluación de reglas | `Rules/RuleConditionEvaluatorTests.cs` | igualdad, diferente, mayor/menor que, rango, AND/OR, eventos recientes (regla 13) |
| Máquina de estados | `Rules/AlarmStateMachineTests.cs` | transiciones válidas e inválidas, estados terminales/activos |
| Alcance / tenant isolation | `Rules/RuleScopeMatcherTests.cs` | reglas por cliente, sucursal, modelo, equipo, componente |
| Mapeo de componentes | `Rules/EventComponentMapperTests.cs` | tipos de evento sin componente asociado devuelven `null` (no un valor por defecto incorrecto) |
| Cálculo de SLA | `Common/SlaCalculatorTests.cs`, `Common/HealthScoreCalculatorTests.cs` | objetivos por severidad, incumplimiento |
| Apertura/deduplicación/cooldown | `Integration/AlarmEngineServiceTests.cs` | contra PostgreSQL vía InMemory: alarma+incidente, repetición, cooldown, mantenimiento |
| Cierre automático | `Integration/AlarmAutoCloseWatcherServiceTests.cs` | `AutoCloseAfterMinutes` cumplido/no cumplido |
| Transiciones vía servicio + pausas de SLA | `Integration/AlarmActionServiceTests.cs`, `Integration/IncidentServiceTests.cs` | ciclo de vida completo, pausar/reanudar SLA |
| Contratos MQTT | `Integration/MqttContractsTests.cs` | round-trip JSON, compatibilidad hacia atrás, topics |
| Flujo completo | `Integration/FullAlarmFlowTests.cs` | escenario de atasco de billete de extremo a extremo a nivel de servicio |

> Nota de ingeniería: las pruebas de integración usan el proveedor `InMemory` de EF Core, que no
> valida traducción SQL. Durante el desarrollo se encontraron y corrigieron 3 bugs reales que solo
> se manifestaban contra PostgreSQL (traducción de expresiones LINQ con métodos locales,
> `OrderBy` después de `Select` a un DTO, y `Dictionary.GetValueOrDefault` con tipo de valor no
> nullable) — verificados ejecutando el escenario completo contra Docker Compose, no solo con
> pruebas unitarias. Verificar siempre contra el entorno real antes de dar por cerrada una fase.
>
> Un 4.º bug se encontró durante una verificación en vivo posterior, ejecutando el flujo manual
> completo (reconocer → asignar → diagnóstico remoto → ticket → resolver) sobre Docker: en
> `simulator/VsafeMonitor.Simulator/Workers/CommandListenerWorker.cs`, cualquier comando remoto
> recibido —incluyendo `REMOTE_DIAGNOSTIC` y `PING`, que son de solo lectura— llamaba
> incondicionalmente a `FaultInjectionWorker.ForceRecoveryAsync`, normalizando la falla activa como
> efecto secundario. Esto resolvía la alarma automáticamente ~3 segundos después de solicitar un
> diagnóstico remoto, antes de poder completar el flujo manual de reconocimiento/asignación/ticket.
> Causa raíz: el manejador de comandos no distinguía entre acciones de remediación (`CLEAR_JAM`,
> `RESTART_SERVICE`, `RESTART_APPLICATION`, `REBOOT_DEVICE`, `UNLOCK_DOOR_REMOTE`) y acciones de
> solo diagnóstico. Corregido restringiendo la normalización automática a la lista de tipos de
> remediación; verificado en vivo que `REMOTE_DIAGNOSTIC` ya no resuelve la alarma y que `CLEAR_JAM`
> sigue haciéndolo correctamente.

## Modelo de datos (resumen)

`Client` 1—N `Branch` 1—N `Device` N—1 `DeviceModel`; `Device` 1—N `Component`,
`TelemetrySnapshot`, `DeviceEvent`. `AlarmRule` + `DeviceEvent` → `Alarm` → `Alert` (a `User`) y
`Alarm` N—N `Incident` (vía `IncidentAlarm`) → `Ticket`, `RemoteAction`. `AuditLogEntry`
correlaciona todo por `CorrelationId`. Ver [`backend/src/VsafeMonitor.Domain/Entities`](backend/src/VsafeMonitor.Domain/Entities).

## Estados de equipo y colores

| Estado | Color | Icono |
|---|---|---|
| ONLINE | Verde | ✓ |
| ONLINE_WITH_WARNING | Amarillo | ⚠ |
| DEGRADED / PARTIAL_SERVICE | Naranja | ⚠ |
| OUT_OF_SERVICE / SECURITY_LOCK | Rojo | ✕ / 🔒 |
| OFFLINE / WAITING_FOR_PART / RETIRED / UNKNOWN | Gris | 📶✕ |
| MAINTENANCE | Azul | 🔧 |

El color nunca es el único indicador: cada estado incluye icono y texto (ver
[`frontend/vsafe-monitor-web/src/lib/status.ts`](frontend/vsafe-monitor-web/src/lib/status.ts)).

## Supuestos documentados `[VALIDAR CON DESARROLLO]`

- **Protocolo MQTT propio**: topics `vsafe/v1/{serial}/{heartbeat|telemetry|event|command}` con
  payload JSON propio. No es un protocolo de hardware real. Ver
  [`MqttContracts.cs`](backend/src/VsafeMonitor.Infrastructure/Mqtt/MqttContracts.cs).
- **Comandos de acción remota**: `REMOTE_DIAGNOSTIC`, `RESTART_SERVICE`,
  `RESTART_APPLICATION`, `REBOOT_DEVICE`, `CLEAR_JAM`, `UNLOCK_DOOR_REMOTE`, `PING` — nombres
  propios, no corresponden a comandos de hardware real.
- **Fórmula de Health Score**: 40% disponibilidad + 40% ausencia de alarmas activas (ponderado
  por severidad) + 20% uso de recursos. Ajustar pesos con negocio real.
- **SLA por severidad**: crítico 30 min, degradado 120 min, advertencia 480 min, normal 24h (por
  defecto; cada `AlarmRule` puede sobreescribirlo con `SlaTargetMinutes`).
- **Capacidades de modelos VSAFE** (Cash 200/400, Vault FJ01, Kiosk 21, PayHub S300): genéricas y
  configurables, no reflejan especificaciones reales de hardware.
- **Severidad vs. prioridad**: `Severity` (normal/advertencia/degradado/crítico) mide el impacto
  técnico reportado por la regla; `AlarmPriority` (baja/media/alta/crítica) mide el orden de
  atención y puede reasignarse manualmente sin cambiar la severidad original.
- **Escenario compuesto (regla 13)**: la secuencia vibración → temperatura → pérdida de energía
  la orquesta el backend (`SimulatorController.AttackCombo`) publicando 3 comandos MQTT
  espaciados 3s, no el simulador de forma autónoma. [VALIDAR CON DESARROLLO] si el patrón real de
  un ataque físico debe modelarse distinto.
- **Grupo de soporte** (`Incident.SupportGroup`): texto libre de ejemplo ("Soporte Nivel 1/2",
  "Ingeniería de Campo"), no un catálogo validado contra una estructura organizacional real.

## Backlog priorizado (siguientes fases)

1. Gestión de usuarios/roles desde la UI (alta/edición, hoy son datos semilla).
2. Editor visual de `AlarmRule` y su árbol de condiciones desde el dashboard (hoy son datos
   semilla, editables solo vía API/base de datos directamente).
3. Notificaciones por correo/SMS reales para `Alert` (hoy solo `IN_APP`, simulado en BD).
4. Reportes exportables (PDF/Excel) de incidentes, tickets y cumplimiento de SLA.
5. Multi-tenancy más estricto para el rol `CLIENTE` (hoy filtra por `ClientId` a nivel de dato
   semilla; falta aplicar el filtro en cada endpoint del API).
6. Backplane Redis para SignalR si se escala el API a múltiples instancias.
7. Suite Playwright ampliada: reconocer alarma, crear incidente/ticket, pausar SLA, panel del
   simulador — como prueba de regresión de CI (hoy solo cubre login y carga del dashboard).
8. WebSockets para la ventana de telemetría en vivo del detalle de equipo (hoy se refresca cada
   15s vía el push de `DeviceUpdated`, pero el gráfico usa el REST inicial + refresco manual).
9. Refacciones simuladas (`TicketPart`) y evidencia de tickets ya existen en el backend/API; falta
   exponerlas en la UI del detalle de ticket (hoy solo se editan diagnóstico/actividades).
10. Vista de detalle de ticket dedicada (`/tickets/[id]`) — hoy la edición completa de un ticket
    solo es posible vía API; la UI solo permite crear y ver el listado.

## Solución de problemas

- **`docker compose up` falla con error de Docker Desktop**: asegúrate de que Docker Desktop esté
  corriendo (icono de la bandeja del sistema) y que WSL2 esté instalado (`wsl -l -v`).
- **El frontend no conecta al API**: revisa que `NEXT_PUBLIC_API_URL` en `.env` apunte a una URL
  alcanzable desde tu navegador (por defecto `http://localhost:5080`).
- **No aparecen equipos / telemetría**: revisa `docker compose logs api` y
  `docker compose logs simulator` — ambos deben mostrar "Conectado al broker MQTT".
- **Puertos ocupados**: cambia `API_PORT`, `WEB_PORT`, `POSTGRES_PORT`, `MQTT_PORT` o
  `EMQX_DASHBOARD_PORT` en `.env`.
