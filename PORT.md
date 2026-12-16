# Gear Mission: port a navegador (2026)

> **Nota del port.** Esta versión es un *port* del juego original de la Global Game Jam 2018. Lo ha hecho Juan Carlos (juank), uno de sus autores, con ayuda de inteligencia artificial (Claude Code). El juego, su diseño, el arte, los modelos, la música y las cinemáticas son del equipo original. El port solo actualiza el proyecto, corrige errores y añade lo que faltaba para jugarlo en un navegador.
>
> **Gracias** a todo el equipo que hizo Gear Mission en 48 horas en la sede Game Jam ODB de Córdoba: czazuaga, DarkesstIowa666, Mario Gonzalez Escribano y miguelangelmorenoexposito (nombres de usuario de la ficha de la GGJ). Gracias también a la organización de la sede y de la Global Game Jam, que nos devolvió el proyecto en 2026.

El juego muestra la misma nota, más corta, al pie del menú principal.

## Ramas

| Rama | Contenido |
| :-- | :-- |
| `original-ggj` | El código fuente tal como se entregó a la jam, sin tocar (sin la carpeta `Library`). La *release* `original-ggj-2018` guarda los dos zips originales (fuente y ejecutable) byte a byte. |
| `main` | Proyecto recuperado y documentado, en Unity 5.6. |
| `port-web` | Este port: preparado para Unity 6 y la plataforma Web. |

## Qué cambia en el port

**Nuevo**

- **Pausa:** `Esc` o `P` durante la partida. Opciones: *Continuar*, *Reiniciar partida* y *Salir al menú*; en el ejecutable de escritorio también *Salir del juego*.
- **Vidas y Game Over:** en marcha 1 un choque quita una vida. En marchas superiores un choque baja una marcha, como en la jam. Sin vidas se llega a la pantalla de *Game Over*, que existía pero nunca entró en el build, y muestra la distancia recorrida.
- **Dificultad:** *Start* lleva a la pantalla de dificultad, que también existía sin usar. Se elige con los botones del panel o con las teclas 1, 2 y 3. Cambia las vidas, lo que hay que recorrer en cada marcha, la velocidad de la partida y la cantidad de tráfico.
- **Marcador:** muestra las vidas, la dificultad, la marcha y una barra de progreso hasta la siguiente marcha.
- **Cinemáticas:** se pueden saltar con Espacio, Intro, Esc o un clic, y pasan solas al terminar el vídeo.
- **Sonido:** botón *Sonido: SÍ / NO* arriba a la derecha en todas las pantallas, o la tecla M. Se recuerda entre partidas.
- **Navegador:**
  - Una pantalla de «haz clic para empezar», porque el navegador no deja reproducir sonido hasta entonces.
  - Los vídeos se cargan por URL desde `StreamingAssets`, porque la plataforma Web no admite vídeos incrustados.
  - El botón de salir del menú se oculta.

**Corregido**

- Tras el *monster truck* se subían varias marchas de golpe; ahora solo una.
- El cohete subía más despacio cuantos más FPS había. Ahora sube a 5 unidades/s siempre, lo mismo que en la jam a 60 FPS.
- Al chocar con un coche podía quedarse su modelo a la vista. Ahora se oculta el vehículo entero, no solo la pieza del *collider*.
- El marcador «KM» y los engranajes no se reiniciaban al volver a jugar.
- Se ha quitado el `Debug.Log` que escribía una línea por cada objeto creado.
- `Application.LoadLevel` y `Random.RandomRange`, obsoletos, se han sustituido por `SceneManager.LoadScene` y `Random.Range`.

**Quitado o sustituido**

- La pista de *Metal Slug* (SNK), que sonaba al llegar al cohete, se ha sustituido por una fanfarria corta generada para el port: `Assets/Prefab/Mission Complete (port).wav`. Conserva el mismo `.meta`, así que el prefab `Gear_6` la sigue usando sin cambios.
- Los *Standard Assets* de CrossPlatformInput y Utility no se usaban y no compilan en Unity 6 (`GUITexture`, `GUIText` y plataformas eliminadas). También el script `Scripts/Camera.cs`, que no se usaba y tapaba la clase `Camera` de Unity. Siguen en `main` y en `original-ggj`.

## Ajustar la dificultad

Todo está en `Assets/Scripts/Port/GameSettings.cs`:

| Dificultad | Vidas | Distancia por marcha | Velocidad | Tráfico |
| :-- | :-: | :-: | :-: | :-: |
| Fácil | 5 | 35 % de la original | 75 % | 55 % de los tramos |
| Normal | 3 | 60 % | 90 % | 80 % |
| Hardcore | 2 | 100 % (la de la jam, unos 700 tramos sin chocar hasta el cohete) | 100 % | 100 % (como en la jam) |

- **Velocidad** escala lo que avanzan el coche del jugador y los demás vehículos. Así el tráfico y los obstáculos se acercan más despacio y hay más tiempo para esquivar. El giro no cambia.
- **Tráfico** es la probabilidad de que cada tramo nuevo de carretera traiga un vehículo u obstáculo; en la jam salía uno siempre. Los *power ups* no cambian.

Son valores de partida: se han jugado partidas cortas, no un equilibrado a fondo.

## Cómo compilar

1. Instalar **Unity Hub** y **Unity 6** con el módulo **Web Build Support** (probado con 6000.7.0f1), y **ffmpeg** en el `PATH` (por ejemplo, `winget install Gyan.FFmpeg`).
2. Abrir esta carpeta con Unity 6 en la rama `port-web`. La actualización del proyecto ya está hecha y subida.
3. Menú **Port → 1. Configurar escenas y opciones Web**. Pone las seis escenas en el build, convierte los vídeos a H.264 en `Assets/StreamingAssets/Video` y configura la compresión Gzip con *Decompression Fallback*.
4. Menú **Port → 3. Compilar para navegador**. El resultado queda en `Builds/Web` (unos 40 MB).

Los vídeos originales están en MPEG-4 Part 2, que los navegadores no reproducen; por eso hace falta ffmpeg. Si no está, se copian tal cual y en el navegador no se verán.

También se puede compilar sin abrir el editor:

```powershell
& "C:\Program Files\Unity\Hub\Editor\<versión>\Editor\Unity.exe" -batchmode -quit -projectPath . -executeMethod PortSetup.CompilarWeb -logFile build-web.log
```

Para probarlo en local hay que servir `Builds/Web` por HTTP (abrir el `index.html` directamente no funciona), por ejemplo con `python -m http.server 8082 --bind 127.0.0.1 --directory Builds/Web`.

La opción **Port → 2** reescribe en texto las escenas y prefabs, que en la jam se guardaron en binario, para poder ver sus cambios en git.

## Qué se ha probado (2026-12-16)

Build Web local en el navegador integrado (Chromium): intro, menú, selección de dificultad (botones y teclas 1/2/3), HUD de vidas y marcha, cambio de marcha, pausa (*Continuar*), choque que baja de marcha, pérdida de vidas, Game Over con la distancia, vuelta al menú y vídeo de créditos.

## Qué no está comprobado

- El equilibrio de las dificultades: solo se ha jugado unos minutos.
- Firefox, Safari y móviles.
- El *power up* del *monster truck* y el cohete (corregidos en código, no vistos en partida).
- Que el botón de sonido silencie también el audio de los vídeos: se silencia por código, pero no se ha podido escuchar.
