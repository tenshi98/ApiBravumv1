# ApiBravum (solución BravumCore)

API REST para la plataforma **Bravum**: gestión de restaurantes (comercios), sucursales, cartas/menús, platos, ingredientes, ofertas y cualidades funcionales (alérgenos, dietas, etc.), además de registro/inicio de sesión de usuarios y usuarios temporales (clientes finales con dispositivo). Está construida sobre **ASP.NET Web API 2 (.NET Framework 4.7.2)** con **Entity Framework 6 (Database First, EDMX)** y **SQL Server**.

## Tabla de Contenidos

1. [Tecnologías utilizadas](#1-tecnologías-utilizadas)
2. [Credenciales utilizadas](#2-credenciales-utilizadas)
3. [Características](#3-características)
4. [Requisitos](#4-requisitos)
5. [Instalación](#5-instalación)
6. [Scripts para crear la base de datos](#6-scripts-para-crear-la-base-de-datos)
7. [Configuración](#7-configuración)
8. [Cómo ejecutar el proyecto](#8-cómo-ejecutar-el-proyecto)
9. [Ejemplos de uso](#9-ejemplos-de-uso)
10. [Estructura de carpetas completa](#10-estructura-de-carpetas-completa)
11. [Explicación breve de cada módulo](#11-explicación-breve-de-cada-módulo)
12. [Migración a otras bases de datos](#12-migración-a-otras-bases-de-datos)
13. [Solución de problemas](#13-solución-de-problemas)
14. [Notas adicionales](#14-notas-adicionales)

Documentación complementaria: [CHANGELOG](CHANGELOG.md) · [Guía de contribución](CONTRIBUIR.md) · [Despliegue](docs/DESPLIEGUE.md) · [Seguridad](docs/SEGURIDAD.md) · [Referencia de la API](docs/API.md) · [Diagrama ER](docs/DIAGRAMA_ER.md) · [Colección Postman](docs/postman_collection.json)

---

## 1. Tecnologías utilizadas

| Componente | Detalle |
|---|---|
| Lenguaje / Framework | C#, .NET Framework **4.7.2** |
| Web | ASP.NET Web API **5.2.7** (hospedada en IIS, `System.Web`; `Global.asax`) |
| Enrutamiento | Atributos (`[RoutePrefix("api")]`, `[Route]`) + ruta convencional `api/{controller}/{id}` |
| CORS | `Microsoft.AspNet.WebApi.Cors` 5.2.7 (`[EnableCors("*", ...)]` en cada controlador) |
| ORM | **Entity Framework 6.4.4**, Database First con `BravumModel.edmx` (T4: `BravumModel.tt`, `BravumModel.Context.tt`) |
| Base de datos | **Microsoft SQL Server** (proveedor `System.Data.SqlClient`) |
| Serialización | Newtonsoft.Json 13.0.3 (`maxJsonLength` = 50 000 000) |
| Correo | `System.Net.Mail.SmtpClient` (SMTP, plantilla HTML) |
| IA | Paquete `OpenAI` 1.11.0 (`OpenAI_API`) en `ChatGPTService` |
| Traducción | Endpoint público `translate.googleapis.com` (cliente `gtx`) vía `WebClient`; paquetes Google.Cloud.Translation.V2 / Google.Apis.Translate.v2 / GoogleTranslateFreeApi referenciados |
| Documentos | DocumentFormat.OpenXml 2.18.0 (referenciado en `BravumCore.Data`) |
| IDE / build | Visual Studio 2019+ (`BravumCore.sln`, formato VS 16), MSBuild, NuGet (`packages.config`) |

## 2. Credenciales utilizadas

> **ADVERTENCIA:** los secretos se han reemplazado por marcadores `CAMBIAR_*`. Los valores reales se configuran localmente en `Web.config` (ignorado por git). Consulte [docs/SEGURIDAD.md](docs/SEGURIDAD.md).

| Recurso | Dato | Valor | Archivo de origen |
|---|---|---|---|
| SQL Server (AWS RDS) – cadena `BravumEntities1` | Servidor | `CAMBIAR_SERVIDOR_SQL,1433` | `BravumCore/Web.config`, `BravumCore/Web.Debug.config` |
| | Base de datos | `Bravum` | ídem |
| | Usuario | `CAMBIAR_USUARIO` | ídem |
| | Contraseña | `CAMBIAR_CLAVE` | ídem |
| SQL Server local – cadena **activa** `BravumEntities` | Servidor | `HEISENBERGDEV\\SQLEXPRESS` (autenticación integrada, `Trusted_Connection=True`) | `BravumCore/Web.config` |
| | Base de datos | `Bravum` | ídem |
| SQL Server de producción (cadena comentada) | Servidor | `CAMBIAR_SERVIDOR_SQL` | `BravumCore/Web.config`, `BravumCore/Web.Debug.config` (comentado) |
| | Base de datos | `bravumcl_production_2` | ídem |
| | Usuario / contraseña | `CAMBIAR_USUARIO` / `CAMBIAR_CLAVE` | ídem |
| SMTP | Servidor / puerto | `mail.bravum.cl` / `587` | `BravumCore/Web.config` (`appSettings`) |
| | Usuario | `contacto@bravum.cl` | ídem |
| | Contraseña | `CAMBIAR_CLAVE_SMTP` | ídem |
| OpenAI | API key | `CAMBIAR_API_KEY_OPENAI` (clave `OpenAIKey` en `appSettings`) | `BravumCore.Data/Implementations/ChatGPTService.cs` |
| Rutas de imágenes | `RutaRestaurant` | `E:\BravumImage\` | `BravumCore/Web.config` |
| | `RutaCliente` | `E:\Proyectos\Bravum\Restaurante\src\assets\Images\` | ídem |
| | `urlProduct` | `https://images.bravum.cl/images/` | ídem |
| API (autenticación propia) | — | **No hay** autenticación/autorización en los endpoints (ver [Notas adicionales](#14-notas-adicionales)) | — |

## 3. Características

- Alta, edición, listado y baja de **restaurantes** (comercios) y **sucursales**, con horarios de funcionamiento.
- Gestión de **cartas/menú**: creación, edición, listado (para administración y para el cliente final), detalle y eliminación; secciones y platos por carta.
- Gestión de **platos/productos**: alta, edición, búsqueda, eliminación, asignación de ingredientes, categorías y cualidades funcionales.
- **Ingredientes**, ingredientes maestros, categorías de ingredientes, **modificadores** y **subrecetas**.
- **Ofertas** comerciales y tipos de oferta.
- **Cualidades funcionales** (alérgenos, dietas) con unidades de medida; cualidades favoritas por usuario.
- **Usuarios**: registro con código de verificación por correo (OTP), inicio de sesión, edición de perfil.
- **Usuarios temporales** (por dispositivo): alta, login, edición; productos y cualidades favoritas.
- **Traducción automática** de textos de la carta a `en, fr, it, zh, ar, de, pt`.
- Validación de RUT chileno, catálogo de íconos y tablas paramétricas (`TabladeTablas`).
- Subida de imágenes (Base64 / arreglo de bytes) a disco.
- CORS abierto (`*`) para métodos `GET` y `POST`.

## 4. Requisitos

- Windows con **IIS** (o IIS Express) y el rol *ASP.NET 4.x*.
- **Visual Studio 2019 o superior** con las cargas de trabajo *ASP.NET y desarrollo web* y *.NET Framework 4.7.2 targeting pack*.
- **SQL Server** 2016+ (Express, Developer o RDS) accesible desde el servidor de la API.
- Acceso a NuGet para restaurar paquetes (`packages.config`).
- Acceso saliente a un servidor SMTP, a `translate.googleapis.com` y (opcional) a la API de OpenAI.
- Una carpeta con permisos de escritura para imágenes (ver `RutaRestaurant` / `RutaCliente`).

## 5. Instalación

```powershell
# 1. Obtener el código
git clone <URL-DEL-REPOSITORIO> ApiBravum
cd ApiBravum

# 2. Restaurar paquetes NuGet
nuget restore BravumCore.sln

# 3. Crear la base de datos (sección 6) y preparar la configuración (sección 7)
copy BravumCore\Web.config.example BravumCore\Web.config   # y editar los valores

# 4. Compilar
msbuild BravumCore.sln /p:Configuration=Debug
```

También puede abrir `BravumCore.sln` en Visual Studio y ejecutar *Restaurar paquetes NuGet* + *Compilar solución*.

## 6. Scripts para crear la base de datos

> **Importante:** el repositorio **no contiene scripts `.sql`**. El siguiente DDL (T-SQL / SQL Server) fue **reconstruido (inferido) a partir del modelo `BravumModel.edmx`** (sección SSDL: 77 tablas, 117 claves foráneas). **Debe validarse** contra la base real antes de usarse (índices, valores por defecto, restricciones `CHECK`, `ON DELETE`, secuencias de `IDENTITY` y colaciones no están en el modelo).
>
> Observaciones:
> - Cuatro tablas (`ClasificacionesIngredientesTipoComercio`, `Colores`, `ServiciosDisponiblesPorPais`, `TabladeTablasporPais`) aparecen en el EDMX como consultas de definición (`DefiningQuery`), es decir, **sin clave primaria** en el origen; se crean sin PK.
> - El modelo también importa **procedimientos almacenados y una función** (esquemas `dbo`, `client`, `bravumcl_main`, `bravumcl_root`, p. ej. `SPLOGIN`, `SPELIMINA_PLATO`, `SPSELECCIONA_CARTA_MENU`, `SPPRODUCTOS_FAVORITOS`, `SP_DESC_CUALIDADES_LANGUAGE`, `FnObtieneTablaDatos`). Sus **cuerpos no están en el repositorio** y deben obtenerse de la base original (en SSMS: *Generate Scripts*). Los usados por el código actual son:
>   `SPACTUALIZA_FORMATO_CATALOGO`, `SPBUSCA_SIMILARES_TIPOCUALIDADES`, `SP_DESC_CUALIDADES_LANGUAGE`, `SPEDITA_INFO_PRODUCTO`, `SPEDITA_INFORMACION_RESTAURANT`, `SPELIMINA_CATALOGO_ATRIBUTOS`, `SPELIMINA_CUALIDADES_POR_PLATO`, `SPELIMINA_CUALIDADES_POR_PLATO_GENERALES`, `SPELIMINA_FORMATO_CATALOGO`, `SPELIMINA_HORARIOS`, `SPELIMINA_MENSAJES_SECCIONES`, `SPELIMINA_OFERTA`, `SPELIMINA_OFERTA_COMERCIAL`, `SPELIMINA_PLATO`, `SPELIMINA_PRODUCTOS_PUBLICADOS`, `SPELIMINA_RESTAURANT`, `SPELIMINA_SECCIONES_CATALOGO`, `SPELIMINA_SUCURSAL`, `SPELIMINA_TIPO_SECCIONES_POR_IDCARTA`, `SPLISTAIMAGENES_PRODUCTOS`, `SPPRODUCTOS_FAVORITOS`, `SPSELECCIONA_CARTA_MENU`, `SPSELECIONA_ID_CATEGORIA`.

```sql
CREATE DATABASE [Bravum];
GO
USE [Bravum];
GO
-- Esquemas usados por procedimientos almacenados importados
IF SCHEMA_ID('client') IS NULL EXEC('CREATE SCHEMA [client]');
GO

CREATE TABLE [dbo].[Acreditaciones] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [TipoAcreditacion] int NOT NULL,
    [CodigoDocumento] int NOT NULL,
    CONSTRAINT [PK_Acreditaciones] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[Animales] (
    [id] int IDENTITY(1,1) NOT NULL,
    [nombre] varchar(200) NULL,
    [descripcion] varchar(200) NULL,
    [imagen] varchar(max) NULL,
    [idTipoAnimal] int NULL,
    [estatus] bit NULL,
    CONSTRAINT [PK_Animales] PRIMARY KEY ([id])
);
GO

CREATE TABLE [dbo].[AtributosComercio] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdComercio] int NOT NULL,
    [NombreSucursal] nvarchar(max) NOT NULL,
    [Aforo] int NOT NULL,
    [NumerodeMesas] int NOT NULL,
    [ReparticionPropina] int NOT NULL,
    [EstadoenlaPlataforma] int NOT NULL,
    [Delivery] int NOT NULL,
    [TakeAway] int NOT NULL,
    [EstacionamientoPropio] int NOT NULL,
    [Terraza] int NOT NULL,
    [PetFriendly] int NOT NULL,
    [DietasEspeciales] int NOT NULL,
    [MediosdePago] int NOT NULL,
    [Imagen] nvarchar(max) NOT NULL,
    [ImagenxSucursal] nvarchar(max) NOT NULL,
    [Estatus] bit NULL,
    [Direccion] varchar(200) NULL,
    [DepartamentoOficina] varchar(200) NULL,
    [Longitud] varchar(max) NULL,
    [Latitud] varchar(max) NULL,
    CONSTRAINT [PK_AtributosComercio] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[Categoria] (
    [IdCategoria] int IDENTITY(1,1) NOT NULL,
    [IdComercio] int NOT NULL,
    [IdCat1] int NULL,
    [IdCat2] int NULL,
    [IdCat3] int NULL,
    [IdCat4] int NULL,
    [IdCat5] int NULL,
    CONSTRAINT [PK_Categoria] PRIMARY KEY ([IdCategoria])
);
GO

CREATE TABLE [dbo].[ClasificacionesIngredientesTipoComercio] (
    [IdClasificacion] int NOT NULL,
    [TipoComercio] int NOT NULL
);
GO

CREATE TABLE [dbo].[Colores] (
    [IdParejaColores] int NOT NULL,
    [ColorLetra] nvarchar(max) NOT NULL,
    [ColorFondo] nvarchar(max) NOT NULL
);
GO

CREATE TABLE [dbo].[ComercioSucursalesGrupo] (
    [IdComercio] int IDENTITY(1,1) NOT NULL,
    [IdTipoComercio] int NOT NULL,
    [PaisVAT] decimal(3,0) NOT NULL,
    [TipodeVAT] int NOT NULL,
    [NumeroVAT] nvarchar(max) NOT NULL,
    [NombreComercio] nvarchar(max) NOT NULL,
    [MarcaComercial] nvarchar(max) NOT NULL,
    [Logo] nvarchar(max) NOT NULL,
    [AtiendePublico] int NOT NULL,
    [GiroComercial] nvarchar(max) NOT NULL,
    [Lema] varchar(30) NOT NULL,
    [EstadoenPlataforma] int NOT NULL,
    [MensajeenCatalogo] nvarchar(max) NOT NULL,
    [AvisoenCatálogos] nvarchar(max) NULL,
    [FechaInicio] datetime NULL,
    [FechaTermino] datetime NULL,
    [Venta] int NOT NULL,
    [Estatus] bit NULL,
    [IdOferta] int NULL,
    [IdUsuario] int NULL,
    CONSTRAINT [PK_ComercioSucursalesGrupo] PRIMARY KEY ([IdComercio])
);
GO

CREATE TABLE [dbo].[ConfiguracionPais] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdPais] varchar(3) NOT NULL,
    [SiglaISO31661Alfa2] varchar(2) NOT NULL,
    [SiglaISO31661Alfa3] varchar(3) NOT NULL,
    [Bandera] nvarchar(max) NOT NULL,
    [IdIdiomaPrincipal] varchar(4) NOT NULL,
    [IdIdiomaSecundario] varchar(4) NOT NULL,
    [IdIdiomaTerciario] varchar(4) NOT NULL,
    [IdMonedaOficial] decimal(3,0) NOT NULL,
    [IdMoneda2] decimal(3,0) NOT NULL,
    [PublicaciondePreciosObligatoria] int NOT NULL,
    [ComoMuestraPrecios] int NOT NULL,
    [HideAlcoholesaMenores] int NOT NULL,
    [EdadparaHide] int NOT NULL,
    [PropinaObligatoria] bit NOT NULL,
    [ReparticionPropina] bit NOT NULL,
    [MinimodePropina] int NOT NULL,
    [MaximodePropina] int NOT NULL,
    [CodigoTelefonicoPais] int NOT NULL,
    CONSTRAINT [PK_ConfiguracionPais] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[Contactabilidad] (
    [IdContactabilidad] int IDENTITY(1,1) NOT NULL,
    [TipoContactabilidad] int NOT NULL,
    CONSTRAINT [PK_Contactabilidad] PRIMARY KEY ([IdContactabilidad])
);
GO

CREATE TABLE [dbo].[ContactabilidadComercio] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdComercio] int NOT NULL,
    [IdContactabilidad] int NOT NULL,
    CONSTRAINT [PK_ContactabilidadComercio] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[ContactabilidadContrato] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdContrato] int NOT NULL,
    [IdContactabilidad] int NOT NULL,
    CONSTRAINT [PK_ContactabilidadContrato] PRIMARY KEY ([IdContrato])
);
GO

CREATE TABLE [dbo].[ContactabilidadPersonas] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdPersona] int NOT NULL,
    [IdContactabilidad] int NOT NULL,
    CONSTRAINT [PK_ContactabilidadPersonas] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[Contratos] (
    [IdContrato] int IDENTITY(1,1) NOT NULL,
    [IdPais] decimal(3,0) NOT NULL,
    [#Contrato] int NOT NULL,
    [FechaContrato] datetime NOT NULL,
    [TipoServicio] int NOT NULL,
    [CodigoTipoContrato] int NOT NULL,
    [FechadeInicio] datetime NOT NULL,
    [FechadeTermino] datetime NOT NULL,
    CONSTRAINT [PK_Contratos] PRIMARY KEY ([IdContrato])
);
GO

CREATE TABLE [dbo].[ContratosComercio] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdComercio] int NOT NULL,
    [IdContrato] int NOT NULL,
    [CodigoTipoPertenencia] int NOT NULL,
    CONSTRAINT [PK_ContratosComercio] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[CualidadesFuncionales] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IDProducto] int NOT NULL,
    [IDCualidad] int NOT NULL,
    [Valor] varchar(100) NOT NULL,
    [IDUnidaddeMedida] int NOT NULL,
    [Estatus] bit NULL,
    CONSTRAINT [PK_CualidadesFuncionales] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[Direccion] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdContactabilidad] int NOT NULL,
    [IdPais] varchar(3) NOT NULL,
    [CodigoPostal] nvarchar(max) NOT NULL,
    [Direccion] nvarchar(max) NOT NULL,
    [DepartamentoOficina] nvarchar(max) NOT NULL,
    [IndicacionesAdicionales] nvarchar(max) NOT NULL,
    [Latitud] varchar(max) NULL,
    [Logitud] varchar(max) NULL,
    CONSTRAINT [PK_Direccion] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[Disponibilidad] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdComercio] int NOT NULL,
    [IdProducto] int NOT NULL,
    [FechadeInicioEstimada] datetime NOT NULL,
    [FechadeTerminoEstimada] datetime NOT NULL,
    [Disponibilidad] int NOT NULL,
    CONSTRAINT [PK_Disponibilidad] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[DisponibilidadHistorica] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdComercio] int NOT NULL,
    [IdProducto] int NOT NULL,
    [FechadeInicio] datetime NOT NULL,
    [FechadeTermino] datetime NOT NULL,
    [Disponibilidad] int NOT NULL,
    CONSTRAINT [PK_DisponibilidadHistorica] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[Emails] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdContactabilidad] int NOT NULL,
    [DirecciondeCorreo] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Emails] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[Facebook] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdContactabilidad] int NOT NULL,
    [UserFacebook] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Facebook] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[FormatoCatalogo] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdCatalogo] int NULL,
    [IdPais] int NOT NULL,
    [Nombre] nvarchar(max) NOT NULL,
    [FechaInicio] datetime NOT NULL,
    [FechaTermino] datetime NOT NULL,
    [Colores] int NOT NULL,
    [TipodeLetra] int NOT NULL,
    [EstadoenlaPlataforma] int NOT NULL,
    [TipodeCatalogo] int NOT NULL,
    [Diasx7] bit NOT NULL,
    [HoraInicio] time NOT NULL,
    [HoraTermino] time NOT NULL,
    [Descripcion] nvarchar(max) NULL,
    [Imagen] varchar(max) NULL,
    [Estatus] bit NULL,
    [IdIdioma] varchar(2) NULL,
    CONSTRAINT [PK_FormatoCatalogo] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[Horarios_Sucursal] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [IdSucursal] int NULL,
    [HoraInicio] varchar(10) NULL,
    [HoraFin] varchar(10) NULL,
    [Lunes] bit NULL,
    [Martes] bit NULL,
    [Miercoles] bit NULL,
    [Jueves] bit NULL,
    [Viernes] bit NULL,
    [Sabado] bit NULL,
    [Domingo] bit NULL,
    [Estatus] bit NULL,
    CONSTRAINT [PK_Horarios_Sucursal] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [dbo].[Icons] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Name] varchar(100) NULL,
    [Code] varchar(100) NULL,
    [Estatus] bit NOT NULL,
    CONSTRAINT [PK_Icons] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [dbo].[Impuestos] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdPais] varchar(3) NOT NULL,
    [Region] int NOT NULL,
    [IdImpuesto] int NOT NULL,
    [Nombre] nvarchar(max) NOT NULL,
    [Tasa] decimal(4,2) NOT NULL,
    [Tratamiento] int NOT NULL,
    CONSTRAINT [PK_Impuestos] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[ImpuestosxProducto] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdProducto] int NOT NULL,
    [IdImpuestoxProducto] int NOT NULL,
    [MontoImpuesto] decimal(6,2) NOT NULL,
    CONSTRAINT [PK_ImpuestosxProducto] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[Ingredientes] (
    [IdIngrediente] int IDENTITY(1,1) NOT NULL,
    [IdClasificacion] int NOT NULL,
    [IdSubClasificacion] int NOT NULL,
    [IdIdioma] varchar(4) NOT NULL,
    [IdPais] int NOT NULL,
    [Nombre] nvarchar(max) NOT NULL,
    [IdTipoUnidaddeMedida] int NOT NULL,
    [Cuarentena] int NOT NULL,
    CONSTRAINT [PK_Ingredientes] PRIMARY KEY ([IdIngrediente])
);
GO

CREATE TABLE [dbo].[Instagram] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdContactabilidad] int NOT NULL,
    [UserInstagram] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Instagram] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[ItemCatalogo] (
    [IdItem] int IDENTITY(1,1) NOT NULL,
    [IdSeccion] int NOT NULL,
    [Nombre] nvarchar(max) NOT NULL,
    [Descripcion] nvarchar(max) NOT NULL,
    [Foto] nvarchar(max) NOT NULL,
    [Ubicacion] int NOT NULL,
    [ConPrecio] int NOT NULL,
    [PrecioNormal] int NOT NULL,
    CONSTRAINT [PK_ItemCatalogo] PRIMARY KEY ([IdItem])
);
GO

CREATE TABLE [dbo].[ItemCatalogoOpcion] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdItem] int NOT NULL,
    [IdProducto] int NULL,
    [IdOpcion] int NOT NULL,
    [TipodeItem] int NOT NULL,
    [Ubicacion] int NOT NULL,
    [MuestraOpciones] int NOT NULL,
    CONSTRAINT [PK_ItemCatalogoOpcion] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[ItemOferta] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdOferta] int NOT NULL,
    [IdProductoPublicado] int NULL,
    [PrecioOferta] int NOT NULL,
    [Descuento] decimal(6,2) NOT NULL,
    [FechaActivacion] datetime NOT NULL,
    [FechaDesactivacion] datetime NOT NULL,
    CONSTRAINT [PK_ItemOferta] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[LogIngresoPersonas] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdPersona] int NOT NULL,
    [FechaRegistro] int NOT NULL,
    [TipoTransaccion] int NOT NULL,
    CONSTRAINT [PK_LogIngresoPersonas] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[MediosDePago] (
    [IdMedioPago] int IDENTITY(1,1) NOT NULL,
    [Pais] int NOT NULL,
    [Nombre] varchar(200) NOT NULL,
    [Tipo] int NOT NULL,
    [AbreGaveta] bit NOT NULL,
    [Comision] decimal(5,2) NOT NULL,
    [ComisionPlataforma] decimal(5,2) NOT NULL,
    [ComisionxVenta] int NOT NULL,
    [URL] int NOT NULL,
    [IdMpInternacional] int NOT NULL,
    CONSTRAINT [PK_MediosDePago] PRIMARY KEY ([IdMedioPago])
);
GO

CREATE TABLE [dbo].[MensajesCatalogo] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdCatalogo] int NOT NULL,
    [IdSeccion] int NOT NULL,
    [IniciooFin] int NOT NULL,
    [Imagen] nvarchar(max) NOT NULL,
    [Texto] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_MensajesCatalogo] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[MisCualidadesFuncionales] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [IdUsuarioTemporal] int NULL,
    [IdCualidad] int NOT NULL,
    [IdUnidadDeMedida] int NOT NULL,
    [Max] int NULL,
    [Min] int NULL,
    [Texto] varchar(200) NOT NULL,
    [Logico] bit NOT NULL,
    [Estatus] bit NOT NULL,
    CONSTRAINT [PK_MisCualidadesFuncionales] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [dbo].[Monedas] (
    [IdMoneda] int IDENTITY(1,1) NOT NULL,
    [IdAlfanumerico] varchar(5) NOT NULL,
    [UnidadMinima] int NOT NULL,
    [Simbolo] nvarchar(max) NOT NULL,
    [Redondeo] int NOT NULL,
    [TipoDeRedondeo] int NOT NULL,
    CONSTRAINT [PK_Monedas] PRIMARY KEY ([IdMoneda])
);
GO

CREATE TABLE [dbo].[NombresPaisesIdioma] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdIdioma] varchar(4) NOT NULL,
    [IdPais] varchar(5) NOT NULL,
    [NombredelPais] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_NombresPaisesIdioma] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[Oferta] (
    [IdOferta] int IDENTITY(1,1) NOT NULL,
    [NombreOferta] varchar(200) NOT NULL,
    [TipoOferta] int NOT NULL,
    [Descuento] decimal(6,2) NOT NULL,
    [FechaPublicaciOn] datetime NOT NULL,
    [FechadeInicio] datetime NOT NULL,
    [FechadeTermino] datetime NOT NULL,
    [HoraInicio] time NOT NULL,
    [HoraTermino] time NOT NULL,
    [TipoPeriodicidad] int NOT NULL,
    [Periodicidad] int NOT NULL,
    CONSTRAINT [PK_Oferta] PRIMARY KEY ([IdOferta])
);
GO

CREATE TABLE [dbo].[OfertaComercial] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdComercio] int NOT NULL,
    [IdOferta] int NOT NULL,
    CONSTRAINT [PK_OfertaComercial] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[OpcionesModificadores] (
    [IdOpcion] int IDENTITY(1,1) NOT NULL,
    [IdComercio] int NOT NULL,
    [NombreOpción] nvarchar(max) NOT NULL,
    [NombreMostrar] nvarchar(max) NOT NULL,
    [TipoOpcion] int NOT NULL,
    [CantidadMaxima] int NOT NULL,
    [CantidadMinima] int NOT NULL,
    [FotoOpcion] int NOT NULL,
    CONSTRAINT [PK_OpcionesModificadores] PRIMARY KEY ([IdOpcion])
);
GO

CREATE TABLE [dbo].[Permisos] (
    [IdPermiso] int IDENTITY(1,1) NOT NULL,
    [Nombre] varchar(200) NULL,
    [Descripcion] varchar(max) NULL,
    [Estatus] bit NULL,
    CONSTRAINT [PK_Permisos] PRIMARY KEY ([IdPermiso])
);
GO

CREATE TABLE [dbo].[Personas] (
    [IdPersona] int IDENTITY(1,1) NOT NULL,
    [PaisVAT] decimal(3,0) NOT NULL,
    [TipodeVAT] int NOT NULL,
    [NumerodeVAT] nvarchar(max) NOT NULL,
    [NombreCompleto] nvarchar(max) NOT NULL,
    [FechadeNacimiento] date NOT NULL,
    [EstadoCivil] int NOT NULL,
    [Profesion] nvarchar(max) NOT NULL,
    [IdiomaPreferido] nvarchar(max) NOT NULL,
    [Foto] nvarchar(max) NOT NULL,
    [EstadoenlaPlataforma] int NOT NULL,
    CONSTRAINT [PK_Personas] PRIMARY KEY ([IdPersona])
);
GO

CREATE TABLE [dbo].[PlantillaCatalogos] (
    [IdPlantilla] int IDENTITY(1,1) NOT NULL,
    [TipodeComercio] int NOT NULL,
    [IdCatalogo] int NOT NULL,
    [Ubicacion] int NOT NULL,
    CONSTRAINT [PK_PlantillaCatalogos] PRIMARY KEY ([IdPlantilla])
);
GO

CREATE TABLE [dbo].[Preparacion] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdPreparacion] int NOT NULL,
    [Contador] int NOT NULL,
    [Idioma] int NOT NULL,
    [Nombre] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Preparacion] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[ProductoOferta] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdOferta] int NOT NULL,
    [IdProductoPublicado] int NOT NULL,
    [IdCategoria] int NOT NULL,
    [PrecioOferta] int NOT NULL,
    [Descuento] decimal(6,2) NOT NULL,
    CONSTRAINT [PK_ProductoOferta] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[ProductoOpciones] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdProducto] int NULL,
    [IdOpcion] int NOT NULL,
    [CantidadMaxima] int NOT NULL,
    [CantidadMinima] int NOT NULL,
    [TipoPrecio] int NOT NULL,
    [Precio] int NOT NULL,
    [NombreMostrar] nvarchar(max) NOT NULL,
    [Ubicacion] int NOT NULL,
    CONSTRAINT [PK_ProductoOpciones] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[ProductoPublicados] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdItem] int NOT NULL,
    [IdProducto] int NOT NULL,
    [IdCategoria] int NOT NULL,
    [ConPrecio] int NOT NULL,
    [PrecioNormal] int NOT NULL,
    [CompartenDescripcion] int NOT NULL,
    [Pack] int NOT NULL,
    CONSTRAINT [PK_ProductoPublicados] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[Productos] (
    [IdProducto] int IDENTITY(1,1) NOT NULL,
    [IdCategoria] int NOT NULL,
    [Nombre] nvarchar(max) NOT NULL,
    [Descripcion] nvarchar(max) NOT NULL,
    [IdIdioma] varchar(4) NOT NULL,
    [NombredeFantasiaInterno] nvarchar(max) NOT NULL,
    [ControlaInventario] int NOT NULL,
    [ProductoFisico] int NOT NULL,
    [RecintodePreparacion] int NOT NULL,
    [FotoPrincipalAlta] nvarchar(max) NOT NULL,
    [EstadoPlataforma] int NOT NULL,
    [Despacho] int NOT NULL,
    [TiempoPreparacion] int NOT NULL,
    [IdComercio] int NULL,
    [Estatus] bit NULL,
    CONSTRAINT [PK_Productos] PRIMARY KEY ([IdProducto])
);
GO

CREATE TABLE [dbo].[ProductosFavoritos] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [IdUsuarioTemporal] int NULL,
    [IdCarta] int NOT NULL,
    [IdProducto] int NULL,
    [Estatus] bit NOT NULL,
    CONSTRAINT [PK_ProductosFavoritos] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [dbo].[RelacionAtributosComercioCatalogo] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [IdCatalogo] int NOT NULL,
    [IdAtributoComercio] int NOT NULL,
    CONSTRAINT [PK_RelacionAtributosComercioCatalogo] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [dbo].[RelacionComercioCatalogo] (
    [IdCatalogo] int IDENTITY(1,1) NOT NULL,
    [IdComercio] int NOT NULL,
    CONSTRAINT [PK_RelacionComercioCatalogo] PRIMARY KEY ([IdCatalogo])
);
GO

CREATE TABLE [dbo].[RelacionComercioGrupo] (
    [IdGrupoComercio] int IDENTITY(1,1) NOT NULL,
    [IdComercio] int NOT NULL,
    [TipoMembresia] int NOT NULL,
    [FechaMenbresia] datetime NOT NULL,
    CONSTRAINT [PK_RelacionComercioGrupo] PRIMARY KEY ([IdGrupoComercio])
);
GO

CREATE TABLE [dbo].[RelacionProductoPreparacion] (
    [IdPreparacion] int IDENTITY(1,1) NOT NULL,
    [IdProductoPublicado] int NOT NULL,
    [Obligatoria] int NOT NULL,
    CONSTRAINT [PK_RelacionProductoPreparacion] PRIMARY KEY ([IdPreparacion])
);
GO

CREATE TABLE [dbo].[Responsable] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdPersona] int NOT NULL,
    [IdComercio] int NOT NULL,
    CONSTRAINT [PK_Responsable] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[Roles] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Nombre] varchar(100) NULL,
    [Estatus] bit NULL,
    CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [dbo].[Roles_Permisos] (
    [IdRolPermiso] int IDENTITY(1,1) NOT NULL,
    [IdRol] int NULL,
    [IdPermiso] int NULL,
    [Create] bit NULL,
    [Read] bit NULL,
    [Update] bit NULL,
    [Delete] bit NULL,
    [Estatus] bit NULL,
    CONSTRAINT [PK_Roles_Permisos] PRIMARY KEY ([IdRolPermiso])
);
GO

CREATE TABLE [dbo].[RolesxUsuario] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [IdUsuario] int NULL,
    [IdRol] int NULL,
    [Estatus] bit NULL,
    CONSTRAINT [PK_RolesxUsuario] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [dbo].[SeccionesCatalogo] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdCatalogo] int NOT NULL,
    [IdSeccion] int NOT NULL,
    [Ubicacion] int NOT NULL,
    [SubUbicacion] int NULL,
    [Nombre] varchar(250) NULL,
    [IconOn] varchar(250) NULL,
    [IconOff] varchar(250) NULL,
    [IdIdioma] varchar(2) NULL,
    CONSTRAINT [PK_SeccionesCatalogo] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[ServiciosDisponiblesPorPais] (
    [IdRegistro] int NOT NULL,
    [IdPais] int NOT NULL,
    [IdServicio] int NOT NULL
);
GO

CREATE TABLE [dbo].[SubReceta] (
    [IdSubReceta] int IDENTITY(1,1) NOT NULL,
    [IdComercio] int NOT NULL,
    [NombreSubReceta] nvarchar(max) NOT NULL,
    [Cantidad] int NOT NULL,
    [IdUnidaddeMedida] int NOT NULL,
    CONSTRAINT [PK_SubReceta] PRIMARY KEY ([IdSubReceta])
);
GO

CREATE TABLE [dbo].[SubRecetaDetalle] (
    [IdSubrecetaDetalle] int IDENTITY(1,1) NOT NULL,
    [IdSubreceta] int NULL,
    [IdIngrediente] int NOT NULL,
    [Cantidad] int NOT NULL,
    [IdUnidaddeMedida] int NOT NULL,
    [CoeficientedeMerma] int NOT NULL,
    CONSTRAINT [PK_SubRecetaDetalle] PRIMARY KEY ([IdSubrecetaDetalle])
);
GO

CREATE TABLE [dbo].[TabladeEstados] (
    [IdEstado] int IDENTITY(1,1) NOT NULL,
    [Tabla] int NOT NULL,
    [Estado] int NOT NULL,
    [Descripcion] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_TabladeEstados] PRIMARY KEY ([IdEstado])
);
GO

CREATE TABLE [dbo].[TabladeTablas] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdTabla] int NOT NULL,
    [IdIdioma] varchar(20) NULL,
    [Codigo] nvarchar(max) NOT NULL,
    [DescripcionCorta] nvarchar(max) NOT NULL,
    [DescripcionLarga] nvarchar(max) NOT NULL,
    [Valor1] int NOT NULL,
    [Valor2] int NOT NULL,
    [Estatus] bit NULL,
    CONSTRAINT [PK_TabladeTablas] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[TabladeTablasporPais] (
    [IdRegistro] int NOT NULL,
    [IdTabla] int NOT NULL,
    [IdPais] varchar(3) NOT NULL,
    [Codigo] nvarchar(max) NOT NULL,
    [DescripcionCorta] nvarchar(max) NOT NULL,
    [DescripcionLarga] nvarchar(max) NOT NULL,
    [Valor1] int NOT NULL,
    [Valor2] int NOT NULL
);
GO

CREATE TABLE [dbo].[Telefonos] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdContactabilidad] int NOT NULL,
    [TipoTelefono] int NOT NULL,
    [CodigoTelefonoPais] int NOT NULL,
    [CodigodeArea] int NOT NULL,
    [NumerodeTelefono] int NOT NULL,
    [Whatsapp] int NOT NULL,
    CONSTRAINT [PK_Telefonos] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[TipoAnimales] (
    [id] int NOT NULL,
    [nombre] varchar(20) NULL,
    CONSTRAINT [PK_TipoAnimales] PRIMARY KEY ([id])
);
GO

CREATE TABLE [dbo].[TipoCategoria] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdPais] varchar(5) NOT NULL,
    [IdIdioma] varchar(4) NOT NULL,
    [Id] int NULL,
    [Nivel] int NULL,
    [IdPadre] int NULL,
    [Nombre] nvarchar(max) NOT NULL,
    [IdComercio] int NOT NULL,
    [Cuarentena] int NOT NULL,
    CONSTRAINT [PK_TipoCategoria] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[TipoCualidadesFuncionales] (
    [IdCualidad] int IDENTITY(1,1) NOT NULL,
    [TipodeComercio] int NOT NULL,
    [IdIdioma] varchar(5) NULL,
    [Nombre] nvarchar(max) NOT NULL,
    [IdTipoUnidaddeMedida] int NOT NULL,
    [Buscable] int NOT NULL,
    [Alergeno] int NOT NULL,
    [Logo] nvarchar(max) NOT NULL,
    [Cuarentena] int NOT NULL,
    [Id] int NULL,
    [Estatus] bit NULL,
    CONSTRAINT [PK_TipoCualidadesFuncionales] PRIMARY KEY ([IdCualidad])
);
GO

CREATE TABLE [dbo].[TipoDeImpuestosxProducto] (
    [IdImpuestoAdicional] int IDENTITY(1,1) NOT NULL,
    [IdPais] varchar(5) NOT NULL,
    [Nombre] nvarchar(max) NOT NULL,
    [SustituyeoSuma] int NOT NULL,
    [ComoseAplica] int NOT NULL,
    CONSTRAINT [PK_TipoDeImpuestosxProducto] PRIMARY KEY ([IdImpuestoAdicional])
);
GO

CREATE TABLE [dbo].[TipoOfertaComercial] (
    [IdOferta] int IDENTITY(1,1) NOT NULL,
    [TipoDeComercio] int NOT NULL,
    [IdPais] decimal(5,2) NOT NULL,
    [IdIdioma] varchar(100) NULL,
    [Nombre] nvarchar(max) NOT NULL,
    [IdComercio] int NOT NULL,
    [Cuarentena] int NOT NULL,
    [Estatus] bit NULL,
    CONSTRAINT [PK_TipoOfertaComercial] PRIMARY KEY ([IdOferta])
);
GO

CREATE TABLE [dbo].[TiposdeVAT] (
    [IdTipoVat] int IDENTITY(1,1) NOT NULL,
    [IdPais] varchar(3) NOT NULL,
    [EmpresasPersonas] int NOT NULL,
    [Nombre] nvarchar(max) NOT NULL,
    [Formato] nvarchar(max) NOT NULL,
    [Prefijo] nvarchar(max) NOT NULL,
    [ValorMaximo] int NOT NULL,
    [ValorMinimo] int NOT NULL,
    CONSTRAINT [PK_TiposdeVAT] PRIMARY KEY ([IdTipoVat])
);
GO

CREATE TABLE [dbo].[TipoSecciones] (
    [IdSeccion] int IDENTITY(1,1) NOT NULL,
    [IdIdioma] nvarchar(max) NULL,
    [TipoComercio] int NOT NULL,
    [Ubicacion] int NOT NULL,
    [Nombre] nvarchar(max) NOT NULL,
    [Cuarentena] int NOT NULL,
    [IconoOn] nvarchar(max) NOT NULL,
    [IconoOff] nvarchar(max) NOT NULL,
    [Estatus] bit NULL,
    [TipoItem] int NULL,
    [TipoSeccion] int NULL,
    CONSTRAINT [PK_TipoSecciones] PRIMARY KEY ([IdSeccion])
);
GO

CREATE TABLE [dbo].[Twitter] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdContactabilidad] int NOT NULL,
    [UserTwiter] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Twitter] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[UnidadeDeMedida] (
    [IdUnidad] int IDENTITY(1,1) NOT NULL,
    [IdTipoUnidadMedia] int NOT NULL,
    [Sigla] varchar(10) NOT NULL,
    [MetricoAnglosajón] int NOT NULL,
    [CoeficienteConversion] decimal(18,5) NULL,
    [Descripcion] varchar(max) NOT NULL,
    [Adicion] decimal(18,5) NULL,
    [Estatus] bit NULL,
    [Minimo] int NULL,
    [Maximo] int NULL,
    [TieneMaxMin] bit NULL,
    CONSTRAINT [PK_UnidadeDeMedida] PRIMARY KEY ([IdUnidad])
);
GO

CREATE TABLE [dbo].[Usuario] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Nombre] varchar(100) NULL,
    [APaterno] varchar(100) NULL,
    [AMaterno] varchar(100) NULL,
    [Correo] varchar(100) NULL,
    [Contraseña] varchar(100) NULL,
    [Estatus] bit NULL,
    [Imagen] varchar(max) NULL,
    CONSTRAINT [PK_Usuario] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [dbo].[usuarios] (
    [id] int IDENTITY(1,1) NOT NULL,
    [nombreUsuario] varchar(200) NULL,
    [fechaNacimiento] datetime NULL,
    [sueldo] int NULL,
    [profesion] int NULL,
    [correo] varchar(200) NULL,
    [contrasena] varchar(200) NULL,
    [Estatus] bit NULL,
    CONSTRAINT [PK_usuarios] PRIMARY KEY ([id])
);
GO

CREATE TABLE [dbo].[UsuarioTemporal] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Nombre] varchar(100) NOT NULL,
    [Email] varchar(max) NOT NULL,
    [Contrasena] varchar(20) NOT NULL,
    [Telefono] varchar(10) NOT NULL,
    [TipoMoneda] int NOT NULL,
    [TipoIdioma] int NOT NULL,
    [PerfilInvitado] bit NOT NULL,
    [Estatus] bit NOT NULL,
    [Verificado] bit NULL,
    [Code] int NULL,
    CONSTRAINT [PK_UsuarioTemporal] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [dbo].[WebSite] (
    [IdRegistro] int IDENTITY(1,1) NOT NULL,
    [IdContactabilidad] int NOT NULL,
    [URL] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_WebSite] PRIMARY KEY ([IdRegistro])
);
GO

ALTER TABLE [dbo].[Animales] ADD CONSTRAINT [FK__Animales__idTipo__47A6A41B] FOREIGN KEY ([idTipoAnimal])
    REFERENCES [dbo].[TipoAnimales] ([id]);
GO

ALTER TABLE [dbo].[Animales] ADD CONSTRAINT [FK__Animales__idTipo__489AC854] FOREIGN KEY ([idTipoAnimal])
    REFERENCES [dbo].[TipoAnimales] ([id]);
GO

ALTER TABLE [dbo].[AtributosComercio] ADD CONSTRAINT [FK__Atributos__IdCom__498EEC8D] FOREIGN KEY ([IdComercio])
    REFERENCES [dbo].[ComercioSucursalesGrupo] ([IdComercio]);
GO

ALTER TABLE [dbo].[AtributosComercio] ADD CONSTRAINT [FK__Atributos__IdCom__4A8310C6] FOREIGN KEY ([IdComercio])
    REFERENCES [dbo].[ComercioSucursalesGrupo] ([IdComercio]);
GO

ALTER TABLE [dbo].[Categoria] ADD CONSTRAINT [FK__Categoria__IdCom__4B7734FF] FOREIGN KEY ([IdComercio])
    REFERENCES [dbo].[ComercioSucursalesGrupo] ([IdComercio]);
GO

ALTER TABLE [dbo].[Categoria] ADD CONSTRAINT [FK__Categoria__IdCom__4C6B5938] FOREIGN KEY ([IdComercio])
    REFERENCES [dbo].[ComercioSucursalesGrupo] ([IdComercio]);
GO

ALTER TABLE [dbo].[ContactabilidadComercio] ADD CONSTRAINT [FK__Contactab__IdCom__4D5F7D71] FOREIGN KEY ([IdComercio])
    REFERENCES [dbo].[ComercioSucursalesGrupo] ([IdComercio]);
GO

ALTER TABLE [dbo].[ContactabilidadComercio] ADD CONSTRAINT [FK__Contactab__IdCom__4E53A1AA] FOREIGN KEY ([IdComercio])
    REFERENCES [dbo].[ComercioSucursalesGrupo] ([IdComercio]);
GO

ALTER TABLE [dbo].[ContactabilidadComercio] ADD CONSTRAINT [FK__Contactab__IdCon__4F47C5E3] FOREIGN KEY ([IdContactabilidad])
    REFERENCES [dbo].[Contactabilidad] ([IdContactabilidad]);
GO

ALTER TABLE [dbo].[ContactabilidadComercio] ADD CONSTRAINT [FK__Contactab__IdCon__503BEA1C] FOREIGN KEY ([IdContactabilidad])
    REFERENCES [dbo].[Contactabilidad] ([IdContactabilidad]);
GO

ALTER TABLE [dbo].[ContactabilidadContrato] ADD CONSTRAINT [FK__Contactab__IdCon__51300E55] FOREIGN KEY ([IdContactabilidad])
    REFERENCES [dbo].[Contactabilidad] ([IdContactabilidad]);
GO

ALTER TABLE [dbo].[ContactabilidadContrato] ADD CONSTRAINT [FK__Contactab__IdCon__5224328E] FOREIGN KEY ([IdContrato])
    REFERENCES [dbo].[ContratosComercio] ([IdRegistro]);
GO

ALTER TABLE [dbo].[ContactabilidadContrato] ADD CONSTRAINT [FK__Contactab__IdCon__531856C7] FOREIGN KEY ([IdContactabilidad])
    REFERENCES [dbo].[Contactabilidad] ([IdContactabilidad]);
GO

ALTER TABLE [dbo].[ContactabilidadContrato] ADD CONSTRAINT [FK__Contactab__IdCon__540C7B00] FOREIGN KEY ([IdContrato])
    REFERENCES [dbo].[ContratosComercio] ([IdRegistro]);
GO

ALTER TABLE [dbo].[ContactabilidadPersonas] ADD CONSTRAINT [FK__Contactab__IdCon__55009F39] FOREIGN KEY ([IdContactabilidad])
    REFERENCES [dbo].[Contactabilidad] ([IdContactabilidad]);
GO

ALTER TABLE [dbo].[ContactabilidadPersonas] ADD CONSTRAINT [FK__Contactab__IdCon__55F4C372] FOREIGN KEY ([IdContactabilidad])
    REFERENCES [dbo].[Contactabilidad] ([IdContactabilidad]);
GO

ALTER TABLE [dbo].[ContactabilidadPersonas] ADD CONSTRAINT [FK__Contactab__IdPer__56E8E7AB] FOREIGN KEY ([IdPersona])
    REFERENCES [dbo].[Personas] ([IdPersona]);
GO

ALTER TABLE [dbo].[ContactabilidadPersonas] ADD CONSTRAINT [FK__Contactab__IdPer__57DD0BE4] FOREIGN KEY ([IdPersona])
    REFERENCES [dbo].[Personas] ([IdPersona]);
GO

ALTER TABLE [dbo].[ContratosComercio] ADD CONSTRAINT [FK__Contratos__IdCom__58D1301D] FOREIGN KEY ([IdComercio])
    REFERENCES [dbo].[ComercioSucursalesGrupo] ([IdComercio]);
GO

ALTER TABLE [dbo].[ContratosComercio] ADD CONSTRAINT [FK__Contratos__IdCom__59C55456] FOREIGN KEY ([IdComercio])
    REFERENCES [dbo].[ComercioSucursalesGrupo] ([IdComercio]);
GO

ALTER TABLE [dbo].[ContratosComercio] ADD CONSTRAINT [FK__Contratos__IdCon__5AB9788F] FOREIGN KEY ([IdContrato])
    REFERENCES [dbo].[Contratos] ([IdContrato]);
GO

ALTER TABLE [dbo].[ContratosComercio] ADD CONSTRAINT [FK__Contratos__IdCon__5BAD9CC8] FOREIGN KEY ([IdContrato])
    REFERENCES [dbo].[Contratos] ([IdContrato]);
GO

ALTER TABLE [dbo].[CualidadesFuncionales] ADD CONSTRAINT [FK__Cualidade__IDCua__5CA1C101] FOREIGN KEY ([IDCualidad])
    REFERENCES [dbo].[TipoCualidadesFuncionales] ([IdCualidad]);
GO

ALTER TABLE [dbo].[CualidadesFuncionales] ADD CONSTRAINT [FK__Cualidade__IDCua__5D95E53A] FOREIGN KEY ([IDCualidad])
    REFERENCES [dbo].[TipoCualidadesFuncionales] ([IdCualidad]);
GO

ALTER TABLE [dbo].[CualidadesFuncionales] ADD CONSTRAINT [FK__Cualidade__IDPro__5E8A0973] FOREIGN KEY ([IDProducto])
    REFERENCES [dbo].[Productos] ([IdProducto]);
GO

ALTER TABLE [dbo].[CualidadesFuncionales] ADD CONSTRAINT [FK__Cualidade__IDPro__5F7E2DAC] FOREIGN KEY ([IDProducto])
    REFERENCES [dbo].[Productos] ([IdProducto]);
GO

ALTER TABLE [dbo].[Direccion] ADD CONSTRAINT [FK__Direccion__IdCon__607251E5] FOREIGN KEY ([IdContactabilidad])
    REFERENCES [dbo].[Contactabilidad] ([IdContactabilidad]);
GO

ALTER TABLE [dbo].[Direccion] ADD CONSTRAINT [FK__Direccion__IdCon__6166761E] FOREIGN KEY ([IdContactabilidad])
    REFERENCES [dbo].[Contactabilidad] ([IdContactabilidad]);
GO

ALTER TABLE [dbo].[Disponibilidad] ADD CONSTRAINT [FK__Disponibi__IdCom__625A9A57] FOREIGN KEY ([IdComercio])
    REFERENCES [dbo].[ComercioSucursalesGrupo] ([IdComercio]);
GO

ALTER TABLE [dbo].[Disponibilidad] ADD CONSTRAINT [FK__Disponibi__IdCom__634EBE90] FOREIGN KEY ([IdComercio])
    REFERENCES [dbo].[ComercioSucursalesGrupo] ([IdComercio]);
GO

ALTER TABLE [dbo].[DisponibilidadHistorica] ADD CONSTRAINT [FK__Disponibi__IdCom__662B2B3B] FOREIGN KEY ([IdComercio])
    REFERENCES [dbo].[ComercioSucursalesGrupo] ([IdComercio]);
GO

ALTER TABLE [dbo].[DisponibilidadHistorica] ADD CONSTRAINT [FK__Disponibi__IdCom__671F4F74] FOREIGN KEY ([IdComercio])
    REFERENCES [dbo].[ComercioSucursalesGrupo] ([IdComercio]);
GO

ALTER TABLE [dbo].[Disponibilidad] ADD CONSTRAINT [FK__Disponibi__IdPro__6442E2C9] FOREIGN KEY ([IdProducto])
    REFERENCES [dbo].[Productos] ([IdProducto]);
GO

ALTER TABLE [dbo].[Disponibilidad] ADD CONSTRAINT [FK__Disponibi__IdPro__65370702] FOREIGN KEY ([IdProducto])
    REFERENCES [dbo].[Productos] ([IdProducto]);
GO

ALTER TABLE [dbo].[DisponibilidadHistorica] ADD CONSTRAINT [FK__Disponibi__IdPro__681373AD] FOREIGN KEY ([IdProducto])
    REFERENCES [dbo].[Productos] ([IdProducto]);
GO

ALTER TABLE [dbo].[DisponibilidadHistorica] ADD CONSTRAINT [FK__Disponibi__IdPro__690797E6] FOREIGN KEY ([IdProducto])
    REFERENCES [dbo].[Productos] ([IdProducto]);
GO

ALTER TABLE [dbo].[Emails] ADD CONSTRAINT [FK__Emails__IdContac__69FBBC1F] FOREIGN KEY ([IdContactabilidad])
    REFERENCES [dbo].[Contactabilidad] ([IdContactabilidad]);
GO

ALTER TABLE [dbo].[Emails] ADD CONSTRAINT [FK__Emails__IdContac__6AEFE058] FOREIGN KEY ([IdContactabilidad])
    REFERENCES [dbo].[Contactabilidad] ([IdContactabilidad]);
GO

ALTER TABLE [dbo].[Facebook] ADD CONSTRAINT [FK__Facebook__IdCont__6BE40491] FOREIGN KEY ([IdContactabilidad])
    REFERENCES [dbo].[Contactabilidad] ([IdContactabilidad]);
GO

ALTER TABLE [dbo].[Facebook] ADD CONSTRAINT [FK__Facebook__IdCont__6CD828CA] FOREIGN KEY ([IdContactabilidad])
    REFERENCES [dbo].[Contactabilidad] ([IdContactabilidad]);
GO

ALTER TABLE [dbo].[FormatoCatalogo] ADD CONSTRAINT [FK__FormatoCa__IdCat__6DCC4D03] FOREIGN KEY ([IdCatalogo])
    REFERENCES [dbo].[RelacionComercioCatalogo] ([IdCatalogo]);
GO

ALTER TABLE [dbo].[FormatoCatalogo] ADD CONSTRAINT [FK__FormatoCa__IdCat__6EC0713C] FOREIGN KEY ([IdCatalogo])
    REFERENCES [dbo].[RelacionComercioCatalogo] ([IdCatalogo]);
GO

ALTER TABLE [dbo].[Horarios_Sucursal] ADD CONSTRAINT [FK__Horarios___IdSuc__6FB49575] FOREIGN KEY ([IdSucursal])
    REFERENCES [dbo].[AtributosComercio] ([IdRegistro]);
GO

ALTER TABLE [dbo].[Horarios_Sucursal] ADD CONSTRAINT [FK__Horarios___IdSuc__70A8B9AE] FOREIGN KEY ([IdSucursal])
    REFERENCES [dbo].[AtributosComercio] ([IdRegistro]);
GO

ALTER TABLE [dbo].[ImpuestosxProducto] ADD CONSTRAINT [FK__Impuestos__IdPro__719CDDE7] FOREIGN KEY ([IdProducto])
    REFERENCES [dbo].[Productos] ([IdProducto]);
GO

ALTER TABLE [dbo].[ImpuestosxProducto] ADD CONSTRAINT [FK__Impuestos__IdPro__72910220] FOREIGN KEY ([IdProducto])
    REFERENCES [dbo].[Productos] ([IdProducto]);
GO

ALTER TABLE [dbo].[Instagram] ADD CONSTRAINT [FK__Instagram__IdCon__73852659] FOREIGN KEY ([IdContactabilidad])
    REFERENCES [dbo].[Contactabilidad] ([IdContactabilidad]);
GO

ALTER TABLE [dbo].[Instagram] ADD CONSTRAINT [FK__Instagram__IdCon__74794A92] FOREIGN KEY ([IdContactabilidad])
    REFERENCES [dbo].[Contactabilidad] ([IdContactabilidad]);
GO

ALTER TABLE [dbo].[ItemCatalogoOpcion] ADD CONSTRAINT [FK__ItemCatal__IdIte__7755B73D] FOREIGN KEY ([IdItem])
    REFERENCES [dbo].[ItemCatalogo] ([IdItem]);
GO

ALTER TABLE [dbo].[ItemCatalogoOpcion] ADD CONSTRAINT [FK__ItemCatal__IdIte__7849DB76] FOREIGN KEY ([IdItem])
    REFERENCES [dbo].[ItemCatalogo] ([IdItem]);
GO

ALTER TABLE [dbo].[ItemCatalogoOpcion] ADD CONSTRAINT [FK__ItemCatal__IdOpc__793DFFAF] FOREIGN KEY ([IdOpcion])
    REFERENCES [dbo].[OpcionesModificadores] ([IdOpcion]);
GO

ALTER TABLE [dbo].[ItemCatalogoOpcion] ADD CONSTRAINT [FK__ItemCatal__IdOpc__7A3223E8] FOREIGN KEY ([IdOpcion])
    REFERENCES [dbo].[OpcionesModificadores] ([IdOpcion]);
GO

ALTER TABLE [dbo].[ItemCatalogoOpcion] ADD CONSTRAINT [FK__ItemCatal__IdPro__7B264821] FOREIGN KEY ([IdProducto])
    REFERENCES [dbo].[ProductoPublicados] ([IdRegistro]);
GO

ALTER TABLE [dbo].[ItemCatalogoOpcion] ADD CONSTRAINT [FK__ItemCatal__IdPro__7C1A6C5A] FOREIGN KEY ([IdProducto])
    REFERENCES [dbo].[ProductoPublicados] ([IdRegistro]);
GO

ALTER TABLE [dbo].[ItemCatalogo] ADD CONSTRAINT [FK__ItemCatal__IdSec__756D6ECB] FOREIGN KEY ([IdSeccion])
    REFERENCES [dbo].[SeccionesCatalogo] ([IdRegistro]);
GO

ALTER TABLE [dbo].[ItemCatalogo] ADD CONSTRAINT [FK__ItemCatal__IdSec__76619304] FOREIGN KEY ([IdSeccion])
    REFERENCES [dbo].[SeccionesCatalogo] ([IdRegistro]);
GO

ALTER TABLE [dbo].[ItemOferta] ADD CONSTRAINT [FK__ItemOfert__IdOfe__7D0E9093] FOREIGN KEY ([IdOferta])
    REFERENCES [dbo].[Oferta] ([IdOferta]);
GO

ALTER TABLE [dbo].[ItemOferta] ADD CONSTRAINT [FK__ItemOfert__IdOfe__7E02B4CC] FOREIGN KEY ([IdOferta])
    REFERENCES [dbo].[Oferta] ([IdOferta]);
GO

ALTER TABLE [dbo].[MensajesCatalogo] ADD CONSTRAINT [FK__MensajesC__IdCat__7EF6D905] FOREIGN KEY ([IdCatalogo])
    REFERENCES [dbo].[FormatoCatalogo] ([IdRegistro]);
GO

ALTER TABLE [dbo].[MensajesCatalogo] ADD CONSTRAINT [FK__MensajesC__IdCat__7FEAFD3E] FOREIGN KEY ([IdCatalogo])
    REFERENCES [dbo].[FormatoCatalogo] ([IdRegistro]);
GO

ALTER TABLE [dbo].[MensajesCatalogo] ADD CONSTRAINT [FK__MensajesC__IdSec__00DF2177] FOREIGN KEY ([IdSeccion])
    REFERENCES [dbo].[SeccionesCatalogo] ([IdRegistro]);
GO

ALTER TABLE [dbo].[MensajesCatalogo] ADD CONSTRAINT [FK__MensajesC__IdSec__01D345B0] FOREIGN KEY ([IdSeccion])
    REFERENCES [dbo].[SeccionesCatalogo] ([IdRegistro]);
GO

ALTER TABLE [dbo].[MisCualidadesFuncionales] ADD CONSTRAINT [FK__MisCualid__IdCua__14B10FFA] FOREIGN KEY ([IdCualidad])
    REFERENCES [dbo].[TipoCualidadesFuncionales] ([IdCualidad]);
GO

ALTER TABLE [dbo].[MisCualidadesFuncionales] ADD CONSTRAINT [FK__MisCualid__IdUni__15A53433] FOREIGN KEY ([IdUnidadDeMedida])
    REFERENCES [dbo].[UnidadeDeMedida] ([IdUnidad]);
GO

ALTER TABLE [dbo].[MisCualidadesFuncionales] ADD CONSTRAINT [FK__MisCualid__IdUni__1699586C] FOREIGN KEY ([IdUnidadDeMedida])
    REFERENCES [dbo].[UnidadeDeMedida] ([IdUnidad]);
GO

ALTER TABLE [dbo].[OpcionesModificadores] ADD CONSTRAINT [FK__OpcionesM__IdCom__0880433F] FOREIGN KEY ([IdComercio])
    REFERENCES [dbo].[ComercioSucursalesGrupo] ([IdComercio]);
GO

ALTER TABLE [dbo].[OpcionesModificadores] ADD CONSTRAINT [FK__OpcionesM__IdCom__09746778] FOREIGN KEY ([IdComercio])
    REFERENCES [dbo].[ComercioSucursalesGrupo] ([IdComercio]);
GO

ALTER TABLE [dbo].[PlantillaCatalogos] ADD CONSTRAINT [FK__Plantilla__IdCat__0A688BB1] FOREIGN KEY ([IdCatalogo])
    REFERENCES [dbo].[FormatoCatalogo] ([IdRegistro]);
GO

ALTER TABLE [dbo].[PlantillaCatalogos] ADD CONSTRAINT [FK__Plantilla__IdCat__0B5CAFEA] FOREIGN KEY ([IdCatalogo])
    REFERENCES [dbo].[FormatoCatalogo] ([IdRegistro]);
GO

ALTER TABLE [dbo].[Preparacion] ADD CONSTRAINT [FK__Preparaci__IdPre__0C50D423] FOREIGN KEY ([IdPreparacion])
    REFERENCES [dbo].[RelacionProductoPreparacion] ([IdPreparacion]);
GO

ALTER TABLE [dbo].[Preparacion] ADD CONSTRAINT [FK__Preparaci__IdPre__0D44F85C] FOREIGN KEY ([IdPreparacion])
    REFERENCES [dbo].[RelacionProductoPreparacion] ([IdPreparacion]);
GO

ALTER TABLE [dbo].[ProductoOferta] ADD CONSTRAINT [FK__ProductoO__IdOfe__0E391C95] FOREIGN KEY ([IdOferta])
    REFERENCES [dbo].[Oferta] ([IdOferta]);
GO

ALTER TABLE [dbo].[ProductoOferta] ADD CONSTRAINT [FK__ProductoO__IdOfe__0F2D40CE] FOREIGN KEY ([IdOferta])
    REFERENCES [dbo].[Oferta] ([IdOferta]);
GO

ALTER TABLE [dbo].[ProductoOpciones] ADD CONSTRAINT [FK__ProductoO__IdOpc__1209AD79] FOREIGN KEY ([IdOpcion])
    REFERENCES [dbo].[OpcionesModificadores] ([IdOpcion]);
GO

ALTER TABLE [dbo].[ProductoOpciones] ADD CONSTRAINT [FK__ProductoO__IdOpc__12FDD1B2] FOREIGN KEY ([IdOpcion])
    REFERENCES [dbo].[OpcionesModificadores] ([IdOpcion]);
GO

ALTER TABLE [dbo].[ProductoOferta] ADD CONSTRAINT [FK__ProductoO__IdPro__10216507] FOREIGN KEY ([IdProductoPublicado])
    REFERENCES [dbo].[Productos] ([IdProducto]);
GO

ALTER TABLE [dbo].[ProductoOferta] ADD CONSTRAINT [FK__ProductoO__IdPro__11158940] FOREIGN KEY ([IdProductoPublicado])
    REFERENCES [dbo].[Productos] ([IdProducto]);
GO

ALTER TABLE [dbo].[ProductoOpciones] ADD CONSTRAINT [FK__ProductoO__IdPro__13F1F5EB] FOREIGN KEY ([IdProducto])
    REFERENCES [dbo].[ProductoPublicados] ([IdRegistro]);
GO

ALTER TABLE [dbo].[ProductoOpciones] ADD CONSTRAINT [FK__ProductoO__IdPro__14E61A24] FOREIGN KEY ([IdProducto])
    REFERENCES [dbo].[ProductoPublicados] ([IdRegistro]);
GO

ALTER TABLE [dbo].[ProductoPublicados] ADD CONSTRAINT [FK__ProductoP__IdPro__15DA3E5D] FOREIGN KEY ([IdProducto])
    REFERENCES [dbo].[Productos] ([IdProducto]);
GO

ALTER TABLE [dbo].[ProductoPublicados] ADD CONSTRAINT [FK__ProductoP__IdPro__16CE6296] FOREIGN KEY ([IdProducto])
    REFERENCES [dbo].[Productos] ([IdProducto]);
GO

ALTER TABLE [dbo].[Productos] ADD CONSTRAINT [FK__Productos__IdCat__17C286CF] FOREIGN KEY ([IdCategoria])
    REFERENCES [dbo].[Categoria] ([IdCategoria]);
GO

ALTER TABLE [dbo].[Productos] ADD CONSTRAINT [FK__Productos__IdCat__18B6AB08] FOREIGN KEY ([IdCategoria])
    REFERENCES [dbo].[Categoria] ([IdCategoria]);
GO

ALTER TABLE [dbo].[ProductosFavoritos] ADD CONSTRAINT [FK__Productos__IdPro__19AACF41] FOREIGN KEY ([IdProducto])
    REFERENCES [dbo].[Productos] ([IdProducto]);
GO

ALTER TABLE [dbo].[ProductosFavoritos] ADD CONSTRAINT [FK__Productos__IdPro__1A9EF37A] FOREIGN KEY ([IdProducto])
    REFERENCES [dbo].[Productos] ([IdProducto]);
GO

ALTER TABLE [dbo].[ProductosFavoritos] ADD CONSTRAINT [FK__Productos__IdUsu__1B9317B3] FOREIGN KEY ([IdUsuarioTemporal])
    REFERENCES [dbo].[UsuarioTemporal] ([Id]);
GO

ALTER TABLE [dbo].[ProductosFavoritos] ADD CONSTRAINT [FK__Productos__IdUsu__1C873BEC] FOREIGN KEY ([IdUsuarioTemporal])
    REFERENCES [dbo].[UsuarioTemporal] ([Id]);
GO

ALTER TABLE [dbo].[RelacionAtributosComercioCatalogo] ADD CONSTRAINT [FK__RelacionA__IdAtr__1D7B6025] FOREIGN KEY ([IdAtributoComercio])
    REFERENCES [dbo].[AtributosComercio] ([IdRegistro]);
GO

ALTER TABLE [dbo].[RelacionAtributosComercioCatalogo] ADD CONSTRAINT [FK__RelacionA__IdAtr__1E6F845E] FOREIGN KEY ([IdAtributoComercio])
    REFERENCES [dbo].[AtributosComercio] ([IdRegistro]);
GO

ALTER TABLE [dbo].[RelacionComercioCatalogo] ADD CONSTRAINT [FK__RelacionC__IdCom__1F63A897] FOREIGN KEY ([IdComercio])
    REFERENCES [dbo].[ComercioSucursalesGrupo] ([IdComercio]);
GO

ALTER TABLE [dbo].[RelacionComercioCatalogo] ADD CONSTRAINT [FK__RelacionC__IdCom__2057CCD0] FOREIGN KEY ([IdComercio])
    REFERENCES [dbo].[ComercioSucursalesGrupo] ([IdComercio]);
GO

ALTER TABLE [dbo].[RelacionComercioGrupo] ADD CONSTRAINT [FK__RelacionC__IdCom__214BF109] FOREIGN KEY ([IdComercio])
    REFERENCES [dbo].[ComercioSucursalesGrupo] ([IdComercio]);
GO

ALTER TABLE [dbo].[RelacionComercioGrupo] ADD CONSTRAINT [FK__RelacionC__IdCom__22401542] FOREIGN KEY ([IdComercio])
    REFERENCES [dbo].[ComercioSucursalesGrupo] ([IdComercio]);
GO

ALTER TABLE [dbo].[RelacionProductoPreparacion] ADD CONSTRAINT [FK__RelacionP__IdPro__2334397B] FOREIGN KEY ([IdProductoPublicado])
    REFERENCES [dbo].[ProductoPublicados] ([IdRegistro]);
GO

ALTER TABLE [dbo].[RelacionProductoPreparacion] ADD CONSTRAINT [FK__RelacionP__IdPro__24285DB4] FOREIGN KEY ([IdProductoPublicado])
    REFERENCES [dbo].[ProductoPublicados] ([IdRegistro]);
GO

ALTER TABLE [dbo].[Responsable] ADD CONSTRAINT [FK__Responsab__IdCom__251C81ED] FOREIGN KEY ([IdComercio])
    REFERENCES [dbo].[ComercioSucursalesGrupo] ([IdComercio]);
GO

ALTER TABLE [dbo].[Responsable] ADD CONSTRAINT [FK__Responsab__IdCom__2610A626] FOREIGN KEY ([IdComercio])
    REFERENCES [dbo].[ComercioSucursalesGrupo] ([IdComercio]);
GO

ALTER TABLE [dbo].[Responsable] ADD CONSTRAINT [FK__Responsab__IdPer__2704CA5F] FOREIGN KEY ([IdPersona])
    REFERENCES [dbo].[Personas] ([IdPersona]);
GO

ALTER TABLE [dbo].[Responsable] ADD CONSTRAINT [FK__Responsab__IdPer__27F8EE98] FOREIGN KEY ([IdPersona])
    REFERENCES [dbo].[Personas] ([IdPersona]);
GO

ALTER TABLE [dbo].[Responsable] ADD CONSTRAINT [FK__Responsab__IdReg__28ED12D1] FOREIGN KEY ([IdRegistro])
    REFERENCES [dbo].[Acreditaciones] ([IdRegistro]);
GO

ALTER TABLE [dbo].[Responsable] ADD CONSTRAINT [FK__Responsab__IdReg__29E1370A] FOREIGN KEY ([IdRegistro])
    REFERENCES [dbo].[Acreditaciones] ([IdRegistro]);
GO

ALTER TABLE [dbo].[SeccionesCatalogo] ADD CONSTRAINT [FK__Secciones__IdCat__2CBDA3B5] FOREIGN KEY ([IdCatalogo])
    REFERENCES [dbo].[FormatoCatalogo] ([IdRegistro]);
GO

ALTER TABLE [dbo].[SeccionesCatalogo] ADD CONSTRAINT [FK__Secciones__IdCat__2DB1C7EE] FOREIGN KEY ([IdCatalogo])
    REFERENCES [dbo].[FormatoCatalogo] ([IdRegistro]);
GO

ALTER TABLE [dbo].[SubReceta] ADD CONSTRAINT [FK__SubReceta__IdCom__2EA5EC27] FOREIGN KEY ([IdComercio])
    REFERENCES [dbo].[ComercioSucursalesGrupo] ([IdComercio]);
GO

ALTER TABLE [dbo].[SubReceta] ADD CONSTRAINT [FK__SubReceta__IdCom__2F9A1060] FOREIGN KEY ([IdComercio])
    REFERENCES [dbo].[ComercioSucursalesGrupo] ([IdComercio]);
GO

ALTER TABLE [dbo].[SubRecetaDetalle] ADD CONSTRAINT [FK__SubReceta__IdIng__308E3499] FOREIGN KEY ([IdIngrediente])
    REFERENCES [dbo].[Ingredientes] ([IdIngrediente]);
GO

ALTER TABLE [dbo].[SubRecetaDetalle] ADD CONSTRAINT [FK__SubReceta__IdIng__318258D2] FOREIGN KEY ([IdIngrediente])
    REFERENCES [dbo].[Ingredientes] ([IdIngrediente]);
GO

ALTER TABLE [dbo].[SubRecetaDetalle] ADD CONSTRAINT [FK__SubReceta__IdSub__32767D0B] FOREIGN KEY ([IdSubreceta])
    REFERENCES [dbo].[SubReceta] ([IdSubReceta]);
GO

ALTER TABLE [dbo].[SubRecetaDetalle] ADD CONSTRAINT [FK__SubReceta__IdSub__336AA144] FOREIGN KEY ([IdSubreceta])
    REFERENCES [dbo].[SubReceta] ([IdSubReceta]);
GO

ALTER TABLE [dbo].[Telefonos] ADD CONSTRAINT [FK__Telefonos__IdCon__345EC57D] FOREIGN KEY ([IdContactabilidad])
    REFERENCES [dbo].[Contactabilidad] ([IdContactabilidad]);
GO

ALTER TABLE [dbo].[Telefonos] ADD CONSTRAINT [FK__Telefonos__IdCon__3552E9B6] FOREIGN KEY ([IdContactabilidad])
    REFERENCES [dbo].[Contactabilidad] ([IdContactabilidad]);
GO

ALTER TABLE [dbo].[Twitter] ADD CONSTRAINT [FK__Twitter__IdConta__36470DEF] FOREIGN KEY ([IdContactabilidad])
    REFERENCES [dbo].[Contactabilidad] ([IdContactabilidad]);
GO

ALTER TABLE [dbo].[Twitter] ADD CONSTRAINT [FK__Twitter__IdConta__373B3228] FOREIGN KEY ([IdContactabilidad])
    REFERENCES [dbo].[Contactabilidad] ([IdContactabilidad]);
GO

ALTER TABLE [dbo].[WebSite] ADD CONSTRAINT [FK__WebSite__IdConta__382F5661] FOREIGN KEY ([IdContactabilidad])
    REFERENCES [dbo].[Contactabilidad] ([IdContactabilidad]);
GO

ALTER TABLE [dbo].[WebSite] ADD CONSTRAINT [FK__WebSite__IdConta__39237A9A] FOREIGN KEY ([IdContactabilidad])
    REFERENCES [dbo].[Contactabilidad] ([IdContactabilidad]);
GO

ALTER TABLE [dbo].[Roles_Permisos] ADD CONSTRAINT [FK_Roles_Permisos_Permisos] FOREIGN KEY ([IdPermiso])
    REFERENCES [dbo].[Permisos] ([IdPermiso]);
GO

ALTER TABLE [dbo].[Roles_Permisos] ADD CONSTRAINT [FK_Roles_Permisos_Roles] FOREIGN KEY ([IdRol])
    REFERENCES [dbo].[Roles] ([Id]);
GO

```

El diagrama entidad-relación está en [docs/DIAGRAMA_ER.md](docs/DIAGRAMA_ER.md).

## 7. Configuración

La configuración vive en `BravumCore/Web.config` (hay una plantilla sin secretos en `BravumCore/Web.config.example`).

### Cadena de conexión
El contexto `BravumEntities` (`BravumCore.Model/BravumModel.Context.cs`, `base("name=BravumEntities")`) busca la cadena de conexión llamada **`BravumEntities`**:

```xml
<add name="BravumEntities"
     connectionString="metadata=res://*/BravumModel.csdl|res://*/BravumModel.ssdl|res://*/BravumModel.msl;provider=System.Data.SqlClient;provider connection string=&quot;data source=SERVIDOR\INSTANCIA;initial catalog=Bravum;user id=USUARIO;password=CLAVE;MultipleActiveResultSets=True;App=EntityFramework&quot;"
     providerName="System.Data.EntityClient" />
```

### appSettings

| Clave | Uso | Ejemplo |
|---|---|---|
| `smtp` | Servidor SMTP | `mail.ejemplo.cl` |
| `port` | Puerto SMTP | `587` |
| `UserMail` | Remitente / usuario SMTP | `contacto@ejemplo.cl` |
| `UserPass` | Contraseña SMTP | `********` |
| `RutaRestaurant` | Carpeta física donde se guardan imágenes de restaurantes/platos | `E:\BravumImage\` |
| `RutaCliente` | Carpeta física de imágenes de la aplicación cliente | `E:\Proyectos\...\assets\Images\` |
| `urlProduct` | URL pública base de las imágenes (se concatena con `<IdProducto>.jpeg`) | `https://images.ejemplo.cl/images/` |

Otros parámetros: `httpRuntime targetFramework="4.7.2"`, `compilation debug="true"` (cambiar a `false` en producción), CORS en cada controlador, `jsonSerialization maxJsonLength=50000000`.

Más detalles de despliegue en [docs/DESPLIEGUE.md](docs/DESPLIEGUE.md).

## 8. Cómo ejecutar el proyecto

**Visual Studio:** establecer `BravumCore` como proyecto de inicio y ejecutar con IIS Express. URL de desarrollo configurada en el proyecto: `http://localhost:59804/`.

**Verificación rápida:**
```bash
curl http://localhost:59804/api/Icons
```

**IIS:** publicar el proyecto `BravumCore` (Web Deploy o carpeta) y apuntar un sitio con *Application Pool* .NET CLR v4.0 en modo integrado (ver [docs/DESPLIEGUE.md](docs/DESPLIEGUE.md)).

## 9. Ejemplos de uso

Sustituya `{{baseUrl}}` por la URL base (p. ej. `http://localhost:59804`). Todas las rutas cuelgan de `/api`. Referencia completa en [docs/API.md](docs/API.md); también hay una [colección Postman](docs/postman_collection.json).

**Login de usuario**
```bash
curl -X POST "{{baseUrl}}/api/Login" -H "Content-Type: application/json" \
  -d '{"usuario":"correo@ejemplo.cl","password":"MiClave"}'
```

**Registro de usuario** (envía un código por correo)
```bash
curl -X POST "{{baseUrl}}/api/Register" -H "Content-Type: application/json" \
  -d '{"Nombres":"Ana Pérez","Email":"ana@ejemplo.cl","Password":"MiClave"}'
```

**Listar restaurantes de un usuario**
```bash
curl "{{baseUrl}}/api/Restaurant/1"
```

**Crear una sucursal**
```bash
curl -X POST "{{baseUrl}}/api/Sucursal" -H "Content-Type: application/json" \
  -d '{"IdComercio":1,"NombreSucursal":"Casa Matriz","Aforo":40,"Mesas":10,"Direccion":"Av. Principal 123","Longitud":"-70.65","Latitud":"-33.45","Horarios":[],"ListaCartas":[]}'
```

**Listar carta para el cliente final**
```bash
curl "{{baseUrl}}/api/CartaMenuCliente/1/1"
```

**Buscar platos** (`id` = comercio, `palabra` = texto)
```bash
curl "{{baseUrl}}/api/Platos/1/pizza"
```

**Validar RUT**
```bash
curl "{{baseUrl}}/api/ValidaRut/12345678-5"
```

**Marcar un producto favorito (usuario temporal)**
```bash
curl -X POST "{{baseUrl}}/api/Products" -H "Content-Type: application/json" \
  -d '{"sndevice":"ABC123","menuId":1,"productId":10,"status":true}'
```

Las respuestas son JSON: listas de DTO, `true/false`, o el envoltorio `{"Response":{...},"error":false,"description":"..."}` en los endpoints de usuario temporal.

## 10. Estructura de carpetas completa

(No se muestran `bin/`, `obj/`, `packages/` ni `.vs/`.)

```text
ApiBravum
├── BravumCore
│   ├── App_Start
│   │   └── WebApiConfig.cs
│   ├── Controllers
│   │   ├── ProductsController.cs
│   │   ├── RestaurantController.cs
│   │   └── UserController.cs
│   ├── E__
│   │   ├── BravumImage
│   │   │   ├── 2003.jpeg
│   │   │   ├── 2010.jpeg
│   │   │   ├── 2018.jpeg
│   │   │   ├── 2019.jpeg
│   │   │   ├── 2020.jpeg
│   │   │   ├── 2021.jpeg
│   │   │   └── 2022.jpeg
│   │   └── .DS_Store
│   ├── Models
│   │   ├── ProductModel.cs
│   │   ├── RestaurantModel.cs
│   │   ├── TraslateAPI.cs
│   │   └── UserModel.cs
│   ├── Properties
│   │   └── AssemblyInfo.cs
│   ├── App.config
│   ├── BravumCore.csproj
│   ├── .DS_Store
│   ├── Global.asax
│   ├── Global.asax.cs
│   ├── packages.config
│   ├── Web.config
│   ├── Web.config.example
│   ├── Web.Debug.config
│   └── Web.Release.config
├── BravumCore.Data
│   ├── Implementations
│   │   ├── ChatGPTService.cs
│   │   ├── ProductoService.cs
│   │   ├── RestaurantService.cs
│   │   ├── TraslateAPI.cs
│   │   └── UserService.cs
│   ├── Interfaces
│   │   ├── IChatGPTService.cs
│   │   ├── IProductosService.cs
│   │   ├── IRestaurantService.cs
│   │   └── IUserService.cs
│   ├── Properties
│   │   └── AssemblyInfo.cs
│   ├── App.config
│   ├── BravumCore.Data.csproj
│   └── packages.config
├── BravumCore.Entities
│   ├── DTOs
│   │   ├── CartaDTO.cs
│   │   ├── CartaMenuDTO.cs
│   │   ├── CategoriaDTO.cs
│   │   ├── CategoriasPlatoDTO.cs
│   │   ├── ChatGpt.cs
│   │   ├── CreateMenuDTO.cs
│   │   ├── CualidadDTO.cs
│   │   ├── CualidadesDePlatos.cs
│   │   ├── CualidadesFuncionalesDTO.cs
│   │   ├── CualidadesGenerales.cs
│   │   ├── DescCualidadesDePlatos.cs
│   │   ├── ElementosModificadores.cs
│   │   ├── IconsDTO.cs
│   │   ├── IngredienteMaestro.cs
│   │   ├── IngredientesDTO.cs
│   │   ├── LikedProducts.cs
│   │   ├── LikedQualities.cs
│   │   ├── ListLikedQualities.cs
│   │   ├── Modificadores.cs
│   │   ├── OfertasDTO.cs
│   │   ├── PlatosDTO.cs
│   │   ├── ProductoDTO.cs
│   │   ├── ProductosDTO.cs
│   │   ├── RestaurantCartaMenu.cs
│   │   ├── RestaurantDTO.cs
│   │   ├── RestaurantesDTO.cs
│   │   ├── sameQuality.cs
│   │   ├── SeccionesDTO.cs
│   │   ├── SubReceta.cs
│   │   ├── SubRecetaDetalle.cs
│   │   ├── SucursalDTO.cs
│   │   ├── SucursalesDTO.cs
│   │   ├── TabladeTablasDTO.cs
│   │   ├── TempUser.cs
│   │   ├── TipoOfertaComercialDTO.cs
│   │   ├── UnidadesDeMedidaDTO.cs
│   │   └── UserDTO.cs
│   ├── Models
│   │   ├── CartaModel.cs
│   │   ├── CodeVerificationModel.cs
│   │   ├── GeneralResponse.cs
│   │   ├── IngredientesModel.cs
│   │   ├── LoginModel.cs
│   │   ├── RegisterModel.cs
│   │   └── SeccionesModel.cs
│   ├── Properties
│   │   └── AssemblyInfo.cs
│   ├── App.config
│   ├── BravumCore.Entities.csproj
│   └── packages.config
├── BravumCore.Model
│   ├── Properties
│   │   └── AssemblyInfo.cs
│   ├── Acreditacione.cs
│   ├── Animale.cs
│   ├── App.Config
│   ├── AtributosComercio.cs
│   ├── BravumCore.Model.csproj
│   ├── BravumModel.Context.cs
│   ├── BravumModel.Context.tt
│   ├── BravumModel.cs
│   ├── BravumModel.Designer.cs
│   ├── BravumModel.edmx
│   ├── BravumModel.edmx.diagram
│   ├── BravumModel.tt
│   ├── Categoria.cs
│   ├── ClasificacionesIngredientesTipoComercio.cs
│   ├── Colore.cs
│   ├── ComercioSucursalesGrupo.cs
│   ├── ConfiguracionPai.cs
│   ├── ContactabilidadComercio.cs
│   ├── ContactabilidadContrato.cs
│   ├── Contactabilidad.cs
│   ├── ContactabilidadPersona.cs
│   ├── Contrato.cs
│   ├── ContratosComercio.cs
│   ├── CualidadesFuncionale.cs
│   ├── ddl.sql
│   ├── Direccion.cs
│   ├── Disponibilidad.cs
│   ├── DisponibilidadHistorica.cs
│   ├── Email.cs
│   ├── er.md
│   ├── Facebook.cs
│   ├── FnObtieneTablaDatos_Result.cs
│   ├── FormatoCatalogo.cs
│   ├── Horarios_Sucursal.cs
│   ├── Icon.cs
│   ├── Impuesto.cs
│   ├── ImpuestosxProducto.cs
│   ├── Ingrediente.cs
│   ├── Instagram.cs
│   ├── ItemCatalogo.cs
│   ├── ItemCatalogoOpcion.cs
│   ├── ItemOferta.cs
│   ├── LogIngresoPersona.cs
│   ├── MediosDePago.cs
│   ├── MensajesCatalogo.cs
│   ├── MisCualidadesFuncionale.cs
│   ├── Moneda.cs
│   ├── NombresPaisesIdioma.cs
│   ├── OfertaComercial.cs
│   ├── Oferta.cs
│   ├── OpcionesModificadore.cs
│   ├── packages.config
│   ├── Permiso.cs
│   ├── Persona.cs
│   ├── PlantillaCatalogo.cs
│   ├── Preparacion.cs
│   ├── Producto.cs
│   ├── ProductoOferta.cs
│   ├── ProductoOpcione.cs
│   ├── ProductoPublicado.cs
│   ├── ProductosFavorito.cs
│   ├── RelacionAtributosComercioCatalogo.cs
│   ├── RelacionComercioCatalogo.cs
│   ├── RelacionComercioGrupo.cs
│   ├── RelacionProductoPreparacion.cs
│   ├── Responsable.cs
│   ├── Role.cs
│   ├── Roles_Permisos.cs
│   ├── RolesxUsuario.cs
│   ├── SeccionesCatalogo.cs
│   ├── ServiciosDisponiblesPorPai.cs
│   ├── SPBUSCA_SIMILARES_TIPOCUALIDADES_Result.cs
│   ├── SPCONSULTA_USUARIO_Result.cs
│   ├── SP_DELETE_ROL_Result.cs
│   ├── SP_DESC_CUALIDADES1_Result.cs
│   ├── SP_DESC_CUALIDADES_LANGUAGE_Result.cs
│   ├── SP_DESC_CUALIDADES_Result.cs
│   ├── SP_DESCUALIADES_Result.cs
│   ├── SP_LISTA_ANIMALES_Result.cs
│   ├── splista_cuarentena_cualidades_funcionales_Result.cs
│   ├── splista_cuarentena_tipo_categoria_Result.cs
│   ├── SPLISTA_CUARENTENA_TIPOOFERTA_COMERCIAL_Result.cs
│   ├── SPLISTA_MISCUALIDADES_FUNCIONALES_Result.cs
│   ├── SPLISTA_MIS_CUALIDADES_Result.cs
│   ├── SPLISTA_MISCUALIDADES_Result.cs
│   ├── SPLISTA_PERMISOS_Result.cs
│   ├── SPLISTA_PRODUCTOS_Result.cs
│   ├── SPLISTA_ROLES_Result.cs
│   ├── SPLISTA_ROLES_X_USUARIO_Result.cs
│   ├── SPLISTA_TABLA_TABLA_POR_ID_Result.cs
│   ├── SPLISTA_TABLA_TABLA_Result.cs
│   ├── SPLISTA_TIPO_COMERCIO_Result.cs
│   ├── SPLISTA_TIPOCUALIDADES_FUNCIONALES_CUARENTENA_Result.cs
│   ├── SPLISTA_TIPO_CUALIDADES_Result.cs
│   ├── SPLISTA_TIPO_ID_TABLA_DE_TABLA_Result.cs
│   ├── SPLISTA_TIPO_OFERTA_COMERCIALES_Result.cs
│   ├── SPLISTA_TIPO_SECCIONES_Result.cs
│   ├── SPLISTA_UNIDADES_MEDIA_TABLA_Result.cs
│   ├── SPLISTA_USUARIOS1_Result.cs
│   ├── SPLISTA_USUARIOS_Result.cs
│   ├── SPLOGIN_Result.cs
│   ├── SPSELECCIONA_CARTA_MENU_Result.cs
│   ├── SP_TIPO_ANIMALES_Result.cs
│   ├── SubReceta.cs
│   ├── SubRecetaDetalle.cs
│   ├── TabladeEstado.cs
│   ├── TabladeTabla.cs
│   ├── TabladeTablasporPai.cs
│   ├── Telefono.cs
│   ├── TipoAnimale.cs
│   ├── TipoCategoria.cs
│   ├── TipoCualidadesFuncionale.cs
│   ├── TipoDeImpuestosxProducto.cs
│   ├── TipoOfertaComercial.cs
│   ├── TiposdeVAT.cs
│   ├── TipoSeccione.cs
│   ├── Twitter.cs
│   ├── UnidadeDeMedida.cs
│   ├── usuario1.cs
│   ├── Usuario.cs
│   ├── UsuarioTemporal.cs
│   └── WebSite.cs
├── BravumCore.Utilities
│   ├── Mail
│   │   ├── HTML
│   │   │   └── plantilla.html
│   │   └── Mail.cs
│   ├── Properties
│   │   └── AssemblyInfo.cs
│   ├── App.config
│   ├── BravumCore.Utilities.csproj
│   ├── BravumCore.Utilities.sln
│   └── packages.config
├── docs
│   ├── API.md
│   ├── DESPLIEGUE.md
│   ├── DIAGRAMA_ER.md
│   ├── postman_collection.json
│   └── SEGURIDAD.md
├── BravumCore.sln
├── CHANGELOG.md
├── CONTRIBUIR.md
├── .gitignore
└── README.md
```

## 11. Explicación breve de cada módulo

| Proyecto | Tipo | Responsabilidad |
|---|---|---|
| `BravumCore` | Web API (ensamblado de biblioteca alojado en IIS) | Punto de entrada HTTP: `Global.asax`, `App_Start/WebApiConfig.cs` (CORS y rutas), controladores `UserController`, `RestaurantController`, `ProductsController` y *Models* de fachada (`UserModel`, `RestaurantModel`, `ProductModel`, `TraslateAPI`) que delegan en la capa de datos. Contiene `Web.config`. |
| `BravumCore.Data` | Biblioteca | Capa de acceso a datos y lógica: interfaces (`IUserService`, `IRestaurantService`, `IProductosService`, `IChatGPTService`) e implementaciones *singleton* (`UserService`, `RestaurantService`, `ProductoService`, `ChatGPTService`, `TraslateAPI`). Usa el contexto EF, procedimientos almacenados, traducción y manejo de imágenes. |
| `BravumCore.Model` | Biblioteca | Modelo EF Database First: `BravumModel.edmx`, contexto `BravumEntities`, 77 entidades de tablas y clases `*_Result` de procedimientos almacenados. |
| `BravumCore.Entities` | Biblioteca | Objetos de transferencia (`DTOs/`) y modelos de entrada/salida (`Models/`: `LoginModel`, `RegisterModel`, `GeneralResponse<T>`, etc.). |
| `BravumCore.Utilities` | Biblioteca | Utilidades: envío de correo (`Mail/Mail.cs`) con plantilla HTML (`Mail/HTML/plantilla.html`). Tiene su propia `.sln`; **no está incluida en `BravumCore.sln`**. |

Flujo de una petición: `Controller` → `Model` (fachada) → `Service` (`BravumCore.Data`) → `BravumEntities` (EF) → SQL Server.

## 12. Migración a otras bases de datos

El modelo es *Database First* con EDMX específico de SQL Server (SSDL con `ProviderManifestToken` de SQL Server) y usa procedimientos almacenados T-SQL, por lo que la migración exige regenerar el modelo y reescribir esos procedimientos.

| Destino | Proveedor EF6 (NuGet) | Cadena de conexión (ejemplo) |
|---|---|---|
| PostgreSQL | `Npgsql.EntityFramework` | `Host=localhost;Port=5432;Database=bravum;Username=app;Password=***` |
| MySQL / MariaDB | `MySql.Data.EntityFramework` (Connector/NET) | `Server=localhost;Port=3306;Database=bravum;Uid=app;Pwd=***;` |
| Oracle | `Oracle.ManagedDataAccess.EntityFramework` | `Data Source=//host:1521/SERVICIO;User Id=app;Password=***;` |

Pasos generales:
1. Instalar el paquete del proveedor y registrarlo en `<entityFramework><providers>` y `<system.data><DbProviderFactories>`.
2. Reemplazar la cadena `BravumEntities` (ya no usa `metadata=res://...` con SSDL de SQL Server si se pasa a *Code First*; con EDMX hay que regenerar el SSDL con el nuevo proveedor: *Actualizar modelo desde la base de datos*).
3. **Tipos:** `nvarchar(max)` → `text` (PG) / `longtext` (MySQL) / `NCLOB` (Oracle); `varchar(n)` → `varchar(n)`/`VARCHAR2(n)`; `bit` → `boolean` (PG/MySQL `tinyint(1)`) / `NUMBER(1)` (Oracle); `datetime` → `timestamp` / `datetime` / `TIMESTAMP`; `time` → `time` / `INTERVAL DAY TO SECOND` (Oracle); `decimal(p,s)` → `numeric(p,s)` / `NUMBER(p,s)`; `int IDENTITY` → `serial`/`GENERATED ... AS IDENTITY` (PG), `AUTO_INCREMENT` (MySQL), `GENERATED AS IDENTITY` (Oracle 12c+).
4. **Procedimientos almacenados y función:** reescribirlos en PL/pgSQL, MySQL stored routines o PL/SQL; las llamadas `context.SP...` (importaciones de función) deben revisarse porque EF6 con Npgsql/MySQL tiene soporte limitado. Alternativa recomendada: mover la lógica a consultas LINQ o `Database.SqlQuery`.
5. Sensibilidad a mayúsculas: PostgreSQL y Oracle pliegan identificadores; hay nombres con tilde y ñ (`Contraseña`, `AvisoenCatálogos`, `IDClasificación`), que conviene normalizar.
6. Regenerar las plantillas T4 (`*.tt`) y volver a probar todos los endpoints.

## 13. Solución de problemas

| Síntoma | Causa probable | Solución |
|---|---|---|
| `The specified named connection is either not found in the configuration...` | Falta la cadena `BravumEntities` en `Web.config` | Agregarla (ver sección 7). Nótese que el contexto usa `BravumEntities`, no `BravumEntities1`. |
| `A network-related or instance-specific error` | Servidor SQL inaccesible, instancia o puerto incorrectos, firewall/Security Group (RDS) | Verificar host, puerto 1433, reglas de entrada y credenciales. |
| `Login failed for user` | Usuario/contraseña o autenticación integrada no válidos | Revisar la cadena de conexión; con `Trusted_Connection=True` el *Application Pool* necesita acceso al SQL Server. |
| `Could not find stored procedure 'SP...'` | La base no tiene los procedimientos almacenados (el DDL no los incluye) | Restaurar/escribir los procedimientos desde la base original. |
| Error 500 al registrar usuario / enviar código | SMTP inaccesible o credenciales incorrectas (`EnableSsl=false` en el código, puerto 587) | Verificar `smtp`, `UserMail`, `UserPass` y firewall. |
| Imágenes no se guardan o URL 404 | Rutas `RutaRestaurant`/`RutaCliente` inexistentes o sin permisos; `SetImages` escribe en `C:\Inetpub\vhosts\bravum.cl\images.bravum.cl\images\` | Crear carpetas y dar permiso de escritura al *Application Pool*; ajustar la ruta fija en `ProductModel.SetImages`. |
| Error de CORS en el navegador | Los controladores solo permiten `GET, POST` y cabeceras `Accept, Origin, Content-Type` | Ajustar `[EnableCors]` si se necesitan otros métodos/cabeceras. |
| `Could not load file or assembly Newtonsoft.Json` | Versión desalineada | Ejecutar *Restaurar paquetes NuGet*; los `bindingRedirect` apuntan a 13.0.0.0. |
| Traducciones vacías | `translate.googleapis.com` bloquea o cambia el formato | `TraslateAPI` devuelve `""` ante error; revisar conectividad o usar la API oficial de Google Cloud. |
| El proyecto `BravumCore` no compila por falta de `OpenAI_API` | Paquete NuGet no restaurado | `nuget restore BravumCore.sln`. |

## 14. Notas adicionales

- **Seguridad (crítico):** el repositorio contiene credenciales reales (SQL, SMTP, OpenAI). **No las versione**; rótelas y use los mecanismos descritos en [docs/SEGURIDAD.md](docs/SEGURIDAD.md). Use `Web.config.example` como plantilla y mantenga `Web.config` fuera del control de versiones (ya está en `.gitignore`).
- **Sin autenticación:** ningún endpoint exige token; el login solo devuelve datos del usuario. Las contraseñas se comparan **en texto plano** (`Usuario.Contraseña`, `UsuarioTemporal.Contrasena`). Se recomienda hash (BCrypt/PBKDF2) y autenticación por token (JWT).
- **Verbos HTTP:** varias operaciones destructivas usan `GET` (`EliminaPlatos`, `EliminarRestaurant`, `EliminarSucursal`, `BorraCartaMenu`).
- **Rutas con prefijo `api`:** `ProductsController`, `RestaurantController` y `UserController` comparten `RoutePrefix("api")`; hay rutas con nombres cortos como `Products`, `User`, `Qualities` y `Login`.
- `ChatGPTService` tiene la llave de OpenAI embebida y no está expuesto por ningún controlador actualmente.
- `ProductsController.Images` recibe `byte[]` y guarda con una ruta absoluta fija de servidor.
- `Web.config` mantiene varias cadenas de conexión comentadas (histórico); limpiar antes de publicar.
- `compilation debug="true"` debe pasar a `false` en producción.
- La carpeta `BravumCore/E__/BravumImage/` contiene 7 imágenes de ejemplo (`.jpeg`).
- Versión del documento: ver [CHANGELOG](CHANGELOG.md).
