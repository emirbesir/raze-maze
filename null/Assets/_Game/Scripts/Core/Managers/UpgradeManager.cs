using System.Linq.Expressions;
using UnityEngine;

public class UpgradeManager : SingletonMonoBehaviour<UpgradeManager>
{
    [Header("References")]
    [SerializeField] private RatVisionRealistic ratVisionEffect;

    [Header("Vision Upgrade Settings")]
    [SerializeField] private int maxVisionLevel = 5;
    [SerializeField] private int currentVisionLevel = 0;
    [Header("Sniff Upgrade Settings")]
    [SerializeField] private int maxSniffLevel = 3;
    [SerializeField] private int currentSniffLevel = 0;
    [Header("Hear Upgrade Settings")]
    [SerializeField] private int maxHearLevel = 3;
    [SerializeField] private int currentHearLevel = 0;

    // Public getters for UI or other systems
    public int VisionLevel => currentVisionLevel;
    public int SniffLevel => currentSniffLevel;
    public int HearLevel => currentHearLevel;
    public int MaxVisionLevel => maxVisionLevel;
    public int MaxSniffLevel => maxSniffLevel;
    public int MaxHearLevel => maxHearLevel;

    protected override void Awake()
    {
        base.Awake();

    }

    private void Start()
    {
        //LoadUpgrades();
        ApplyAllUpgrades();
                if (ratVisionEffect == null)
        {
            ratVisionEffect = FindObjectOfType<RatVisionRealistic>();
            if (ratVisionEffect == null)
            {
                Debug.LogWarning("[UpgradeManager] RatVisionRealistic not found in the scene.");
                ratVisionEffect = Camera.main?.GetComponent<RatVisionRealistic>();
                if (ratVisionEffect == null)
                {
                    Debug.LogError("[UpgradeManager] RatVisionRealistic component not found on the main camera.");
                    
                }
            }



        }
    }

    private void OnEnable()
    {
        GameEvents.OnCheeseInteracted += HandleVisionUpgraded;
        GameEvents.OnSniffUpgraded += HandleSniffUpgraded;
        GameEvents.OnHearUpgraded += HandleHearUpgraded;
    }

    private void OnDisable()
    {
        GameEvents.OnCheeseInteracted -= HandleVisionUpgraded;
        GameEvents.OnSniffUpgraded -= HandleSniffUpgraded;
        GameEvents.OnHearUpgraded -= HandleHearUpgraded;
    }

    private void HandleVisionUpgraded(object sender, System.EventArgs e)
    {   
        if (ratVisionEffect == null)
        {
            ratVisionEffect = FindObjectOfType<RatVisionRealistic>();
            if (ratVisionEffect == null)
            {
                Debug.LogWarning("[UpgradeManager] RatVisionRealistic not found in the scene.");
                ratVisionEffect = Camera.main?.GetComponent<RatVisionRealistic>();
                if (ratVisionEffect == null)
                {
                    Debug.LogError("[UpgradeManager] RatVisionRealistic component not found on the main camera.");
                    return;
                }
            }
        }
        if (currentVisionLevel < maxVisionLevel)
        {
            currentVisionLevel++;
            if (ratVisionEffect != null)
            {
                Debug.Log("Upgrading vision from level " + currentVisionLevel + " to level " + (int) currentVisionLevel + 1);
                ratVisionEffect.UpgradeVision(currentVisionLevel);
            }
            //SaveUpgrades();
        }
    }

    private void HandleSniffUpgraded(object sender, System.EventArgs e)
    {
        if (currentSniffLevel < maxSniffLevel)
        {
            currentSniffLevel++;
            // Implement sniff upgrade effects here
            //SaveUpgrades();
        }
    }

    private void HandleHearUpgraded(object sender, System.EventArgs e)
    {
        if (currentHearLevel < maxHearLevel)
        {
            currentHearLevel++;
            // Implement hear upgrade effects here
            //SaveUpgrades();
        }
    }

    // private void LoadUpgrades()
    // {
    //     if (SaveManager.Instance == null)
    //     {
    //         Debug.LogWarning("[UpgradeManager] SaveManager not found, using default upgrade levels.");
    //         return;
    //     }

    //     SaveData data = SaveManager.Instance.Load();
    //     currentVisionLevel = Mathf.Clamp(data.visionLevel, 0, maxVisionLevel);
    //     currentSniffLevel = Mathf.Clamp(data.sniffLevel, 0, maxSniffLevel);
    //     currentHearLevel = Mathf.Clamp(data.hearLevel, 0, maxHearLevel);
    // }

    // private void SaveUpgrades()
    // {
    //     if (SaveManager.Instance == null)
    //     {
    //         Debug.LogWarning("[UpgradeManager] SaveManager not found, cannot save upgrades.");
    //         return;
    //     }

    //     SaveData data = SaveManager.Instance.Load();
    //     data.visionLevel = currentVisionLevel;
    //     data.sniffLevel = currentSniffLevel;
    //     data.hearLevel = currentHearLevel;
    //     SaveManager.Instance.Save(data);
    // }

    private void ApplyAllUpgrades()
    {
        // Apply vision upgrades
        if (ratVisionEffect != null && currentVisionLevel > 0)
        {
            ratVisionEffect.UpgradeVision(currentVisionLevel);
        }

        // Apply sniff upgrades
        // TODO: Implement sniff effect application

        // Apply hear upgrades
        // TODO: Implement hear effect application
    }

    public void ResetUpgrades()
    {
        currentVisionLevel = 0;
        currentSniffLevel = 0;
        currentHearLevel = 0;
        //SaveUpgrades();
        ApplyAllUpgrades();
    }
}
