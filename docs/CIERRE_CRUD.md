# LYRA — cierre CRUD (rama de revisión)

## Cambios
- Gestión global: listado, alta de personal administrativo con perfil e institución, edición de correo, suspensión/reactivación; profesores, estudiantes y familias se gestionan en sus propios módulos.
- Suspensión de cuentas y revocación de JWT, incluyendo sesiones anteriores. Es necesario iniciar sesión otra vez después de actualizar.
- Instituciones: validación de nombre, dominio y plan, control de dominios repetidos, preservación del plan al editar, errores y paginación.
- Tareas/planificación: edición y eliminación antes de entregas; estudiante ve retroalimentación.
- Cargos: edición/eliminación únicamente sin pagos; pagos registrados se conservan. No hay pago electrónico ni factura fiscal.
- La baja de cuenta por el endpoint antiguo ya no borra datos; el registro genérico se remite a los módulos con perfil. La eliminación directa de la propia cuenta se remite a la institución.

## Validación local en Windows
Instalar Git, Node.js 22 y SDK .NET 10 si faltan. PowerShell:
```powershell
git clone -b lyra/cierre-crud https://github.com/Livi005/GE.git
cd GE
dotnet restore ASP.Net-backend/SchoolManagement.Api/SchoolManagement.Api.csproj
dotnet build ASP.Net-backend/SchoolManagement.Api/SchoolManagement.Api.csproj --no-restore
cd frontend
npm ci
npm run build
```
Auditar con `npm audit --omit=dev` y `dotnet list ../ASP.Net-backend/SchoolManagement.Api/SchoolManagement.Api.csproj package --vulnerable --include-transitive`.

## Pruebas funcionales pendientes (instancia de prueba, datos ficticios)
1. SuperAdmin: crear institución, editar plan y correo, rechazar dominio duplicado; crear director, verificar acceso, suspender y confirmar que el JWT anterior es rechazado, reactivar y volver a iniciar sesión.
2. Profesor: crear y editar planificación/tarea; estudiante asignado entrega, profesor comenta y alumno ve comentario; impedir editar/eliminar actividad con entregas; impedir accesos entre instituciones.
3. Director/secretaría: vincular familiar y comprobar acceso de solo lectura a estudiantes vinculados; desvincular y comprobar revocación.
4. Facturación opcional: crear, editar y borrar cargo sin pagos; registrar pago parcial; impedir eliminar/editar cargo con pagos y superar saldo.
5. Verificar tema claro/oscuro, móvil, estados vacíos y errores de conexión.

## Limitaciones
No se ejecutaron Docker ni MySQL, no se hizo despliegue. El entorno local no estaba disponible. No se afirma que todos los CRUD ni la seguridad estén certificados. Pendiente compilar, ejecutar pruebas de integración y resolver la dependencia AutoMapper 14.0.0 después de comprobar sus mapeos, auditoría de dependencias y revisión final de accesos/roles. Facturación es un registro interno opcional, no fiscal.
