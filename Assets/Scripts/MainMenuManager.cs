using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void Jugar()
    {
        // Si el GameManager ya existe (porque regresamos de una partida), reseteamos los datos
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ReiniciarDatosJuego();
        }

        // Cargamos la escena de juego
        SceneManager.LoadScene("EscenaPrincipal");
    }

    public void VerTutorial()
    {
        SceneManager.LoadScene("Tutorial");
    }

    public void VerCreditos()
    {
        SceneManager.LoadScene("Creditos");
    }

    public void SalirDelJuego()
    {
        Debug.Log("Saliendo del juego..."); // Esto solo se ve en el editor de Unity
        Application.Quit(); // Esto cierra el juego final compilado (.exe)
    }
}