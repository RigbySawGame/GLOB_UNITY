using UnityEngine;
using UnityEngine.SceneManagement;

// ============================================================
// VIRUSPATROL.CS — Versión actualizada
// ============================================================
// Cambios respecto a tu versión original:
//   + En vez de reiniciar la escena directamente, llama a
//     GameManager.Instance.PerderVida()
//   + Si el GameManager no existe (por si acaso), mantiene
//     el comportamiento original de reiniciar la escena
//   + Se agrega invulnerabilidad temporal (0.1s) para evitar
//     que 3 virus distintos quiten 3 vidas en el mismo frame
// El movimiento de patrulla queda exactamente igual.
// ============================================================

public class VirusPatrol : MonoBehaviour
{
    [Header("Movimiento")]
    public Transform puntoA;
    public Transform puntoB;
    public float velocidad = 2f;

    private Vector3 destinoActual;

    // ── Control de daño ─────────────────────────────────────
    // Evita que el jugador reciba daño múltiples veces seguidas
    private static float tiempoUltimoDaño = -10f;
    private const float cooldownDaño = 1.0f; // segundos entre daños

    void Start()
    {
        if (puntoA != null)
            destinoActual = puntoA.position;
    }

    void Update()
    {
        // Movimiento de patrulla (igual que antes)
        if (puntoA != null && puntoB != null)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, destinoActual, velocidad * Time.deltaTime);

            if (Vector3.Distance(transform.position, destinoActual) < 0.1f)
            {
                destinoActual = (destinoActual == puntoA.position)
                    ? puntoB.position
                    : puntoA.position;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        // Cooldown: evita perder varias vidas en el mismo instante
        if (Time.time - tiempoUltimoDaño < cooldownDaño) return;
        tiempoUltimoDaño = Time.time;

        Debug.Log("¡El jugador fue tocado por un virus!");

        if (GameManager.Instance != null)
        {
            // NUEVO: el GameManager decide si ir a Game Over o solo restar vida
            GameManager.Instance.PerderVida();
        }
        else
        {
            // Fallback: comportamiento original por si no existe el GameManager
            Debug.LogWarning("GameManager no encontrado. Reiniciando escena...");
            string nombreEscena = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene(nombreEscena);
        }
    }
}