# DentalFlow – Laboratorio Dental Camilo Ayala

Aplicación web académica desarrollada en C# con ASP.NET Core MVC y Entity Framework Core, con SQL Server LocalDB como motor de persistencia.

## Requisitos
- Windows 10/11.
- .NET 10 SDK.
- Visual Studio Code.
- Extensión C# Dev Kit (recomendado).
- SQL Server Express LocalDB instalado y disponible como `(localdb)\\MSSQLLocalDB`.

## Ejecución
1. Descomprima el proyecto y abra esta carpeta en Visual Studio Code.
2. Abra la terminal integrada en la carpeta donde está `DentalFlow.csproj`.
3. Compruebe el SDK con `dotnet --version` (debe mostrar una versión 10.x).
4. Ejecute `dotnet restore`.
5. Ejecute `dotnet run`.
6. Abra en el navegador la dirección local que muestra la terminal (por ejemplo, `http://localhost:5000`).

En el primer inicio, la aplicación ejecuta `EnsureCreated()` y crea `DentalFlowDB` y sus tablas en LocalDB si la base aún no existe.

## Módulos
- Panel principal: indicadores y órdenes recientes.
- Clientes y pacientes: registro y eliminación de contactos.
- Órdenes de trabajo: creación y eliminación de órdenes.
- Trazabilidad: cambio de estado entre Recibido, En proceso, Terminado y Entregado.
- Gestión financiera: registro de abonos y cálculo del saldo pendiente.
- Reportes: resumen de órdenes, vencimientos y cartera.

## Estructura
- `Models`: clases de dominio Contact, WorkOrder y Payment.
- `Data`: contexto de Entity Framework Core.
- `Controllers`: lógica de navegación y operaciones de cada módulo.
- `Views`: interfaces Razor MVC.
- `wwwroot/css`: estilos de la aplicación.
- `Program.cs`: configuración, servicios, rutas y creación inicial de la base.

## Conexión a SQL Server LocalDB
La cadena se encuentra en `appsettings.json`, bajo `ConnectionStrings:DentalFlowDb`. Si el nombre de instancia o servidor cambia, ajuste esa cadena según la instalación local.

## Datos de prueba
Utilice nombres y datos ficticios. El proyecto es un ejercicio académico y no debe almacenar información clínica o personal real sin implementar previamente autenticación, autorización, controles de seguridad, copias de respaldo y políticas de protección de datos.

## Alcance y limitaciones
Esta versión implementa la lógica principal de los cinco módulos y persistencia local en SQL Server LocalDB. No incluye autenticación, roles, despliegue en producción, notificaciones por correo, carga de imágenes ni portal externo para odontólogos. La base se crea con `EnsureCreated`; para evolución de esquemas en versiones posteriores se recomienda incorporar migraciones de EF Core.
