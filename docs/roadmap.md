# Roadmap de cambios OpenSpec

Orden de trabajo previsto. Cada cambio vive en `openspec/changes/<nombre>/` (proposal, design, specs, tasks).
Estado: **redactado** (specs listas para revisar), **pendiente** (sin redactar) o **bloqueado** (falta una decisión).

| # | Cambio | Contenido | Estado |
|---|---|---|---|
| 1 | `arquitectura-base` | Capas .NET, EF Core + SQLite cifrado (SQLCipher 4), migraciones, i18n, distribución, contrato de feedback, arranque y registro | redactado |
| 2 | `taquilles-i-zones` | Zonas, taquillas, estados derivados, altas por rangos e individual, historial | redactado |
| 3 | `alumnes-i-assignacions` | Curso escolar (año académico), alumno persistente con matrícula por curso, catálogo de niveles y grupos, asignación 1 a 1, importación ODS (correo como identificador único) con revisión, baja y cambio de taquilla, reasignar y liberar al averiarse | redactado |
| 4 | `pagaments` | Importes por curso, cargos con estados (pendiente, pagado, exento, condonado, anulado), fianza única por estancia y devolución, deuda arrastrada o condonada, morosos | redactado |
| 5 | `claus` | Estado de la llave por asignación, entrega, devolución individual y masiva, pérdida con reposición y copia, disponibilidad de la llave de la taquilla | redactado |
| 6 | `incidencies` | Taquilla fuera de servicio (averiada o en mantenimiento) con motivo de una lista y nota, una incidencia abierta por taquilla, reparar, historial y lista | redactado |
| 7 | `manteniment` | Operaciones en bloque sobre incidencias: poner un grupo de taquillas en mantenimiento o averiadas y repararlas de una vez, con motivo y nota opcional | redactado |
| 8 | `cursos-i-historial` | Cierre de curso guiado con liberación masiva de taquillas y devolución masiva de llaves, apertura del curso siguiente, conservación y anonimización. La actualización de alumnos (niveles, grupos, bajas de finalistas, repetidores) se hace con la conciliación de la importación anual, definida en `alumnes-i-assignacions` | redactado |
| 9 | `informes-csv` | Morosos, taquillas libres y averiadas, asignaciones, resumen de cobros (solo CSV) | redactado |
| 10 | `copies-de-seguretat` | Copia y restauración manuales | implementado y archivado (`2026-09-30-copies-de-seguretat`) |
| 11 | `registre-i-actualitzacions` | Registro opcional de la instalación y aviso de versión nueva (software libre y gratuito, sin licencias) | redactado |
| 12 | `configuracio-inicial` | Asistente guiado de primera configuración | redactado |
| 13 | `ux-fonaments` | Sistema de diseño: adaptabilidad, colapsables, arrastrar y soltar, menús, componentes de feedback | redactado |
| 14 | `ui-shell` | Navegación, búsqueda global, pantalla principal, tema e identidad del centro | implementado y archivado (`2026-09-29-ui-shell`); el mapa pasó a Taquillas y Inicio a un resumen mínimo con `ui-llistats-i-detall` |
| 15 | `pantalles-de-domini` | Pantallas de dominio (curso e importes, zonas, taquillas, alumnos, cargos, y después el resto), solo las del hito 1 (Curso, Taquillas, Alumnos, Cobros); sin maquetas, interfaz decidida en las specs y a iterar | implementado y archivado (`2026-09-29-pantalles-de-domini`) |
| 16 | `acces-i-xifrat` | Contraseña compartida del centro, clave de recuperación obligatoria, fichero de claves y copias (sustituye la clave interna de `arquitectura-base`) | redactado; va con `arquitectura-base` |
| 17 | `ui-llistats-i-detall` | Patrón común de lista y detalle, ficha del alumno en una columna, sección Cobros retirada, mapa dentro de Taquillas e Inicio mínimo | implementado y archivado (`2026-09-30-ui-llistats-i-detall`) |
| 18 | `filtres-i-targetes` | Inicio como panel de tarjetas: filtros guardados y personalizables con recuento, tarjetas de serie, crear desde una pantalla filtrada o desde Inicio | implementado |
| 19 | `icona-d-aplicacio` | Icono sencillo y provisional de la aplicación, sustituible con un fichero y un script | implementado y archivado (`2026-09-30-icona-d-aplicacio`) |
| 21 | `distribucio-store` | Paquete MSIX para la Microsoft Store (vía principal en Windows) con la portable como alternativa, canal de la compilación, datos fuera del paquete y ficha. Con él se actualizan `configuracio-inicial` (demo, identidad, `%USERPROFILE%\ARCA`) y `registre-i-actualitzacions` (canal Store con «Actualitzar») | redactado (2026-12-18) |
| 20 | `versio-visible` | Número de versión `x.y.z` en pequeño junto al título y en Ajustes | implementado y archivado (`2026-09-30-versio-visible`) |

## Fuera de este repositorio
- Servidor de registro y avisos de versión: otro proyecto. Aquí solo el cliente y su contrato público (`docs/registro-de-instalaciones.md`).

## Decisiones abiertas
- Pantalla principal: el mapa está en Taquillas e Inicio es un panel de tarjetas de filtros guardados (`filtres-i-targetes`); validar con los conserjes.
- Alojamiento, dominio y correos del servidor de registro.

## Backlog v2 o posterior (fuera de v1)
- Tareas de mantenimiento programadas, recurrentes o anuales, recordatorios y avisos al abrir la aplicación.
- Revisión general de fin de curso como proceso de la aplicación.
- Idiomas castellano e inglés con selector.
- Niveles distintos de ESO y Bachillerato (FP y otros).
- Firma y notarización en macOS; paquetes nativos de Linux y macOS.

## Próxima sesión
Fase de especificación cerrada: 16 cambios redactados y validados (`openspec validate --all --strict`); el repaso de coherencia está hecho. Pendiente, por este orden:
1. Spike técnico (punto 1 de `docs/preparacion-desarrollo.md`) en rama descartable `spike/tecnico` (D2 decidido).
2. Esqueleto de solución (punto 3) y empezar a implementar con `/opsx:apply`, cambio a cambio, siguiendo `docs/hito-1.md`.
3. Definir: carga inicial de asignaciones y pagos existentes, presupuestos de rendimiento, guía de sesión con los conserjes y ficha de datos personales.

## Por consultar con los conserjes
- Zonas y taquillas reales (zonas, numeración, rangos, averiadas, reservas, llaves, asignaciones y pagos actuales, formato en que lo tienen). Se crean una vez y luego se modifican a mano; preguntas en `docs/datos-de-ejemplo.md`.
- Política de conservación de datos de cursos cerrados (cuántos cursos, si se automatiza). Hasta entonces es manual y por curso (`cursos-i-historial`).
- Informes adicionales y sus columnas (`informes-csv` solo incluye seis; el catálogo es ampliable).
- Si echan en falta un recordatorio o la fecha de la última copia (`copies-de-seguretat` no los tiene).
- ¿Los ordenadores del centro tienen habilitada la **Microsoft Store**? **Decidido (2026-12-18)**: ARCA se distribuye por la Store y como portable (`distribucio-store`); la respuesta decide qué versión se instala en cada centro.

## Pendiente de recibir
- Decidir dónde se aloja el servidor de registro y desde qué dominio se envían los correos.
- Valoración RGPD con la dirección del centro (correo como identificador, conservación).
- Validación de la pantalla principal con los conserjes.
