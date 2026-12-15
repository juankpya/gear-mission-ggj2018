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
        Terminar();
    }

    protected virtual void Update()
    {
        // En navegador, esperar al primer clic (lo gestiona GameFlow).
        if (!GameFlow.Desbloqueado) return;

        tiempo += Time.unscaledDeltaTime;
        bool saltar = tiempo > 0.5f && Input.anyKeyDown;
        if (saltar || tiempo > DuracionMaxima) Terminar();
    }

    void Terminar()
    {
        if (terminado) return;
        terminado = true;
        GameFlow.CargarEscena(Siguiente);
    }
}
