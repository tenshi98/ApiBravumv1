```mermaid
erDiagram
    Usuario {
        int Id PK
        string Nombre
        string APaterno
        string AMaterno
        string Correo
        string Contraseña
        string Imagen
        bool EsAdmin
        bool Estatus
        bool PrimeraVez
        string OTP
    }
    Roles {
        int Id_Rol PK
        string Nombre_Rol
        string Descripcion_Rol
    }
    Rol_Permisos {
        int Id_Rol_Permiso PK
        int Id_Rol FK
        int Id_Pantalla FK
        int Id_Permiso FK
    }
    Permisos {
        int Id_Permiso PK
        string Nombre_Permiso
    }
    Pantallas {
        int Id PK
        string Nombre
        bool Estatus
    }
    Usuario_Roles {
        int Id_Usuario_Rol PK
        int Id_Usuario FK
        int Id_Rol FK
    }
    ComercioSucursalesGrupo {
        int IdComercio PK
        int IdTipoComercio
        decimal PaisVAT
        int TipodeVAT
        string NumeroVAT
        string NombreComercio
        string MarcaComercial
        string Logo
        int AtiendePublico
        string GiroComercial
        string Lema
        int EstadoenPlataforma
        string MensajeenCatalogo
        string AvisoenCatálogos
        DateTime FechaInicio
        DateTime FechaTermino
        int Venta
        bool Estatus
        int IdOferta
        int IdUsuario
    }
    FormatoCatalogo {
        int IdRegistro PK
        int IdCatalogo
        int IdPais
        string Nombre
        DateTime FechaInicio
        DateTime FechaTermino
        int Colores
        int TipodeLetra
        int EstadoenlaPlataforma
        int TipodeCatalogo
        bool Diasx7
        TimeSpan HoraInicio
        TimeSpan HoraTermino
        string Descripcion
        string Imagen
        bool Estatus
        string IdIdioma
    }
    RelacionAtributosComercioCatalogo {
        int Id PK
        int IdCatalogo
        int IdAtributoComercio
    }
    ContactabilidadComercio {
        int IdRegistro PK
        int IdComercio FK
        int IdContactabilidad FK
    }
    Direccion {
        int IdRegistro PK
        int IdContactabilidad FK
        string IdPais
        string CodigoPostal
        string Direccion
        string DepartamentoOficina
        string IndicacionesAdicionales
        string Latitud
        string Logitud
    }
    Contactabilidad {
        int IdContactabilidad
        int TipoContactabilidad
    }
    Emails {
        int IdRegistro PK
        int IdContactabilidad FK
        string DirecciondeCorreo
    }
    WebSite {
        int IdRegistro PK
        int IdContactabilidad FK
        string URL
    }
    OfertaComercial {
        int IdRegistro PK
        int IdComercio FK
        int IdOferta FK
    }
    TipoOfertaComercial {
        int IdOferta PK
        int TipoDeComercio
        decimal IdPais
        string IdIdioma
        string Nombre
        int IdComercio
        int Cuarentena
        bool Estatus
    }
    Telefonos {
        int IdRegistro PK
        int IdContactabilidad FK
        int TipoTelefono
        int CodigoTelefonoPais
        int CodigodeArea
        int NumerodeTelefono
        int Whatsapp
    }
    UsuarioComercios {
        int Id PK
        int IdUsuario FK
        int IdComercio FK
    }
    SeccionesCatalogo {
        int IdRegistro PK
        int IdCatalogo
        int IdSeccion FK
        int Ubicacion
        int SubUbicacion
        string Nombre
        string IconOn
        string IconOff
        string IdIdioma
    }
    TipoSecciones {
        int IdSeccion PK
        string IdIdioma
        int TipoComercio
        int Ubicacion
        string Nombre
        int Cuarentena
        string IconoOn
        string IconoOff
        bool Estatus
        int TipoItem
        int TipoSeccion
    }
    ProductoPublicados {
        int IdRegistro PK
        int IdItem
        int IdProducto FK
        int IdCategoria
        int ConPrecio
        int PrecioNormal
        int CompartenDescripcion
        int Pack
    }
    Productos {
        int IdProducto PK
        int IdCategoria
        string Nombre
        string Descripcion
        string IdIdioma
        string NombredeFantasiaInterno
        int ControlaInventario
        int ProductoFisico
        int RecintodePreparacion
        string FotoPrincipalAlta
        int EstadoPlataforma
        int Despacho
        int TiempoPreparacion
        int IdComercio FK
        bool Estatus
    }
    ItemOferta {
        int IdRegistro PK
        int IdOferta FK
        int IdProductoPublicado FK
        int PrecioOferta
        decimal Descuento
        DateTime FechaActivacion
        DateTime FechaDesactivacion
    }
    Oferta {
        int IdOferta PK
        string NombreOferta
        int TipoOferta
        decimal Descuento
        DateTime FechaPublicaciOn
        DateTime FechadeInicio
        DateTime FechadeTermino
        TimeSpan HoraInicio
        TimeSpan HoraTermino
        int TipoPeriodicidad
        int Periodicidad
    }
    ProductoOferta {
        int IdRegistro PK
        int IdOferta FK
        int IdProductoPublicado FK
        int IdCategoria
        int PrecioOferta
        decimal Descuento
    }
    RelacionComercioCatalogo {
        int IdCatalogo PK
        int IdComercio FK
    }
    UsuarioTemporal {
        int Id PK
        string Nombre
        string Email
        string Contrasena
        string Telefono
        int TipoIdioma
        int TipoMoneda
        bool PerfilInvitado
        bool Verificado
        int Code
        bool Estatus
    }
    Roles ||--o{ Rol_Permisos : "Id_Rol"
    Pantallas ||--o{ Rol_Permisos : "Id_Pantalla"
    Permisos ||--o{ Rol_Permisos : "Id_Permiso"
    Usuario ||--o{ Usuario_Roles : "Id_Usuario"
    Roles ||--o{ Usuario_Roles : "Id_Rol"
    Usuario ||--o{ UsuarioComercios : "IdUsuario"
    ComercioSucursalesGrupo ||--o{ UsuarioComercios : "IdComercio"
    ComercioSucursalesGrupo ||--o{ ContactabilidadComercio : "IdComercio"
    Contactabilidad ||--o{ ContactabilidadComercio : "IdContactabilidad"
    Contactabilidad ||--o{ Direccion : "IdContactabilidad"
    Contactabilidad ||--o{ Emails : "IdContactabilidad"
    Contactabilidad ||--o{ Telefonos : "IdContactabilidad"
    Contactabilidad ||--o{ WebSite : "IdContactabilidad"
    ComercioSucursalesGrupo ||--o{ OfertaComercial : "IdComercio"
    Oferta ||--o{ OfertaComercial : "IdOferta"
    ComercioSucursalesGrupo ||--o{ RelacionComercioCatalogo : "IdComercio"
    Oferta ||--o{ ItemOferta : "IdOferta"
    ProductoPublicados ||--o{ ItemOferta : "IdProductoPublicado"
    Oferta ||--o{ ProductoOferta : "IdOferta"
    ProductoPublicados ||--o{ ProductoOferta : "IdProductoPublicado"
    Productos ||--o{ ProductoPublicados : "IdProducto"
    ComercioSucursalesGrupo ||--o{ Productos : "IdComercio"
    TipoSecciones ||--o{ SeccionesCatalogo : "IdSeccion"
```
