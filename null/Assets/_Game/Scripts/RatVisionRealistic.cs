using UnityEngine;
using System.Collections;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class RatVisionRealistic : MonoBehaviour
{
    [Header("Shader Reference")]
    public Shader ratShader;
    private Material _ratMaterial;
    private Camera _cam;

    [Header("=== PROXIMITY VISION (Passive) ===")]
    [Tooltip("Radius around player where you can always see")]
    [Range(1f, 8f)] 
    public float proximityRadius = 3f;
    
    [Tooltip("How sharply vision falls off (higher = sharper edge)")]
    [Range(0.5f, 5f)]
    public float proximityFalloff = 2f;
    
    [Tooltip("Color tint for close-range vision (warm, tactile)")]
    public Color proximityColor = new Color(0.3f, 0.25f, 0.2f, 1f);

    [Header("=== PULSE VISION (Active Sniff) ===")]
    [Tooltip("How fast the pulse wave travels")]
    [Range(5f, 40f)]
    public float pulseSpeed = 25f;
    
    [Tooltip("How thick the visible wavefront is")]
    [Range(1f, 15f)]
    public float pulseThickness = 5f;
    
    [Tooltip("How quickly the pulse fades as it travels")]
    [Range(0.1f, 3f)]
    public float pulseFadeSpeed = 1f;
    
    [Tooltip("Maximum distance the pulse can travel")]
    [Range(10f, 100f)]
    public float pulseMaxRange = 50f;

    [Header("=== MEMORY SYSTEM (Görünür Kalma Süresi) ===")]
    [Tooltip("How long revealed areas stay visible (LEVEL ARTTIKÇA BU ARTAR!)")]
    [Range(1f, 10f)]
    public float memoryDuration = 3f;
    
    [Tooltip("Memory brightness (0-1)")]
    [Range(0f, 1f)]
    public float memoryIntensity = 0.6f;
    
    [Tooltip("Memory color (ghostly, fading)")]
    public Color memoryColor = new Color(0.6f, 0.55f, 0.45f, 1f);

    [Header("=== EDGE DETECTION ===")]
    [Tooltip("Edge highlight color (bright, defining)")]
    public Color edgeColor = new Color(1f, 0.95f, 0.85f, 1f);
    
    [Tooltip("Edge brightness multiplier")]
    [Range(0.5f, 5f)]
    public float edgeIntensity = 2f;
    
    [Tooltip("Edge detection thickness")]
    [Range(0.0005f, 0.005f)]
    public float edgeSampleDistance = 0.002f;
    
    [Tooltip("Sensitivity to depth changes")]
    [Range(1f, 15f)]
    public float depthSensitivity = 5f;
    
    [Tooltip("Sensitivity to surface angle changes")]
    [Range(1f, 15f)]
    public float normalSensitivity = 3f;

    [Header("=== VISUAL POLISH ===")]
    [Tooltip("Background darkness")]
    public Color backgroundColor = new Color(0.01f, 0.01f, 0.02f, 1f);
    
    [Tooltip("Color for pulse-revealed areas")]
    public Color revealColor = new Color(0.85f, 0.8f, 0.65f, 1f);
    
    [Tooltip("Overall contrast")]
    [Range(0.8f, 2.5f)]
    public float contrast = 1.5f;
    
    [Tooltip("Glow around bright edges")]
    [Range(0f, 1f)]
    public float glowIntensity = 0.3f;

    [Header("=== UPGRADE PRESETS ===")]
    public VisionPreset currentPreset = VisionPreset.VeryPoor;

    public enum VisionPreset
    {
        VeryPoor,      // Level 0 - Tiny radius, short memory
        Poor,          // Level 1
        BelowModerate, // Level 2
        Moderate,      // Level 3 - Mid game
        Good,          // Level 4
        Excellent,     // Level 5 - Long memory!
        Custom
    }

    // Pulse state
    private Vector3 pulseOrigin;
    private float currentPulseRadius;
    private bool isPulsing;
    private Coroutine pulseCoroutine;

    // Memory render textures
    private RenderTexture memoryRT;
    private RenderTexture memoryTempRT;
    private Material memoryDecayMaterial;
    private float decayPerSecond;

    private void Start()
    {
        _cam = GetComponent<Camera>();
        _cam.depthTextureMode = DepthTextureMode.Depth | DepthTextureMode.DepthNormals;
        
        InitializeMemorySystem();
        ApplyPreset();
    }

    private void InitializeMemorySystem()
    {
        // Create memory render textures
        int width = Screen.width / 2;  // Half res for performance
        int height = Screen.height / 2;
        
        memoryRT = new RenderTexture(width, height, 0, RenderTextureFormat.RFloat);
        memoryRT.filterMode = FilterMode.Bilinear;
        memoryRT.Create();
        
        memoryTempRT = new RenderTexture(width, height, 0, RenderTextureFormat.RFloat);
        memoryTempRT.filterMode = FilterMode.Bilinear;
        memoryTempRT.Create();
        
        // Clear to black
        RenderTexture.active = memoryRT;
        GL.Clear(true, true, Color.black);
        RenderTexture.active = memoryTempRT;
        GL.Clear(true, true, Color.black);
        RenderTexture.active = null;
    }

    private void Update()
    {
        if (memoryRT != null)
        {
            DecayMemory();
        }
    }

    private void DecayMemory()
    {
        if (ratShader == null) return;
        
        // Calculate decay amount per frame
        decayPerSecond = 1f / memoryDuration;
        float decayThisFrame = decayPerSecond * Time.deltaTime;
        
        // Create decay material if needed
        if (memoryDecayMaterial == null)
        {
            memoryDecayMaterial = new Material(ratShader);
        }
        
        // Apply decay using Pass 2
        memoryDecayMaterial.SetFloat("_DecayAmount", decayThisFrame);
        Graphics.Blit(memoryRT, memoryTempRT, memoryDecayMaterial, 2);
        
        // Swap
        RenderTexture temp = memoryRT;
        memoryRT = memoryTempRT;
        memoryTempRT = temp;
    }

    private void OnValidate()
    {
        if (currentPreset != VisionPreset.Custom)
        {
            ApplyPreset();
        }
    }

    private void ApplyPreset()
    {
        switch (currentPreset)
        { 
            case VisionPreset.VeryPoor:
                proximityRadius = 2.5f;
                proximityFalloff = 3f;
                pulseSpeed = 20f;
                pulseMaxRange = 25f;
                pulseThickness = 4f;
                memoryDuration = 2f;        // Çok kısa hafıza
                memoryIntensity = 0.4f;
                edgeIntensity = 1.8f;
                break;
                
            case VisionPreset.Poor:
                proximityRadius = 3f;
                proximityFalloff = 2.5f;
                pulseSpeed = 25f;
                pulseMaxRange = 35f;
                pulseThickness = 5f;
                memoryDuration = 4f;        // Kısa hafıza
                memoryIntensity = 0.5f;
                edgeIntensity = 2f;
                break;

            case VisionPreset.BelowModerate:
                proximityRadius = 4f;
                proximityFalloff = 2.2f;
                pulseSpeed = 28f;
                pulseMaxRange = 45f;
                pulseThickness = 6f;
                memoryDuration = 5.5f;        // Orta hafıza
                memoryIntensity = 0.6f;
                edgeIntensity = 2.2f;
                break;

            case VisionPreset.Moderate:
                proximityRadius = 5f;
                proximityFalloff = 2f;
                pulseSpeed = 30f;
                pulseMaxRange = 55f;
                pulseThickness = 7f;
                memoryDuration = 7.5f;        // İyi hafıza
                memoryIntensity = 0.7f;
                edgeIntensity = 2.5f;
                break;
                
            case VisionPreset.Good:
                proximityRadius = 6f;
                proximityFalloff = 1.8f;
                pulseSpeed = 35f;
                pulseMaxRange = 70f;
                pulseThickness = 9f;
                memoryDuration = 9f;        // Uzun hafıza
                memoryIntensity = 0.8f;
                edgeIntensity = 2.8f;
                break;
                
            case VisionPreset.Excellent:
                proximityRadius = 8f;
                proximityFalloff = 1.5f;
                pulseSpeed = 40f;
                pulseMaxRange = 100f;
                pulseThickness = 12f;
                memoryDuration = 6f;       // Çok uzun hafıza!
                memoryIntensity = 0.9f;
                edgeIntensity = 3f;
                break;
        }
    }

    public void TriggerPulse()
    {
        if (isPulsing && pulseCoroutine != null)
        {
            StopCoroutine(pulseCoroutine);
        }
        
        pulseOrigin = _cam.transform.position;
        currentPulseRadius = 0f;
        isPulsing = true;
        
        pulseCoroutine = StartCoroutine(PulseExpansion());
    }

    private IEnumerator PulseExpansion()
    {
        while (currentPulseRadius < pulseMaxRange)
        {
            currentPulseRadius += pulseSpeed * Time.deltaTime;
            yield return null;
        }
        
        isPulsing = false;
        currentPulseRadius = 0f;
    }

    public void UpgradeVision(int level)
    {
        level = Mathf.Clamp(level, 0, 5);
        currentPreset = (VisionPreset)level;
        ApplyPreset();
    }

    public void UpgradeProximityRadius(float amount)
    {
        currentPreset = VisionPreset.Custom;
        proximityRadius = Mathf.Clamp(proximityRadius + amount, 1f, 8f);
    }

    public void UpgradePulseRange(float amount)
    {
        currentPreset = VisionPreset.Custom;
        pulseMaxRange = Mathf.Clamp(pulseMaxRange + amount, 10f, 100f);
    }

    public void UpgradeMemoryDuration(float amount)
    {
        currentPreset = VisionPreset.Custom;
        memoryDuration = Mathf.Clamp(memoryDuration + amount, 1f, 10f);
    }

    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (ratShader == null)
        {
            Debug.LogWarning("RatVision shader not assigned!");
            Graphics.Blit(source, destination);
            return;
        }

        if (_ratMaterial == null)
        {
            _ratMaterial = new Material(ratShader);
            _ratMaterial.hideFlags = HideFlags.HideAndDontSave;
        }

        // Update memory texture if pulse is active
        if (isPulsing)
        {
            UpdateMemoryTexture();
        }

        // Set all shader properties
        _ratMaterial.SetTexture("_RevealMemoryTex", memoryRT);
        
        _ratMaterial.SetFloat("_ProximityRadius", proximityRadius);
        _ratMaterial.SetFloat("_ProximityFalloff", proximityFalloff);
        _ratMaterial.SetColor("_ProximityColor", proximityColor);

        _ratMaterial.SetFloat("_PulseOriginX", pulseOrigin.x);
        _ratMaterial.SetFloat("_PulseOriginY", pulseOrigin.y);
        _ratMaterial.SetFloat("_PulseOriginZ", pulseOrigin.z);
        _ratMaterial.SetFloat("_PulseRadius", isPulsing ? currentPulseRadius : 0f);
        _ratMaterial.SetFloat("_PulseThickness", pulseThickness);
        _ratMaterial.SetFloat("_PulseFadeSpeed", pulseFadeSpeed);

        _ratMaterial.SetFloat("_MemoryIntensity", memoryIntensity);
        _ratMaterial.SetColor("_MemoryColor", memoryColor);

        _ratMaterial.SetColor("_EdgeColor", edgeColor);
        _ratMaterial.SetFloat("_EdgeIntensity", edgeIntensity);
        _ratMaterial.SetFloat("_SampleDistance", edgeSampleDistance);
        _ratMaterial.SetFloat("_DepthSensitivity", depthSensitivity);
        _ratMaterial.SetFloat("_NormalSensitivity", normalSensitivity);

        _ratMaterial.SetColor("_BgColor", backgroundColor);
        _ratMaterial.SetColor("_RevealColor", revealColor);
        _ratMaterial.SetFloat("_Contrast", contrast);
        _ratMaterial.SetFloat("_Glow", glowIntensity);

        // Render with Pass 0
        Graphics.Blit(source, destination, _ratMaterial, 0);
    }

    private void UpdateMemoryTexture()
    {
        if (_ratMaterial == null) return;
        
        // Use Pass 1 to write pulse hits to memory
        _ratMaterial.SetTexture("_RevealMemoryTex", memoryRT);
        Graphics.Blit(memoryRT, memoryTempRT, _ratMaterial, 1);
        
        // Swap
        RenderTexture temp = memoryRT;
        memoryRT = memoryTempRT;
        memoryTempRT = temp;
    }

    private void OnDestroy()
    {
        if (_ratMaterial != null)
        {
            DestroyImmediate(_ratMaterial);
        }
        
        if (memoryDecayMaterial != null)
        {
            DestroyImmediate(memoryDecayMaterial);
        }
        
        if (memoryRT != null)
        {
            memoryRT.Release();
            DestroyImmediate(memoryRT);
        }
        
        if (memoryTempRT != null)
        {
            memoryTempRT.Release();
            DestroyImmediate(memoryTempRT);
        }
    }
}