# Contribuyendo a Restaurant Reservation System

¡Gracias por tu interés en contribuir! ??

## Cómo Contribuir

### Reportar Bugs

Si encuentras un bug, por favor crea un issue con:
- Descripción clara del problema
- Pasos para reproducirlo
- Comportamiento esperado vs actual
- Capturas de pantalla (si aplica)
- Información del entorno (OS, navegador, versión de .NET)

### Sugerir Mejoras

Para sugerir nuevas características:
- Abre un issue con la etiqueta "enhancement"
- Describe detalladamente la funcionalidad
- Explica por qué sería útil
- Proporciona ejemplos de uso

### Pull Requests

1. **Fork el repositorio**
2. **Crea una rama** desde `main`:
   ```bash
   git checkout -b feature/mi-nueva-caracteristica
   ```

3. **Realiza tus cambios**:
   - Sigue las convenciones de código existentes
   - Agrega comentarios cuando sea necesario
   - Actualiza la documentación si es relevante

4. **Commits descriptivos**:
   ```bash
   git commit -m "feat: agrega funcionalidad de notificaciones por email"
   ```

   Usa prefijos convencionales:
   - `feat:` Nueva característica
   - `fix:` Corrección de bug
   - `docs:` Cambios en documentación
   - `style:` Formato, punto y coma, etc
   - `refactor:` Refactorización de código
 - `test:` Agregar o modificar tests
   - `chore:` Mantenimiento

5. **Push a tu fork**:
   ```bash
   git push origin feature/mi-nueva-caracteristica
   ```

6. **Abre un Pull Request**:
 - Describe los cambios realizados
   - Referencia issues relacionados
   - Incluye capturas de pantalla si hay cambios visuales

## Estándares de Código

### C#
- Usa PascalCase para clases, métodos y propiedades
- Usa camelCase para variables locales
- Agrega comentarios XML para métodos públicos
- Sigue las convenciones de .NET

### JavaScript
- Usa ES6+ features
- camelCase para variables y funciones
- Comentarios claros y concisos

### CSS
- Usa kebab-case para clases
- Agrupa estilos relacionados
- Comenta secciones complejas

### Razor Views
- Indentación consistente
- Separa lógica compleja en métodos
- Usa ViewModels en lugar de ViewBag/ViewData

## Configuración del Entorno de Desarrollo

1. **Instala las dependencias**:
   ```bash
   dotnet restore
   ```

2. **Configura la base de datos**:
   - Edita `appsettings.Development.json`
   - Ejecuta la aplicación (migraciones automáticas)

3. **Ejecuta la aplicación**:
   ```bash
   dotnet run --project RestaurantReservationSystem.Web
   ```

## Testing

Antes de enviar un PR:
- ? Compila sin errores
- ? No rompe funcionalidades existentes
- ? Funciona en diferentes navegadores
- ? Es responsive (móvil/tablet/desktop)

## Proceso de Revisión

1. Tu PR será revisado por los mantenedores
2. Se pueden solicitar cambios
3. Una vez aprobado, se fusionará a `main`
4. Tu contribución aparecerá en la próxima release

## Código de Conducta

- Sé respetuoso y constructivo
- Acepta críticas constructivas
- Enfócate en lo mejor para el proyecto
- Ayuda a otros contribuyentes

## Preguntas

Si tienes preguntas:
- Abre un issue con la etiqueta "question"
- Únete a las discusiones en GitHub
- Contacta a los mantenedores

## Reconocimientos

Todos los contribuyentes serán mencionados en el README y en las release notes.

---

¡Gracias por hacer que Restaurant Reservation System sea mejor! ??
