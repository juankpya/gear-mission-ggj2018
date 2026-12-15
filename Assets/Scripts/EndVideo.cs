// Cinematica final y creditos (52 s). Port 2026: se puede saltar y espera al video.
public class EndVideo : VideoScene
{
    protected override string Siguiente { get { return GameSettings.Escenas.Menu; } }
    protected override float DuracionMaxima { get { return 53f; } }
}
