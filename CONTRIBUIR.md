# Guía de contribución

Gracias por colaborar con **ApiBravum**. Este documento resume cómo proponer cambios.

## Flujo de trabajo

1. Cree una rama desde la rama principal: `feature/<descripcion-corta>`, `fix/<descripcion-corta>` o `docs/<tema>`.
2. Realice cambios pequeños y enfocados; un propósito por *pull request*.
3. Compile la solución completa (`BravumCore.sln`) y compruebe que no hay errores ni advertencias nuevas.
4. Pruebe manualmente los endpoints afectados (Postman: `docs/postman_collection.json`).
5. Actualice la documentación (`README.md`, `docs/API.md`) y el `CHANGELOG.md` en la sección *Sin publicar*.
6. Abra el *pull request* describiendo qué cambia, por qué y cómo se probó.

## Mensajes de commit

Use el formato `tipo: resumen en imperativo` (en español), con tipos `feat`, `fix`, `docs`, `refactor`, `chore`, `test`.
Ejemplo: `fix: validar correo vacío en Register`.

## Estilo de código (C#)

- Nombres de clases y métodos en `PascalCase`; variables locales en `camelCase`.
- Mantenga la separación por capas: Controlador → Model (fachada) → Service (`BravumCore.Data`) → EF. No acceda al contexto EF desde los controladores.
- Cada nuevo servicio debe exponer su interfaz en `BravumCore.Data/Interfaces`.
- Nuevos DTO en `BravumCore.Entities/DTOs`; modelos de entrada/salida en `BravumCore.Entities/Models`.
- Los endpoints deben usar el verbo HTTP adecuado (no usar `GET` para operaciones que modifican datos en código nuevo).

## Base de datos y modelo EF

- El modelo es *Database First*: tras cambiar la base, use *Actualizar modelo desde la base de datos* en `BravumModel.edmx` y revise las plantillas T4.
- No edite a mano los archivos generados (`BravumModel.Designer.cs`, `BravumModel.Context.cs`, entidades `*.cs`).
- Entregue los scripts SQL de cambios (idealmente numerados) junto con el *pull request*.

## Secretos

- **Nunca** haga commit de contraseñas, llaves de API ni cadenas de conexión reales. Use `Web.config.example` como plantilla y consulte `docs/SEGURIDAD.md`.
- Si detecta un secreto expuesto, avise al responsable para rotarlo.

## Revisión

Todo *pull request* requiere al menos una revisión. Los cambios que afecten contratos de la API deben reflejarse en `docs/API.md` y en la colección Postman.
