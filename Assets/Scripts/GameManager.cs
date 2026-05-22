using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Puan")]
    private int currentScore = 0;
    public Text scoreText;

    [Header("PowerUp Seçim Ekranı")]
    public GameObject powerUpPanel;
    public Button speedButton;
    public Button fireRateButton;
    public Button damageButton;
    public float timeScaleDuringSelection = 0f;

    [Header("PowerUp Etkileri")]
    public float speedIncreaseAmount = 2f;
    public float fireRateIncreaseAmount = 3f;
    public int magIncreaseAmount = 15;

    private int nextPowerUpThreshold = 1000;
    private bool isWaitingForPowerUp = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        powerUpPanel.SetActive(false);
        UpdateScoreUI();

        speedButton.onClick.AddListener(() => SelectPowerUp(0));
        fireRateButton.onClick.AddListener(() => SelectPowerUp(1));
        damageButton.onClick.AddListener(() => SelectPowerUp(2));
    }

    public void AddScore(int amount)
    {
        currentScore += amount;
        UpdateScoreUI();

        if (!isWaitingForPowerUp && currentScore >= nextPowerUpThreshold)
        {
            nextPowerUpThreshold += 1000;
            StartPowerUpSelection();
        }
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + currentScore;
    }

    private void StartPowerUpSelection()
    {
        isWaitingForPowerUp = true;
        Time.timeScale = timeScaleDuringSelection;
        powerUpPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void SelectPowerUp(int powerUpIndex)
    {
        switch (powerUpIndex)
        {
            case 0:
                ApplySpeedBoost();
                break;
            case 1:
                ApplyFireRateBoost();
                break;
            case 2:
                ApplyMagBoost();
                break;
        }


        powerUpPanel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        isWaitingForPowerUp = false;
    }

    private void ApplySpeedBoost()
    {
        RB_FPSController player = FindAnyObjectByType<RB_FPSController>();
        if (player != null)
        {
            player.walkSpeed += speedIncreaseAmount;
            player.runSpeed += speedIncreaseAmount;
            Debug.Log("Hız artırıldı! Yürüme: " + player.walkSpeed + " Koşma: " + player.runSpeed);
        }
    }

    private void ApplyFireRateBoost()
    {
        Weapon weapon = FindAnyObjectByType<Weapon>();
        if (weapon != null)
        {
            weapon.fireRate += fireRateIncreaseAmount;
            Debug.Log("Ateş hızı artırıldı! Yeni ateş hızı: " + weapon.fireRate);
        }
    }

    private void ApplyMagBoost()
    {
        Weapon weapon = FindAnyObjectByType<Weapon>();
        if (weapon != null)
        {
            weapon.magazineSize += magIncreaseAmount;
            Debug.Log("Mermi artırıldı! Yeni sayı: " + weapon.magazineSize);
        }
    }
}