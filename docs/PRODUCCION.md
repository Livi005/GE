# LYRA — candidata de producción (fase 1)

No desplegar con información real hasta superar la revisión de seguridad, migración y pruebas.
La demo pública es de solo lectura y usa datos locales ficticios, independientes de la API.

## Entorno aislado (Windows + Docker Desktop)
1. Instalar Docker Desktop con WSL2 e iniciar Docker. En PowerShell, desde la raíz:
   `Copy-Item .env.example .env`
2. Editar .env: generar tres secretos aleatorios distintos, introducir usuario/contraseña temporal de administrador. No subir .env.
3. `docker compose config --quiet`
4. `docker compose build`
5. `docker compose up -d db`
6. `docker compose run --rm api --migrate`
7. `docker compose run --rm api --bootstrap` (solo la primera vez). Retirar los valores BOOTSTRAP de .env.
8. `docker compose up -d`
9. Abrir http://localhost:8080/ y /demo. Probar /backend/health.
10. `docker compose logs --tail=100 api` para diagnóstico.

La migración AcademicModules se generó con EF y se incorporó al repositorio (seis tablas nuevas). Se conserva el índice único de documento de estudiante del esquema original. Frontend y backend compilaron con cero errores; se generó un script SQL idempotente. Docker y la ejecución contra MySQL aún requieren validación. Se actualizaron dependencias Microsoft y dependencias frontend; npm audit --omit=dev informó 0 vulnerabilidades después de la actualización. AutoMapper 14.0.0 sigue con avisos de alta severidad: sustituir o actualizar con una licencia apropiada y repetir el análisis antes de producción. Prueba local de API sin BD: cinco rutas privadas devolvieron 401; /health devolvió 503 como corresponde cuando la BD no está disponible. Las siete rutas SPA devolvieron 200 al solicitar HTML; no equivale a una prueba de interacción en navegador.

## Pruebas de aceptación obligatorias
- Dos instituciones independientes: intentar leer o modificar registros ajenos, incluidos IDs de relaciones.
- Familia: alta, asociación, revocación, consulta solo de estudiantes vinculados.
- Profesor: publicar tarea y planificación solo de su asignatura; estudiante: entrega, plazo, duplicados; docente: revisión.
- Informes: comparar recuentos y medias con datos conocidos; CSV.
- Facturación: apagada por defecto; moneda; pagos parciales; impedir exceso y duplicidad concurrente.
- Usuarios: autorización por rol, expiración y revocación de JWT, acceso directo a URLs, login y cambio de contraseña.
- Restauración de copia MySQL, migrar desde instalación anterior, actualizar y volver atrás.
- HTTPS, dominio, secretos fuera del repositorio, logs sin datos personales, políticas de privacidad y retención, monitorización.
- Rotar las credenciales y clave JWT que estaban en archivos de configuración históricos. Eliminarlas del último commit NO las elimina del historial.

## Alcance actual
Portal familiar (vínculos, notas, asistencia), tareas y planificación (entregas de texto y revisión), informe agregado por curso y CSV, cobros internos opcionales (sin pasarela ni factura fiscal), portada, demo ilustrativa. Pendientes: capturas reales, agenda familiar/mensajería, análisis por periodos y exportaciones formales, borrados y retención, auditoría de permisos de todos los controladores y pruebas E2E. La demo no permite operar datos reales. El acceso familiar se restringió al módulo, preferencias propias y cambio de contraseña. El sistema aún no tiene certificación de producción ni se ha publicado.
