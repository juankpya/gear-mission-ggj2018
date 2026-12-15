using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Port web 2026. Menu "Port" del editor y metodos para la linea de comandos:
//   Unity.exe -batchmode -quit -projectPath <ruta> -executeMethod PortSetup.CompilarWeb -logFile build.log
public static class PortSetup
{
    static readonly string[] Escenas =
    {
        "Assets/Scenes/StartVideo.unity",
        "Assets/Scenes/MainMenu.unity",
        "Assets/Scenes/Dificulty.unity",   // existia en la jam, pero fuera del build
        "Assets/Scenes/mockup.unity",      // la partida
        "Assets/Scenes/EndVideo.unity",
        "Assets/Scenes/GameOver.unity",    // existia en la jam, pero fuera del build
    };

    // La plataforma Web no reproduce VideoClip: GameFlow los carga por URL desde StreamingAssets.
    static readonly string[,] Videos =
    {
        { "Assets/Images/cinematica intro.mp4", "intro.mp4" },
        { "Assets/Images/cinematica/cinematica final creditos.mp4", "final.mp4" },
        { "Assets/Images/cinematica/game over0001-0140_1.mp4", "gameover.mp4" },
    };

    const string CarpetaVideos = "Assets/StreamingAssets/Video";
    const string CarpetaBuild = "Builds/Web";

    [MenuItem("Port/1. Configurar escenas y opciones Web")]
    public static void Configurar()
    {
        var lista = new EditorBuildSettingsScene[Escenas.Length];
        for (int i = 0; i < Escenas.Length; i++)
            lista[i] = new EditorBuildSettingsScene(Escenas[i], true);
        EditorBuildSettings.scenes = lista;

        CopiarVideos();

        PlayerSettings.defaultWebScreenWidth = 960;
        PlayerSettings.defaultWebScreenHeight = 540;
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        // Permite publicar en cualquier servidor aunque no envie la cabecera Content-Encoding.
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.dataCaching = true;

        AssetDatabase.SaveAssets();
        Debug.Log("[Port] Escenas y opciones Web configuradas.");
    }

    // Opcional: las escenas y prefabs de la jam estan en formato binario. Esto los reescribe
    // en texto (YAML) para poder ver cambios en git. Genera un commit muy grande.
    [MenuItem("Port/2. Guardar escenas y prefabs como texto")]
    public static void PasarATexto()
    {
        // Por reflexion: si la propiedad cambiara de nombre en esta version de Unity, el script sigue compilando.
        var modo = typeof(EditorSettings).GetProperty("serializationMode");
        if (modo == null) { Debug.LogError("[Port] No se encuentra EditorSettings.serializationMode; cambia Asset Serialization a Force Text en Project Settings > Editor."); return; }
        modo.SetValue(null, System.Enum.Parse(modo.PropertyType, "ForceText"));
        AssetDatabase.ForceReserializeAssets();
        Debug.Log("[Port] Recursos reescritos en texto.");
    }

    [MenuItem("Port/3. Compilar para navegador")]
    public static void CompilarWeb()
    {
        Configurar();
        var opciones = new BuildPlayerOptions
        {
            scenes = Escenas,
            locationPathName = CarpetaBuild,
            target = BuildTarget.WebGL,
            options = BuildOptions.None,
        };
        BuildReport informe = BuildPipeline.BuildPlayer(opciones);
        var resumen = informe.summary;
        Debug.Log("[Port] Resultado: " + resumen.result + ", " + (resumen.totalSize / (1024 * 1024)) + " MB, " +
                  resumen.totalErrors + " errores, " + resumen.totalWarnings + " avisos. Carpeta: " + CarpetaBuild);
        if (Application.isBatchMode)
            EditorApplication.Exit(resumen.result == BuildResult.Succeeded ? 0 : 1);
    }

    static void CopiarVideos()
    {
        Directory.CreateDirectory(CarpetaVideos);
        for (int i = 0; i < Videos.GetLength(0); i++)
        {
            string origen = Videos[i, 0];
            string destino = Path.Combine(CarpetaVideos, Videos[i, 1]);
            if (!File.Exists(origen))
            {
                Debug.LogError("[Port] No se encuentra el video " + origen);
                continue;
            }
            // Los videos originales usan MPEG-4 Part 2 (mp4v), que los navegadores no decodifican
            // (pantalla gris). Se convierten a H.264 + AAC con ffmpeg, que solo hace falta al compilar.
            if (!ConvertirAH264(origen, destino))
            {
                Debug.LogError("[Port] No se pudo convertir " + origen + " (¿ffmpeg en el PATH?). Se copia tal cual y no se vera en navegador.");
                File.Copy(origen, destino, true);
            }
        }
        AssetDatabase.Refresh();
    }

    static bool ConvertirAH264(string origen, string destino)
    {
        try
        {
            var info = new System.Diagnostics.ProcessStartInfo("ffmpeg",
                "-y -loglevel error -i \"" + Path.GetFullPath(origen) + "\" -c:v libx264 -pix_fmt yuv420p -crf 23 -preset medium " +
                "-c:a aac -b:a 128k -movflags +faststart \"" + Path.GetFullPath(destino) + "\"")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true,
            };
            using (var p = System.Diagnostics.Process.Start(info))
            {
                string errores = p.StandardError.ReadToEnd();
                p.WaitForExit();
                if (p.ExitCode != 0) Debug.LogError("[Port] ffmpeg: " + errores);
                return p.ExitCode == 0;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("[Port] ffmpeg no disponible: " + e.Message);
            return false;
        }
    }
}
