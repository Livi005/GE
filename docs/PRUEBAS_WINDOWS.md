# LYRA — instalación y pruebas en Windows 10/11
Rama: lyra/produccion-fase1. La demo web de ChatGPT es de solo lectura y no utiliza ASP.NET ni MySQL.
La aplicación completa debe instalarse y probarse antes de publicar o usar datos reales.

## 1. Requisitos
- Git para Windows (https://git-scm.com/download/win); VS Code (opcional).
- Recomendado: Docker Desktop con WSL2 y virtualización activa. No necesita instalar MySQL, Node ni .NET por separado. Consulta sus condiciones de licencia si se usará en una empresa.
- Sin Docker: .NET SDK 10, Node.js 22 LTS, npm, MySQL Server 8.4, Git. Python no es requisito.
- Internet para descargar las dependencias e imágenes la primera vez.

## 2. Clonar
PowerShell:
```powershell
git clone --branch lyra/produccion-fase1 --single-branch https://github.com/Livi005/GE.git LYRA
cd LYRA
code .
```
Si el repo es privado, inicia sesión en GitHub mediante el diálogo de Git Credential Manager. Si ya lo clonaste: git fetch; git switch lyra/produccion-fase1; git pull --ff-only. No trabajar en una carpeta con cambios sin respaldarlos.

## 3. Opción recomendada: Docker, demo local
Deja Docker Desktop iniciado y comprueba `docker --version` y `docker compose version`.
En la raíz de LYRA:
```powershell
Copy-Item .env.example .env
notepad .env
```
Asigna MYSQL_PASSWORD, MYSQL_ROOT_PASSWORD (letras/números sin punto y coma), JWT_SECRET (aleatorio mínimo 32 bytes), DEMO_PASSWORD (contraseña privada con mayúscula, minúscula, número y al menos 12 caracteres). El resto puede quedar como en el ejemplo.
Puedes generar un secreto con:
```powershell
[Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
```
En Windows PowerShell 5.1 usa `$bytes = New-Object byte[] 48; $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create(); $rng.GetBytes($bytes); [Convert]::ToBase64String($bytes)`.
No subir .env a GitHub.

```powershell
docker compose -p lyra-demo -f compose.yaml -f compose.demo.yaml config --quiet
docker compose -p lyra-demo -f compose.yaml -f compose.demo.yaml up -d --build
docker compose -p lyra-demo -f compose.yaml -f compose.demo.yaml logs -f api
```
La inicialización de la demo migra y puebla la BD separada del proyecto lyra-demo. Espera que termine (Ctrl+C solo sale del log).
Abre http://localhost:8080/ y http://localhost:8080/backend/health (debe indicar healthy).

En Iniciar sesión usa uno de estos usuarios y la contraseña privada DEMO_PASSWORD configurada:
- Profesor: prof.juan.gomez
- Dirección: director.juan.gomez
- Secretaría: secretaria.ana.ruiz
- Estudiante: alumno.pedro.torres
- Recursos: mantenimiento.pedro.lopez
- Jefe de año: jefe.maria.soto
- Superadministración: superadmin
Crea una familia desde Dirección/Secretaría y activa facturación solo si quieres probarla. Los datos son ficticios. Si ya se creó la BD, cambiar DEMO_PASSWORD no modifica las contraseñas existentes.

Apagar sin borrar datos:
```powershell
docker compose -p lyra-demo -f compose.yaml -f compose.demo.yaml down
```
No utilizar down -v si quieres conservar datos. No usar esta configuración de demo en producción.

## 4. Sin Docker (opcional)
Instala Git, .NET SDK 10 (dotnet --list-sdks), Node.js 22 LTS (node -v, npm -v) y MySQL 8.4. Crear una BD lyra_demo y un usuario lyra_demo con permisos solo a esa BD en MySQL Workbench, sin datos reales. Ejemplo SQL (sustituir la contraseña por una propia):
```sql
CREATE DATABASE lyra_demo CHARACTER SET utf8mb4;
CREATE USER 'lyra_demo'@'localhost' IDENTIFIED BY 'CAMBIAR_POR_CLAVE_PRIVADA';
GRANT ALL PRIVILEGES ON lyra_demo.* TO 'lyra_demo'@'localhost';
```

**Terminal 1, raíz de LYRA:** configurar credenciales de prueba en sesión PowerShell, reemplazando los marcadores.
```powershell
$env:ConnectionStrings__DefaultConnection = 'Server=localhost;Port=3306;Database=lyra_demo;User=lyra_demo;Password=CAMBIAR_POR_CLAVE_PRIVADA'
$env:JwtSettings__Secret = 'SUSTITUIR_POR_SECRETO_ALEATORIO_MINIMO_32_BYTES'
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:Demo__Enabled = 'true'
$env:Demo__Password = 'SUSTITUIR_POR_CLAVE_DEMO_SEGURA'
dotnet restore .\ASP.Net-backend\SchoolManagement.Api\SchoolManagement.Api.csproj
dotnet run --project .\ASP.Net-backend\SchoolManagement.Api\SchoolManagement.Api.csproj --launch-profile http
```
API: http://localhost:5164/health, Swagger: http://localhost:5164/swagger.

**Terminal 2, otra PowerShell en raíz LYRA:**
```powershell
cd frontend
npm ci
$env:VITE_DEMO_MODE = 'true'
npm run dev
```
Abre http://localhost:5173/ y prueba la demo o el login. Ctrl+C en cada terminal detiene cada aplicación.

Solo frontend: npm ci; npm run dev; abrir /demo (sin acceso a funciones privadas). El frontend usa el proxy Vite a localhost:5164.

## 5. Validación
- Portada, demo de solo lectura, navegación, búsqueda, paginación y modo oscuro.
- API: salud, login, roles, consultar y editar únicamente datos ficticios.
- Crear familia vinculada; crear tarea, entregar como estudiante, revisar como profesor.
- Informes y CSV; facturación desactivada por defecto, activar y registrar cobros ficticios.
- Comprobar rechazo de acceso cruzado entre instituciones.
- No publicar el sistema real hasta resolver avisos de AutoMapper y completar las pruebas con MySQL/Docker, seguridad, privacidad y respaldo.
- La demostración de ChatGPT no muestra datos reales, ni permite editar o simular guardado en backend.
