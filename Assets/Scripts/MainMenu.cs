using UnityEngine;

public class MainMenu : MonoBehaviour {

    public bool isStart;
    public bool isCredit;
    public bool isQuit;
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Port 2026: antes era OnMouseUp, que no llega en el build Web. Ahora GameFlow detecta
    // el clic con un rayo en todas las plataformas y llama aqui (asi tampoco se cuela un clic
    // del panel de dificultad al texto 3D de detras).
    public void Activar()
    {
        if (audioSource != null) audioSource.Play();

        // Port 2026: Start lleva a la seleccion de dificultad, que existia pero no estaba en el build.
        if (isStart)
            GameFlow.CargarEscena(GameSettings.Escenas.Seleccion);
        else if (isCredit)
            GameFlow.CargarEscena(GameSettings.Escenas.Final);
        else if (isQuit)
            GameFlow.Salir();
    }
}
