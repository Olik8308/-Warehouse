using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Таймер")]
    public float duration = 90f;
    public TMP_Text timerText;

    [Header("Звуки")]
    public AudioClip explosionSound;

    [Header("Эффекты")]
    public GameObject explosionPrefab;

    [Header("Концовки")]
    public GameObject winScreen;
    public GameObject loseScreen;
    public GameObject kobyakovScreen;
    public float restartDelay = 10f;

    private GameObject dogObject;
    private XRGrabInteractable dog;
    private AudioSource audioSource;

    private float timeLeft;
    private bool started;
    private bool finished;
    private bool resolving;

    void Start()
    {
        dogObject = GameObject.Find("Собачка");

        if (dogObject != null)
            dog = dogObject.GetComponentInChildren<XRGrabInteractable>();

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.loop = false;

        timeLeft = duration;

        if (timerText != null)
            timerText.gameObject.SetActive(false);

        SetScreen(winScreen, false);
        SetScreen(loseScreen, false);
        SetScreen(kobyakovScreen, false);
    }

    void Update()
    {
        if (finished || resolving) return;

        if (!started && dog != null && dog.isSelected)
        {
            started = true;

            if (timerText != null)
                timerText.gameObject.SetActive(true);
        }

        if (!started) return;

        timeLeft = Mathf.Max(0f, timeLeft - Time.deltaTime);

        UpdateTimer();

        if (timeLeft <= 0f)
            Explode();
    }

    void UpdateTimer()
    {
        if (timerText == null) return;

        int seconds = Mathf.CeilToInt(timeLeft);

        timerText.text = $"{seconds / 60:00}:{seconds % 60:00}";
        timerText.color = timeLeft <= 10f ? Color.red : Color.white;
    }

    void Explode()
    {
        if (dogObject != null)
        {
            if (explosionPrefab != null)
                Instantiate(explosionPrefab,
                    dogObject.transform.position,
                    Quaternion.identity);

            dogObject.SetActive(false);
        }

        Lose();

        if (explosionSound != null)
            audioSource.PlayOneShot(explosionSound);
    }


    public bool BeginKobyakovEnding()
    {
        if (finished || resolving) return false;

        resolving = true;

        if (timerText != null)
            timerText.gameObject.SetActive(false);

        return true;
    }
    public bool BeginBathEnding(bool victory, float delay)
    {
        if (finished || resolving) return false;

        resolving = true;

        if (timerText != null)
            timerText.gameObject.SetActive(false);

        StartCoroutine(BathEnding(victory, delay));

        return true;
    }

    IEnumerator BathEnding(bool victory, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (victory)
            Win();
        else
            Lose();
    }

    public void Win()
    {
        Finish(winScreen, "ПОБЕДА");
    }

    public void Lose()
    {
        Finish(loseScreen, "ПОРАЖЕНИЕ");
    }

    public void KobyakovEnding()
    {
        Finish(kobyakovScreen, "КОБЯКОВ");
    }

    void Finish(GameObject screen, string result)
    {
        if (finished) return;

        finished = true;

        if (timerText != null)
            timerText.gameObject.SetActive(false);

        SetScreen(screen, true);

        Debug.Log(result);

        Invoke(nameof(RestartGame), restartDelay);
    }

    void SetScreen(GameObject screen, bool active)
    {
        if (screen != null)
            screen.SetActive(active);
    }

    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}