## Why

Los conserjes no deberían tener que descomprimir un ZIP ni autorizar un ejecutable sin firmar para instalar ARCA. La Microsoft Store instala sin permisos de administrador, firma el paquete gratis (sin aviso de SmartScreen, riesgo P8) y gestiona las versiones nuevas. El usuario ha decidido distribuir ARCA por la Store como vía principal en Windows, manteniendo la versión portable para los equipos que tengan la Store bloqueada.

## What Changes

- **Canal de la compilación**: cada compilación sabe si es la de la Store o la portable, y de eso dependen el canal de actualización (`registre-i-actualitzacions`) y la carpeta de datos (`configuracio-inicial`).
- **Paquete MSIX** para la Store, generado con un script de `build/` a partir de la misma publicación `win-x64` que la versión portable, con el icono de `assets/icon` y la versión de `Directory.Build.props`.
- **Datos fuera del paquete**: la compilación de la Store nunca guarda la base ni las copias dentro de la carpeta del paquete, que Windows borra al desinstalar.
- **Versión portable** sin cambios: sigue siendo el ZIP de `build/package.sh win-x64`.
- **Ficha de la Store**: nombre, descripción y capturas en catalán, política de privacidad publicada gratis, clasificación por edades y notas de versión. Alta como desarrollador particular (gratis).
- Se resuelve la pregunta abierta del roadmap sobre la Store: se ofrece, con la portable como alternativa.

## Capabilities

### New Capabilities
- `distribucio-store`: canal de la compilación, paquete MSIX, versión del paquete, datos fuera del paquete, coexistencia con la versión portable y requisitos de publicación.

### Modified Capabilities

<!-- Ninguna en las specs vigentes. Los cambios de carpeta de datos y de actualización van en `configuracio-inicial` y `registre-i-actualitzacions`, aún sin implementar. -->

## Fuera de alcance

- Instalador de Inno Setup: sigue diferido; la Store lo hace innecesario por ahora.
- Paquetes de la Store para ARM64 (Windows en ARM ejecuta la versión x64 con emulación), Linux y macOS.
- Actualizaciones automáticas fuera de la Store.
- Pantallas: el aviso de versión es de `registre-i-actualitzacions` y la primera ejecución, de `configuracio-inicial`.

## Impacto

- **Código**: constante de canal en la compilación, manifiesto del paquete (`Package.appxmanifest`), recursos de icono de los tamaños que pide la Store, script `build/package-store.sh` y documentación en `docs/distribucion-store.md`.
- **Datos personales (RGPD)**: el paquete no cambia qué sale del equipo. La ficha de la Store exige una política de privacidad pública, que dirá que ARCA no envía datos de alumnos y que el registro es opcional.
- **Coste**: cero. Registro de particular gratuito, firma de la Store gratuita y política de privacidad en GitHub Pages del repositorio público.
- **Depende de**: `versio-visible` e `icona-d-aplicacio` (ya implementados), `configuracio-inicial` (carpeta de datos) y `registre-i-actualitzacions` (canal de actualización).
