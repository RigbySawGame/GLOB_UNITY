using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    [Header("UI — Arrastra el texto del puntaje")]
    public TMP_Text textoPuntajeFinal;

    void Start()
    {
        // Recuperamos el puntaje guardado mediante PlayerPrefs
        int puntajeFinal = PlayerPrefs.GetInt("PuntajeFinal", 0);
        
        if (textoPuntajeFinal != null)
        {
            textoPuntajeFinal.text = "Puntaje Final: " + puntajeFinal + " pts";
        }
    }

    public void ReintentarJuego()
    {
        // Le decimos al GameManager que limpie los puntos y vidas viejos
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ReiniciarDatosJuego();
        }
        
        // Cargamos la escena de juego de nuevo
        SceneManager.LoadScene("EscenaPrincipal");
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }
}