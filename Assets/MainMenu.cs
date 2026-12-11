using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameScene;
    [SerializeField] private Button playButton;

    public void Play()
    {
        if (!playButton.interactable)
            return;

        playButton.interactable = false;
        GameAudio.PlayMenuClick();
        SceneManager.LoadSceneAsync(gameScene, LoadSceneMode.Single);
    }
}
