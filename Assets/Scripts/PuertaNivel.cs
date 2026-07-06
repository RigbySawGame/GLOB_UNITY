using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Opcional: por si quieres mostrar un texto en pantalla

public class PuertaNivel : MonoBehaviour
{
    [Header("Configuración de Escena")]
    [Tooltip("Nombre exacto de la escena a la que quieres viajar")]
    public string nombreSiguienteEscena;

    [Header("UI Indicador (Opcional)")]
    [Tooltip("Un objeto de texto (ej. 'Presiona E para entrar') que se active al estar cerca")]
    public GameObject indicadorTexto;

    private bool jugadorCerca = false;

    void Start()
    {
        // Aseguramos que el indicador empiece oculto
        if (indicadorTexto != null)
        {
            indicadorTexto.SetActive(false);
        }
    }

    void Update()
    {
        // Si el jugador está en la zona y presiona la tecla 'E'
        if (jugadorCerca && Input.GetKeyDown(KeyCode.E))
        {
            CambiarDeNivel();
        }
    }

    private void CambiarDeNivel()
    {
        if (!string.IsNullOrEmpty(nombreSiguienteEscena))
        {
            // Opcional: Si quieres reiniciar o guardar algo en el GameManager antes de irte
            // GameManager.Instance.MetodoQueQuieras();

            SceneManager.LoadScene(nombreSiguienteEscena);
        }
        else
        {
            Debug.LogWarning("¡No has asignado el nombre de la siguiente escena en el Inspector!");
        }
    }

    // Detectar cuando el jugador entra al área de la puerta
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorCerca = true;
            if (indicadorTexto != null)
            {
                indicadorTexto.SetActive(true);
            }
        }
    }

    // Detectar cuando el jugador se aleja de la puerta
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorCerca = false;
            if (indicadorTexto != null)
            {
                indicadorTexto.SetActive(false);
            }
        }
    }
}