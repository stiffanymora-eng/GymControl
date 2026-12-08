# GymControl

Sistema de información de escritorio para la gestión de un gimnasio: miembros, entrenadores, tipos de membresía, membresías, pagos y asistencias.

Proyecto final del curso ISB-13 Programación II, Universidad Internacional San Isidro Labrador. Profesor: Ing. Joshua Granados Loría.

## Integrantes

- Tiffany Mora Sánchez

## Descripción

GymControl centraliza en una base de datos relacional la información que un gimnasio pequeño suele llevar en cuadernos u hojas de cálculo. Permite registrar, consultar, buscar, modificar y eliminar información, valida los datos ingresados y calcula la edad del miembro, los días restantes de la membresía, el saldo pendiente y el estado de cada membresía.

## Estado actual del proyecto (Entrega final)

- Base de datos diseñada y creada en SQL Server, con script y datos de prueba.
- Clases de las entidades en la carpeta Logica, con herencia, encapsulamiento y valores calculados.
- Programación por capas: interfaz (formularios), lógica (Logica) y acceso a datos (Datos).
- Conexión funcional entre C# y SQL Server.
- Menú principal para navegar entre los módulos.
- Módulo de miembros: registro, consulta, búsqueda, modificación y eliminación.
- Módulo de membresías: registro con cálculo automático del vencimiento, filtro por estado (activa, por vencer o vencida), modificación y eliminación.
- Módulo de pagos: registro con control del saldo pendiente, búsqueda, modificación y eliminación.
- Validaciones con ErrorProvider y mensajes de éxito, error, advertencia y confirmación.
- Pendiente (trabajo futuro): formularios de entrenadores, tipos de membresía y asistencias. Sus tablas y clases ya existen.

## Tecnologías utilizadas

- Lenguaje: C#
- Interfaz: Windows Forms (.NET 10)
- Base de datos: Microsoft SQL Server (SQL Server Express)
- Acceso a datos: ADO.NET con Microsoft.Data.SqlClient
- Herramientas: Visual Studio, SQL Server Management Studio (SSMS), Git y GitHub

## Requisitos para ejecutar el programa

- Windows
- Visual Studio con la carga de trabajo de desarrollo de escritorio con .NET
- SQL Server Express y SQL Server Management Studio

## Instalación de la base de datos

1. Abrir SQL Server Management Studio y conectarse al servidor local.
2. Abrir el archivo GymControl.sql (menú Archivo, Abrir, Archivo).
3. Ejecutarlo completo con F5.

El script crea la base de datos GymControl, sus seis tablas, las restricciones y los datos de prueba. Se puede ejecutar más de una vez, porque borra y vuelve a crear las tablas.

## Ejecución del proyecto

1. Abrir el archivo GymControl.slnx con Visual Studio.
2. En el archivo Datos/ConexionBD.cs, cambiar el nombre del servidor de la cadena de conexión por el de la instancia de SQL Server del equipo.
3. Compilar con Ctrl + Shift + B y ejecutar con F5.

## Credenciales de prueba

No aplica: el sistema se conecta con la autenticación de Windows y no tiene inicio de sesión.

## Estructura del proyecto

- GymControl.sql: script de la base de datos.
- Datos: acceso a SQL Server (ConexionBD, MiembroDatos, MembresiaDatos y PagoDatos).
- Logica: entidades (Persona, Miembro, Entrenador, TipoMembresia, Membresia, Pago y Asistencia) y reglas de negocio (MiembroLogica, MembresiaLogica y PagoLogica).
- frmPrincipal, frmMiembros, frmMembresias y frmPagos: formularios de la interfaz.
- Program.cs: punto de entrada.
- GymControl_Avance1.docx: documento del primer avance.

## Herramientas adicionales

Paquete NuGet Microsoft.Data.SqlClient, para la conexión con SQL Server.

## Declaración del uso de inteligencia artificial generativa

* Herramienta: Claude (Anthropic).
* Uso: apoyo en el diseño de la base de datos, la documentación, la organización del proyecto y las clases base en C#.
* El estudiante eligió el tema, generó el diagrama, realizo con ayuda, ejecutó y verificó el script de la base de datos, creó y compiló el proyecto con sus clases, y administró el repositorio de GitHub.
