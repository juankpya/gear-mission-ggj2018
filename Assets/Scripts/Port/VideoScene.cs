using UnityEngine;
using UnityEngine.Video;

// Port web 2026. Base comun de las escenas de video (intro, final y Game Over).
// Antes cada una cambiaba de escena con un temporizador fijo y no se podia saltar.
// Ahora pasa a la siguiente cuando termina el video, al pulsar una tecla o un boton
// del raton, o, si el video no llega a cargar, al agotarse un tiempo maximo.
public abstract class VideoScene : MonoBehaviour
{
    protected abstract string Siguiente { get; }
    protected abstract float DuracionMaxima { get; }
    // Si es false, la escena sigue hasta DuracionMaxima aunque el video acabe antes.
    protected virtual bool TerminarConVideo { get { return true; } }

    float tiempo;
    bool terminado;

    protected virtual void Start()
    {
        var vp = FindAnyObjectByType<VideoPlayer>();
        if (vp != null && TerminarConVideo) vp.loopPointReached += AlTerminarVideo;
    }

    void AlTerminarVideo(VideoPlayer vp)
    {
        // En navegador el aviso de fin puede llegar al parar o reanudar el video; solo
        // cuenta si lleva un rato reproduciendose.
        if (tiempo < 1f) return;
        Terminar("fin del video");
    }

    protected virtual void Update()
    {
        // En navegador, esperar al primer clic (lo gestiona GameFlow).
        if (!GameFlow.Desbloqueado) return;

        tiempo += Time.unscaledDeltaTime;
        // En navegador la tecla o clic que desbloquea el audio puede volver a leerse
        // como pulsacion un momento despues: se ignora lo de los 2 primeros segundos.
        bool saltar = Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Space) ||
                      Input.GetKeyDown(KeyCode.Return) ||
                      (Input.GetMouseButtonDown(0) && !GameFlow.RatonSobreBotonSonido());
        if (tiempo > 2f && saltar) Terminar("tecla");
        else if (tiempo > DuracionMaxima) Terminar("tiempo maximo");
    }

    void Terminar(string motivo)
    {
        if (terminado) return;
        terminado = true;
        Debug.Log("[Port] " + GetType().Name + ": " + motivo + " a los " + tiempo.ToString("0.0") + " s");
        GameFlow.CargarEscena(Siguiente);
    }
}
