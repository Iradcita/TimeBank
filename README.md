# TimeBank | Banco de Tiempo Comunitario

Prototipo en C# Windows Forms + SQL Server para la práctica final de Programación V.
Los usuarios intercambian servicios usando **horas** como moneda: quien enseña una hora gana una hora y quien la recibe la paga.

## Cómo ejecutarlo

1. Abrir `TimeBank/BaseDatos/TimeBankDB.sql` en SQL Server Management Studio y ejecutarlo completo (F5).
   Crea la base `TimeBankDB` con datos de prueba (si ya existía, la reinicia).
2. Revisar `TimeBank/configuracion.json`. Por defecto usa `Server=localhost`; si su SQL Server es Express, cambie a `Server=localhost\\SQLEXPRESS`.
3. Abrir `TimeBank.sln` en Visual Studio y presionar F5 (.NET 8).

## Usuarios de prueba

| Rol | Correo | Contraseña |
|---|---|---|
| Administrador | admin@timebank.com | Admin123* |
| Usuario | maria@correo.com | Clave123* |
| Usuario | carlos@correo.com | Clave123* |
| Usuario | ana@correo.com | Clave123* |
| Usuario | sebastian@correo.com | Clave123* |

## Estructura (separación en capas)

```
TimeBank/
├── Presentacion/   10 formularios (FrmLogin ... FrmReportes), FormBase, TarjetaIndicador y GraficoBarras
├── Negocio/        reglas, validaciones, seguridad, sesión y bitácora
├── Datos/          DAO con ADO.NET (DAOBase + un DAO por tabla)
├── DTO/            objetos que viajan entre capas
└── BaseDatos/      script SQL
```

## Requisitos de la práctica y dónde se cumplen

| Requisito | Dónde |
|---|---|
| Interfaz Windows Forms | 10 pantallas de `Presentacion/`, según el boceto |
| Clases, objetos, propiedades y métodos | DTO, DAO y clases de negocio |
| Encapsulamiento | `ServicioDTO.Horas` y `ValoracionDTO.Puntaje` validan en el `set`; `Sesion.Usuario` tiene `private set`; `UsuarioDTO.Disponible` es de solo lectura |
| Herencia | `FormBase` (todas las pantallas), `DAOBase` (todos los DAO) |
| Listas y LINQ | Recomendaciones (`ServicioNegocio.Recomendar`), filtros del explorador, billetera, actividad mensual, indicadores del reporte y agrupación por categoría |
| MSSQL con ADO.NET | `Datos/` con `SqlConnection`, `SqlCommand`, `SqlDataReader` y `SqlTransaction` |
| CRUD | Mis servicios (crear, consultar, editar, eliminar o desactivar) y categorías (administrador) |
| DAO / DTO | Carpetas `Datos/` y `DTO/` |
| try-catch-finally | `FormBase.Ejecutar` y `DAOBase.EnTransaccion` |

## Seguridad

| Medida | Cómo se aplica |
|---|---|
| Autenticación | Inicio de sesión con correo y contraseña (`UsuarioNegocio.IniciarSesion`) |
| Autorización | Cada rol abre un menú distinto y las acciones de administración se validan otra vez en la capa de negocio (`Sesion.ExigirAdmin`) |
| Protección de contraseñas | PBKDF2-SHA256 con sal aleatoria por usuario (`Seguridad.cs`); no se guardan en texto plano |
| Protección de la base de datos | Todas las consultas usan parámetros (`@correo`, `@id`...), nunca texto concatenado |
| Validación de datos | `Validador.cs` (obligatorios, longitudes, correo, teléfono, contraseña, caracteres `< >`), controles con `MaxLength`, `NumericUpDown` y listas desplegables |
| Bloqueo por intentos | La cuenta se bloquea tras 5 contraseñas incorrectas; solo el administrador la desbloquea |
| Bitácora | Tabla `Bitacora` con fecha, usuario, acción y resultado (incluye errores técnicos) |
| Integridad del saldo | Transacciones SQL y restricciones `CHECK` impiden saldos negativos y pagos duplicados |

### Tres riesgos y cómo se mitigan

1. **Inyección SQL** (por ejemplo, escribir `' OR 1=1 --` en el correo): se mitiga con consultas parametrizadas en todos los DAO.
2. **Robo de contraseñas o adivinarlas por fuerza bruta**: se mitiga con hash PBKDF2 con sal, un mensaje genérico ("Correo o contraseña incorrectos") y el bloqueo tras 5 intentos.
3. **Fraude o errores en el saldo** (gastar horas que no se tienen, cobrar dos veces): las horas se reservan al aceptar, se transfieren en una sola transacción cuando ambas partes confirman, y la base tiene `CHECK (Saldo >= 0 AND Reservado <= Saldo)` y un índice único por movimiento.

## Funcionalidades complementarias

- Dashboard con gráficos (menú principal y reportes)
- Generación de reportes con filtro por fechas
- Exportación a Excel (.xlsx)
- Lectura y escritura de JSON (configuración y exportación del reporte)
- Registro de operaciones importantes (bitácora)

## Guion sugerido para la demostración

1. Entrar como **María**: el explorador recomienda primero "Clases de cocina" (100 %). "Clases de programación" no se puede solicitar por saldo insuficiente (3 h, María tiene 2 h).
2. María solicita "Soporte informático" a Carlos.
3. Entrar como **Carlos**: en Solicitudes > Recibidas, aceptar (se reserva 1 h de María) y confirmar.
4. Volver con **María**: en Enviadas, confirmar. El intercambio queda completado y la hora pasa a Carlos (se ve en Billetera).
5. María valora el servicio en Valoraciones.
6. Escribir mal la contraseña de Ana 5 veces para mostrar el bloqueo.
7. Entrar como **admin**: desbloquear a Ana, revisar la bitácora, abrir Reportes y exportar a Excel o JSON.

## Limitaciones del prototipo

- Las horas son enteras (de 1 a 8 por servicio) y no hay pagos con dinero real.
- No hay chat ni notificaciones; los avisos se ven en el menú principal y en Solicitudes.
- La compatibilidad usa reglas simples (palabras de los intereses, horario, reputación y saldo).
- Aplicación de escritorio para un solo equipo, con SQL Server local.
