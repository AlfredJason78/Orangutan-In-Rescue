using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Put this on the "Game Manager" object in the Game scene.
public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public static bool isPaused; // true while the pause menu or win screen is open

    [Header("Player")]
    public PlayerMovement player;
    public CameraFollow cameraFollow;
    public Checkpoint startCheckpoint; // the fire truck you start next to

    [Header("Goal")]
    public int totalOrangutans = 3;

    [Header("HUD")]
    public TMP_Text orangutanText;   // the "0/3" text
    public TMP_Text messageText;
    public Image fadeScreen;         // black image that covers the screen when you die

    [Header("Menus")]
    public GameObject pauseMenu;
    public GameObject winMenu;
    public TMP_Text winText;

    [Header("Sounds")]
    public AudioSource audioSource;
    public AudioClip jumpSound;
    public AudioClip fireOutSound;
    public AudioClip rescueSound;
    public AudioClip checkpointSound;
    public AudioClip deathSound;
    public AudioClip winSound;

    int orangutansSaved;
    Checkpoint currentCheckpoint;
    bool respawning;
    bool won;
    float messageTimer;

    void Awake()
    {
        instance = this;
        isPaused = false;
        Time.timeScale = 1;
    }

    void Start()
    {
        pauseMenu.SetActive(false);
        winMenu.SetActive(false);

        currentCheckpoint = startCheckpoint;
        currentCheckpoint.TurnOn();

        UpdateHUD();
        StartCoroutine(Fade(1, 0));
        ShowMessage("Find and rescue the 3 orangutans!", 4f);
    }

    void Update()
    {
        // Esc opens and closes the pause menu
        if (!won && !respawning && Input.GetKeyDown(KeyCode.Escape))
        {
            if (pauseMenu.activeSelf) Resume();
            else Pause();
        }

        // the message fades out after a few seconds
        messageTimer -= Time.unscaledDeltaTime;
        messageText.alpha = Mathf.Clamp01(messageTimer);
    }

    public void ShowMessage(string text, float seconds = 2.5f)
    {
        messageText.text = text;
        messageTimer = seconds;
    }

    void UpdateHUD()
    {
        orangutanText.text = orangutansSaved + "/" + totalOrangutans;
    }

    // ---------- things that happen in the game ----------

    public void PlayerJumped()
    {
        audioSource.PlayOneShot(jumpSound);
    }

    public void FirePutOut()
    {
        audioSource.PlayOneShot(fireOutSound);
    }

    public void RescueOrangutan()
    {
        orangutansSaved++;
        UpdateHUD();

        if (orangutansSaved >= totalOrangutans)
        {
            Win();
            return;
        }

        audioSource.PlayOneShot(rescueSound);
    }

    public void SetCheckpoint(Checkpoint checkpoint)
    {
        if (checkpoint == currentCheckpoint) return;

        currentCheckpoint.TurnOff();
        currentCheckpoint = checkpoint;
        currentCheckpoint.TurnOn();
        audioSource.PlayOneShot(checkpointSound);
    }

    public void PlayerDied()
    {
        if (respawning || won) return;
        StartCoroutine(Respawn());
    }

    IEnumerator Respawn()
    {
        respawning = true;
        audioSource.PlayOneShot(deathSound);
        yield return new WaitForSeconds(0.3f);
        yield return Fade(0, 1);

        player.Respawn(currentCheckpoint.spawnPoint.position);
        cameraFollow.SnapToTarget();

        yield return Fade(1, 0);
        respawning = false;
    }

    IEnumerator Fade(float from, float to)
    {
        float time = 0;
        float duration = 0.35f;
        while (time < duration)
        {
            time += Time.deltaTime;
            fadeScreen.color = new Color(0, 0, 0, Mathf.Lerp(from, to, time / duration));
            yield return null;
        }
        fadeScreen.color = new Color(0, 0, 0, to);
    }

    void Win()
    {
        won = true;
        SetPaused(true);
        audioSource.PlayOneShot(winSound);
        winText.text = "All " + totalOrangutans + " orangutans are safe!";
        winMenu.SetActive(true);
    }

    // ---------- pause menu ----------

    void SetPaused(bool paused)
    {
        isPaused = paused;
        Time.timeScale = paused ? 0 : 1;

        // forget the last clicked button, otherwise Space (spray) would press it again
        if (!paused && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }

    public void Pause()
    {
        if (won || respawning) return;
        SetPaused(true);
        pauseMenu.SetActive(true);
    }

    public void Resume()
    {
        SetPaused(false);
        pauseMenu.SetActive(false);
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitToMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }
}
