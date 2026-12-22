# Referencia de la API

Base URL de desarrollo: `http://localhost:59804` (configurable). Todas las rutas empiezan con `/api`. Formato: JSON (`Content-Type: application/json`). **No hay autenticación**; CORS abierto (`*`) para `GET, POST` con cabeceras `Accept, Origin, Content-Type`.

Resumen: **56 endpoints** en 3 controladores. Los tipos (`ProductoDTO`, etc.) están en `BravumCore.Entities` (`DTOs/` y `Models/`).  
Las respuestas se envían con `Ok(...)` (HTTP 200) con el objeto serializado; las excepciones no controladas devuelven HTTP 500.

## Tabla de contenidos

- [ProductsController](#productscontroller)
- [RestaurantController](#restaurantcontroller)
- [UserController](#usercontroller)

## ProductsController

| Método | Ruta | Parámetros | Cuerpo | Respuesta | Descripción |
|---|---|---|---|---|---|
| POST | `/api/Producto` | — | `ProductoDTO` | string (resultado de `AgregarRestaurante`, ver notas) | Agrega un plato/producto. |
| GET | `/api/Producto` | — | — | `ProductoDTO[]` | Lista todos los productos. |
| GET | `/api/Platos/{id}/{palabra}` | `id` (int), `palabra` (string) | — | `ProductoDTO[]` | Busca productos de un comercio por texto. |
| POST | `/api/EditarPlatos/{idRestaurant}` | `idRestaurant` (int) | `ProductoDTO` | `bool` | Edita un plato de un restaurante. |
| POST | `/api/AsignarCualidadesFuncionales` | — | `CualidadesGenerales` | `bool` | Asigna cualidades funcionales a varios productos. |
| POST | `/api/EditarPlatoCarta` | — | `ProductoDTO` | `bool` | Edita un plato dentro de una carta. |
| GET | `/api/EliminaPlatos/{IdPlato}` | `IdPlato` (int) | — | `bool` | Elimina un plato (operación destructiva vía GET). |
| POST | `/api/Ingredientes` | — | `IngredientesDTO` | `bool` | Crea un ingrediente. |
| GET | `/api/Ingredientes/{IdClasificacion}` | `IdClasificacion` (int) | — | `IngredientesModel[]` (`IdClasificacion`, `Nombre`, `ingredientes`) | Lista ingredientes por clasificación. |
| POST | `/api/Modificadores` | — | `Modificadores` | `bool` | Crea un modificador. |
| GET | `/api/Modificadores/{IdSucursal}` | `IdSucursal` (int) | — | `Modificadores[]` | Lista modificadores de una sucursal. |
| GET | `/api/IngredientesMaestro` | — | — | `IngredienteMaestro[]` | Lista ingredientes maestros. |
| POST | `/api/CrearSubReceta` | — | `SubReceta` | `bool` | Crea una subreceta con su detalle. |
| GET | `/api/ListaSubReceta` | — | — | `SubReceta[]` | Lista subrecetas. |
| GET | `/api/CategoriaIngredientes` | — | — | `IngredienteMaestro[]` | Lista categorías de ingredientes. |
| GET | `/api/ListaCategorias` | — | — | `CategoriaDTO[]` | Lista categorías. |
| GET | `/api/ListaTipoOfertaComercial` | — | — | `TipoOfertaComercialDTO[]` | Lista tipos de oferta comercial. |
| GET | `/api/Imagen` | — | — | `bool` | Ejecuta el procesamiento de imágenes de productos (`Imagenes()`). |
| POST | `/api/ImagenesMsd` | — | `byte[]` | `200 OK` sin cuerpo | Recibe una imagen como arreglo de bytes y la guarda en disco. |

## RestaurantController

| Método | Ruta | Parámetros | Cuerpo | Respuesta | Descripción |
|---|---|---|---|---|---|
| POST | `/api/Restaurant/{idUsuario}` | `idUsuario` (int) | `RestaurantDTO` | `bool` | Crea un restaurante (comercio) para un usuario. |
| GET | `/api/Restaurant/{idUsuario}` | `idUsuario` (int) | — | `RestaurantesDTO[]` | Lista los restaurantes de un usuario. |
| POST | `/api/EditarRestaurant/{IdComercio}/{idUsuario}` | `IdComercio` (int), `idUsuario` (int) | `RestaurantDTO` | `bool` | Actualiza un restaurante. |
| GET | `/api/EliminarRestaurant/{IdComercio}` | `IdComercio` (int) | — | `bool` | Elimina un restaurante (vía GET). |
| POST | `/api/Sucursal` | — | `SucursalDTO` | `bool` | Crea una sucursal. |
| GET | `/api/Sucursal/{id}` | `id` (int) | — | `SucursalesDTO[]` | Lista las sucursales de un comercio. |
| POST | `/api/EditarSucursal/{IdComercio}` | `IdComercio` (int) | `SucursalDTO` | `bool` | Actualiza una sucursal. |
| GET | `/api/EliminarSucursal/{IdComercio}` | `IdComercio` (int) | — | `bool` | Elimina una sucursal (vía GET). |
| POST | `/api/CartaMenu/{IdSucursal}` | `IdSucursal` (int) | `CreateMenuDTO` | `bool` | Crea una carta/menú en una sucursal. |
| POST | `/api/EditarCartaMenu/{IdSucursal}` | `IdSucursal` (int) | `CartaDTO` | `CartaDTO` | Edita una carta de una sucursal. |
| GET | `/api/CartaMenu/{idRestaurant}/{language}/{idCarta}` | `idRestaurant` (int), `language` (string), `idCarta` (int) | — | `CartaDTO[]` | Lista cartas de un restaurante en un idioma. |
| GET | `/api/CartaMenuCliente/{idRestaurant}/{idCarta}` | `idRestaurant` (int), `idCarta` (int) | — | `CartaDTO[]` | Lista cartas para el cliente final. |
| GET | `/api/DetalleCarta/{idCarta}` | `idCarta` (int) | — | `CartaDTO` | Detalle de una carta. |
| GET | `/api/BorraCartaMenu/{id}` | `id` (int) | — | `bool` | Elimina una carta (vía GET). |
| POST | `/api/EditaInformacionCartaMenu` | — | `CartaDTO` | `bool` | Edita la información general de una carta. |
| POST | `/api/CrearOfertas` | — | `OfertasDTO` | `bool` | Crea una oferta. |
| GET | `/api/ListarOfertas` | — | — | `OfertasDTO[]` | Lista ofertas. |
| GET | `/api/ListaCualidades` | — | — | `CualidadesFuncionalesDTO[]` | Lista cualidades funcionales. |
| GET | `/api/ListaUnidades` | — | — | `UnidadesDeMedidaDTO[]` | Lista unidades de medida. |
| POST | `/api/CreaCualidad/{op}` | `op` (int) | `CualidadDTO` | `sameQuality` | Crea una cualidad (op = opción de operación). |
| GET | `/api/TabladeTablas/{IdTabla}` | `IdTabla` (int) | — | `TabladeTablasDTO[]` | Lista elementos de una tabla paramétrica. |
| GET | `/api/ValidaRut/{rut}` | `rut` (string) | — | `bool` | Valida un RUT. |
| GET | `/api/Restaurantes/Carta` | — | — | `RestaurantCartaMenu` | Lista restaurantes con sus cartas. |
| GET | `/api/Icons` | — | — | `IconsDTO[]` | Lista íconos disponibles. |
| GET | `/api/DetalleRestaurant/{id}` | `id` (int) | — | `RestaurantDTO` | Detalle de un restaurante. |

## UserController

| Método | Ruta | Parámetros | Cuerpo | Respuesta | Descripción |
|---|---|---|---|---|---|
| POST | `/api/Login` | — | `LoginModel` | `UserDTO` | Inicia sesión. |
| POST | `/api/Edit` | — | `UserDTO` | `UserDTO` | Edita el perfil del usuario. |
| POST | `/api/Register` | — | `RegisterModel` | `bool` | Registra un usuario y dispara el envío del código. |
| POST | `/api/SendCode` | — | `CodeVerificationModel` | `bool` | Verifica el código enviado por correo. |
| GET | `/api/User/Verification/{email}` | `email` (string) | — | `bool` | Regenera y reenvía el código de verificación. |
| POST | `/api/Login/User` | — | `TempUser` | `GeneralResponse<TempUser>` | Login de usuario temporal. |
| POST | `/api/User` | — | `TempUser` | `GeneralResponse<TempUser>` | Crea un usuario temporal. |
| POST | `/api/User/Edit` | — | `TempUser` | `GeneralResponse<TempUser>` | Edita un usuario temporal. |
| POST | `/api/Products` | — | `LikedProducts` | `bool` | Marca/desmarca producto favorito. |
| GET | `/api/Products/{sndevice}/{menuId}` | `sndevice` (string), `menuId` (int) | — | `int[]` | Lista ids de productos favoritos de un dispositivo en una carta. |
| POST | `/api/Qualities` | — | `LikedQualities` | `bool` | Guarda una cualidad favorita. |
| GET | `/api/Qualities/{email}` | `email` (string) | — | `ListLikedQualities[]` | Lista cualidades favoritas de un usuario. |

## Ejemplos de cuerpos

Los siguientes JSON son ejemplos de forma (campos tomados de las clases C#).

### `CartaDTO`

```json
{
  "idCarta": 1,
  "nombre": "Carta principal",
  "descripcion": "",
  "imagen": "",
  "fechaInicio": "2026-01-01",
  "fechaFin": "2026-12-31",
  "horaInicio": "09:00",
  "horaFin": "22:00",
  "check": true,
  "secciones": [],
  "Ofertas": []
}
```

### `CodeVerificationModel`

```json
{
  "Correo": "ana@ejemplo.cl",
  "Codigo": "123456"
}
```

### `CreateMenuDTO`

```json
{
  "nombre": "Carta principal",
  "descripcion": "Carta de almuerzo",
  "imagen": "",
  "fechaInicio": "2026-01-01",
  "fechaFin": "2026-12-31",
  "horaInicio": "09:00",
  "horaFin": "22:00"
}
```

### `CualidadDTO`

```json
{
  "Nombre": "Sin gluten",
  "IdCualidad": 0
}
```

### `CualidadesGenerales`

```json
{
  "Productos": [
    1,
    2
  ],
  "Cualidades": [
    {
      "id": 1,
      "valor": "true"
    }
  ]
}
```

### `IngredientesDTO`

```json
{
  "IDClasificación": 1,
  "IDSubClasificación": 0,
  "IDIngrediente": 0,
  "IDIdioma": "es",
  "Nombre": "Tomate",
  "IDTipoUnidaddeMedida": 1,
  "IDComercio": 1,
  "Cuarentena": 0
}
```

### `LikedProducts`

```json
{
  "sndevice": "ABC123",
  "menuId": 1,
  "productId": 10,
  "status": true
}
```

### `LikedQualities`

```json
{
  "email": "cliente@ejemplo.cl",
  "qualityId": 1,
  "unityMesureId": 1,
  "max": 10,
  "min": 0,
  "text": "",
  "logic": true,
  "status": true,
  "action": 1
}
```

### `LoginModel`

```json
{
  "usuario": "correo@ejemplo.cl",
  "password": "MiClave"
}
```

### `Modificadores`

```json
{
  "IdModificador": 0,
  "Nombre": "Extras",
  "SeleccionMultiple": true,
  "SeleccionUnica": false,
  "Minimo": 0,
  "Maximo": 3,
  "Precio": 500.0,
  "Elementos": []
}
```

### `OfertasDTO`

```json
{
  "Id": 0,
  "IdComercio": 1,
  "NombrePromocion": "2x1",
  "DetallePromocion": "Dos por uno",
  "TipoComercio": "1",
  "TipoOferta": 1,
  "DescuentoOferta": 50,
  "FechadeInicio": "2026-01-01",
  "FechadeTermino": "2026-01-31",
  "HoraInicio": "12:00",
  "HoraFin": "16:00",
  "TipoPeriodicidad": 1,
  "Periodicidad": 1,
  "Platos": []
}
```

### `ProductoDTO`

```json
{
  "IdPlato": 0,
  "IDComercio": 1,
  "Nombre": "Pizza",
  "Foto": "",
  "Descripcion": "Pizza artesanal",
  "NombredeFantasiaInterno": "Pizza Napolitana",
  "ControlaInventario": 0,
  "Orden": 1,
  "Checked": true,
  "Precio": 9500,
  "TieneOferta": false,
  "TipoOferta": 0,
  "ValorOferta": 0,
  "Ingredientes": [],
  "Cualidades": [],
  "Categorias": {}
}
```

### `RegisterModel`

```json
{
  "Nombres": "Ana Pérez",
  "Email": "ana@ejemplo.cl",
  "Password": "MiClave"
}
```

### `RestaurantDTO`

```json
{
  "IDTipoComercio": 1,
  "IdPais": 56,
  "TipoVAT": 1,
  "NumeroVAT": "12345678-5",
  "NombreComercio": "Mi Restaurante",
  "MarcaComercial": "Mi Marca",
  "Logo": "",
  "AtiendePublico": 1,
  "GiroComercial": "Restaurante",
  "Lema": "Sabor casero",
  "EstadoEnPlataforma": 1,
  "MensajeEnCatalogo": "",
  "AvisoEnCatalogos": "",
  "Venta": 1,
  "Direcion": "Av. Principal 123",
  "Longitud": "-70.65",
  "Latitud": "-33.45",
  "Detalles": "",
  "Correo": "contacto@ejemplo.cl",
  "TelefonoFijo": 0,
  "TelefonoMovil": 0,
  "PaginaWeb": "https://ejemplo.cl",
  "Oferta": [],
  "FechaInicio": "2026-01-01T00:00:00",
  "FechaTermino": "2026-12-31T00:00:00"
}
```

### `SubReceta`

```json
{
  "IdSubReceta": 0,
  "IdComercio": 1,
  "Nombre": "Salsa base",
  "Cantidad": 1,
  "IdUnidaddeMedida": 1,
  "Detalles": [
    {
      "IdDetalle": 0,
      "IdSubReceta": 0,
      "IdIngrediente": 1,
      "Cantidad": 200,
      "IdUnidaddeMedida": 1,
      "CoeficienteMerma": 0
    }
  ]
}
```

### `SucursalDTO`

```json
{
  "IdSucursal": 0,
  "IdComercio": 1,
  "NombreSucursal": "Casa Matriz",
  "Aforo": 40,
  "Mesas": 10,
  "Horario_Funcionamiento": "09:00",
  "Horario_Funcionamiento_Fin": "22:00",
  "ReparticionPropina": 0,
  "EstadoenlaPlataforma": 1,
  "Delivery": 0,
  "TakeAway": 0,
  "Estacionamiento_Propio": false,
  "Terraza": false,
  "PetFriendly": false,
  "DietasEspeciales": false,
  "MediosdePago": false,
  "Imagen": "",
  "ImagenxSucursal": "",
  "Direccion": "Av. Principal 123",
  "DepartamentoOficina": "",
  "Longitud": "-70.65",
  "Latitud": "-33.45",
  "Horarios": [
    {
      "Index": 0,
      "HoraInicio": "09:00",
      "HoraFin": "22:00",
      "Dias": [
        {
          "Dia": "Lunes",
          "Valor": true
        }
      ]
    }
  ],
  "ListaCartas": [
    1
  ]
}
```

### `TempUser`

```json
{
  "id": 0,
  "name": "Invitado",
  "email": "cliente@ejemplo.cl",
  "password": "MiClave",
  "phoneNumber": "+56900000000",
  "moneyType": 1,
  "lenguajeType": 1,
  "invitatedUser": false,
  "status": true,
  "verificated": false,
  "code": 0
}
```

### `UserDTO`

```json
{
  "Id": 1,
  "Nombre": "Ana",
  "Imagen": "",
  "Correo": "ana@ejemplo.cl"
}
```

### `byte[]`

```json
[
  255,
  216,
  255
]
```

## Notas

- `GeneralResponse<T>`: `{ "Response": T, "error": bool, "description": string }` (endpoints de usuario temporal).
- Las respuestas exactas dependen de los datos y de los procedimientos almacenados de la base.
- Los endpoints con ruta `Platos/{id}/{palabra}` esperan el segmento `palabra` (aunque el parámetro tenga valor por defecto en C#).
- `POST /api/Producto` (`AgregaPlato`) invoca `ProductModel.AgregarRestaurante(ProductoDTO)` y devuelve un `string`.
- Operaciones destructivas expuestas con `GET`: `EliminaPlatos`, `EliminarRestaurant`, `EliminarSucursal`, `BorraCartaMenu`.
