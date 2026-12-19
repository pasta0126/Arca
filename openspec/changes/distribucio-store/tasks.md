## 1. Comprobaciones previas

- [x] 1.1 Comprobar si `makemsix` (msix-packaging, MIT) empaqueta desde macOS; si no, preparar el script para Windows con `makeappx` (D3)
- [x] 1.2 Alta como desarrollador particular en Partner Center y reserva del nombre (D5) (persona responsable)
- [x] 1.3 Anotar el resultado en `design.md` y en `docs/distribucion-store.md`

## 2. Canal de la compilación

- [x] 2.1 Propiedad `ArcaChannel` (Portable por defecto, Store) y `DistributionChannel` en Infrastructure (D1)
- [x] 2.2 Rutas de datos de la compilación de la Store en `%USERPROFILE%\ARCA` y registro técnico en la carpeta local (D4)
- [x] 2.3 Pruebas: canal según la compilación, ninguna ruta de datos de la Store dentro de `LocalApplicationData` y la portable sin cambios

## 3. Paquete MSIX

- [x] 3.1 `Package.appxmanifest` de escritorio con `runFullTrust`, identidad tomada de `build/store.props` y versión `x.y.z.0` (D2, D5)
- [x] 3.2 Iconos de los tamaños que pide la Store generados desde `assets/icon` con `build/icons.sh`
- [x] 3.3 `build/package-store.sh`: publicación `win-x64` con canal Store, manifiesto, iconos y `artifacts/ARCA-<versión>-store.msix` sin firmar
- [ ] 3.4 Firma local opcional con `build/sign-local.sh` para instalar de prueba
- [ ] 3.5 Prueba manual en Windows: instalar, arrancar, primera ejecución con `%USERPROFILE%\ARCA`, desinstalar, reinstalar y encontrar los datos

## 4. Publicación

- [ ] 4.1 Política de privacidad en `docs/privacitat.md`, publicada en GitHub Pages
- [ ] 4.2 Ficha en catalán, capturas con la demo del centro ficticio y cuestionario de edades (D6)
- [ ] 4.3 Vuelo privado (*package flight*) y prueba de la actualización con dos versiones seguidas (con `registre-i-actualitzacions`, tarea 3b.6)
- [ ] 4.4 `docs/distribucion-store.md`: cómo generar, probar, subir y publicar, y qué hacer si la certificación falla

## 5. Documentación transversal

- [ ] 5.1 Actualizar `docs/stack.md` (scripts y verificación del paquete de la Store); `config.yaml`, `firma-de-codigo.md`, `roadmap.md` y los riesgos P15-P17 ya se actualizaron al redactar
- [ ] 5.2 Revisar los riesgos P8 y P15-P17 de `docs/riesgos.md` con lo aprendido al publicar
