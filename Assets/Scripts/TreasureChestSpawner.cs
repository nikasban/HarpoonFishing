using UnityEngine;

public class TreasureChestSpawner : MonoBehaviour
{
    [Header("Сундук")]
    [SerializeField] private TreasureChest chestPrefab;

    [Header("Область появления")]
    [SerializeField] private float minX = -30f;
    [SerializeField] private float maxX = 30f;
    [SerializeField] private float seabedY = -80f;
    [SerializeField] private GameObject endingPanel;
    private bool chestSpawned;

    void Update()
    {
        if (chestSpawned)
            return;

        if (GameManager.Instance == null || chestPrefab == null)
            return;

        if (!GameManager.Instance.AreAllUpgradesMaxed())
            return;

        SpawnChest();
    }

    private void SpawnChest()
    {
        chestPrefab.SetEndingPanel(endingPanel);
        float randomX = Random.Range(minX, maxX);

        Vector3 spawnPosition = new Vector3(
            randomX,
            seabedY,
            0f
        );

        TreasureChest chest = Instantiate(
            chestPrefab,
            spawnPosition,
            Quaternion.identity
        );

        chestSpawned = true;

        Debug.Log(
            "Сундук появился на дне! Координаты: " +
            spawnPosition
        );
    }
}
