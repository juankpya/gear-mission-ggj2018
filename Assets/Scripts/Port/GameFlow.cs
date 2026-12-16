using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

// Port web 2026. Objeto persistente que se crea solo al arrancar el juego y anade lo que
// faltaba sin tocar las escenas de la jam: pausa, vidas, Game Over, seleccion de dificultad,
// videos desde StreamingAssets y la pantalla de "haz clic" que exige el navegador para el audio.
public class GameFlow : MonoBehaviour
{
    public static GameFlow Instance { get; private set; }
    public static int Vidas { get; private set; }
    public static bool EnPausa { get; private set; }

    static bool webDesbloqueado;

    static bool EsWeb
    {
        get { return Application.platform == RuntimePlatform.WebGLPlayer; }
    }

    // En navegador el audio no puede sonar hasta que el jugador pulsa algo.
    public static bool Desbloqueado
    {
        get { return !EsWeb || webDesbloqueado; }
    }

    // Videos copiados a StreamingAssets/Video por Assets/Editor/PortSetup.cs.
    // La plataforma Web no admite VideoClip; hay que reproducirlos por URL.
    static string VideoDeEscena(string escena)
    {
        switch (escena)
        {
            case GameSettings.Escenas.Intro: return "intro.mp4";
            case GameSettings.Escenas.Final: return "final.mp4";
            case GameSettings.Escenas.GameOver: return "gameover.mp4";
            default: return null;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Crear()
    {
        if (Instance != null) return;
        var go = new GameObject("GameFlow (port)");
        DontDestroyOnLoad(go);
        Instance = go.AddComponent<GameFlow>();
        Silenciado = PlayerPrefs.GetInt(ClaveSilencio, 0) == 1;
        AplicarSonido();
    }

    // ---------------------------------------------------------------- sonido

    const string ClaveSilencio = "port.silencio";
    public static bool Silenciado { get; private set; }

    static void CambiarSilencio()
    {
        Silenciado = !Silenciado;
        PlayerPrefs.SetInt(ClaveSilencio, Silenciado ? 1 : 0);
        PlayerPrefs.Save();
        AplicarSonido();
    }

    static void AplicarSonido()
    {
        AudioListener.volume = Silenciado ? 0f : 1f;
        // El audio de los videos puede no pasar por el AudioListener: se silencia tambien aparte.
        foreach (var vp in FindObjectsByType<VideoPlayer>())
        {
            if (vp.audioOutputMode == VideoAudioOutputMode.AudioSource)
            {
                var fuente = vp.GetTargetAudioSource(0);
                if (fuente != null) fuente.mute = Silenciado;
            }
            else vp.SetDirectAudioMute(0, Silenciado);
        }
    }

    // Esquina superior derecha, en coordenadas de la interfaz (alto de referencia 540).
    static Rect BotonSonido(float ancho)
    {
        return new Rect(ancho - 128, 8, 120, 28);
    }

    // Para que un clic en el boton no salte un video ni pulse un boton del menu que haya detras.
    public static bool RatonSobreBotonSonido()
    {
        if (!Desbloqueado) return false;
        float escala = Screen.height / AltoReferencia;
        var raton = new Vector2(Input.mousePosition.x / escala, (Screen.height - Input.mousePosition.y) / escala);
        return BotonSonido(Screen.width / escala).Contains(raton);
    }

    void OnEnable() { SceneManager.sceneLoaded += AlCargarEscena; }
    void OnDisable() { SceneManager.sceneLoaded -= AlCargarEscena; }

    static string EscenaActual
    {
        get { return SceneManager.GetActiveScene().name; }
    }

    // ---------------------------------------------------------------- escenas

    static int fotogramaUltimaCarga = -1;

    public static void CargarEscena(string nombre)
    {
        // Evita cargar dos veces en el mismo fotograma (por ejemplo, tecla y clic a la vez).
        if (Time.frameCount == fotogramaUltimaCarga) return;
        fotogramaUltimaCarga = Time.frameCount;
        PonerPausa(false);
        SceneManager.LoadScene(nombre);
    }

    // Los botones del menu y de la dificultad son objetos 3D que usaban OnMouseUp. En el build
    // Web de Unity 6 ese evento no llegaba, asi que el clic se resuelve aqui con un rayo
    // (en todas las plataformas, para que se comporten igual).
    static void ClicEnBoton3D()
    {
        var camaras = UnityEngine.Camera.allCameras;
        System.Array.Sort(camaras, (a, b) => b.depth.CompareTo(a.depth));

        foreach (var cam in camaras)
        {
            RaycastHit golpe;
            if (!Physics.Raycast(cam.ScreenPointToRay(Input.mousePosition), out golpe, 1000f)) continue;

            var menu = golpe.collider.GetComponentInParent<MainMenu>();
            if (menu != null) { menu.Activar(); return; }
            var seleccion = golpe.collider.GetComponentInParent<RoadSelection>();
            if (seleccion != null) { seleccion.Activar(); return; }
        }
    }

    public static void EmpezarPartida(Dificultad dificultad)
    {
        GameSettings.Actual = dificultad;
        CargarEscena(GameSettings.Escenas.Juego);
    }

    public static void Salir()
    {
        if (EsWeb) return; // En el navegador no hay ventana que cerrar.
        Application.Quit();
    }

    void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        PonerPausa(false);
        if (EsWeb && !webDesbloqueado) AudioListener.pause = true;

        switch (escena.name)
        {
            case GameSettings.Escenas.Juego:
                Vidas = GameSettings.Perfil.vidas;
                break;

            case GameSettings.Escenas.Seleccion:
                PrepararBotonDificultad("Easy", Dificultad.Facil);
                PrepararBotonDificultad("Medium", Dificultad.Normal);
                PrepararBotonDificultad("Hardcore", Dificultad.Hardcore);
                break;

            case GameSettings.Escenas.Menu:
                if (EsWeb)
                {
                    foreach (var boton in FindObjectsByType<MainMenu>())
                        if (boton.isQuit) boton.gameObject.SetActive(false);
                }
                break;
        }

        string video = VideoDeEscena(escena.name);
        if (EsWeb && video != null)
        {
            // En el build Web el modo "plano lejano de camara" no llegaba a pintar el video
            // (se veia el cielo gris). Se pinta en una textura y OnGUI la dibuja a pantalla completa.
            if (texturaVideo == null) texturaVideo = new RenderTexture(1280, 720, 0);
            var anterior = RenderTexture.active;
            RenderTexture.active = texturaVideo;
            GL.Clear(true, true, Color.black);
            RenderTexture.active = anterior;
            foreach (var vp in FindObjectsByType<VideoPlayer>())
            {
                // Sin esto el video empieza detras del aviso de "haz clic" y el jugador se pierde el principio.
                vp.playOnAwake = false;
                vp.Stop();
                vp.source = VideoSource.Url;
                vp.url = Application.streamingAssetsPath + "/Video/" + video;
                vp.renderMode = VideoRenderMode.RenderTexture;
                vp.targetTexture = texturaVideo;
                vp.aspectRatio = VideoAspectRatio.FitInside;
                vp.errorReceived += (p, mensaje) => Debug.LogError("[Port] Error de video: " + mensaje);
                videoActual = vp;
                if (webDesbloqueado) vp.Play();
            }
            foreach (var cam in UnityEngine.Camera.allCameras)
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = Color.black;
            }
        }
        else videoActual = null;

        AplicarSonido();
    }

    static RenderTexture texturaVideo;
    static VideoPlayer videoActual;

    static void PrepararBotonDificultad(string nombreObjeto, Dificultad dificultad)
    {
        var go = GameObject.Find(nombreObjeto);
        if (go == null) return;
        var sel = go.GetComponent<RoadSelection>();
        if (sel == null) sel = go.AddComponent<RoadSelection>();
        sel.isEasy = dificultad == Dificultad.Facil;
        sel.isNormal = dificultad == Dificultad.Normal;
        sel.isHardcore = dificultad == Dificultad.Hardcore;
    }

    // ---------------------------------------------------------------- partida

    public static void PerderVida()
    {
        Vidas--;
        if (Vidas <= 0)
        {
            GameSettings.UltimaDistancia = Controller.points;
            CargarEscena(GameSettings.Escenas.GameOver);
        }
    }

    static void PonerPausa(bool pausa)
    {
        EnPausa = pausa;
        Time.timeScale = pausa ? 0f : 1f;
        AudioListener.pause = pausa || (EsWeb && !webDesbloqueado);
    }

    void Update()
    {
        if (!Desbloqueado)
        {
            if (Input.anyKeyDown) Desbloquear();
            return;
        }

        string escena = EscenaActual;

        // Solo en el menu principal. En la seleccion de dificultad se elige con los botones del
        // panel o con 1/2/3: el clic en los rotulos 3D se colaba por detras del panel y podia
        // empezar una dificultad distinta de la pulsada.
        if (escena == GameSettings.Escenas.Menu && Input.GetMouseButtonUp(0) && !RatonSobreBotonSonido())
            ClicEnBoton3D();

        if (Input.GetKeyDown(KeyCode.M)) CambiarSilencio();

        if (escena == GameSettings.Escenas.Juego)
        {
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
                PonerPausa(!EnPausa);
        }
        else if (escena == GameSettings.Escenas.Seleccion)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1)) EmpezarPartida(Dificultad.Facil);
            else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2)) EmpezarPartida(Dificultad.Normal);
            else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3)) EmpezarPartida(Dificultad.Hardcore);
            else if (Input.GetKeyDown(KeyCode.Escape)) CargarEscena(GameSettings.Escenas.Menu);
        }
    }

    static void Desbloquear()
    {
        webDesbloqueado = true;
        AudioListener.pause = EnPausa;
        foreach (var vp in FindObjectsByType<VideoPlayer>())
            if (!string.IsNullOrEmpty(vp.url) || vp.clip != null) vp.Play();
    }

    // ---------------------------------------------------------------- interfaz (IMGUI)

    const float AltoReferencia = 540f;
    GUIStyle estiloTitulo, estiloTexto, estiloBoton, estiloPequeno, estiloBotonSonido;
    Texture2D blanco;

    void CrearEstilos()
    {
        if (estiloTitulo != null) return;
        blanco = Texture2D.whiteTexture;
        estiloTitulo = new GUIStyle(GUI.skin.label) { fontSize = 34, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        estiloTitulo.normal.textColor = Color.white;
        estiloTexto = new GUIStyle(GUI.skin.label) { fontSize = 18, alignment = TextAnchor.MiddleCenter, wordWrap = true };
        estiloTexto.normal.textColor = Color.white;
        estiloPequeno = new GUIStyle(GUI.skin.label) { fontSize = 12, alignment = TextAnchor.LowerCenter, wordWrap = true };
        estiloPequeno.normal.textColor = new Color(1f, 1f, 1f, 0.85f);
        estiloBoton = new GUIStyle(GUI.skin.button) { fontSize = 20 };
        estiloBotonSonido = new GUIStyle(GUI.skin.button) { fontSize = 14 };
    }

    void Panel(Rect r, float opacidad)
    {
        var c = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, opacidad);
        GUI.DrawTexture(r, blanco);
        GUI.color = c;
    }

    void OnGUI()
    {
        CrearEstilos();
        float escala = Screen.height / AltoReferencia;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(escala, escala, 1f));
        float ancho = Screen.width / escala;
        float alto = AltoReferencia;

        if (videoActual != null && texturaVideo != null)
        {
            GUI.DrawTexture(new Rect(0, 0, ancho, alto), Texture2D.blackTexture, ScaleMode.StretchToFill);
            GUI.DrawTexture(new Rect(0, 0, ancho, alto), texturaVideo, ScaleMode.ScaleToFit, false);
        }

        if (!Desbloqueado)
        {
            Panel(new Rect(0, 0, ancho, alto), 0.85f);
            GUI.Label(new Rect(0, alto / 2 - 60, ancho, 60), "GEAR MISSION", estiloTitulo);
            GUI.Label(new Rect(0, alto / 2 + 10, ancho, 40), "Haz clic o pulsa una tecla para empezar", estiloTexto);
            return;
        }

        switch (EscenaActual)
        {
            case GameSettings.Escenas.Juego: DibujarPartida(ancho, alto); break;
            case GameSettings.Escenas.Seleccion: DibujarSeleccion(ancho, alto); break;
            case GameSettings.Escenas.GameOver: DibujarGameOver(ancho, alto); break;
            case GameSettings.Escenas.Menu:
                GUI.Label(new Rect(20, alto - 50, ancho - 40, 40), GameSettings.NotaPort, estiloPequeno);
                break;
        }

        // Al final, para que quede por encima del panel de pausa.
        if (GUI.Button(BotonSonido(ancho), Silenciado ? "Sonido: NO (M)" : "Sonido: SÍ (M)", estiloBotonSonido))
            CambiarSilencio();
    }

    void DibujarPartida(float ancho, float alto)
    {
        // Marcador: vidas, dificultad y progreso hasta la siguiente marcha.
        var cubo = Cube.Instance;
        Panel(new Rect(10, alto - 70, 260, 60), 0.5f);
        var izq = new GUIStyle(estiloTexto) { alignment = TextAnchor.MiddleLeft, fontSize = 16 };
        GUI.Label(new Rect(20, alto - 68, 250, 26), "Vidas: " + Vidas + "   ·   " + GameSettings.Perfil.nombre, izq);
        if (cubo != null && cubo.Marcha >= 1 && cubo.Marcha <= 5)
        {
            GUI.Label(new Rect(20, alto - 44, 110, 26), "Marcha " + cubo.Marcha, izq);
            var barra = new Rect(110, alto - 36, 150, 12);
            Panel(barra, 0.6f);
            var c = GUI.color;
            GUI.color = new Color(1f, 0.75f, 0.1f);
            GUI.DrawTexture(new Rect(barra.x, barra.y, barra.width * cubo.ProgresoMarcha, barra.height), blanco);
            GUI.color = c;
        }
        GUI.Label(new Rect(ancho - 230, alto - 34, 220, 26), "Esc / P: pausa", new GUIStyle(izq) { alignment = TextAnchor.MiddleRight, fontSize = 13 });

        if (!EnPausa) return;

        Panel(new Rect(0, 0, ancho, alto), 0.6f);
        GUI.Label(new Rect(0, 120, ancho, 50), "PAUSA", estiloTitulo);
        float x = ancho / 2 - 130;
        float y = 200;
        if (GUI.Button(new Rect(x, y, 260, 44), "Continuar", estiloBoton)) PonerPausa(false);
        if (GUI.Button(new Rect(x, y + 56, 260, 44), "Reiniciar partida", estiloBoton)) CargarEscena(GameSettings.Escenas.Juego);
        if (GUI.Button(new Rect(x, y + 112, 260, 44), "Salir al menú", estiloBoton)) CargarEscena(GameSettings.Escenas.Menu);
        if (!EsWeb && GUI.Button(new Rect(x, y + 168, 260, 44), "Salir del juego", estiloBoton)) Salir();
    }

    void DibujarSeleccion(float ancho, float alto)
    {
        Panel(new Rect(0, alto - 120, ancho, 120), 0.6f);
        float bw = 260;
        float x = ancho / 2 - (bw * 3 + 40) / 2;
        for (int i = 0; i < GameSettings.Perfiles.Length; i++)
        {
            var p = GameSettings.Perfiles[i];
            var r = new Rect(x + i * (bw + 20), alto - 110, bw, 44);
            if (GUI.Button(r, (i + 1) + ". " + p.nombre, estiloBoton)) EmpezarPartida((Dificultad)i);
            GUI.Label(new Rect(r.x, r.y + 46, bw, 40), p.descripcion, new GUIStyle(estiloTexto) { fontSize = 14 });
        }
        GUI.Label(new Rect(0, alto - 24, ancho, 20), "Elige con los botones o con las teclas 1, 2 y 3. Esc: volver al menú.", new GUIStyle(estiloTexto) { fontSize = 12 });
    }

    void DibujarGameOver(float ancho, float alto)
    {
        Panel(new Rect(0, alto - 90, ancho, 90), 0.6f);
        GUI.Label(new Rect(0, alto - 86, ancho, 40), "Distancia: " + GameSettings.UltimaDistancia + "   ·   " + GameSettings.Perfil.nombre, estiloTexto);
        GUI.Label(new Rect(0, alto - 48, ancho, 36), "Pulsa Espacio o haz clic para volver al menú", new GUIStyle(estiloTexto) { fontSize = 14 });
    }
}
