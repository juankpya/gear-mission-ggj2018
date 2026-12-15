// Pantalla de Game Over (video de unos 11 s). Estaba hecha en la jam pero no llego al build.
// Port 2026: ahora se llega a ella al perder todas las vidas; se puede saltar.
public class GameOver : VideoScene
{
    protected override string Siguiente { get { return GameSettings.Escenas.Menu; } }
    protected override float DuracionMaxima { get { return 10f; } }
    // El video es corto (unos 5 s); se deja la pantalla 10 s, como en la jam, para leer la distancia.
    protected override bool TerminarConVideo { get { return false; } }
}
