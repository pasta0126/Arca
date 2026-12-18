## ADDED Requirements

### Requirement: Canal de la compilación
El sistema SHALL saber en cada compilación si es la versión de la Microsoft Store o la portable, y SHALL usar ese canal para decidir cómo se comprueban las actualizaciones y dónde se guardan los datos.

#### Scenario: Compilación de la Store
- **WHEN** se genera la compilación de la Store
- **THEN** la aplicación se identifica como canal Store y comprueba las actualizaciones con la Store

#### Scenario: Compilación portable
- **WHEN** se genera el paquete portable
- **THEN** la aplicación se identifica como canal portable y nunca usa la API de la Store

### Requirement: Paquete MSIX para la Store
El sistema SHALL generarse como paquete MSIX de aplicación de escritorio con un script de `build/`, a partir de la misma publicación `win-x64` que la versión portable, con el icono de la aplicación y sin firmar para la subida a la Store.

#### Scenario: Generar el paquete
- **WHEN** se ejecuta el script del paquete de la Store
- **THEN** se obtiene `ARCA-<versión>-store.msix` en `artifacts/` con el icono de la aplicación

#### Scenario: Instalación de prueba
- **WHEN** se firma el paquete con el certificado local y se instala en un Windows
- **THEN** ARCA aparece en el menú Inicio con su icono y arranca

### Requirement: Versión del paquete
El sistema SHALL tomar la versión del paquete de la única fuente de versión, añadiendo un cuarto número a cero.

#### Scenario: Versión del paquete
- **WHEN** la versión de la aplicación es 1.4.2
- **THEN** el paquete tiene la versión 1.4.2.0 y la cabecera de la aplicación muestra 1.4.2

### Requirement: Los datos sobreviven a desinstalar
El sistema SHALL guardar, en la versión de la Store, la base de datos, su fichero de claves, las copias automáticas y los ajustes que deban conservarse fuera de cualquier carpeta que Windows borre al desinstalar el paquete.

#### Scenario: Desinstalar y reinstalar
- **WHEN** el usuario desinstala ARCA desde la Store y la vuelve a instalar
- **THEN** la aplicación encuentra la base de datos del centro y pide la contraseña sin pasar por la primera ejecución

#### Scenario: Ninguna ruta dentro del paquete
- **WHEN** se calculan las rutas de datos de la versión de la Store
- **THEN** ninguna está dentro de la carpeta de datos locales de la aplicación, que se redirige al paquete

### Requirement: Versión portable como alternativa
El sistema SHALL seguir distribuyéndose como paquete portable de Windows, con sus datos junto al programa, para los equipos que no puedan usar la Store.

#### Scenario: Equipo con la Store bloqueada
- **WHEN** un centro no puede instalar desde la Store
- **THEN** puede usar la versión portable con las mismas funciones, salvo la actualización por la Store

### Requirement: Requisitos de publicación
El sistema SHALL publicarse con una ficha en catalán, una política de privacidad pública que indique que no se envían datos de alumnos y que el registro es opcional, y capturas tomadas con los datos de demo del centro ficticio.

#### Scenario: Política de privacidad
- **WHEN** se prepara la ficha de la Store
- **THEN** la ficha enlaza a una política de privacidad pública y gratuita, coherente con `docs/registro-de-instalaciones.md`

#### Scenario: Capturas sin datos reales
- **WHEN** se toman las capturas de la ficha
- **THEN** solo muestran los datos de demo del centro ficticio
