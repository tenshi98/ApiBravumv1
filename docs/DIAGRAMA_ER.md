# Diagrama entidad-relación

Diagrama **inferido** del modelo `BravumCore.Model/BravumModel.edmx` (77 tablas, 117 claves foráneas). Para mantener el diagrama legible solo se listan las columnas que son **PK** o **FK**; el detalle completo de columnas y tipos está en el DDL del [README](../README.md#6-scripts-para-crear-la-base-de-datos).

Algunas tablas no tienen PK en el origen (`ClasificacionesIngredientesTipoComercio`, `Colores`, `ServiciosDisponiblesPorPais`, `TabladeTablasporPais`). Las cardinalidades se muestran como uno-a-muchos (`||--o{`) por simplicidad; deben validarse contra la base real.

```mermaid
erDiagram
    Acreditaciones {
        int IdRegistro PK
    }
    Animales {
        int id PK
        int idTipoAnimal FK
    }
    AtributosComercio {
        int IdRegistro PK
        int IdComercio FK
    }
    Categoria {
        int IdCategoria PK
        int IdComercio FK
    }
    ClasificacionesIngredientesTipoComercio {
    }
    Colores {
    }
    ComercioSucursalesGrupo {
        int IdComercio PK
    }
    ConfiguracionPais {
        int IdRegistro PK
    }
    Contactabilidad {
        int IdContactabilidad PK
    }
    ContactabilidadComercio {
        int IdRegistro PK
        int IdComercio FK
        int IdContactabilidad FK
    }
    ContactabilidadContrato {
        int IdContrato PK,FK
        int IdContactabilidad FK
    }
    ContactabilidadPersonas {
        int IdRegistro PK
        int IdPersona FK
        int IdContactabilidad FK
    }
    Contratos {
        int IdContrato PK
    }
    ContratosComercio {
        int IdRegistro PK
        int IdComercio FK
        int IdContrato FK
    }
    CualidadesFuncionales {
        int IdRegistro PK
        int IDProducto FK
        int IDCualidad FK
    }
    Direccion {
        int IdRegistro PK
        int IdContactabilidad FK
    }
    Disponibilidad {
        int IdRegistro PK
        int IdComercio FK
        int IdProducto FK
    }
    DisponibilidadHistorica {
        int IdRegistro PK
        int IdComercio FK
        int IdProducto FK
    }
    Emails {
        int IdRegistro PK
        int IdContactabilidad FK
    }
    Facebook {
        int IdRegistro PK
        int IdContactabilidad FK
    }
    FormatoCatalogo {
        int IdRegistro PK
        int IdCatalogo FK
    }
    Horarios_Sucursal {
        int Id PK
        int IdSucursal FK
    }
    Icons {
        int Id PK
    }
    Impuestos {
        int IdRegistro PK
    }
    ImpuestosxProducto {
        int IdRegistro PK
        int IdProducto FK
    }
    Ingredientes {
        int IdIngrediente PK
    }
    Instagram {
        int IdRegistro PK
        int IdContactabilidad FK
    }
    ItemCatalogo {
        int IdItem PK
        int IdSeccion FK
    }
    ItemCatalogoOpcion {
        int IdRegistro PK
        int IdItem FK
        int IdProducto FK
        int IdOpcion FK
    }
    ItemOferta {
        int IdRegistro PK
        int IdOferta FK
    }
    LogIngresoPersonas {
        int IdRegistro PK
    }
    MediosDePago {
        int IdMedioPago PK
    }
    MensajesCatalogo {
        int IdRegistro PK
        int IdCatalogo FK
        int IdSeccion FK
    }
    MisCualidadesFuncionales {
        int Id PK
        int IdCualidad FK
        int IdUnidadDeMedida FK
    }
    Monedas {
        int IdMoneda PK
    }
    NombresPaisesIdioma {
        int IdRegistro PK
    }
    Oferta {
        int IdOferta PK
    }
    OfertaComercial {
        int IdRegistro PK
    }
    OpcionesModificadores {
        int IdOpcion PK
        int IdComercio FK
    }
    Permisos {
        int IdPermiso PK
    }
    Personas {
        int IdPersona PK
    }
    PlantillaCatalogos {
        int IdPlantilla PK
        int IdCatalogo FK
    }
    Preparacion {
        int IdRegistro PK
        int IdPreparacion FK
    }
    ProductoOferta {
        int IdRegistro PK
        int IdOferta FK
        int IdProductoPublicado FK
    }
    ProductoOpciones {
        int IdRegistro PK
        int IdProducto FK
        int IdOpcion FK
    }
    ProductoPublicados {
        int IdRegistro PK
        int IdProducto FK
    }
    Productos {
        int IdProducto PK
        int IdCategoria FK
    }
    ProductosFavoritos {
        int Id PK
        int IdUsuarioTemporal FK
        int IdProducto FK
    }
    RelacionAtributosComercioCatalogo {
        int Id PK
        int IdAtributoComercio FK
    }
    RelacionComercioCatalogo {
        int IdCatalogo PK
        int IdComercio FK
    }
    RelacionComercioGrupo {
        int IdGrupoComercio PK
        int IdComercio FK
    }
    RelacionProductoPreparacion {
        int IdPreparacion PK
        int IdProductoPublicado FK
    }
    Responsable {
        int IdRegistro PK,FK
        int IdPersona FK
        int IdComercio FK
    }
    Roles {
        int Id PK
    }
    Roles_Permisos {
        int IdRolPermiso PK
        int IdRol FK
        int IdPermiso FK
    }
    RolesxUsuario {
        int Id PK
    }
    SeccionesCatalogo {
        int IdRegistro PK
        int IdCatalogo FK
    }
    ServiciosDisponiblesPorPais {
    }
    SubReceta {
        int IdSubReceta PK
        int IdComercio FK
    }
    SubRecetaDetalle {
        int IdSubrecetaDetalle PK
        int IdSubreceta FK
        int IdIngrediente FK
    }
    TabladeEstados {
        int IdEstado PK
    }
    TabladeTablas {
        int IdRegistro PK
    }
    TabladeTablasporPais {
    }
    Telefonos {
        int IdRegistro PK
        int IdContactabilidad FK
    }
    TipoAnimales {
        int id PK
    }
    TipoCategoria {
        int IdRegistro PK
    }
    TipoCualidadesFuncionales {
        int IdCualidad PK
    }
    TipoDeImpuestosxProducto {
        int IdImpuestoAdicional PK
    }
    TipoOfertaComercial {
        int IdOferta PK
    }
    TiposdeVAT {
        int IdTipoVat PK
    }
    TipoSecciones {
        int IdSeccion PK
    }
    Twitter {
        int IdRegistro PK
        int IdContactabilidad FK
    }
    UnidadeDeMedida {
        int IdUnidad PK
    }
    Usuario {
        int Id PK
    }
    usuarios {
        int id PK
    }
    UsuarioTemporal {
        int Id PK
    }
    WebSite {
        int IdRegistro PK
        int IdContactabilidad FK
    }
    TipoAnimales ||--o{ Animales : "idTipoAnimal"
    ComercioSucursalesGrupo ||--o{ AtributosComercio : "IdComercio"
    ComercioSucursalesGrupo ||--o{ Categoria : "IdComercio"
    ComercioSucursalesGrupo ||--o{ ContactabilidadComercio : "IdComercio"
    Contactabilidad ||--o{ ContactabilidadComercio : "IdContactabilidad"
    Contactabilidad ||--o{ ContactabilidadContrato : "IdContactabilidad"
    ContratosComercio ||--o{ ContactabilidadContrato : "IdContrato"
    Contactabilidad ||--o{ ContactabilidadPersonas : "IdContactabilidad"
    Personas ||--o{ ContactabilidadPersonas : "IdPersona"
    ComercioSucursalesGrupo ||--o{ ContratosComercio : "IdComercio"
    Contratos ||--o{ ContratosComercio : "IdContrato"
    TipoCualidadesFuncionales ||--o{ CualidadesFuncionales : "IDCualidad"
    Productos ||--o{ CualidadesFuncionales : "IDProducto"
    Contactabilidad ||--o{ Direccion : "IdContactabilidad"
    ComercioSucursalesGrupo ||--o{ Disponibilidad : "IdComercio"
    ComercioSucursalesGrupo ||--o{ DisponibilidadHistorica : "IdComercio"
    Productos ||--o{ Disponibilidad : "IdProducto"
    Productos ||--o{ DisponibilidadHistorica : "IdProducto"
    Contactabilidad ||--o{ Emails : "IdContactabilidad"
    Contactabilidad ||--o{ Facebook : "IdContactabilidad"
    RelacionComercioCatalogo ||--o{ FormatoCatalogo : "IdCatalogo"
    AtributosComercio ||--o{ Horarios_Sucursal : "IdSucursal"
    Productos ||--o{ ImpuestosxProducto : "IdProducto"
    Contactabilidad ||--o{ Instagram : "IdContactabilidad"
    ItemCatalogo ||--o{ ItemCatalogoOpcion : "IdItem"
    OpcionesModificadores ||--o{ ItemCatalogoOpcion : "IdOpcion"
    ProductoPublicados ||--o{ ItemCatalogoOpcion : "IdProducto"
    SeccionesCatalogo ||--o{ ItemCatalogo : "IdSeccion"
    Oferta ||--o{ ItemOferta : "IdOferta"
    FormatoCatalogo ||--o{ MensajesCatalogo : "IdCatalogo"
    SeccionesCatalogo ||--o{ MensajesCatalogo : "IdSeccion"
    TipoCualidadesFuncionales ||--o{ MisCualidadesFuncionales : "IdCualidad"
    UnidadeDeMedida ||--o{ MisCualidadesFuncionales : "IdUnidadDeMedida"
    ComercioSucursalesGrupo ||--o{ OpcionesModificadores : "IdComercio"
    FormatoCatalogo ||--o{ PlantillaCatalogos : "IdCatalogo"
    RelacionProductoPreparacion ||--o{ Preparacion : "IdPreparacion"
    Oferta ||--o{ ProductoOferta : "IdOferta"
    OpcionesModificadores ||--o{ ProductoOpciones : "IdOpcion"
    Productos ||--o{ ProductoOferta : "IdProductoPublicado"
    ProductoPublicados ||--o{ ProductoOpciones : "IdProducto"
    Productos ||--o{ ProductoPublicados : "IdProducto"
    Categoria ||--o{ Productos : "IdCategoria"
    Productos ||--o{ ProductosFavoritos : "IdProducto"
    UsuarioTemporal ||--o{ ProductosFavoritos : "IdUsuarioTemporal"
    AtributosComercio ||--o{ RelacionAtributosComercioCatalogo : "IdAtributoComercio"
    ComercioSucursalesGrupo ||--o{ RelacionComercioCatalogo : "IdComercio"
    ComercioSucursalesGrupo ||--o{ RelacionComercioGrupo : "IdComercio"
    ProductoPublicados ||--o{ RelacionProductoPreparacion : "IdProductoPublicado"
    ComercioSucursalesGrupo ||--o{ Responsable : "IdComercio"
    Personas ||--o{ Responsable : "IdPersona"
    Acreditaciones ||--o{ Responsable : "IdRegistro"
    FormatoCatalogo ||--o{ SeccionesCatalogo : "IdCatalogo"
    ComercioSucursalesGrupo ||--o{ SubReceta : "IdComercio"
    Ingredientes ||--o{ SubRecetaDetalle : "IdIngrediente"
    SubReceta ||--o{ SubRecetaDetalle : "IdSubreceta"
    Contactabilidad ||--o{ Telefonos : "IdContactabilidad"
    Contactabilidad ||--o{ Twitter : "IdContactabilidad"
    Contactabilidad ||--o{ WebSite : "IdContactabilidad"
    Permisos ||--o{ Roles_Permisos : "IdPermiso"
    Roles ||--o{ Roles_Permisos : "IdRol"
```
