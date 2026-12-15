using UnityEngine;

// Botones de la escena de dificultad (Easy / Medium / Hardcore).
// En la jam el script estaba a medias y sin asignar; en el port lo anade GameFlow al cargar la escena.
public class RoadSelection : MonoBehaviour {

    public bool isEasy;
    public bool isNormal;
    public bool isHardcore;
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Port 2026: antes era OnMouseUp. Ahora la dificultad se elige con el panel de GameFlow;
    // se deja como metodo publico por si se quiere volver a usar el rotulo 3D.
    public void Activar()
    {
        if (audioSource != null) audioSource.Play();

        Dificultad dificultad = Dificultad.Normal;
        if (isEasy) dificultad = Dificultad.Facil;
        else if (isHardcore) dificultad = Dificultad.Hardcore;

        GameFlow.EmpezarPartida(dificultad);
    }
}
