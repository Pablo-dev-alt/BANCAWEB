# BancaWeb

Sistema bancario web desarrollado en ASP.NET Core MVC con Entity Framework Core e implementación de base de datos en memoria.

## Descripción

BancaWeb es una aplicación web orientada a la gestión básica de cuentas bancarias y movimientos financieros. El sistema permite:

- Crear cuentas bancarias.
- Administrar saldos.
- Registrar movimientos (abonos y débitos).
- Realizar transferencias entre cuentas.
- Consultar cuentas mediante interfaz web y API REST.
- Manejar múltiples monedas (Bolivianos y Dólares).
- Aplicar conversión de moneda según tipo de transacción.

---

# Tecnologías utilizadas

- ASP.NET Core MVC (.NET 9)
- Entity Framework Core
- Base de datos InMemory
- Razor Views
- C#

---

# Estructura del proyecto

```text
BancaWeb/
│
├── Controllers/       # Controladores MVC y API
├── Data/              # Contexto de base de datos
├── Models/            # Modelos y enums
├── Services/          # Lógica de negocio
├── Views/             # Vistas Razor
├── wwwroot/           # Archivos estáticos
├── Program.cs         # Configuración principal
└── appsettings.json   # Configuración general
```

---

# Arquitectura

El proyecto sigue una arquitectura basada en capas:

## 1. Controllers
Responsables de manejar las solicitudes HTTP.

### Controladores principales

| Controlador | Función |
|---|---|
| CuentaController | Gestión de cuentas desde interfaz web |
| MovimientoController | Gestión de movimientos y transferencias |
| CuentaApiController | API REST para cuentas |
| HomeController | Vistas generales |

---

## 2. Services
Contienen la lógica de negocio.

### CuentaService
Funciones principales:

- Crear cuentas.
- Generar números de cuenta.
- Listar cuentas.
- Eliminación lógica.
- Conversión a DTO.

### MovimientoService
Funciones principales:

- Registrar débitos.
- Registrar abonos.
- Realizar transferencias.
- Aplicar conversiones monetarias.
- Validar saldo disponible.

---

## 3. Models

### Cuenta
Representa una cuenta bancaria.

Propiedades relevantes:

- NumeroCuenta
- NombreTitular
- Moneda
- Departamento
- Saldo
- Activo

### Movimiento
Representa una operación financiera.

Incluye:

- Tipo de transacción.
- Monto original.
- Monto aplicado.
- Fecha.
- Descripción.

### Enums

#### Moneda
- BOLIVIANOS
- DOLARES

#### TipoTransaccion
- DEBITO
- CREDITO
- ABONO

#### Departamento
- LA_PAZ
- ORURO
- POTOSI
- PANDO
- SANTA_CRUZ
- BENI
- COCHABAMBA
- TARIJA
- CHUQUISACA

---

# Base de datos

El sistema utiliza:

```csharp
UseInMemoryDatabase("BancaDB")
```

Esto significa que:

- Los datos se almacenan únicamente en memoria.
- Los datos se pierden al reiniciar la aplicación.
- Ideal para pruebas y desarrollo.

---

# Configuración principal

Archivo:

```text
Program.cs
```

Configuraciones importantes:

```csharp
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseInMemoryDatabase("BancaDB"));

builder.Services.AddScoped<CuentaService>();
builder.Services.AddScoped<MovimientoService>();
```

Ruta principal:

```csharp
{controller=Cuenta}/{action=Index}/{id?}
```

---

# API REST

## Endpoint base

```text
/api/CuentaApi
```

## Endpoints disponibles

### Obtener cuentas completas

```http
GET /api/CuentaApi
```

### Obtener cuentas simples

```http
GET /api/CuentaApi/simple
```

### Crear cuenta

```http
POST /api/CuentaApi
```

Ejemplo de body:

```json
{
  "primerNombre": "Juan",
  "apellidoPaterno": "Perez",
  "moneda": 0,
  "departamento": 1,
  "saldoInicial": 1000
}
```

---

# Generación de número de cuenta

Formato:

```text
{CM}-{CD}-{CORRELATIVO}
```

Ejemplo:

```text
201-01-000001
```

Donde:

| Segmento | Significado |
|---|---|
| CM | Código de moneda |
| CD | Código de departamento |
| CORRELATIVO | Número incremental |

### Monedas

| Código | Moneda |
|---|---|
| 201 | Bolivianos |
| 202 | Dólares |

---

# Conversión de moneda

Definida en:

```csharp
TipoCambio
```

Valores:

```csharp
public const decimal BOL_A_DOL = 6.86m;
public const decimal DOL_A_BOL = 6.91m;
```

El sistema aplica automáticamente conversiones dependiendo:

- Moneda de la cuenta.
- Moneda del movimiento.
- Tipo de transacción.

---

# Funcionalidades principales

## Gestión de cuentas

- Crear cuenta.
- Listar cuentas.
- Eliminación lógica.
- Consulta API.

## Movimientos

- Débitos.
- Abonos.
- Transferencias.
- Conversión automática.
- Validación de saldo.

---

# Ejecución del proyecto

## Requisitos

- .NET SDK 9

## Ejecutar

```bash
dotnet restore
dotnet run
```

La aplicación iniciará normalmente en:

```text
https://localhost:xxxx
```

---

# Mejoras recomendadas

- Implementar persistencia real con SQL Server o PostgreSQL.
- Agregar autenticación y autorización.
- Implementar JWT para la API.
- Agregar pruebas unitarias.
- Implementar logging estructurado.
- Validaciones avanzadas.
- Dockerización.
- Swagger/OpenAPI.

---

# Estado del proyecto

Proyecto funcional para fines académicos, pruebas técnicas y demostraciones de arquitectura MVC + EF Core.

---

# Autor

Proyecto desarrollado como sistema bancario de ejemplo en ASP.NET Core MVC.

