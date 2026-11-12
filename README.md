# Gear Mission — Global Game Jam 2018

Juego hecho en 48 horas en la **Global Game Jam 2018** (26–28 de enero de 2018), en la sede **Game Jam ODB** de Córdoba (Casa de la Juventud). El tema de aquel año era *Transmission*.

> A car running free for an infinite world. Put marches to escape from this planet.
> — descripción de la ficha original en globalgamejam.org

Un coche recorre una carretera sin fin. Cada objeto de tipo `Buffer` que recoge le sube una marcha (cinco coches distintos, cada uno más rápido) hasta convertirse en un cohete y escapar del planeta. Chocar con un obstáculo baja una marcha; el *power-up* lo transforma durante cinco segundos en un *monster truck*, el más rápido de todos. (Descrito a partir de `Assets/Scripts/Cube.cs`.)

![Portada](Assets/Images/portada%20gear%20mission.png)

## Estado de este repositorio

Es una **restauración hecha en noviembre de 2026**, no el proyecto original completo.

- El proyecto final que se subió a la jam (`Gear Mission Full.zip`) y el ejecutable (`gear mission.zip`) **no se conservan**. Estaban en el archivo de la Global Game Jam, que ya no es público.
- Lo que hay aquí se ha reconstruido a partir de tres restos guardados por uno de los miembros del equipo: unas carpetas sueltas de `Assets` y dos exportaciones `.unitypackage`.
- Los ficheros `.meta` y sus GUID son los originales, así que las referencias entre escenas, prefabs, materiales y scripts se mantienen. Comprobado: solo quedan dos referencias rotas, en `Assets/Images/Materials/start.mat` y `quit.mat`, que apuntan a texturas que ya no existían en las exportaciones.
- **No se ha abierto en Unity** tras la restauración. No se sabe si compila ni si se puede jugar.

### Historial

Cada resto es un commit, con la fecha de autor del fichero original:

| Commit | Origen | Fecha original |
| :-- | :-- | :-- |
| Instantánea 1 | Carpetas sueltas de `Assets` | 27-01-2018, tarde |
| Instantánea 2 | `Juank.unitypackage` | 27-01-2018 20:50 |
| Instantánea 3 | `Scenes.unitypackage` (parcial, superpuesto al anterior) | 28-01-2018 13:25 |
| Restauración | Este README, `ProjectSettings/` y `extras/` | 2026 |

### Qué es reconstruido y no original

- `ProjectSettings/` no se conservaba. Se han escrito a mano tres ficheros mínimos:
  - `TagManager.asset`: las etiquetas `PowerUp`, `Obstacle` y `Buffer`, que son las que usan las escenas y los prefabs.
  - `EditorBuildSettings.asset`: el orden de escenas **deducido** de las llamadas `Application.LoadLevel(n)` de los scripts (0 `StartVideo`, 1 `MainMenu`, 2 `Game`, 3 `GameOver`, 4 `EndVideo`). La posición de `GameOver` y la de `Dificulty` (última) son una suposición: ningún script las carga por índice.
  - `ProjectVersion.txt`: `2017.3.0f3` es una **estimación** a partir del formato de los `.meta` (enero de 2018). El resto de ajustes los regenera Unity con valores por defecto.
- `extras/Cube.variante-2018-01-28.cs` es una versión posterior de `Cube.cs` (28-01-2018 14:27) que estaba suelta. Añade el contador de engranajes (`gearCount`) y un multiplicador `offset`. No se ha puesto en `Assets` porque las escenas conservadas no tienen valor para `offset` y el coche se quedaría parado.

## Contenido

| Carpeta | Qué hay |
| :-- | :-- |
| `Assets/Scenes` | `StartVideo`, `MainMenu`, `Dificulty`, `Game`, `GameOver`, `EndVideo` |
| `Assets/Scripts` | 11 scripts C#. La lógica del jugador está en `Cube.cs` |
| `Assets/Models` | Modelos FBX: cinco coches, coche «S», cohete, tres enemigos, alpaca, oso, valla, carretera y *power-up* |
| `Assets/Prefab` | `Player`, `Obstacle`, `PowerUp` |
| `Assets/Images` | Portada, botones del menú, pantalla de selección de nivel (con su PSD) y cinemáticas en vídeo |
| `Assets/Sounds` | Música del menú y efectos, con sus proyectos de LMMS |

La escena `Game` conservada es un prototipo con cubos y cápsulas como obstáculos; no es el nivel final que se entregó.

## Equipo

Según la ficha del juego en globalgamejam.org (nombres de usuario): czazuaga, DarkesstIowa666, juank, Mario Gonzalez Escribano y miguelangelmorenoexposito.

## Enlaces

- Ficha original (ya no funciona): `https://v3.globalgamejam.org/2018/games/gear-mission`
- Copia archivada del 30-05-2020: <http://web.archive.org/web/20200530034526/https://globalgamejam.org/2018/games/gear-mission>
- Juegos de la sede en 2018: <http://web.archive.org/web/20190917102309/https://globalgamejam.org/2018/jam-sites/game-jam-odb/games>

## Licencia

La ficha archivada no indica ninguna licencia. Las normas de la Global Game Jam pedían publicar los juegos bajo Creative Commons BY-NC-SA 3.0, pero ese dato no se ha verificado para este juego. El trabajo es de las cinco personas del equipo; consúltalas antes de reutilizarlo.
