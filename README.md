# AutenticacionSegura

## 1. Descripción

AutenticacionSegura es un módulo web de autenticación y seguridad desarrollado para la actividad autónoma AA01 de Programación Web I del Instituto Superior Tecnológico Cordillera.

Permite registrar usuarios, iniciar y cerrar sesión, recuperar contraseñas mediante correo electrónico real, administrar roles y controlar el acceso según los permisos de cada usuario.

## 2. Tecnologías utilizadas

- ASP.NET Core MVC con .NET 10.
- C#.
- ASP.NET Core Identity.
- SQL Server.
- Entity Framework Core 10.
- MailKit para el envío de correos mediante SMTP.
- Razor Views, HTML, CSS y JavaScript.

## 3. Arquitectura del proyecto

El proyecto utiliza una arquitectura lógica de tres capas, organizada mediante carpetas:

- **Presentación:** Controllers, Views y ViewModels.
- **Negocio:** Services, con los servicios de cuentas, administración y correo.
- **Datos:** Data, Models y Migrations, para la persistencia y configuración de Identity.

La carpeta wwwroot contiene archivos estáticos, CSS y JavaScript. La carpeta Scripts contiene el script SQL generado para la base de datos.

## 4. Funcionalidades

### Autenticación
- Registro de usuarios.
- Validación de correo único.
- Inicio de sesión con opción Recordarme.
- Cierre de sesión.
- Consulta de perfil.
- Cambio de contraseña.
- Recuperación de contraseña mediante correo electrónico real.

### Seguridad
- Gestión de contraseñas mediante ASP.NET Core Identity.
- Política de contraseñas seguras.
- Bloqueo temporal después de cinco intentos fallidos durante 15 minutos.
- Tokens de recuperación con vigencia de 30 minutos.
- Cookies HttpOnly y configuración SameSite.
- Protección antiforgery en formularios.
- Autorización en el servidor mediante roles.

### Administración
- Creación de los roles Cliente y Administrador.
- Creación controlada del administrador inicial.
- Consulta de usuarios.
- Cambio de roles.
- Habilitación y deshabilitación de cuentas.
- Protección del último administrador activo.

## 5. Requisitos previos

- Windows.
- .NET 10 SDK.
- SQL Server o SQL Server Express.
- Git.
- SQL Server Management Studio (opcional).

## 6. Instalación y ejecución

### 6.1. Clonar el repositorio

Reemplazar URL_DEL_REPOSITORIO por la dirección del repositorio de GitHub.

    git clone URL_DEL_REPOSITORIO
    cd AutenticacionSegura

### 6.2. Restaurar dependencias

    dotnet restore

### 6.3. Configurar SQL Server

Revisar la cadena de conexión en appsettings.json y adaptarla a la instancia de SQL Server del equipo.

La configuración utilizada en desarrollo emplea autenticación de Windows mediante Trusted_Connection.

### 6.4. Configurar User Secrets

Las credenciales SMTP y del administrador inicial se almacenan mediante User Secrets y no se incluyen en el repositorio.

Configurar los siguientes valores con las credenciales propias:

    dotnet user-secrets set "EmailSettings:Host" "smtp.gmail.com"
    dotnet user-secrets set "EmailSettings:Port" "587"
    dotnet user-secrets set "EmailSettings:UserName" "CORREO_EMISOR"
    dotnet user-secrets set "EmailSettings:Password" "CLAVE_DE_APLICACION"
    dotnet user-secrets set "EmailSettings:FromEmail" "CORREO_EMISOR"
    dotnet user-secrets set "EmailSettings:FromName" "AutenticacionSegura"

    dotnet user-secrets set "AdminUser:Email" "CORREO_ADMINISTRADOR"
    dotnet user-secrets set "AdminUser:Password" "CONTRASEÑA_SEGURA"

Para Gmail se debe utilizar una contraseña de aplicación, no la contraseña habitual de la cuenta.

No publicar estos valores ni compartir los secretos del entorno de desarrollo.

### 6.5. Preparar la base de datos

Ejecutar:

    dotnet ef database update

Entity Framework Core aplicará las migraciones y preparará la base de datos.

También se incluye el script SQL generado en:

Scripts/AutenticacionSeguraDB.sql

Este script puede utilizarse para preparar el esquema de la base de datos en SQL Server.

### 6.6. Ejecutar la aplicación

    dotnet run --urls "http://localhost:5055"

Abrir en el navegador:

http://localhost:5055

## 7. Usuarios y roles de prueba

### Administrador

El administrador inicial se crea automáticamente mediante IdentitySeeder, utilizando las credenciales configuradas con User Secrets:

- AdminUser:Email
- AdminUser:Password

### Cliente

Los usuarios Cliente se crean mediante el formulario público de registro. El sistema asigna automáticamente el rol Cliente.

Para las pruebas se deben utilizar cuentas ficticias y credenciales de prueba, sin publicar contraseñas personales ni secretos de producción.

## 8. Configuración de seguridad

- Las contraseñas se gestionan mediante ASP.NET Core Identity.
- La política exige un mínimo de ocho caracteres, mayúsculas, minúsculas, números y caracteres especiales.
- El bloqueo temporal se configura después de cinco intentos fallidos durante 15 minutos.
- Los tokens de recuperación tienen una vigencia de 30 minutos.
- Las cookies tienen una vigencia configurada de 30 minutos y expiración deslizante.
- Las operaciones POST cuentan con protección antiforgery.
- Las rutas administrativas están protegidas mediante autorización por roles.

En desarrollo local se permite HTTP. En producción se exige HTTPS para las cookies de autenticación.

## 9. Pruebas realizadas

Se verificaron los siguientes casos:

1. Registro de usuario Cliente.
2. Rechazo de correos duplicados.
3. Validación de contraseñas.
4. Inicio y cierre de sesión.
5. Bloqueo temporal por cinco intentos fallidos.
6. Envío real de correos de recuperación.
7. Restablecimiento de contraseña mediante token.
8. Rechazo de tokens reutilizados.
9. Cambio de contraseña con contraseña actual.
10. Gestión de roles y estados de usuarios.
11. Restricción del acceso administrativo a clientes.
12. Protección del perfil para usuarios no autenticados.
13. Persistencia de sesión con Recordarme.
14. Aislamiento de sesión en ventana de incógnito.

## 10. Consideraciones para el despliegue

La dirección localhost funciona únicamente en el equipo donde se ejecuta la aplicación.

Para acceder desde Internet se requiere desplegar el sistema en un servidor, configurar HTTPS, SQL Server y el proveedor de correo electrónico.

Las credenciales y claves privadas deben mantenerse fuera del repositorio.

## 11. Autoría académica

Proyecto desarrollado para la actividad autónoma AA01 de Programación Web I del Instituto Superior Tecnológico Cordillera.

El apoyo de herramientas de inteligencia artificial, los prompts utilizados, las correcciones realizadas y las fuentes consultadas se documentan en el PDF de uso de IA y prompts entregado junto con el proyecto.
