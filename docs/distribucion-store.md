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

## Pendiente

Política de privacidad, ficha y capturas, cuestionario de edades, vuelo privado y qué hacer si falla la certificación (grupo 4 del cambio).
