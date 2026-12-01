using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopUI : MonoBehaviour
{
    [System.Serializable]
    public class UpgradeRowUI
    {
        public UpgradeType type;
        public Button buyButton;

        [Header("Заполнение полоски по уровням")]
        [Tooltip("Объект Fill должен иметь Image и занимать всю ширину фоновой полоски. Значения задаются отдельно для уровней 1–6: 0 = пусто, 1 = полностью заполнено.")]
        public RectTransform progressBarFill;

        [Range(0f, 1f)]
        public float[] fillAmountsByLevel = new float[6]
        {
            0.1667f, 0.3333f, 0.5f, 0.6667f, 0.8333f, 1f
        };

        [HideInInspector]
        public TMP_Text buyButtonText;
    }

    [SerializeField] private GameObject salePage;
    [SerializeField] private GameObject upgradePage;

    [SerializeField] private TMP_Text pageTitle;
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private TMP_Text statusText;

    [SerializeField] private TMP_Text saleInfoText;
    [SerializeField] private Button sellAllButton;

    [SerializeField] private Button saleMenuButton;
    [SerializeField] private Button upgradeMenuButton;
    [SerializeField] private Button exitMenuButton;
    [SerializeField]
    private UpgradeRowUI[] upgradeRows = new UpgradeRowUI[5];
    [SerializeField] private bool pauseGameWhileOpen = true;

    private bool initialized;
    private bool isOpen;
    private bool showingUpgradePage;

    private float previousTimeScale = 1f;
    private readonly Dictionary<UpgradeType, int> lastPurchaseFrame =
        new Dictionary<UpgradeType, int>();

    private readonly HashSet<Button> registeredBuyButtons =
        new HashSet<Button>();

    void Awake()
    {
        Initialize();
    }

    void Initialize()
    {
        if (initialized)
            return;

        initialized = true;

        if (saleMenuButton != null)
            saleMenuButton.onClick.AddListener(ShowSalePage);

        if (upgradeMenuButton != null)
            upgradeMenuButton.onClick.AddListener(ShowUpgradePage);

        if (exitMenuButton != null)
            exitMenuButton.onClick.AddListener(CloseShop);

        if (sellAllButton != null)
            sellAllButton.onClick.AddListener(SellAllFish);

        if (upgradeRows != null)
        {
            foreach (UpgradeRowUI row in upgradeRows)
            {
                if (row == null || row.buyButton == null)
                    continue;
                if (!registeredBuyButtons.Add(row.buyButton))
                {
                    Debug.LogError(
                        "ShopUI: одна и та же кнопка покупки назначена нескольким строкам. " +
                        "Проверь Upgrade Rows в Inspector.",
                        row.buyButton
                    );
                    continue;
                }

                UpgradeType capturedType = row.type;

                row.buyButton.onClick.AddListener(
                    () => PurchaseUpgrade(capturedType)
                );

                row.buyButtonText =
                    row.buyButton.GetComponentInChildren<TMP_Text>(true);
            }
        }

        ShowSalePage();
    }

    public void OpenShop()
    {
        Initialize();

        if (!isOpen && pauseGameWhileOpen)
        {
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
        }

        isOpen = true;

        gameObject.SetActive(true);

        ShowSalePage();
    }

    public void CloseShop()
    {
        if (isOpen && pauseGameWhileOpen)
            Time.timeScale = previousTimeScale;

        isOpen = false;
        gameObject.SetActive(false);
    }

    public void ClosePanel()
    {
        CloseShop();
    }

    void OnDisable()
    {
        if (isOpen && pauseGameWhileOpen)
            Time.timeScale = previousTimeScale;

        isOpen = false;
    }

    void Update()
    {
        if (!isOpen || GameManager.Instance == null)
            return;

        RefreshCoins();

        if (showingUpgradePage)
            RefreshUpgradePage();
        else
            RefreshSalePage();
    }

    public void ShowSalePage()
    {
        showingUpgradePage = false;

        if (salePage != null)
            salePage.SetActive(true);

        if (upgradePage != null)
            upgradePage.SetActive(false);

        if (pageTitle != null)
            pageTitle.text = "ПРОДАЖА";

        if (statusText != null)
            statusText.text = "";

        RefreshSalePage();
    }

    public void ShowUpgradePage()
    {
        showingUpgradePage = true;

        if (salePage != null)
            salePage.SetActive(false);

        if (upgradePage != null)
            upgradePage.SetActive(true);

        if (pageTitle != null)
            pageTitle.text = "ПРОКАЧКА";

        if (statusText != null)
            statusText.text = "";

        RefreshUpgradePage();
    }

    void RefreshCoins()
    {
        if (coinsText == null || GameManager.Instance == null)
            return;

        coinsText.text = "МОНЕТЫ: " + GameManager.Instance.coins;
    }

    void RefreshSalePage()
    {
        if (GameManager.Instance == null || saleInfoText == null)
            return;

        GameManager gm = GameManager.Instance;

        Dictionary<string, int> fishCounts = new Dictionary<string, int>();
        int totalValue = 0;

        for (int i = 0; i < gm.inventory.Count; i++)
        {
            FishType fish = gm.inventory[i];

            if (fish == null)
                continue;

            string name = string.IsNullOrEmpty(fish.fishName)
                ? "Рыба"
                : fish.fishName;

            if (!fishCounts.ContainsKey(name))
                fishCounts[name] = 0;

            fishCounts[name]++;
            totalValue += gm.GetFishSellPrice(i);
        }

        StringBuilder text = new StringBuilder();
        text.AppendLine("ТВОЙ УЛОВ");
        text.AppendLine();

        if (fishCounts.Count == 0)
        {
            text.AppendLine("У тебя пока нет рыбы.");
        }
        else
        {
            foreach (var fish in fishCounts)
                text.AppendLine(fish.Key + " x" + fish.Value);
        }

        text.AppendLine();
        text.AppendLine(
            "Вес: " + gm.TotalWeight.ToString("F2") +
            " / " + gm.CurrentMaxWeight.ToString("F2") + " кг"
        );
        text.AppendLine("Общая стоимость: " + totalValue + " монет");

        saleInfoText.text = text.ToString();

        if (sellAllButton != null)
            sellAllButton.interactable = gm.inventory.Count > 0;
    }

    void SellAllFish()
    {
        if (GameManager.Instance == null)
            return;

        int earned = GameManager.Instance.SellAllFish();

        if (statusText != null)
        {
            statusText.text = earned > 0
                ? "ПРОДАНО! +" + earned + " МОНЕТ"
                : "НЕЧЕГО ПРОДАВАТЬ";
        }

        RefreshSalePage();
        RefreshCoins();
    }

    void RefreshUpgradePage()
    {
        if (GameManager.Instance == null || upgradeRows == null)
            return;

        GameManager gm = GameManager.Instance;

        foreach (UpgradeRowUI row in upgradeRows)
        {
            if (row == null)
                continue;

            int level = gm.GetUpgradeLevel(row.type);
            int cost = gm.GetUpgradeCost(row.type);

            if (row.progressBarFill != null)
            {
                Image fillImage = row.progressBarFill.GetComponent<Image>();

                if (fillImage != null)
                {
                    fillImage.type = Image.Type.Filled;
                    fillImage.fillMethod = Image.FillMethod.Horizontal;
                    fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;

                    int displayedLevel = Mathf.Clamp(level, 0, 6);

                    if (displayedLevel == 0)
                    {
                        fillImage.fillAmount = 0f;
                    }
                    else if (row.fillAmountsByLevel != null &&
                             row.fillAmountsByLevel.Length >= displayedLevel)
                    {
                        fillImage.fillAmount = Mathf.Clamp01(
                            row.fillAmountsByLevel[displayedLevel - 1]
                        );
                    }
                    else
                    {
                        Debug.LogWarning(
                            "ShopUI: для улучшения " + row.type +
                            " нужно задать шесть значений заполнения.",
                            row.progressBarFill
                        );
                    }
                }
                else
                {
                    Debug.LogWarning(
                        "ShopUI: на Progress Bar Fill отсутствует компонент Image для " + row.type,
                        row.progressBarFill
                    );
                }
            }

            bool isMaxLevel = level >= gm.maxUpgradeLevel;

            if (row.buyButton != null)
                row.buyButton.interactable = !isMaxLevel && gm.coins >= cost;

            if (row.buyButtonText != null)
            {
                row.buyButtonText.text = isMaxLevel ? "МАКС." : cost.ToString();
            }
        }
    }

    void PurchaseUpgrade(UpgradeType type)
    {
        if (GameManager.Instance == null)
            return;

        if (lastPurchaseFrame.TryGetValue(type, out int previousFrame) &&
            previousFrame == Time.frameCount)
        {
            Debug.LogWarning(
                "ShopUI: повторная покупка " + type +
                " в одном кадре проигнорирована. Проверь On Click у кнопки."
            );
            return;
        }

        lastPurchaseFrame[type] = Time.frameCount;

        bool success = GameManager.Instance.TryPurchaseUpgrade(type);

        if (statusText != null)
        {
            statusText.text = success
                ? "УЛУЧШЕНИЕ ПРИОБРЕТЕНО!"
                : "НЕДОСТАТОЧНО МОНЕТ!";
        }

        RefreshUpgradePage();
        RefreshCoins();
    }
}
