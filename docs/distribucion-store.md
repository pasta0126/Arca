# Distribución en la Microsoft Store

Cómo se genera y se publica el paquete de la Store (cambio `distribucio-store`). La versión portable no cambia: `build/package.sh win-x64`.

## Estado (2026-12-19)

- Nombre reservado en Partner Center: **ARCA - Administració de Recursos, Claus i Armariets**. «ARCA» a secas estaba cogido. Hay que enviar la aplicación antes de tres meses (hacia el 2027-03-19) o se pierde la reserva.
- Identidad del paquete en `build/store.props`. No es secreta.
- El paquete se genera y se puede desempaquetar en macOS. **Sin probar todavía en un Windows.**

## Generar el paquete (macOS)

1. Una sola vez: `build/makemsix.sh` (compila la herramienta libre de Microsoft en `artifacts/tools`; tarda uno o dos minutos).
2. `build/package-store.sh`
3. Resultado: `artifacts/ARCA-<versión>-store.msix`, sin firmar. La Store lo firma.

## Antes de subirlo

1. Quitar el sufijo `-dev` de `<Version>` en `Directory.Build.props`. La Store no admite versiones que empiecen por 0 y cada envío necesita un número mayor que el anterior.
2. `build/test.sh` en verde y paquete generado de nuevo.
3. Instalarlo firmado en un Windows de prueba. El editor del certificado tiene que ser el `StorePublisher` de `build/store.props`; el de `build/sign-local.sh` usa otro y aún no sirve para esto (tarea 3.4).
4. Comprobar: menú Inicio, arranque, datos en `%USERPROFILE%\ARCA`, desinstalar, reinstalar y encontrar los datos.

## Borrador en Partner Center (2026-12-19)

Las seis secciones están completas. **No se ha enviado a certificación.**

| Sección | Valor |
|---|---|
| Precio | Gratis, todos los mercados, visible para todo el mundo |
| Propiedades | Categoría *Productivity*, política en <https://pasta0126.github.io/Arca/privacitat/>, web y soporte en GitHub |
| Declaraciones | Desmarcada la copia automática de datos a OneDrive: Microsoft la trae marcada y va contra la regla de no sacar datos del equipo |
| Edades | 3+ / todos los públicos (IARC) |
| Opciones | `runFullTrust` justificado (el campo admite unos 500 caracteres). No se publica hasta pulsar *Publish now* |
| Ficha | Catalán, con capturas del centro ficticio «Institut de Demostració» |

La política publicada es una copia de `docs/privacitat.md` en la rama `gh-pages`: si cambia una, hay que cambiar la otra.

## Alcance de la primera versión

Se publica **sin demo, sin asistente y sin aviso de versión nueva**; llegarán en actualizaciones. La ficha dice también que aún no hay seguimiento de llaves, informes ni importación de alumnos.

**Por decidir antes de enviar**: «Claus i incidències» e «Informes» están en el menú, pero solo muestran «Aquesta secció encara no és disponible en aquesta versió». Puede contar como aplicación incompleta en la certificación.

## Pendiente

1. Decidir qué se hace con las dos secciones vacías.
2. Paquete definitivo sin `-dev`, que sustituye al `1.0.0-dev` del borrador.
3. Prueba en Windows (tareas 3.4 y 3.5).
4. Envío a certificación, y anotar aquí qué hacer si falla.
