using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Gameplay References")]
    public Campfire campfire;
    public PlayerController playerController;
    public PlayerInteract playerInteract;

    [Header("HUD Elements")]
    public Slider fuelSlider;
    public Slider staminaSlider;
    public TMP_Text firewoodText;
    public TMP_Text clockText;

    [Header("Menu & End Panels")]
    public GameObject titlePanel;
    public GameObject winPanel;
    public GameObject losePanel;
    public TMP_Text loseReasonText;

    [Header("Time Settings (2:00 AM to 6:00 AM)")]
    public float secondsPerGameHour = 300f;
    private float elapsedSeconds = 0f;
    private bool isGameActive = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        
        isGameActive = false;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (titlePanel != null) titlePanel.SetActive(true);
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);

        if (campfire != null && fuelSlider != null)
        {
            fuelSlider.maxValue = campfire.maxFuel;
            fuelSlider.value = campfire.currentFuel;
        }

        if (playerController != null && staminaSlider != null)
        {
            staminaSlider.maxValue = playerController.maxStamina;
            staminaSlider.value = playerController.currentStamina;
        }
    }

    void Update()
    {
        if (!isGameActive) return;

        //Update fuel and stamina
        if (campfire != null && fuelSlider != null)
            fuelSlider.value = campfire.currentFuel;

        if (playerController != null && staminaSlider != null)
            staminaSlider.value = playerController.currentStamina;

        //Update sticks counter
        if (playerInteract != null && firewoodText != null)
            firewoodText.text = "Sticks : " + playerInteract.firewoodCount + " / " + playerInteract.maxFirewood;

        //update clock
        elapsedSeconds += Time.deltaTime;
        float totalGameHours = elapsedSeconds / secondsPerGameHour;

        if (totalGameHours >= 4f)
        {
            TriggerWin();
            return;
        }

        int currentHour = 2 + Mathf.FloorToInt(totalGameHours);
        int currentMinute = Mathf.FloorToInt((totalGameHours - Mathf.Floor(totalGameHours)) * 60f);

        if (clockText != null)
            clockText.text = string.Format("{0:00}:{1:00} AM", currentHour, currentMinute);
    }

    public void StartGame()
    {
        if (titlePanel != null) titlePanel.SetActive(false);
        Time.timeScale = 1f;
        isGameActive = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void TriggerWin()
    {
        if (!isGameActive) return;
        isGameActive = false;
        Time.timeScale = 0f;

        if (clockText != null) clockText.text = "06:00 AM";
        if (winPanel != null) winPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void TriggerLose(string reason)
    {
        if (!isGameActive) return;
        isGameActive = false;
        Time.timeScale = 0f;

        if (loseReasonText != null) loseReasonText.text = reason;
        if (losePanel != null) losePanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}