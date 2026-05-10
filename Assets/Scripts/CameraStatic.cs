using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class CameraStatic : MonoBehaviour
{
    [Header("Static Effect")]
    public RawImage staticImage;
    public float fadeSpeed = 2f;

    private float targetAlpha = 0f;
    public bool isStaticOn = false;

    [Header("Static Sound")]
    public AudioSource staticAudio;   // ← NUEVO

    [Header("Death Settings")]
    public float killTime = 8f;
    private float staticTimer = 0f;

    [Header("Screamer Settings")]
    public VideoPlayer screamerPlayer;

    void Start()
    {
        if (staticAudio != null)
            staticAudio.loop = true;  // asegurar que es loop
    }

    void Update()
    {
        // ***** FADE DE LA ESTÁTICA *****
        Color c = staticImage.color;
        c.a = Mathf.MoveTowards(c.a, targetAlpha, Time.deltaTime * fadeSpeed);
        staticImage.color = c;

        // ***** CONTADOR DE MUERTE *****
        if (isStaticOn)
        {
            staticTimer += Time.deltaTime;

            if (staticTimer >= killTime)
            {
                TriggerDeath();
            }
        }
        else
        {
            staticTimer = 0f;
        }
    }

    public void ShowStatic()
    {
        targetAlpha = 0.7f;
        isStaticOn = true;

        if (staticAudio != null && !staticAudio.isPlaying)
            staticAudio.Play();
    }

    public void HideStatic()
    {
        targetAlpha = 0f;
        isStaticOn = false;

        if (staticAudio != null && staticAudio.isPlaying)
            staticAudio.Stop();
    }

    void TriggerDeath()
    {
        if (!screamerPlayer.isPlaying)
        {
            // APAGAR ESTÁTICA TOTALMENTE ANTES DEL SCREAMER
            staticImage.gameObject.SetActive(false);
            isStaticOn = false;
            targetAlpha = 0f;

            // Activamos y reproducimos el screamer
            screamerPlayer.gameObject.SetActive(true);
            screamerPlayer.Play();

            // Congelar juego (opcional)
            Time.timeScale = 0f;

            // Cuando termine el video, ir a escena GameOver
            screamerPlayer.loopPointReached += OnScreamerFinished;
        }
    }


    void OnScreamerFinished(VideoPlayer vp)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameOver");
    }
}
