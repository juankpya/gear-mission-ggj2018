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
    // Escala la velocidad de la partida: lo que avanza el coche del jugador y lo que avanzan los
    // demas vehiculos. Con menos de 1 el trafico y los obstaculos se acercan mas despacio y hay
    // mas tiempo para esquivar (el giro no cambia). 1 = velocidad de la jam.
    public float multiplicadorVelocidad;
    // Probabilidad de que cada tramo nuevo de carretera traiga un vehiculo u obstaculo.
    // En la jam salia siempre uno (1). Los power ups no cambian.
    public float probabilidadTrafico;
    public string descripcion;

    public PerfilDificultad(string nombre, int vidas, float multiplicadorDistancia, float multiplicadorVelocidad,
                            float probabilidadTrafico, string descripcion)
    {
        this.nombre = nombre;
        this.vidas = vidas;
        this.multiplicadorDistancia = multiplicadorDistancia;
        this.multiplicadorVelocidad = multiplicadorVelocidad;
        this.probabilidadTrafico = probabilidadTrafico;
        this.descripcion = descripcion;
    }
}

public static class GameSettings
{
    public static readonly PerfilDificultad[] Perfiles =
    {
        //                    nombre      vidas distancia velocidad trafico
        new PerfilDificultad("Fácil",    5,    0.35f,    0.75f,    0.55f, "5 vidas, tráfico lento y escaso"),
        new PerfilDificultad("Normal",   3,    0.6f,     0.9f,     0.8f,  "3 vidas, algo menos de tráfico"),
        new PerfilDificultad("Hardcore", 2,    1f,       1f,       1f,    "2 vidas, como en la jam original"),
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
