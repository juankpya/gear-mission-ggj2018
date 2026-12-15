// Cinematica de introduccion (31 s). Port 2026: se puede saltar y espera al video.
public class MainVideo : VideoScene
{
    protected override string Siguiente { get { return GameSettings.Escenas.Menu; } }
    protected override float DuracionMaxima { get { return 32f; } }
}
