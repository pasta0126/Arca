## Purpose

Definir qué ocurre al arrancar ARCA por primera vez en un equipo, antes de que exista la base de datos: dónde se guardan los datos y si se empieza de cero, desde una copia de seguridad o con datos de demo.

## ADDED Requirements

### Requirement: Detección de primera ejecución
El sistema SHALL detectar que no existe una base de datos en la ubicación configurada y SHALL mostrar entonces la pantalla de primera ejecución en lugar de crear una base vacía en silencio.

#### Scenario: Instalación nueva
- **WHEN** el usuario abre ARCA por primera vez y no existe la base de datos
- **THEN** ve la pantalla de primera ejecución con las opciones de empezar de cero, restaurar una copia o probar con datos de demo

#### Scenario: Base de datos existente
- **WHEN** existe la base de datos en la ubicación configurada
- **THEN** el sistema arranca con normalidad sin mostrar la primera ejecución

#### Scenario: Base de datos dañada
- **WHEN** el fichero existe pero está dañado
- **THEN** el sistema aplica el tratamiento de fichero dañado y no muestra la primera ejecución

### Requirement: Carpeta de datos visible y modificable
El sistema SHALL mostrar en la primera ejecución la carpeta de datos propuesta, SHALL permitir elegir otra antes de crear nada y SHALL comprobar que admite escritura.

#### Scenario: Ubicación propuesta
- **WHEN** el usuario abre la primera ejecución
- **THEN** ve la carpeta de datos por defecto del sistema operativo

#### Scenario: Carpeta por defecto en Windows
- **WHEN** el usuario abre la primera ejecución en Windows con la versión instalada
- **THEN** la carpeta propuesta es `ARCA` dentro de su carpeta personal, y no una carpeta que Windows borre al desinstalar la aplicación ni una que OneDrive respalde de serie

#### Scenario: Base en la ubicación anterior
- **WHEN** existe una base de datos de ARCA en la carpeta por defecto de versiones anteriores
- **THEN** el sistema la usa y no muestra la primera ejecución

#### Scenario: Desinstalar conserva los datos
- **WHEN** el usuario desinstala ARCA y la vuelve a instalar en Windows
- **THEN** la base de datos sigue en la carpeta de datos y la aplicación arranca con ella

#### Scenario: Elegir otra carpeta
- **WHEN** el usuario elige otra carpeta con permisos
- **THEN** se guarda como ruta configurada y se usa para crear la base de datos

#### Scenario: Carpeta sin permisos
- **WHEN** el usuario elige una carpeta que no admite escritura
- **THEN** el sistema lo rechaza con un mensaje comprensible y no crea nada

#### Scenario: Ya existe una base de datos en esa carpeta
- **WHEN** el usuario elige una carpeta que ya contiene una base de datos de ARCA
- **THEN** el sistema pregunta si usarla y, si la elige, arranca con ella sin crear otra

### Requirement: Empezar de cero
El sistema SHALL, cuando el usuario elige empezar de cero, pedirle la contraseña del centro y mostrarle la clave de recuperación según `acces-i-xifrat`, crear después la base de datos aplicando todas las migraciones y continuar con el asistente de configuración.

#### Scenario: Base de datos nueva
- **WHEN** el usuario elige empezar de cero, crea la contraseña y confirma la clave de recuperación
- **THEN** se crea la base de datos cifrada y se abre el asistente de configuración en su primer paso pendiente

#### Scenario: Sin contraseña o sin confirmar la clave
- **WHEN** el usuario no completa la contraseña o no confirma la clave de recuperación
- **THEN** el sistema no crea la base de datos y explica qué falta

#### Scenario: Fallo al crear
- **WHEN** falla la creación de la base de datos
- **THEN** el sistema muestra un mensaje claro, no deja un fichero a medias y permite reintentar o elegir otra carpeta

### Requirement: Restaurar una copia en una instalación nueva
El sistema SHALL ofrecer en la primera ejecución restaurar una copia de seguridad con el asistente de restauración, y SHALL arrancar con los datos restaurados, sin repetir los pasos que ya están hechos.

#### Scenario: Restaurar en un equipo nuevo
- **WHEN** el usuario elige restaurar y selecciona una copia válida
- **THEN** la aplicación arranca con los datos de la copia y el asistente de configuración solo muestra los pasos que sigan pendientes

#### Scenario: Contraseña de la copia
- **WHEN** el usuario selecciona una copia protegida
- **THEN** el sistema le pide la contraseña o la clave de recuperación de esa copia y avisa de que pasará a ser la contraseña del centro

#### Scenario: Copia rechazada
- **WHEN** la copia no supera la verificación
- **THEN** el sistema lo indica y permite elegir otra copia o empezar de cero

### Requirement: Probar con datos de demo
El sistema SHALL ofrecer en la primera ejecución probar ARCA con datos de demo, creando una base aparte con datos ficticios de un centro ficticio, sin pedir contraseña y sin crear ni modificar la base real.

#### Scenario: Entrar en la demo
- **WHEN** el usuario elige probar con datos de demo
- **THEN** la aplicación se abre con el centro «Institut de Demostració», dos zonas, 200 alumnos y 190 taquillas, sin pedir contraseña

#### Scenario: Base separada
- **WHEN** el usuario está en modo demo
- **THEN** la base de demo está en su propia subcarpeta y no existe ni se modifica ninguna base real

#### Scenario: Aviso permanente
- **WHEN** el usuario trabaja en modo demo
- **THEN** ve en todo momento un aviso de que está en modo demo con datos ficticios

#### Scenario: Arrancar otro día
- **WHEN** el usuario cierra la aplicación en modo demo y la vuelve a abrir
- **THEN** continúa en modo demo con los cambios que hizo

#### Scenario: Sin envíos en demo
- **WHEN** el usuario está en modo demo
- **THEN** no se ofrece el registro de la instalación ni el aviso por correo

### Requirement: Salir de la demo
El sistema SHALL permitir salir del modo demo en cualquier momento, con confirmación, borrando solo la base de demo y volviendo a la primera ejecución.

#### Scenario: Salir de la demo
- **WHEN** el usuario elige salir de la demo y lo confirma
- **THEN** se borra la base de demo y se muestra la primera ejecución para empezar de cero o restaurar

#### Scenario: Volver a la demo
- **WHEN** el usuario vuelve a elegir la demo después de salir
- **THEN** se crea una base de demo nueva con los datos iniciales

#### Scenario: Cancelar la salida
- **WHEN** el usuario cancela la confirmación
- **THEN** sigue en modo demo sin cambios

### Requirement: Registro opcional de la instalación
El sistema SHALL ofrecer en la primera ejecución el paso de registro opcional de `registre-i-actualitzacions`, con todas sus casillas desactivadas por defecto, y SHALL permitir continuar sin activar nada y sin conexión.

#### Scenario: Continuar sin registro
- **WHEN** el usuario continúa sin marcar ninguna casilla
- **THEN** la aplicación funciona igual y no se envía nada

#### Scenario: Información visible
- **WHEN** el usuario llega a ese paso
- **THEN** ve la lista exacta de los datos que se enviarían si activara cada casilla

### Requirement: Feedback en la primera ejecución
El sistema SHALL explicar cada opción con su consecuencia, informar del resultado y de la ubicación de los datos, y evitar la doble ejecución.

#### Scenario: Doble clic
- **WHEN** el usuario pulsa dos veces empezar de cero
- **THEN** la base de datos se crea una sola vez

#### Scenario: Confirmación de ubicación
- **WHEN** se crea la base de datos
- **THEN** el sistema indica dónde se guardan los datos
