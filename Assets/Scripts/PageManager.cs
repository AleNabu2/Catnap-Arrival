using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PageManager : MonoBehaviour
{
    public static PageManager instance;

    public int totalPages = 8;
    public int currentPages = 0;

    public TextMeshProUGUI pagesText;

    [Header("Win UI")]
    public GameObject winPanel; // ← agrega un panel de victoria

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UpdateUI();
        
        if (winPanel != null)
            winPanel.SetActive(false);
    }

    public void CollectPage()
    {
        currentPages++;
        UpdateUI();

        Debug.Log("Notas recogidas: " + currentPages);

        if (currentPages >= totalPages)
        {
            Debug.Log("¡Has recogido todas las notas!");
            WinGame();
        }
    }

    void WinGame()
    {
        if (winPanel != null)
            winPanel.SetActive(true);

        Time.timeScale = 0f; // pausa el juego

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game");
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    void UpdateUI()
    {
        if (pagesText != null)
            pagesText.text = currentPages + " / " + totalPages;
    }
}
