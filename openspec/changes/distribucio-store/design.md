## Context

Decidido por el usuario el 2026-12-18: la Microsoft Store como vía principal en Windows, más la versión portable; en la Store, aviso de versión nueva y botón «Actualitzar»; datos en `Documents\ARCA`; demo con un centro ficticio. Antecedentes en `docs/firma-de-codigo.md` (la Store firma gratis) y en la pregunta abierta de `docs/roadmap.md`, que este cambio resuelve. Restricciones: coste cero, scripts locales sin CI remota, desarrollo en macOS con pruebas puntuales en Windows.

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
ARCA es una aplicación Avalonia, no UWP: el manifiesto la declara como aplicación de escritorio con la capacidad `runFullTrust`, que la Store admite para aplicaciones de escritorio. Se publica autocontenida `win-x64` con `build/publish.sh` y el script añade el manifiesto y los iconos. La versión del paquete es la de `Directory.Build.props` con un cuarto número a cero (`1.4.2` → `1.4.2.0`), como exige la Store.

### D3. Generación del paquete
`build/package-store.sh` genera `artifacts/ARCA-<versión>-store.msix` sin firmar, que es lo que se sube a la Store (la Store lo firma). Para instalarlo en local antes de subirlo, se firma con el certificado autofirmado de `build/sign-local.sh`. **Por verificar en el grupo 1**: si `makemsix` del proyecto de código abierto `msix-packaging` de Microsoft (MIT) empaqueta desde macOS; si no, el script se ejecuta en Windows con `makeappx` del Windows SDK (gratuito). Cualquiera de las dos cumple el coste cero.

### D4. Datos fuera del paquete
En un MSIX las escrituras en `LocalApplicationData` se redirigen a la carpeta privada del paquete, que se borra al desinstalar. La base, el fichero de claves, las copias de seguridad automáticas y los ajustes locales que deban sobrevivir van a `Documents\ARCA` (D12 de `configuracio-inicial`). El registro técnico puede quedarse en la carpeta del paquete, porque perderlo al desinstalar no daña nada. El fichero de ajustes locales va también en `Documents\ARCA`, junto a la base. Si el centro eligió otra carpeta y reinstala, la primera ejecución la vuelve a pedir y, al elegirla, encuentra la base existente (`primera-execucio`). Una prueba fija que ninguna ruta de datos de la compilación de la Store cae dentro de `LocalApplicationData`.

### D5. Identidad del paquete fuera del código
El nombre de identidad, el editor (`CN=…`) y el nombre visible los asigna Partner Center al reservar el nombre. Van en `build/store.props`, no en el código. No son secretos, pero sin ellos el paquete no se puede subir. La marca «ARCA» (`TRADEMARK.md`) se reserva como nombre en la Store; si ya estuviera cogido, se usará «ARCA Taquilles» (riesgo P13).

### D6. Ficha y requisitos de la Store
- Política de privacidad en GitHub Pages del repositorio (`docs/privacitat.md` publicado), en catalán y castellano.
- Ficha en catalán, con la descripción, capturas de la demo (centro ficticio) y las notas de versión.
- Clasificación por edades con el cuestionario IARC: aplicación de gestión, sin contenido para usuarios finales menores.
- Pruebas antes de publicar: un vuelo privado (*package flight*) para un grupo reducido.

### D7. La versión portable sigue igual
El ZIP portable sigue saliendo de `build/package.sh win-x64` con el marcador `arca.portable` y la carpeta de datos junto al programa. Se ofrece en las publicaciones de GitHub como alternativa a la Store.

## Risks / Trade-offs

- **La Store está bloqueada en los equipos del centro** (habitual en equipos gestionados) → versión portable como alternativa (D7); se pregunta a los conserjes.
- **Certificación rechazada** (`runFullTrust`, política de privacidad, contenido) → documentar los motivos en `docs/distribucion-store.md` y corregir; la versión portable no se ve afectada.
- **No se puede empaquetar desde macOS** → empaquetar en el Windows en el que ya se hacen las pruebas (D3).
- **La Store actualiza sola** → ver D13 de `registre-i-actualitzacions`: migraciones con copia previa verificada.
- **Tiempos de certificación** (horas o días) → una versión crítica tarda más en llegar; el aviso solo aparece cuando la Store la publica.

## Migration Plan

Nada que migrar: aún no hay instalaciones de la Store. Quien use la portable y pase a la Store copia la carpeta de datos en `Documents\ARCA` o restaura una copia desde la primera ejecución.

## Open Questions

- Si `makemsix` empaqueta desde macOS (grupo 1).
- Nombre reservado en Partner Center (D5).
