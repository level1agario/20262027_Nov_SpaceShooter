using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(TwinBee))]
public sealed class PlayerLives : MonoBehaviour
{
    private const int StartingLives = 3;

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
    }

    public void GetShot()
    {
        if (lives == 0)
            return;

        lives--;
        updateHearts();

        if (lives == 0)
        {
            shipControl.enabled = false;
            gameOverPanel.SetActive(true);
            scaleBeforeEnd = Time.timeScale;
            Time.timeScale = 0f;
        }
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
}