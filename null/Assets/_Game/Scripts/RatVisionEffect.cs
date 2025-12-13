using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class RatVisionEffect : MonoBehaviour
{
    [Header("Shader Reference")]
    public Shader ratShader;
    private Material _ratMaterial;
    private Camera _cam;

    [Header("Vision Distance Settings")]
    [Tooltip("Base viewing distance - lower = harder to see far")]
    [Range(0.05f, 0.5f)] 
    public float viewDistance = 0.15f;
    
    [Tooltip("How quickly visibility fades with distance")]
    [Range(0.01f, 0.3f)]
    public float falloff = 0.08f;

    [Header("Near Vision Difficulty")]
    [Tooltip("Distance at which near-blur starts affecting vision")]
    [Range(0.0f, 0.2f)]
    public float nearBlurStart = 0.05f;
    
    [Tooltip("How much near vision is impaired (higher = harder to see close)")]
    [Range(0.0f, 1.0f)]
    public float nearBlurStrength = 0.5f;

    [Header("Edge Detection")]
    [Tooltip("Color of detected edges")]
    public Color edgeColor = new Color(0.8f, 0.8f, 0.8f, 1f);
    
    [Tooltip("Background darkness")]
    public Color backgroundColor = new Color(0.05f, 0.05f, 0.05f, 1f);
    
    [Tooltip("Thickness of edge detection")]
    [Range(0.0005f, 0.005f)]
    public float edgeThickness = 0.0015f;
    
    [Tooltip("Sensitivity to depth changes")]
    [Range(0.5f, 5.0f)]
    public float depthSensitivity = 2.0f;
    
    [Tooltip("Sensitivity to surface angle changes")]
    [Range(0.5f, 5.0f)]
    public float normalSensitivity = 1.5f;

    [Header("Visual Distortion")]
    [Tooltip("Scale of noise pattern")]
    [Range(10.0f, 200.0f)]
    public float noiseScale = 50.0f;
    
    [Tooltip("Intensity of visual noise")]
    [Range(0.0f, 1.0f)]
    public float noiseStrength = 0.3f;
    
    [Tooltip("Amount of screen distortion")]
    [Range(0.0f, 0.05f)]
    public float distortionStrength = 0.02f;
    
    [Tooltip("Temporal grain/static effect")]
    [Range(0.0f, 0.3f)]
    public float temporalNoise = 0.1f;

    [Header("Visual Effects")]
    [Tooltip("Edge darkening effect strength")]
    [Range(0.0f, 1.0f)]
    public float vignetteStrength = 0.6f;
    
    [Tooltip("Color separation at distance")]
    [Range(0.0f, 0.01f)]
    public float chromaticAberration = 0.002f;

    [Header("Upgrade Presets")]
    [Tooltip("Quick preset for testing different vision levels")]
    public VisionPreset currentPreset = VisionPreset.VeryPoor;

    public enum VisionPreset
    {
        VeryPoor,       // Early-game
        Poor,           // 
        BelowModerate,        
        Moderate,    // Mid-game
        Good,        // Late-game
        Excellent,   // Max upgrade
        Custom       // Use manual settings
    }

    private void Start()
    {
        _cam = GetComponent<Camera>();
        
        // CRITICAL: Enable depth and depth-normals textures
        _cam.depthTextureMode = DepthTextureMode.Depth | DepthTextureMode.DepthNormals;

        _cam.depth = -10;
        
        ApplyPreset();
    }

    private void OnValidate()
    {
        // Apply preset when changed in inspector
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
                viewDistance = 0.1f;
                falloff = 0.12f;
                nearBlurStart = 0.03f;
                nearBlurStrength = 0.25f;
                noiseStrength = 0.15f;
                temporalNoise = 0.05f;
                vignetteStrength = 0.35f;
                distortionStrength = 0.01f;
                break;
                
            case VisionPreset.Poor:
                viewDistance = 0.35f;
                falloff = 0.15f;
                nearBlurStart = 0.02f;
                nearBlurStrength = 0.1f;
                noiseStrength = 0.08f;
                temporalNoise = 0.03f;
                vignetteStrength = 0.2f;
                distortionStrength = 0.005f;
                break;

            case VisionPreset.BelowModerate:
                viewDistance = 0.38f;
                falloff = 0.16f;
                nearBlurStart = 0.015f;
                nearBlurStrength = 0.075f;
                noiseStrength = 0.06f;
                temporalNoise = 0.02f;
                vignetteStrength = 0.15f;
                distortionStrength = 0.003f;
                break;

            case VisionPreset.Moderate:
                viewDistance = 0.4f;
                falloff = 0.18f;
                nearBlurStart = 0.01f;
                nearBlurStrength = 0.05f;
                noiseStrength = 0.04f;
                temporalNoise = 0.015f;
                vignetteStrength = 0.1f;
                distortionStrength = 0.002f;
                break;
            case VisionPreset.Good:
                viewDistance = 0.5f;
                falloff = 0.2f;
                nearBlurStart = 0.005f;
                nearBlurStrength = 0.025f;
                noiseStrength = 0.02f;
                temporalNoise = 0.007f;
                vignetteStrength = 0.05f;
                distortionStrength = 0.001f;
                break;
            case VisionPreset.Excellent:
                viewDistance = 0.55f;
                falloff = 0.25f;
                nearBlurStart = 0.0f;
                nearBlurStrength = 0.0f;
                noiseStrength = 0.0f;
                temporalNoise = 0.0f;
                vignetteStrength = 0.0f;
                distortionStrength = 0.0f;
                break;
        }
    }

    public void UpgradeVision(int currentVisionLevel)
    {
        VisionPreset newPreset = (VisionPreset) currentVisionLevel + 1;
        currentPreset = newPreset;
        ApplyPreset();
    }

    // Alternative: Upgrade specific stats individually
    public void UpgradeViewDistance(float amount)
    {
        currentPreset = VisionPreset.Custom;
        viewDistance = Mathf.Clamp(viewDistance + amount, 0.05f, 0.5f);
    }

    public void ReduceNoise(float amount)
    {
        currentPreset = VisionPreset.Custom;
        noiseStrength = Mathf.Clamp(noiseStrength - amount, 0f, 1f);
        temporalNoise = Mathf.Clamp(temporalNoise - amount * 0.3f, 0f, 0.3f);
    }

    public void ImproveCloseVision(float amount)
    {
        currentPreset = VisionPreset.Custom;
        nearBlurStrength = Mathf.Clamp(nearBlurStrength - amount, 0f, 1f);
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

        // Update all shader properties
        _ratMaterial.SetFloat("_ViewDistance", viewDistance);
        _ratMaterial.SetFloat("_Falloff", falloff);
        _ratMaterial.SetFloat("_SampleDistance", edgeThickness);
        _ratMaterial.SetFloat("_DepthSensitivity", depthSensitivity);
        _ratMaterial.SetFloat("_NormalSensitivity", normalSensitivity);
        _ratMaterial.SetFloat("_NoiseScale", noiseScale);
        _ratMaterial.SetFloat("_NoiseStrength", noiseStrength);
        _ratMaterial.SetFloat("_VignetteStrength", vignetteStrength);
        _ratMaterial.SetFloat("_ChromaticAberration", chromaticAberration);
        _ratMaterial.SetFloat("_NearBlurStart", nearBlurStart);
        _ratMaterial.SetFloat("_NearBlurStrength", nearBlurStrength);
        _ratMaterial.SetFloat("_TemporalNoise", temporalNoise);
        _ratMaterial.SetFloat("_DistortionStrength", distortionStrength);
        _ratMaterial.SetColor("_EdgeColor", edgeColor);
        _ratMaterial.SetColor("_BgColor", backgroundColor);

        Graphics.Blit(source, destination, _ratMaterial);
    }

    private void OnDestroy()
    {
        if (_ratMaterial != null)
        {
            DestroyImmediate(_ratMaterial);
        }
    }
}