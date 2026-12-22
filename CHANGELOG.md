# Registro de cambios

Todos los cambios notables de este proyecto se documentan en este archivo.

El formato se basa en [Keep a Changelog](https://keepachangelog.com/es-ES/1.1.0/) y el proyecto sigue [Versionado Semántico](https://semver.org/lang/es/).

## [Sin publicar]

## [1.0.0] - 2026-12-22

Estado inicial documentado del proyecto.

### Añadido
- API REST ASP.NET Web API 2 (.NET Framework 4.7.2) con tres controladores: `UserController`, `RestaurantController` y `ProductsController` (prefijo `api`).
- Gestión de restaurantes, sucursales, horarios, cartas/menú, secciones, platos, ingredientes, modificadores, subrecetas, ofertas y cualidades funcionales.
- Registro, login y verificación por código (OTP) por correo; usuarios temporales por dispositivo; productos y cualidades favoritas.
- Capa de datos (`BravumCore.Data`) con servicios singleton y modelo Entity Framework 6 Database First (`BravumModel.edmx`, 77 entidades).
- Traducción automática de contenidos a `en, fr, it, zh, ar, de, pt`.
- Envío de correo mediante SMTP con plantilla HTML (`BravumCore.Utilities`).
- CORS habilitado para `GET` y `POST`.
- Documentación: `README.md`, `CONTRIBUIR.md`, `docs/API.md`, `docs/DESPLIEGUE.md`, `docs/SEGURIDAD.md`, `docs/DIAGRAMA_ER.md`, `docs/postman_collection.json`, `Web.config.example` y `.gitignore`.

### Seguridad
- Se identifican credenciales expuestas en la configuración y el código fuente (ver `docs/SEGURIDAD.md`); pendiente su rotación y traslado a un almacén de secretos.

