using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    public GameObject mainPanel;
    public GameObject instructionsPanel;

    // Cargar el juego
    public void StartGame()
    {
        SceneManager.LoadScene("Game"); // Tu escena del juego
    }

    // Mostrar instrucciones
    public void ShowInstructions()
    {
        mainPanel.SetActive(false);
        instructionsPanel.SetActive(true);
    }

    // Volver al menú
    public void BackToMenu()
    {
        instructionsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    // Salir del juego (opcional)
    public void QuitGame()
    {
        Application.Quit();
    }
}
