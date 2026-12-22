CREATE TABLE [dbo].[Usuario] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Nombre] NVARCHAR(MAX) NOT NULL,
    [APaterno] NVARCHAR(MAX),
    [AMaterno] NVARCHAR(MAX),
    [Correo] NVARCHAR(MAX) NOT NULL,
    [Contraseña] NVARCHAR(MAX) NOT NULL,
    [Imagen] NVARCHAR(MAX),
    [EsAdmin] BIT NOT NULL,
    [Estatus] BIT NOT NULL,
    [PrimeraVez] BIT NOT NULL,
    [OTP] NVARCHAR(MAX) NOT NULL,
    CONSTRAINT [PK_Usuario] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [dbo].[Roles] (
    [Id_Rol] INT IDENTITY(1,1) NOT NULL,
    [Nombre_Rol] NVARCHAR(50) NOT NULL,
    [Descripcion_Rol] NVARCHAR(200) NOT NULL,
    CONSTRAINT [PK_Roles] PRIMARY KEY ([Id_Rol])
);
GO

CREATE TABLE [dbo].[Rol_Permisos] (
    [Id_Rol_Permiso] INT IDENTITY(1,1) NOT NULL,
    [Id_Rol] INT NOT NULL,
    [Id_Pantalla] INT NOT NULL,
    [Id_Permiso] INT NOT NULL,
    CONSTRAINT [PK_Rol_Permisos] PRIMARY KEY ([Id_Rol_Permiso])
);
GO

CREATE TABLE [dbo].[Permisos] (
    [Id_Permiso] INT IDENTITY(1,1) NOT NULL,
    [Nombre_Permiso] NVARCHAR(MAX) NOT NULL,
    CONSTRAINT [PK_Permisos] PRIMARY KEY ([Id_Permiso])
);
GO

CREATE TABLE [dbo].[Pantallas] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Nombre] NVARCHAR(MAX) NOT NULL,
    [Estatus] BIT NOT NULL,
    CONSTRAINT [PK_Pantallas] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [dbo].[Usuario_Roles] (
    [Id_Usuario_Rol] INT IDENTITY(1,1) NOT NULL,
    [Id_Usuario] INT NOT NULL,
    [Id_Rol] INT NOT NULL,
    CONSTRAINT [PK_Usuario_Roles] PRIMARY KEY ([Id_Usuario_Rol])
);
GO

CREATE TABLE [dbo].[ComercioSucursalesGrupo] (
    [IdComercio] INT IDENTITY(1,1) NOT NULL,
    [IdTipoComercio] INT NOT NULL,
    [PaisVAT] DECIMAL(18,2) NOT NULL,
    [TipodeVAT] INT NOT NULL,
    [NumeroVAT] NVARCHAR(MAX) NOT NULL,
    [NombreComercio] NVARCHAR(MAX) NOT NULL,
    [MarcaComercial] NVARCHAR(MAX) NOT NULL,
    [Logo] NVARCHAR(MAX) NOT NULL,
    [AtiendePublico] INT NOT NULL,
    [GiroComercial] NVARCHAR(MAX) NOT NULL,
    [Lema] NVARCHAR(MAX) NOT NULL,
    [EstadoenPlataforma] INT NOT NULL,
    [MensajeenCatalogo] NVARCHAR(MAX) NOT NULL,
    [AvisoenCatálogos] NVARCHAR(MAX) NOT NULL,
    [FechaInicio] DATETIME2,
    [FechaTermino] DATETIME2,
    [Venta] INT NOT NULL,
    [Estatus] BIT,
    [IdOferta] INT,
    [IdUsuario] INT,
    CONSTRAINT [PK_ComercioSucursalesGrupo] PRIMARY KEY ([IdComercio])
);
GO

CREATE TABLE [dbo].[FormatoCatalogo] (
    [IdRegistro] INT IDENTITY(1,1) NOT NULL,
    [IdCatalogo] INT,
    [IdPais] INT,
    [Nombre] NVARCHAR(MAX),
    [FechaInicio] DATETIME2 NOT NULL,
    [FechaTermino] DATETIME2 NOT NULL,
    [Colores] INT,
    [TipodeLetra] INT,
    [EstadoenlaPlataforma] INT,
    [TipodeCatalogo] INT,
    [Diasx7] BIT,
    [HoraInicio] TIME NOT NULL,
    [HoraTermino] TIME NOT NULL,
    [Descripcion] NVARCHAR(MAX),
    [Imagen] NVARCHAR(MAX),
    [Estatus] BIT,
    [IdIdioma] NVARCHAR(MAX),
    CONSTRAINT [PK_FormatoCatalogo] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[RelacionAtributosComercioCatalogo] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [IdCatalogo] INT NOT NULL,
    [IdAtributoComercio] INT NOT NULL,
    CONSTRAINT [PK_RelacionAtributosComercioCatalogo] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [dbo].[ContactabilidadComercio] (
    [IdRegistro] INT IDENTITY(1,1) NOT NULL,
    [IdComercio] INT NOT NULL,
    [IdContactabilidad] INT NOT NULL,
    CONSTRAINT [PK_ContactabilidadComercio] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[Direccion] (
    [IdRegistro] INT IDENTITY(1,1) NOT NULL,
    [IdContactabilidad] INT NOT NULL,
    [IdPais] NVARCHAR(MAX) NOT NULL,
    [CodigoPostal] NVARCHAR(MAX) NOT NULL,
    [Direccion] NVARCHAR(MAX) NOT NULL,
    [DepartamentoOficina] NVARCHAR(MAX) NOT NULL,
    [IndicacionesAdicionales] NVARCHAR(MAX) NOT NULL,
    [Latitud] NVARCHAR(MAX) NOT NULL,
    [Logitud] NVARCHAR(MAX) NOT NULL,
    CONSTRAINT [PK_Direccion] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[Contactabilidad] (
    [IdContactabilidad] INT NOT NULL,
    [TipoContactabilidad] INT NOT NULL,
    CONSTRAINT [PK_Contactabilidad] PRIMARY KEY ([None])
);
GO

CREATE TABLE [dbo].[Emails] (
    [IdRegistro] INT IDENTITY(1,1) NOT NULL,
    [IdContactabilidad] INT NOT NULL,
    [DirecciondeCorreo] NVARCHAR(MAX) NOT NULL,
    CONSTRAINT [PK_Emails] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[WebSite] (
    [IdRegistro] INT IDENTITY(1,1) NOT NULL,
    [IdContactabilidad] INT NOT NULL,
    [URL] NVARCHAR(MAX) NOT NULL,
    CONSTRAINT [PK_WebSite] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[OfertaComercial] (
    [IdRegistro] INT IDENTITY(1,1) NOT NULL,
    [IdComercio] INT NOT NULL,
    [IdOferta] INT NOT NULL,
    CONSTRAINT [PK_OfertaComercial] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[TipoOfertaComercial] (
    [IdOferta] INT IDENTITY(1,1) NOT NULL,
    [TipoDeComercio] INT NOT NULL,
    [IdPais] DECIMAL(18,2) NOT NULL,
    [IdIdioma] NVARCHAR(MAX) NOT NULL,
    [Nombre] NVARCHAR(MAX) NOT NULL,
    [IdComercio] INT NOT NULL,
    [Cuarentena] INT NOT NULL,
    [Estatus] BIT NOT NULL,
    CONSTRAINT [PK_TipoOfertaComercial] PRIMARY KEY ([IdOferta])
);
GO

CREATE TABLE [dbo].[Telefonos] (
    [IdRegistro] INT IDENTITY(1,1) NOT NULL,
    [IdContactabilidad] INT NOT NULL,
    [TipoTelefono] INT NOT NULL,
    [CodigoTelefonoPais] INT NOT NULL,
    [CodigodeArea] INT NOT NULL,
    [NumerodeTelefono] INT NOT NULL,
    [Whatsapp] INT NOT NULL,
    CONSTRAINT [PK_Telefonos] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[UsuarioComercios] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [IdUsuario] INT NOT NULL,
    [IdComercio] INT NOT NULL,
    CONSTRAINT [PK_UsuarioComercios] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [dbo].[SeccionesCatalogo] (
    [IdRegistro] INT IDENTITY(1,1) NOT NULL,
    [IdCatalogo] INT NOT NULL,
    [IdSeccion] INT NOT NULL,
    [Ubicacion] INT NOT NULL,
    [SubUbicacion] INT,
    [Nombre] NVARCHAR(MAX),
    [IconOn] NVARCHAR(MAX),
    [IconOff] NVARCHAR(MAX),
    [IdIdioma] NVARCHAR(MAX) NOT NULL,
    CONSTRAINT [PK_SeccionesCatalogo] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[TipoSecciones] (
    [IdSeccion] INT IDENTITY(1,1) NOT NULL,
    [IdIdioma] NVARCHAR(MAX),
    [TipoComercio] INT,
    [Ubicacion] INT,
    [Nombre] NVARCHAR(MAX),
    [Cuarentena] INT NOT NULL,
    [IconoOn] NVARCHAR(MAX),
    [IconoOff] NVARCHAR(MAX),
    [Estatus] BIT NOT NULL,
    [TipoItem] INT NOT NULL,
    [TipoSeccion] INT NOT NULL,
    CONSTRAINT [PK_TipoSecciones] PRIMARY KEY ([IdSeccion])
);
GO

CREATE TABLE [dbo].[ProductoPublicados] (
    [IdRegistro] INT IDENTITY(1,1) NOT NULL,
    [IdItem] INT NOT NULL,
    [IdProducto] INT NOT NULL,
    [IdCategoria] INT NOT NULL,
    [ConPrecio] INT NOT NULL,
    [PrecioNormal] INT NOT NULL,
    [CompartenDescripcion] INT NOT NULL,
    [Pack] INT NOT NULL,
    CONSTRAINT [PK_ProductoPublicados] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[Productos] (
    [IdProducto] INT IDENTITY(1,1) NOT NULL,
    [IdCategoria] INT NOT NULL,
    [Nombre] NVARCHAR(MAX),
    [Descripcion] NVARCHAR(MAX),
    [IdIdioma] NVARCHAR(MAX),
    [NombredeFantasiaInterno] NVARCHAR(MAX),
    [ControlaInventario] INT NOT NULL,
    [ProductoFisico] INT NOT NULL,
    [RecintodePreparacion] INT NOT NULL,
    [FotoPrincipalAlta] NVARCHAR(MAX),
    [EstadoPlataforma] INT NOT NULL,
    [Despacho] INT NOT NULL,
    [TiempoPreparacion] INT NOT NULL,
    [IdComercio] INT NOT NULL,
    [Estatus] BIT NOT NULL,
    CONSTRAINT [PK_Productos] PRIMARY KEY ([IdProducto])
);
GO

CREATE TABLE [dbo].[ItemOferta] (
    [IdRegistro] INT IDENTITY(1,1) NOT NULL,
    [IdOferta] INT NOT NULL,
    [IdProductoPublicado] INT NOT NULL,
    [PrecioOferta] INT NOT NULL,
    [Descuento] DECIMAL(18,2) NOT NULL,
    [FechaActivacion] DATETIME2 NOT NULL,
    [FechaDesactivacion] DATETIME2 NOT NULL,
    CONSTRAINT [PK_ItemOferta] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[Oferta] (
    [IdOferta] INT IDENTITY(1,1) NOT NULL,
    [NombreOferta] NVARCHAR(MAX),
    [TipoOferta] INT NOT NULL,
    [Descuento] DECIMAL(18,2) NOT NULL,
    [FechaPublicaciOn] DATETIME2 NOT NULL,
    [FechadeInicio] DATETIME2 NOT NULL,
    [FechadeTermino] DATETIME2 NOT NULL,
    [HoraInicio] TIME NOT NULL,
    [HoraTermino] TIME NOT NULL,
    [TipoPeriodicidad] INT NOT NULL,
    [Periodicidad] INT NOT NULL,
    CONSTRAINT [PK_Oferta] PRIMARY KEY ([IdOferta])
);
GO

CREATE TABLE [dbo].[ProductoOferta] (
    [IdRegistro] INT IDENTITY(1,1) NOT NULL,
    [IdOferta] INT NOT NULL,
    [IdProductoPublicado] INT NOT NULL,
    [IdCategoria] INT NOT NULL,
    [PrecioOferta] INT NOT NULL,
    [Descuento] DECIMAL(18,2) NOT NULL,
    CONSTRAINT [PK_ProductoOferta] PRIMARY KEY ([IdRegistro])
);
GO

CREATE TABLE [dbo].[RelacionComercioCatalogo] (
    [IdCatalogo] INT IDENTITY(1,1) NOT NULL,
    [IdComercio] INT NOT NULL,
    CONSTRAINT [PK_RelacionComercioCatalogo] PRIMARY KEY ([IdCatalogo])
);
GO

CREATE TABLE [dbo].[UsuarioTemporal] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Nombre] NVARCHAR(MAX) NOT NULL,
    [Email] NVARCHAR(MAX) NOT NULL,
    [Contrasena] NVARCHAR(MAX) NOT NULL,
    [Telefono] NVARCHAR(MAX) NOT NULL,
    [TipoIdioma] INT NOT NULL,
    [TipoMoneda] INT NOT NULL,
    [PerfilInvitado] BIT NOT NULL,
    [Verificado] BIT NOT NULL,
    [Code] INT NOT NULL,
    [Estatus] BIT NOT NULL,
    CONSTRAINT [PK_UsuarioTemporal] PRIMARY KEY ([Id])
);
GO

-- Llaves foraneas (inferidas por convencion de nombres; EF no las declara)
ALTER TABLE [dbo].[Rol_Permisos] ADD CONSTRAINT [FK_Rol_Permisos_Roles] FOREIGN KEY ([Id_Rol]) REFERENCES [dbo].[Roles]([Id_Rol]);
GO
ALTER TABLE [dbo].[Rol_Permisos] ADD CONSTRAINT [FK_Rol_Permisos_Pantallas] FOREIGN KEY ([Id_Pantalla]) REFERENCES [dbo].[Pantallas]([Id]);
GO
ALTER TABLE [dbo].[Rol_Permisos] ADD CONSTRAINT [FK_Rol_Permisos_Permisos] FOREIGN KEY ([Id_Permiso]) REFERENCES [dbo].[Permisos]([Id_Permiso]);
GO
ALTER TABLE [dbo].[Usuario_Roles] ADD CONSTRAINT [FK_Usuario_Roles_Usuario] FOREIGN KEY ([Id_Usuario]) REFERENCES [dbo].[Usuario]([Id]);
GO
ALTER TABLE [dbo].[Usuario_Roles] ADD CONSTRAINT [FK_Usuario_Roles_Roles] FOREIGN KEY ([Id_Rol]) REFERENCES [dbo].[Roles]([Id_Rol]);
GO
ALTER TABLE [dbo].[ContactabilidadComercio] ADD CONSTRAINT [FK_ContactabilidadComercio_ComercioSucursalesGrupo] FOREIGN KEY ([IdComercio]) REFERENCES [dbo].[ComercioSucursalesGrupo]([IdComercio]);
GO
ALTER TABLE [dbo].[ContactabilidadComercio] ADD CONSTRAINT [FK_ContactabilidadComercio_Contactabilidad] FOREIGN KEY ([IdContactabilidad]) REFERENCES [dbo].[Contactabilidad]([IdContactabilidad]);
GO
ALTER TABLE [dbo].[Direccion] ADD CONSTRAINT [FK_Direccion_Contactabilidad] FOREIGN KEY ([IdContactabilidad]) REFERENCES [dbo].[Contactabilidad]([IdContactabilidad]);
GO
ALTER TABLE [dbo].[Emails] ADD CONSTRAINT [FK_Emails_Contactabilidad] FOREIGN KEY ([IdContactabilidad]) REFERENCES [dbo].[Contactabilidad]([IdContactabilidad]);
GO
ALTER TABLE [dbo].[WebSite] ADD CONSTRAINT [FK_WebSite_Contactabilidad] FOREIGN KEY ([IdContactabilidad]) REFERENCES [dbo].[Contactabilidad]([IdContactabilidad]);
GO
ALTER TABLE [dbo].[OfertaComercial] ADD CONSTRAINT [FK_OfertaComercial_ComercioSucursalesGrupo] FOREIGN KEY ([IdComercio]) REFERENCES [dbo].[ComercioSucursalesGrupo]([IdComercio]);
GO
ALTER TABLE [dbo].[OfertaComercial] ADD CONSTRAINT [FK_OfertaComercial_Oferta] FOREIGN KEY ([IdOferta]) REFERENCES [dbo].[Oferta]([IdOferta]);
GO
ALTER TABLE [dbo].[Telefonos] ADD CONSTRAINT [FK_Telefonos_Contactabilidad] FOREIGN KEY ([IdContactabilidad]) REFERENCES [dbo].[Contactabilidad]([IdContactabilidad]);
GO
ALTER TABLE [dbo].[UsuarioComercios] ADD CONSTRAINT [FK_UsuarioComercios_Usuario] FOREIGN KEY ([IdUsuario]) REFERENCES [dbo].[Usuario]([Id]);
GO
ALTER TABLE [dbo].[UsuarioComercios] ADD CONSTRAINT [FK_UsuarioComercios_ComercioSucursalesGrupo] FOREIGN KEY ([IdComercio]) REFERENCES [dbo].[ComercioSucursalesGrupo]([IdComercio]);
GO
ALTER TABLE [dbo].[SeccionesCatalogo] ADD CONSTRAINT [FK_SeccionesCatalogo_TipoSecciones] FOREIGN KEY ([IdSeccion]) REFERENCES [dbo].[TipoSecciones]([IdSeccion]);
GO
ALTER TABLE [dbo].[ProductoPublicados] ADD CONSTRAINT [FK_ProductoPublicados_Productos] FOREIGN KEY ([IdProducto]) REFERENCES [dbo].[Productos]([IdProducto]);
GO
ALTER TABLE [dbo].[Productos] ADD CONSTRAINT [FK_Productos_ComercioSucursalesGrupo] FOREIGN KEY ([IdComercio]) REFERENCES [dbo].[ComercioSucursalesGrupo]([IdComercio]);
GO
ALTER TABLE [dbo].[ItemOferta] ADD CONSTRAINT [FK_ItemOferta_Oferta] FOREIGN KEY ([IdOferta]) REFERENCES [dbo].[Oferta]([IdOferta]);
GO
ALTER TABLE [dbo].[ItemOferta] ADD CONSTRAINT [FK_ItemOferta_ProductoPublicados] FOREIGN KEY ([IdProductoPublicado]) REFERENCES [dbo].[ProductoPublicados]([IdRegistro]);
GO
ALTER TABLE [dbo].[ProductoOferta] ADD CONSTRAINT [FK_ProductoOferta_Oferta] FOREIGN KEY ([IdOferta]) REFERENCES [dbo].[Oferta]([IdOferta]);
GO
ALTER TABLE [dbo].[ProductoOferta] ADD CONSTRAINT [FK_ProductoOferta_ProductoPublicados] FOREIGN KEY ([IdProductoPublicado]) REFERENCES [dbo].[ProductoPublicados]([IdRegistro]);
GO
ALTER TABLE [dbo].[RelacionComercioCatalogo] ADD CONSTRAINT [FK_RelacionComercioCatalogo_ComercioSucursalesGrupo] FOREIGN KEY ([IdComercio]) REFERENCES [dbo].[ComercioSucursalesGrupo]([IdComercio]);
GO
