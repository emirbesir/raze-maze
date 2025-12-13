using UnityEngine;

public class RatVisionManager : MonoBehaviour
{
    // Bu scripti diðer scriptlerden kolayca bulmak için (Singleton)
    public static RatVisionManager Instance;

    [Header("Anlýk Görme Seviyesi")]
    public VisionLevel currentVision = VisionLevel.Moderate;

    private void Awake()
    {
        // Oyunda sadece tek bir fare var, o da benim diyoruz.
        if (Instance == null)
        {
            Instance = this;
        }
    }
}