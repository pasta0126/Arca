## Context

Decidido por el usuario el 2026-12-18: la Microsoft Store como vía principal en Windows, más la versión portable; en la Store, aviso de versión nueva y botón «Actualitzar»; datos en `%USERPROFILE%\ARCA`; demo con un centro ficticio. Antecedentes en `docs/firma-de-codigo.md` (la Store firma gratis) y en la pregunta abierta de `docs/roadmap.md`, que este cambio resuelve. Restricciones: coste cero, scripts locales sin CI remota, desarrollo en macOS con pruebas puntuales en Windows.

## Goals / Non-Goals

**Goals:**
- Un único binario publicado, empaquetado de dos formas (MSIX y ZIP).
- Que desinstalar desde la Store nunca borre los datos del centro.
- Generar el paquete con un script, sin pasos a mano salvo la subida a Partner Center.

**Non-Goals:**
- Instalador propio, ARM64, otras tiendas y actualización fuera de la Store.

## Decisions

### D1. Canal fijado en la compilación
Una propiedad de MSBuild `ArcaChannel` (`Portable` por defecto, `Store` en la compilación de la Store) genera una constante que Infrastructure expone como `DistributionChannel`. No se detecta en tiempo de ejecución (por ejemplo, preguntando si hay identidad de paquete) porque así las pruebas pueden fijar el canal y el ZIP portable nunca se comporta como la Store. *Alternativa descartada*: detectar la identidad de paquete en ejecución; es más frágil y depende de APIs de Windows que no están en macOS ni en Linux.

### D2. Paquete MSIX de aplicación de escritorio de confianza total
ARCA es una aplicación Avalonia, no UWP: el manifiesto la declara como aplicación de escritorio con la capacidad `runFullTrust`, que la Store admite para aplicaciones de escritorio. Se publica autocontenida `win-x64` con `build/publish.sh` y el script añade el manifiesto y los iconos. La versión del paquete es la de `Directory.Build.props` con un cuarto número a cero (`1.4.2` → `1.4.2.0`), como exige la Store. La Store tampoco admite que el primer número sea 0, así que la primera versión publicada es la `1.0.0`; el sufijo `-dev` se quita al preparar la publicación.

### D3. Generación del paquete
`build/package-store.sh` genera `artifacts/ARCA-<versión>-store.msix` sin firmar, que es lo que se sube a la Store (la Store lo firma). Para instalarlo en local antes de subirlo, se firma con el certificado autofirmado de `build/sign-local.sh`. **Verificado el 2026-12-19**: `makemsix` del proyecto de código abierto `msix-packaging` de Microsoft (MIT), compilado con `./makemac.sh --pack --skip-samples --skip-tests -arch arm64` (necesita CMake 3), empaqueta desde macOS la publicación `win-x64` (77 MB) y al desempaquetar los ficheros coinciden. Falta instalar el paquete en un Windows (tarea 3.5). Alternativa si fallara: `makeappx` del Windows SDK, gratuito.

### D4. Datos fuera del paquete
En un MSIX las escrituras en `LocalApplicationData` se redirigen a la carpeta privada del paquete, que se borra al desinstalar. La base, el fichero de claves, las copias de seguridad automáticas y los ajustes locales que deban sobrevivir van a `%USERPROFILE%\ARCA` (D12 de `configuracio-inicial`). El registro técnico puede quedarse en la carpeta del paquete, porque perderlo al desinstalar no daña nada. El fichero de ajustes locales va también en `%USERPROFILE%\ARCA`, junto a la base. Si el centro eligió otra carpeta y reinstala, la primera ejecución la vuelve a pedir y, al elegirla, encuentra la base existente (`primera-execucio`). Una prueba fija que ninguna ruta de datos de la compilación de la Store cae dentro de `LocalApplicationData`.

### D5. Identidad del paquete fuera del código
El nombre de identidad, el editor (`CN=…`) y el nombre visible los asigna Partner Center al reservar el nombre. Van en `build/store.props`, no en el código. No son secretos, pero sin ellos el paquete no se puede subir. La marca «ARCA» (`TRADEMARK.md`) ya estaba cogida en la Store, así que el 2026-12-19 se reservó el nombre completo, **«ARCA - Administració de Recursos, Claus i Armariets»** (decisión del usuario; *alternativa descartada*: «ARCA Taquilles», más corto y también libre). Dentro de la aplicación y en el menú Inicio el nombre sigue siendo «ARCA». La reserva caduca si no se envía la aplicación en tres meses (hacia el 2027-03-19).

### D6. Ficha y requisitos de la Store
- Política de privacidad en GitHub Pages del repositorio (`docs/privacitat.md` publicado), en catalán y castellano.
- Ficha en catalán, con la descripción, capturas de la demo (centro ficticio) y las notas de versión.
- Clasificación por edades con el cuestionario IARC: aplicación de gestión, sin contenido para usuarios finales menores.
- Pruebas antes de publicar: un vuelo privado (*package flight*) para un grupo reducido.

### D7. La versión portable sigue igual
El ZIP portable sigue saliendo de `build/package.sh win-x64` con el marcador `arca.portable` y la carpeta de datos junto al programa. Se ofrece en las publicaciones de GitHub como alternativa a la Store.

### D8. Alcance de la primera publicación
Decidido por el usuario el 2026-12-19: la `1.0.0` sale **sin** la demo, el asistente de primera configuración ni el aviso de versión nueva; `configuracio-inicial` y `registre-i-actualitzacions` llegan en actualizaciones posteriores. La ficha solo anuncia lo que la aplicación ya hace. La publicación queda retenida hasta pulsar *Publish now*, aunque pase la certificación. *Alternativa descartada*: esperar a tener los tres.

## Risks / Trade-offs

- **La Store está bloqueada en los equipos del centro** (habitual en equipos gestionados) → versión portable como alternativa (D7); se pregunta a los conserjes.
- **Certificación rechazada** (`runFullTrust`, política de privacidad, contenido) → documentar los motivos en `docs/distribucion-store.md` y corregir; la versión portable no se ve afectada.
- **El paquete hecho desde macOS no se instala o no pasa la certificación** → empaquetar en el Windows en el que ya se hacen las pruebas (D3).
- **La Store actualiza sola** → ver D13 de `registre-i-actualitzacions`: migraciones con copia previa verificada.
- **Tiempos de certificación** (horas o días) → una versión crítica tarda más en llegar; el aviso solo aparece cuando la Store la publica.

## Migration Plan

Nada que migrar: aún no hay instalaciones de la Store. Quien use la portable y pase a la Store copia la carpeta de datos en `%USERPROFILE%\ARCA` o restaura una copia desde la primera ejecución.

## Open Questions

- Qué hacer con «Claus i incidències» e «Informes», que hoy solo muestran que aún no están disponibles: ocultarlas hasta que existan o publicar así.
- Si la certificación acepta «ARCA» como nombre corto en el menú Inicio, distinto del reservado; si no, se usa el completo en los dos sitios.
