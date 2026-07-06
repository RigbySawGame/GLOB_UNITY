using UnityEngine;

// ============================================================
// OXIGENO.CS — Versión actualizada
// ============================================================
// Cambios respecto a tu versión original:
//   + Llama a GameManager.Instance.RecogerO2() para sumar puntos
//   + El mensaje educativo ahora lo maneja el GameManager (ABJ)
// Todo lo demás queda igual (efecto visual, Destroy, etc.)
// ============================================================

public class Oxigeno : MonoBehaviour
{
    [Header("Efecto Visual")]
    public GameObject efectoDestelloPrefab; // Arrastrá el Prefab de partículas

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // 1. Efecto visual (igual que antes)
            if (efectoDestelloPrefab != null)
            {
                GameObject destello = Instantiate(efectoDestelloPrefab, transform.position, Quaternion.identity);
                Destroy(destello, 1f);
            }

            // 2. NUEVO: avisar al GameManager (suma puntaje + muestra mensaje educativo)
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RecogerO2();
            }
            else
            {
                // Si no encontró el GameManager, avisa en consola
                Debug.LogWarning("GameManager no encontrado. ¿Creaste el GameObject GameManager en la escena?");
            }

            Debug.Log("¡Jugador vitalizado con O2!");

            // 3. Destruir el O₂ (igual que antes)
            Destroy(gameObject);
        }
    }
}