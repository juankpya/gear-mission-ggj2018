using System.Collections;
using UnityEngine;

// Jugador. Cambios del port 2026 (los campos publicos no cambian, para no romper el prefab):
//  - Vidas y Game Over: chocar en marcha 1 quita una vida (GameFlow.PerderVida).
//  - Distancia por marcha escalada segun la dificultad (GameSettings).
//  - Tras el monster truck solo se sube UNA marcha aunque se pasara el umbral varias veces.
//  - El cohete sube a velocidad constante (antes multiplicaba dos veces por Time.deltaTime y dependia de los FPS).
//  - Al chocar se oculta el vehiculo entero, no solo el objeto del collider.
//  - El contador de engranajes se reinicia al empezar cada partida.
public class Cube : MonoBehaviour {
    public float Speed;
    public float offset;

    // Unidades por segundo. Cuando el cohete despega se pone a VelocidadSubidaCohete.
    private float Elevation = 0;

    // Lo que subia el cohete en la jam a 60 FPS (300 * dt * dt por fotograma = 5 u/s).
    public const float VelocidadSubidaCohete = 5f;

    public float LeftLimit;

    public float RightLimit;

    public GameObject[] PlayerModels; // 0= Monster Truck, 1 = Marcha 1, 2 = Marcha 2, 3 = Marcha 3, 4 = Marcha 4, 5 = Marcha 5, 6 = Cohete

    private int ActualState = 1;

    private int State = 1;

    private int PreState = 1;

    private float CountDown = 1;

    private Vector3 Size;

    private CharacterController cc;

    public static int gearCount = 0;
    private int gearLimit = 300;

    public GameObject camera;
    public GameObject badParticles;
    public GameObject goodParticles;

    private bool inGame = true;

    public AudioSource source;
    public AudioClip clip;

    // Port 2026
    public static Cube Instance { get; private set; }
    private bool subidaPendiente = false;
    private float invulnerableHasta = 0f;

    public int Marcha { get { return ActualState; } }
    public float ProgresoMarcha { get { return gearLimit > 0 ? Mathf.Clamp01((float)gearCount / gearLimit) : 0f; } }

	void Start () {
        cc = GetComponent<CharacterController>();
        Instance = this;
        gearCount = 0;
	}

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

	void Update () {
        if (GameFlow.EnPausa) return;

        CheckState();
        CheckGear();
        float horizontal = Input.GetAxis("Horizontal");
        // Port 2026: el avance se escala con la dificultad; el giro no, para que en Facil se esquive igual de rapido.
        float avance = Speed * GameSettings.Perfil.multiplicadorVelocidad;
        cc.Move(new Vector3(horizontal * Speed / 2 * Time.deltaTime, Elevation * Time.deltaTime, avance * Time.deltaTime));
        if (horizontal < 0)
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(new Vector3(0,-45,0)), Speed/2 * Time.deltaTime);
        }
        else if (horizontal > 0)
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(new Vector3(0, 45, 0)), 1 * Speed/2 * Time.deltaTime);
        }
        else
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(new Vector3(0, 0, 0)), 1 * Speed * Time.deltaTime);
        }
        float newX = Mathf.Clamp(transform.position.x, LeftLimit, RightLimit);
        transform.position = new Vector3(newX, transform.position.y, transform.position.z);

        if (inGame && transform.position.y > 35)
        {
            inGame = false;
            GameFlow.CargarEscena(GameSettings.Escenas.Final);
        }
    }

    // El collider puede estar en un hijo del vehiculo; se busca la raiz del obstaculo instanciado.
    private static GameObject RaizDelObstaculo(Collider other)
    {
        var movil = other.GetComponentInParent<ObstacleMovement>();
        if (movil != null) return movil.gameObject;
        var autoDestroy = other.GetComponentInParent<AutoDestroy>();
        if (autoDestroy != null) return autoDestroy.gameObject;
        return other.gameObject;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PowerUp"))
        {
            other.gameObject.SetActive(false);
            if (ActualState == 6) return; // el cohete ya ha despegado
            CountDown = 0;
            if(ActualState != 0)
            {
                camera.GetComponent<FollowPlayer>().ChangeSound(1);
                PreState = ActualState;
            }
            ChangeModel(0);
        }

        else if (other.gameObject.CompareTag("Obstacle"))
        {
            GameObject obstaculo = RaizDelObstaculo(other);

            if (Time.time < invulnerableHasta)
            {
                // Recien golpeado: se atraviesa el obstaculo sin otro castigo.
                obstaculo.SetActive(false);
                return;
            }

            GameObject badParticleNew = Instantiate(badParticles,this.transform.position, Quaternion.identity);
            badParticleNew.transform.parent = gameObject.transform;
            camera.GetComponent<ScreenShake>().setShake(2);
            obstaculo.SetActive(false);

            source.PlayOneShot(clip);

            // Monster truck: aplasta sin castigo. Cohete: ya ha ganado.
            if (ActualState == 0 || ActualState == 6) return;

            invulnerableHasta = Time.time + GameSettings.InvulnerabilidadTrasChoque;
            if (ActualState > 1)
            {
                ChangeModel(ActualState - 1);
                gearCount = 0;
            }
            else
            {
                GameFlow.PerderVida();
            }
        }

    }

    private IEnumerator Prueba()
    {
        while (ActualState == 0)
        {
            yield return null;
        }

        if (ActualState != 6 && ActualState != 0)
        {
            ChangeModel(ActualState + 1);
            camera.GetComponent<FollowPlayer>().CreateLabel(ActualState - 1);
        }
        subidaPendiente = false;
    }

    public void ChangeModel(int model)
    {
        PlayerModels[ActualState].gameObject.SetActive(false);

        PlayerModels[model].gameObject.SetActive(true);

        ActualState = model;
    }

    private int Limite(int distanciaJam)
    {
        return Mathf.Max(1, Mathf.RoundToInt(distanciaJam * GameSettings.Perfil.multiplicadorDistancia));
    }

    private void CheckState()
    {

        switch (ActualState)
        {
            case 0:
                Speed = 10 * offset;
                CountDown = CountDown + 1 * Time.deltaTime;
                if (CountDown > 12){
                    ChangeModel(PreState);
                    camera.GetComponent<FollowPlayer>().ChangeSound(0);
                }
                break;

            case 1:
                Speed = 5 * offset;
                gearLimit = Limite(100);
                break;
            case 2:
                Speed = 6 * offset;
                gearLimit = Limite(300);
                break;
            case 3:
                Speed = 7 * offset;
                gearLimit = Limite(500);
                break;
            case 4:
                Speed = 8 * offset;
                gearLimit = Limite(800);
                break;
            case 5:
                Speed = 9 * offset;
                gearLimit = Limite(1100);
                break;
            case 6:
                Speed = 0 * offset;
                Elevation = VelocidadSubidaCohete;
                break;
        }
    }

    private void CheckGear(){
        // Una sola subida pendiente a la vez: durante el monster truck el contador sigue
        // sumando, y antes cada umbral superado lanzaba otra corrutina y al acabar el
        // truck se subian varias marchas de golpe.
        if (subidaPendiente || ActualState == 6) return;
        if(gearCount > gearLimit){
            gearCount = 0;
            subidaPendiente = true;
            GameObject goodParticleNew = Instantiate(goodParticles,this.transform.position, Quaternion.identity);
            goodParticleNew.transform.parent = gameObject.transform;
            StartCoroutine(Prueba());
        }
    }

}
