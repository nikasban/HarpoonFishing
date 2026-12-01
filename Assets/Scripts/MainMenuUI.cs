using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject controlsHintPanel;

    [Header("Player")]
    [SerializeField] private Player player;

    [Header("Gameplay UI")]
    [SerializeField] private GameObject gameplayUI;

    private void Awake()
    {
        if (player == null)
            player = FindAnyObjectByType<Player>();

        if (gameplayUI != null)
            gameplayUI.SetActive(false);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);
        else
            Debug.LogError("MainMenuUI: не назначен MainMenuPanel!");

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (controlsHintPanel != null)
            controlsHintPanel.SetActive(false);
        else
            Debug.LogError("MainMenuUI: не назначен ControlsHintPanel!");

        if (player != null)
            player.SetGameplayEnabled(false);
        else
            Debug.LogError("MainMenuUI: Player не найден!");
    }

    public void PlayGame()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (GameManager.Instance != null &&
            !GameManager.Instance.HasSeenControlsHint)
        {
            if (mainMenuPanel != null)
                mainMenuPanel.SetActive(false);

            if (controlsHintPanel != null)
            {
                controlsHintPanel.SetActive(true);
                return;
            }

            Debug.LogError(
                "MainMenuUI: ControlsHintPanel не назначен!"
            );
        }
        StartGameplay();
    }

    public void ConfirmControlsHint()
    {
        if (GameManager.Instance != null)
        {

            GameManager.Instance.MarkControlsHintSeen();
        }
        else
        {
            Debug.LogError(
                "MainMenuUI: GameManager не найден!"
            );
        }

        if (controlsHintPanel != null)
            controlsHintPanel.SetActive(false);

        StartGameplay();
    }

    private void StartGameplay()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (controlsHintPanel != null)
            controlsHintPanel.SetActive(false);

        if (gameplayUI != null)
            gameplayUI.SetActive(true);

        if (player != null)
            player.SetGameplayEnabled(true);
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (controlsHintPanel != null)
            controlsHintPanel.SetActive(false);

        if (gameplayUI != null)
            gameplayUI.SetActive(false);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);

        if (player != null)
            player.SetGameplayEnabled(false);
    }
    public void ReloadSceneToMainMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
