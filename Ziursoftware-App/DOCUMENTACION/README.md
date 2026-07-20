Documentación - Solución Ziursoftware (Blazor)

1. Resumen
- Propósito: Aplicación web consumir servicio de un api  que arroja un Json, y muestre la información en una grilla (Blazor Server/Client).
- Público objetivo: desarrolladores y administradores que revisaran la solución.
- Tecnologías principales: .NET (ASP.NET Core), Blazor (Server o WebAssembly según proyecto), Entity Framework Core (posible), NPM/Libs de frontend según sea necesario.

2. Requisitos previos
- .NET SDK (versión usada en el proyecto, p. ej. 6.0/7.0).
- Visual Studio 2026.
- Base de datos soportada (SQL Server, SQLite, PostgreSQL) y cadena de conexión configurada, sin embargo, no se desarrolló para este proyecto.
- Navegador moderno (Chrome, Edge, Firefox).
- Permisos para abrir puertos locales y certificados de desarrollo (HTTPS).

3. Instalación y ejecución
- Clonar el repositorio.
- Configurar variables de entorno o appsettings.json con la cadena de conexión y otros secretos, si es necesario.
- Ejecutar la aplicación:
  - Para correr el proyecto simplemente inícielo desde Visual Studio, la solución ya está configurada para correr los dos proyectos que contiene de forma simultánea.
- Si el sistema solicita la instalación de un certificado de seguridad, aceptelo
- Verificar páginas: / (home), /movimientos, endpoints de API si existen (/api/*).
- El front de ejecuta en (localhost:7066).
- El api se ejecuta en (localhost:7099/api/movimientos)
- Nota sobre HTTPS: usar el certificado de desarrollo o deshabilitar HTTPS en entorno local solo para pruebas.

4. Estructura general del proyecto
- /Ziursoftware-API: backend (API, servicios, controladores, Información que se expone en formato Json (\Ziursoftware-API\Controllers\MovimientosController.cs)).
- /src/ Ziursoftware-App: cliente Blazor (páginas .razor, componentes, servicios JS interop).
- README.md: instrucciones rápidas y notas.

5. Arquitectura y flujo de datos
- Patrón general: cliente Blazor consume servicios y/o API REST en el servidor.
- Capas:
  - Presentación: componentes y páginas Blazor.
  - Aplicación: servicios que encapsulan lógica y llamadas a repositorio/API.
  - Persistencia: DbContext y repositorios para acceso a BD (no de desarrollados en el presente proyecto.
- Comunicación: HTTP/JSON entre cliente y API; SignalR si hay comunicación en tiempo real.
- Autenticación/Autorización: JWT o cookie-based (según configuración); políticas y roles si aplican.

6. Rutas y navegación (Blazor)
- Páginas principales:
  - \Ziursoftware-App\Components\Pages\Inicio.razor : página de bienvenida (Home).
  - \Ziursoftware-App\Pages\Movimientos.razor: listado y gestión de movimientos.
  - (Otros según proyecto).
- Menú lateral y top-bar: elementos que enlazan a las rutas. Para eliminar o modificar un enlace, editar el componente de navegación (NavMenu) y quitar la entrada correspondiente.

7. Controladores y API (si aplica)
- Base URL API: https://{host}:{port}/api/
- Endpoints típicos (ejemplos generales):
  - GET /api/movimientos : listar movimientos.
  - GET /api/movimientos/{id} : obtener detalle.
  - POST /api/movimientos : crear.
  - PUT /api/movimientos/{id} : actualizar.
  - DELETE /api/movimientos/{id} : eliminar.
- Autorización: verificar si endpoints requieren autenticación; tokens en encabezados Authorization, no requerido.

8. Configuración
- appsettings.json / appsettings.Development.json: cadenas de conexión, logging, URLs externas , no son necesarias, ya están configuradas dentro del proyecto, si es requerido se puede cambiar la fuente de datos, por ejemplo SQL.
- launchSettings.json: puertos locales y perfiles de ejecución. 
- Variables de entorno: preferibles para secretos en CI/CD.
- CORS: configurar en el servidor si el cliente está en distinto origen.

9. Despliegue
Nota: en el presente desarrollo no se completa despliegue, sin embargo de anotan las consideraciones generales para cualquier proyecto
- Entornos: Development, Staging, Production.
- Pasos genéricos:
  - Publicar el proyecto (dotnet publish).
  - Empaquetar e instalar en servidor web (Kestrel + reverse proxy Nginx/IIS/Apache).
  - Configurar certificados TLS/HTTPS y variables de entorno.
  - Ejecutar migraciones de base de datos (EF Core migrations).
- Consideraciones: escalabilidad, logging centralizado, backup BD.

10. Testing
- Pruebas unitarias: proyectos de test para lógica de negocio y repositorios.
- Pruebas de integración: endpoints API con base de datos en memoria o contenedores.
- Pruebas end-to-end: Selenium/Playwright para flujo UI en Blazor.

11. Seguridad
- Validar y sanear entradas en backend.
- No exponer secretos en repo.
- Usar HTTPS en producción.
- Implementar control de accesos y validaciones de permisos.

12. Buenas prácticas y recomendaciones
- Separar lógica en servicios reutilizables.
- Manejar errores con middleware global y logs estructurados.
- Versionar la API si hay cambios incompatibles.
- Documentar contratos DTOs y endpoints (OpenAPI/Swagger recomendado).

13. Troubleshooting (problemas comunes)
- HTTP 404 en /movimientos: comprobar rutas y que la aplicación esté escuchando en el puerto correcto; verificar controlador o página Movimientos exista y coincida la ruta.
- Errores de conexión a BD: revisar cadena de conexión y migraciones pendientes.
- CORS: permite orígenes necesarios en Server.
- Problemas HTTPS: regenerar certificado de desarrollo o configurar certificación válida.

14. Mantenimiento y extensiones
- Añadir Swagger para documentación automática de API.
- Agregar logging remoto (Seq, ELK).
- Implementar health checks y endpoints para orquestadores.
