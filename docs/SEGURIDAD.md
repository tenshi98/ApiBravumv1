# Seguridad

## 1. Secretos expuestos que deben rotarse

Los siguientes secretos están escritos en claro en el código o la configuración de este proyecto. Se debe asumir que están **comprometidos** y rotarlos de inmediato:

| Secreto | Dónde está | Acción |
|---|---|---|
| Usuario `admin` de SQL Server en AWS RDS (`bravum.cgkuacvmw9vn.us-east-2.rds.amazonaws.com`) | `BravumCore/Web.config`, `BravumCore/Web.Debug.config` | Cambiar la contraseña del usuario maestro de RDS; crear un usuario de aplicación con privilegios mínimos (no usar `admin`). |
| Usuario `bravumcl_s1` en el servidor `198.59.144.4` (cadena comentada) | `BravumCore/Web.config`, `BravumCore/Web.Debug.config` | Cambiar la contraseña y eliminar las cadenas comentadas. |
| Cuenta SMTP `contacto@bravum.cl` | `BravumCore/Web.config` (`UserPass`) | Cambiar la contraseña; preferir una cuenta o credencial de aplicación dedicada. |
| API key de OpenAI (`sk-proj-...`) | `BravumCore.Data/Implementations/ChatGPTService.cs` | **Revocar** la llave en el panel de OpenAI y generar otra; leerla desde configuración segura. |

Si el repositorio estuvo publicado o compartido, además **purgue el historial de Git** (`git filter-repo` o BFG) y fuerce la rotación aunque ya haya borrado los archivos.

## 2. Mover los secretos fuera del código

1. **Cadena de conexión y `appSettings`:**
   - Use un archivo externo no versionado: `<appSettings file="secrets.config">` y `<connectionStrings configSource="connections.config">`.
   - O cifre las secciones con `aspnet_regiis -pef` (ver [DESPLIEGUE.md](DESPLIEGUE.md)).
   - O inyecte valores en el despliegue (Azure App Service, AWS Systems Manager Parameter Store / Secrets Manager, Azure Key Vault) mediante transformaciones XDT en la canalización de CI/CD.
2. **API key de OpenAI:** eliminar la constante de `ChatGPTService` y leer `ConfigurationManager.AppSettings["OpenAIKey"]` (definida en el archivo de secretos).
3. **Base de datos:** preferir autenticación integrada o un usuario de aplicación con permisos solo sobre las tablas/procedimientos necesarios.
4. **SMTP:** habilitar SSL/TLS (actualmente `EnableSsl = false`).

## 3. Qué no versionar

Ya cubierto por `.gitignore`, pero revise antes de cada commit:

- `BravumCore/Web.config` (real) y cualquier `*.secrets.config`, `.env`, `appsettings.*.json`.
- Carpetas `bin/`, `obj/`, `packages/`, `.vs/`.
- Imágenes subidas por usuarios y datos locales (`BravumCore/E__/`).
- Respaldos de base de datos (`*.bak`, `*.mdf`) y volcados con datos reales.

Versione únicamente `Web.config.example` con marcadores `CAMBIAR_...`.

## 4. Hallazgos de seguridad del código

| Hallazgo | Riesgo | Recomendación |
|---|---|---|
| Sin autenticación ni autorización en los endpoints | Cualquiera puede leer/modificar/eliminar datos | Incorporar tokens (JWT/OAuth2) y `[Authorize]`; validar que el usuario es dueño del recurso. |
| Contraseñas comparadas en texto plano (`Usuario.Contraseña`, `UsuarioTemporal.Contrasena`) | Fuga de credenciales de usuarios | Almacenar hash con sal (PBKDF2/BCrypt/Argon2). |
| Operaciones destructivas por `GET` (`Elimina*`, `Eliminar*`, `BorraCartaMenu`) | CSRF, prefetch, caché | Usar `DELETE`/`POST` con autorización. |
| CORS `*` | Cualquier origen puede invocar la API desde navegador | Restringir a dominios conocidos. |
| `compilation debug="true"` | Exposición de información y menor rendimiento | `debug="false"` en producción. |
| SMTP sin SSL | Credenciales y códigos OTP en claro | `EnableSsl = true` / STARTTLS. |
| Entrada sin validar (DTO directo a servicios) | Datos inválidos / inyección vía procedimientos con cadenas (`Productos`, `IdSecciones` como `varchar` separados por coma) | Validar y parametrizar; limitar longitudes. |
| Subida de imágenes por `byte[]` con ruta fija | Escritura arbitraria / DoS por tamaño | Validar tipo y tamaño; no usar rutas controladas por el cliente. |
| Mensajes de excepción no controlados | Filtración de detalles internos | Manejo global de errores (`ExceptionFilter`) con respuestas genéricas. |
| Sin limitación de intentos de login ni expiración de OTP documentada | Fuerza bruta | Rate limiting y caducidad del código. |

## 5. Lista de verificación previa a publicar el repositorio

- [ ] Credenciales rotadas (sección 1).
- [ ] `Web.config` real fuera del repositorio.
- [ ] `ChatGPTService` sin llave embebida.
- [ ] Historial de Git limpio de secretos.
- [ ] `.gitignore` aplicado (`git status` sin archivos sensibles).
- [ ] HTTPS y CORS restringido en producción.
