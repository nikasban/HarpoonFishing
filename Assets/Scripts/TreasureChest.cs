using UnityEngine;

public class TreasureChest : MonoBehaviour
{
    [Header("Экран завершения игры")]
    [SerializeField] private GameObject endingPanel;

    private bool opened;
    public void SetEndingPanel(GameObject panel)
    {
        endingPanel = panel;
    }
    public void Interact()
    {
        if (opened)
            return;

        if (GameManager.Instance == null ||
            !GameManager.Instance.AreAllUpgradesMaxed())
            return;

        opened = true;
        Player player = FindAnyObjectByType<Player>();

        if (player != null)
            player.SetGameplayEnabled(false);
        else
            Debug.LogError("TreasureChest: игрок не найден!");

        if (endingPanel != null)
            endingPanel.SetActive(true);
        else
            Debug.LogError("TreasureChest: не назначен Ending Panel!");

        Time.timeScale = 0f;
    }
}
