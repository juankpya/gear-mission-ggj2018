# Gear Mission — Global Game Jam 2018

> **Rama `port-web`:** port del juego original para jugarlo en el navegador, hecho por Juan Carlos (juank) con ayuda de IA. Qué cambia, cómo compilarlo y los agradecimientos al equipo están en [PORT.md](PORT.md). El código original sin tocar está en la rama `original-ggj`.

Juego hecho en 48 horas en la **Global Game Jam 2018** (26–28 de enero de 2018), en la sede **Game Jam ODB** de Córdoba (Casa de la Juventud). El tema de aquel año era *Transmission*.

> A car running free for an infinite world. Put marches to escape from this planet.
> — descripción de la ficha original en globalgamejam.org

Un coche recorre una carretera infinita que cambia de ciudad a desierto y a hielo. Recorrer carretera sin chocar le sube de marcha (cinco coches distintos, cada uno más rápido y con un umbral mayor) hasta convertirse en un cohete; cuando el cohete sube lo bastante, salta la escena final. Chocar con un obstáculo o un coche baja una marcha; el *power-up* lo transforma durante unos 12 segundos en un *monster truck*. (Descrito a partir del código y de una partida de prueba con el ejecutable original, 2026-12-15.)

![Portada](Assets/Images/portada%20gear%20mission.png)

## Estado de este repositorio

Contiene **el proyecto Unity tal como se entregó a la jam** (`Gear Mission Full.zip`, subido el 28-01-2018 a las 17:38), recuperado en diciembre de 2026 de los servidores de la Global Game Jam. El ejecutable que se publicó (`gear mission.zip`, 31,7 MB) no está aquí: va aparte, fuera del repositorio.

- **Unity 5.6.0f3** (`ProjectSettings/ProjectVersion.txt`).
- Sin `Library/`, `obj/`, `.vs/`, `.csproj` ni `.sln`: Unity los regenera al abrir el proyecto.
- **No se ha abierto ni ejecutado en Unity** tras la recuperación. Se ha comprobado el contenido, no que compile.

### Historial

Los cuatro primeros commits son una **reconstrucción previa**, hecha en noviembre de 2026 cuando solo se conservaban restos sueltos (carpetas de `Assets` y dos `.unitypackage`). Se mantienen porque documentan cómo avanzó el trabajo durante la jam. El último commit es la entrega real y sustituye todo el contenido:

| Commit | Origen | Fecha original |
| :-- | :-- | :-- |
| Instantánea 1 | Carpetas sueltas de `Assets` | 27-01-2018, tarde |
| Instantánea 2 | `Juank.unitypackage` | 27-01-2018 20:50 |
| Instantánea 3 | `Scenes.unitypackage` (parcial) | 28-01-2018 13:25 |
| Restauración 2026 | README, `ProjectSettings/` escritos a mano y `extras/` | 2026-11-12 |
| **Entrega final** | `Gear Mission Full.zip` de la GGJ | 28-01-2018 17:38 |

La reconstrucción fue fiel: de los 220 ficheros que tenía, 211 son idénticos a los del proyecto final y los otros 9 son versiones anteriores de escenas, scripts y el prefab del jugador. Lo que sí era erróneo: la versión de Unity (se estimó 2017.3; es 5.6.0f3), el orden de escenas (se dedujo mal) y que la escena `Game` fuera el juego (era un prototipo; el juego real es `mockup`).

Las fechas de autor de los commits de 2018 son las de los ficheros originales; las de los commits de 2026 son las de su creación.

## Cómo está montado

| Carpeta | Qué hay |
| :-- | :-- |
| `Assets/Scenes` | `StartVideo`, `MainMenu`, `mockup` (**el juego**), `EndVideo`, y fuera de la compilación: `Game` (prototipo), `GameOver`, `Dificulty` |
| `Assets/Scripts` y raíz de `Assets` | Scripts C#: `Cube.cs` (jugador y marchas), `Controller.cs` (carretera infinita y biomas), `FollowPlayer`, `ScreenShake`, etc. |
| `Assets/Models`, `fbx props`, `Resources` | Modelos FBX propios (coches, cohete, enemigos, alpaca, oso, valla) y prefabs de escenario |
| `Assets/Prefab`, `VFX` | Prefabs del jugador, obstáculos, engranajes (`Gear_1`…`Gear_6`) y explosiones |
| `Assets/Images` | Portada, menú, selección de nivel (con su PSD) y cinemáticas en vídeo |
| `Assets/Sounds` y otras pistas `.mp3` | Música y efectos, con sus proyectos de LMMS |

Orden de escenas de la compilación (según `EditorBuildSettings`): `StartVideo` → `MainMenu` → `mockup` → `EndVideo`. Desde el menú, *Start* carga `mockup` y *Credits* carga `EndVideo`.

### Material de terceros dentro del proyecto

- `Assets/Standard Assets`: *Standard Assets* de Unity (CrossPlatformInput y Utility).
- `Assets/CubeSpace`: paquete de efectos gratuito *CubeSpace Effects Free*.
- 🔴 `Assets/Prefab/Metal Slug - Mission Complete.mp3`: una pista de la banda sonora de *Metal Slug*, **de SNK, no del equipo**. Está en el proyecto, así que se conserva por fidelidad, pero **no debe usarse ni mostrarse públicamente**. Esta es una razón más para mantener el repositorio privado. *En la rama `port-web` está sustituida por una fanfarria propia, y los Standard Assets que no se usaban se han quitado.*

## Equipo

Según la ficha del juego en globalgamejam.org (nombres de usuario): czazuaga, DarkesstIowa666, juank, Mario Gonzalez Escribano y miguelangelmorenoexposito.

## Enlaces

- Ficha original (ya no funciona): `https://v3.globalgamejam.org/2018/games/gear-mission`
- Copia archivada del 30-05-2020: <http://web.archive.org/web/20200530034526/https://globalgamejam.org/2018/games/gear-mission>
- Juegos de la sede en 2018: <http://web.archive.org/web/20190917102309/https://globalgamejam.org/2018/jam-sites/game-jam-odb/games>

## Licencia

La ficha archivada no indica ninguna licencia. Las normas de la Global Game Jam pedían publicar los juegos bajo Creative Commons BY-NC-SA 3.0, pero ese dato no se ha verificado para este juego. El trabajo es de las cinco personas del equipo; consúltalas antes de reutilizarlo. El material de terceros de arriba tiene sus propias condiciones.
