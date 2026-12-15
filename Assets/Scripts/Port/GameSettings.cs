// Port web 2026. Ajustes de partida: cambia aqui los numeros para equilibrar el juego.

public enum Dificultad { Facil = 0, Normal = 1, Hardcore = 2 }

public struct PerfilDificultad
{
    public string nombre;
    // Choques en marcha 1 que aguanta el jugador antes del Game Over.
    // En marchas superiores un choque solo baja una marcha, como en la jam.
    public int vidas;
    // Escala la distancia necesaria para subir de marcha. 1 = distancias de la jam
    // (unos 700 tramos sin chocar para llegar al cohete).
    public float multiplicadorDistancia;
    public string descripcion;

    public PerfilDificultad(string nombre, int vidas, float multiplicadorDistancia, string descripcion)
    {
        this.nombre = nombre;
        this.vidas = vidas;
        this.multiplicadorDistancia = multiplicadorDistancia;
        this.descripcion = descripcion;
    }
}

public static class GameSettings
{
    public static readonly PerfilDificultad[] Perfiles =
    {
        new PerfilDificultad("Fácil", 5, 0.35f, "5 vidas, marchas mucho más cortas"),
        new PerfilDificultad("Normal", 3, 0.6f, "3 vidas, marchas más cortas"),
        new PerfilDificultad("Hardcore", 2, 1f, "2 vidas, distancias de la jam original"),
    };

    public static Dificultad Actual = Dificultad.Normal;

    public static PerfilDificultad Perfil
    {
        get { return Perfiles[(int)Actual]; }
    }

    // Segundos en los que el jugador no puede volver a chocar tras un golpe.
    public const float InvulnerabilidadTrasChoque = 1f;

    // Distancia recorrida en la ultima partida, para la pantalla de Game Over.
    public static int UltimaDistancia;

    public static class Escenas
    {
        public const string Intro = "StartVideo";
        public const string Menu = "MainMenu";
        public const string Seleccion = "Dificulty";
        public const string Juego = "mockup";
        public const string Final = "EndVideo";
        public const string GameOver = "GameOver";
    }

    public const string NotaPort =
        "Port web (2026) del juego original de la Global Game Jam 2018, hecho por Juan Carlos (juank) con ayuda de IA. " +
        "Gracias a todo el equipo original.";
}
