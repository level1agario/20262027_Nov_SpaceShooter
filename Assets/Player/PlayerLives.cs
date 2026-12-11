using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(TwinBee))]
public sealed class PlayerLives : MonoBehaviour
{
    private const int StartingLives = 3;

    private const float InvulnerabilityDuration = 3f;
    private const float BlinkInterval = 0.12f;

    private SpriteRenderer shipRenderer;
    private float invulnerableUntil;
    private bool isBlinking;

    [SerializeField] private Image[] hearts = new Image[StartingLives];
    [SerializeField] private GameObject gameOverPanel;

    private int lives;
    private TwinBee shipControl;
    private float scaleBeforeEnd;

    private void Awake()
    {
        lives = StartingLives;
        shipControl = GetComponent<TwinBee>();
        gameOverPanel.SetActive(false);
        updateHearts();
        shipRenderer = GetComponent<SpriteRenderer>();
    }

    public void GetShot()
    {
        if (lives == 0 || Time.time < invulnerableUntil)
            return;

        lives--;
        updateHearts();

        if (lives > 0)
        {
            invulnerableUntil = Time.time + InvulnerabilityDuration;
            isBlinking = true;
            GameAudio.StartDamageLoop();
            return;
        }

        isBlinking = false;
        shipRenderer.enabled = true;
        shipControl.enabled = false;
        gameOverPanel.SetActive(true);
        scaleBeforeEnd = Time.timeScale;
        GameAudio.StopDamageLoop();
        Time.timeScale = 0f;
    }

    private void Update()
    {
        if (!isBlinking)
            return;

        float remaining = invulnerableUntil - Time.time;
        if (remaining <= 0f)
        {
            shipRenderer.enabled = true;
            isBlinking = false;
            GameAudio.StopDamageLoop();
            return;
        }

        float elapsed = InvulnerabilityDuration - remaining;
        shipRenderer.enabled = Mathf.FloorToInt(elapsed / BlinkInterval) % 2 == 0;
    }

    private void updateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
            hearts[i].enabled = i < lives;
    }

    private void OnDestroy()
    {
        if (lives == 0)
            Time.timeScale = scaleBeforeEnd;
    }

    private void OnDisable()
    {
        if (isBlinking)
            GameAudio.StopDamageLoop();
    }
}