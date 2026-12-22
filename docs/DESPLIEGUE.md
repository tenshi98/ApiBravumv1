# Guía de despliegue

Despliegue de **ApiBravum** (proyecto web `BravumCore`, .NET Framework 4.7.2) en **IIS**.

## 1. Requisitos del servidor

- Windows Server con **IIS** y las características: *ASP.NET 4.x*, *.NET Extensibility 4.x*, *ISAPI Extensions/Filters*, *Static Content*.
- **.NET Framework 4.7.2** (o superior) instalado.
- Acceso de red al servidor SQL Server (puerto 1433 por defecto) y a SMTP (587).
- Carpeta de imágenes con permiso de escritura para la identidad del *Application Pool*.

## 2. Compilar y publicar

### Opción A: publicar a carpeta desde Visual Studio
1. Abrir `BravumCore.sln`, configuración **Release**.
2. Clic derecho en el proyecto `BravumCore` → *Publicar* → destino *Carpeta*.
3. Copiar el contenido publicado al servidor (p. ej. `C:\inetpub\wwwroot\ApiBravum`).

### Opción B: línea de comandos
```powershell
nuget restore BravumCore.sln
msbuild BravumCore\BravumCore.csproj /p:Configuration=Release /p:DeployOnBuild=true /p:WebPublishMethod=FileSystem /p:publishUrl=C:\publicar\ApiBravum
```

La carpeta publicada debe incluir `bin\`, `Global.asax` y `Web.config`. No debe incluir `Web.config.example`.

## 3. Configurar IIS

1. Crear un **Application Pool**: *.NET CLR v4.0*, modo de canalización **Integrado**.
2. Crear el sitio (o aplicación) apuntando a la carpeta publicada y asignarle ese *pool*.
3. Dar permisos de **lectura** a `IIS AppPool\<NombrePool>` sobre la carpeta del sitio y de **escritura** sobre las carpetas de imágenes (`RutaRestaurant`, `RutaCliente` y la ruta fija usada por `ProductModel.SetImages`).
4. Si la cadena de conexión usa autenticación integrada (`Trusted_Connection=True`), otorgar un inicio de sesión SQL a la identidad del *pool* (o ejecutar el *pool* con una cuenta de dominio con acceso).
5. Habilitar HTTPS con un certificado y redirigir HTTP → HTTPS.

## 4. Variables y configuración de producción

Se configuran en `Web.config` (no hay variables de entorno en el código actual). Parta de `BravumCore/Web.config.example`:

| Elemento | Qué definir |
|---|---|
| `connectionStrings` → `BravumEntities` | Cadena EF con `metadata=res://*/BravumModel...` y la cadena SQL Server real |
| `appSettings` → `smtp`, `port`, `UserMail`, `UserPass` | Servidor y credenciales SMTP |
| `appSettings` → `RutaRestaurant`, `RutaCliente` | Rutas físicas de imágenes |
| `appSettings` → `urlProduct` | URL pública base de imágenes |
| `system.web/compilation` | `debug="false"` |

Recomendado: cifrar secciones sensibles (ver [SEGURIDAD.md](SEGURIDAD.md)):
```powershell
aspnet_regiis -pef "connectionStrings" "C:\inetpub\wwwroot\ApiBravum"
aspnet_regiis -pef "appSettings" "C:\inetpub\wwwroot\ApiBravum"
```
También puede usar `configSource`/`file` para mantener los secretos en un archivo externo no versionado.

### Transformaciones por entorno
`Web.Debug.config` y `Web.Release.config` son plantillas de transformación XDT; actualmente no contienen transformaciones útiles. Úselas para sobrescribir la cadena de conexión y `debug` por entorno **sin** incluir secretos en el repositorio.

## 4.1 Base de datos
Cree la base y los objetos según el DDL del README (sección 6) y restaure los procedimientos almacenados desde la base original.

## 5. Verificación posterior al despliegue

```bash
curl -i https://su-dominio/api/Icons
curl -i https://su-dominio/api/ListaCategorias
```
Debe responder `200 OK` con JSON. Si recibe `500`, revise el *Event Viewer* y active temporalmente `customErrors`/`<httpErrors>` para ver el detalle.

## 6. Actualizaciones y *rollback*

1. Poner `app_offline.htm` en la raíz del sitio.
2. Respaldar la carpeta actual y la base de datos.
3. Copiar los archivos nuevos (conservando el `Web.config` del servidor).
4. Eliminar `app_offline.htm`.
5. *Rollback*: restaurar la copia anterior.

## 7. Notas

- `ProductModel.SetImages` escribe en una ruta absoluta fija del servidor original (`C:\Inetpub\vhosts\bravum.cl\images.bravum.cl\images\`); ajústela o cree la ruta.
- El tamaño máximo de JSON está en 50 000 000 caracteres (`maxJsonLength`); para subir imágenes grandes puede requerir ajustar `maxRequestLength` / `maxAllowedContentLength`.
- CORS permite cualquier origen; restrinja `[EnableCors]` a los dominios reales de los clientes.
