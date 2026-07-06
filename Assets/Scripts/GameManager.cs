using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI — Arrastra desde el Canvas (Solo primera vez)")]
    public TMP_Text scoreText;
    public TMP_Text vidasText;
    public TMP_Text mensajeEducativo;

    [Header("Respawn")]
    public Transform puntoRespawn;

    [Header("Configuracion de juego")]
    public int vidasIniciales  = 3;
    public int puntosPorO2     = 10;
    public int puntosExtraVida = 50;
    public float duracionMensaje = 2.5f;

    [Header("Escenas")]
    public string nombreEscenaGameOver = "GameOver";

    private int puntaje;
    private int vidas;
    private int umbralProximaVida;
    private GameObject jugador;

    private string[] mensajes = new string[]
    {
        "La hemoglobina transporta el O2 por todo el cuerpo",
        "Los eritrocitos llevan O2 desde los pulmones a los tejidos",
        "Sin O2, las celulas no pueden producir energia ATP",
        "La sangre oxigenada es de color rojo brillante",
        "El corazon bombea 5 litros de sangre por minuto",
        "Los globulos rojos viven aproximadamente 120 dias",
        "El O2 entra a la sangre a traves de los alveolos pulmonares"
    };

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        ReiniciarDatosJuego();
        BuscarReferenciasEnEscena();
    }

    // ── GESTIÓN DE ESCENAS (NUEVO) ─────────────────────────
    
    void OnEnable()  { SceneManager.sceneLoaded += OnSceneLoaded; }
    void OnDisable() { SceneManager.sceneLoaded -= OnSceneLoaded; }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Cada vez que se cargue una escena de juego, reconectamos los cables automáticamente
        if (scene.name == "EscenaPrincipal" || scene.name == "Nivel1" || scene.name == "Nivel2")
        {
            BuscarReferenciasEnEscena();
        }
    }

    private void BuscarReferenciasEnEscena()
    {
        // Busca al nuevo jugador y el punto de respawn en la jerarquía activa
        jugador = GameObject.FindWithTag("Player");
        
        GameObject spawnObj = GameObject.Find("PuntoSpawn");
        if (spawnObj != null) puntoRespawn = spawnObj.transform;

        // Busca los componentes de texto por el nombre exacto que tienen en tu Canvas
        GameObject scoreObj = GameObject.Find("ScoreText");
        if (scoreObj != null) scoreText = scoreObj.GetComponent<TMP_Text>();

        GameObject vidasObj = GameObject.Find("VidasText");
        if (vidasObj != null) vidasText = vidasObj.GetComponent<TMP_Text>();

        GameObject mensajeObj = GameObject.Find("MensajeText");
        if (mensajeObj != null) mensajeEducativo = mensajeObj.GetComponent<TMP_Text>();

        if (mensajeEducativo != null)
            mensajeEducativo.gameObject.SetActive(false);

        ActualizarUI();
        RespawnJugador();
    }

    public void ReiniciarDatosJuego()
    {
        puntaje           = 0;
        vidas             = vidasIniciales;
        umbralProximaVida = puntosExtraVida;
    }

    // ── PUNTAJE ────────────────────────────────────────────

    public void RecogerO2()
    {
        puntaje += puntosPorO2;

        if (puntaje >= umbralProximaVida)
        {
            vidas++;
            umbralProximaVida += puntosExtraVida;
            Debug.Log("Vida extra ganada! Total: " + vidas);
        }

        MostrarMensajeEducativo();
        ActualizarUI();
    }

    // ── VIDAS Y RESPAWN ────────────────────────────────────

    public void PerderVida()
    {
        vidas--;
        ActualizarUI();
        Debug.Log("Vida perdida. Vidas restantes: " + vidas);

        if (vidas <= 0)
        {
            // Guardamos el puntaje de forma persistente para la pantalla de GameOver
            PlayerPrefs.SetInt("PuntajeFinal", puntaje);
            PlayerPrefs.Save();

            // Cargamos la escena directamente
            SceneManager.LoadScene(nombreEscenaGameOver);
        }
        else
        {
            RespawnJugador();
        }
    }

    private void RespawnJugador()
    {
        if (jugador == null)
            jugador = GameObject.FindWithTag("Player");

        if (jugador == null)
        {
            Debug.LogError("Jugador no encontrado. Asegurate que tiene el tag Player.");
            return;
        }

        if (puntoRespawn != null)
        {
            jugador.transform.position = puntoRespawn.position;

            Rigidbody2D rb = jugador.GetComponent<Rigidbody2D>();
            if (rb != null)
                rb.linearVelocity = Vector2.zero;

            Debug.Log("Jugador respawneado en: " + puntoRespawn.position);
        }
        else
        {
            Debug.LogWarning("PuntoRespawn no asignado en el GameManager.");
        }
    }

    // ── UI ─────────────────────────────────────────────────

    private void ActualizarUI()
    {
        if (scoreText != null)
            scoreText.text = "O2: " + puntaje + " pts";

        if (vidasText != null)
            vidasText.text = GenerarCorazones(Mathf.Max(0, vidas));
    }

    private string GenerarCorazones(int cantidad)
    {
        string resultado = "";
        for (int i = 0; i < cantidad; i++)
            resultado += "♥ ";
        return resultado.Trim();
    }

    // ── MENSAJE EDUCATIVO (ABJ) ────────────────────────────

    private void MostrarMensajeEducativo()
    {
        if (mensajeEducativo == null) return;

        string msg = mensajes[Random.Range(0, mensajes.Length)];
        mensajeEducativo.text = msg;
        mensajeEducativo.gameObject.SetActive(true);

        CancelInvoke(nameof(OcultarMensaje));
        Invoke(nameof(OcultarMensaje), duracionMensaje);
    }

    private void OcultarMensaje()
    {
        if (mensajeEducativo != null)
            mensajeEducativo.gameObject.SetActive(false);
    }

    // ── GETTERS ────────────────────────────────────────────

    public int GetPuntaje() => puntaje;
    public int GetVidas()   => vidas;
}