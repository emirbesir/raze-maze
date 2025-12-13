Shader "Hidden/RatVisionRealistic"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _RevealMemoryTex ("Reveal Memory", 2D) = "black" {}
        
        // Base Vision (Proximity)
        _ProximityRadius ("Proximity Radius", Float) = 3.0
        _ProximityFalloff ("Proximity Falloff", Float) = 2.0
        _ProximityColor ("Proximity Color", Color) = (0.3, 0.25, 0.2, 1)
        
        // Echo Pulse (Sniff Reveal)
        _PulseOriginX ("Pulse Origin X", Float) = 0.0
        _PulseOriginY ("Pulse Origin Y", Float) = 0.0
        _PulseOriginZ ("Pulse Origin Z", Float) = 0.0
        _PulseRadius ("Pulse Radius", Float) = 0.0
        _PulseThickness ("Pulse Thickness", Float) = 5.0
        _PulseFadeSpeed ("Pulse Fade Speed", Float) = 1.0
        
        // Memory System (NEW!)
        _MemoryIntensity ("Memory Intensity", Float) = 0.8
        _MemoryColor ("Memory Color", Color) = (0.6, 0.55, 0.45, 1)
        
        // Edge Detection
        _EdgeColor ("Edge Color", Color) = (1.0, 0.95, 0.85, 1)
        _EdgeIntensity ("Edge Intensity", Float) = 2.0
        _SampleDistance ("Edge Sample Distance", Float) = 0.002
        _DepthSensitivity ("Depth Sensitivity", Float) = 5.0
        _NormalSensitivity ("Normal Sensitivity", Float) = 3.0
        
        // Visual Style
        _BgColor ("Background Color", Color) = (0.01, 0.01, 0.02, 1)
        _RevealColor ("Reveal Color", Color) = (0.85, 0.8, 0.65, 1)
        _Contrast ("Contrast", Float) = 1.5
        _Glow ("Glow Intensity", Float) = 0.3
    }
    
    SubShader
    {
        Cull Off ZWrite Off ZTest Always

        // Pass 0: Main Render with Memory Read
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float3 ray : TEXCOORD1;
            };

            sampler2D _MainTex;
            sampler2D _CameraDepthTexture;
            sampler2D _CameraDepthNormalsTexture;
            sampler2D _RevealMemoryTex;
            
            float4 _ProximityColor;
            float4 _RevealColor;
            float4 _MemoryColor;
            float4 _EdgeColor;
            float4 _BgColor;
            
            float _ProximityRadius;
            float _ProximityFalloff;
            
            float _PulseOriginX;
            float _PulseOriginY;
            float _PulseOriginZ;
            float _PulseRadius;
            float _PulseThickness;
            float _PulseFadeSpeed;
            
            float _MemoryIntensity;
            float _EdgeIntensity;
            float _SampleDistance;
            float _DepthSensitivity;
            float _NormalSensitivity;
            float _Contrast;
            float _Glow;

            v2f vert (appdata v) {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                
                float3 viewDir = mul(unity_CameraInvProjection, float4(v.uv * 2.0 - 1.0, 0, -1)).xyz;
                o.ray = mul(unity_CameraToWorld, float4(viewDir, 0)).xyz;
                
                return o;
            }

            float hash(float2 p) {
                p = frac(p * 0.3183099 + 0.1);
                p *= 17.0;
                return frac(p.x * p.y * (p.x + p.y));
            }

            float noise(float2 x) {
                float2 i = floor(x);
                float2 f = frac(x);
                f = f * f * (3.0 - 2.0 * f);
                
                float a = hash(i);
                float b = hash(i + float2(1.0, 0.0));
                float c = hash(i + float2(0.0, 1.0));
                float d = hash(i + float2(1.0, 1.0));
                
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            float DetectEdges(float2 uv) {
                float depth0 = Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, uv));
                float depthX = Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, uv + float2(_SampleDistance, 0)));
                float depthY = Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, uv + float2(0, _SampleDistance)));
                
                float depthEdge = abs(depth0 - depthX) + abs(depth0 - depthY);
                depthEdge *= _DepthSensitivity;
                
                float4 normalSample0 = tex2D(_CameraDepthNormalsTexture, uv);
                float4 normalSample1 = tex2D(_CameraDepthNormalsTexture, uv + float2(_SampleDistance, 0));
                float4 normalSample2 = tex2D(_CameraDepthNormalsTexture, uv + float2(0, _SampleDistance));
                
                float depth_unused;
                float3 n0, n1, n2;
                DecodeDepthNormal(normalSample0, depth_unused, n0);
                DecodeDepthNormal(normalSample1, depth_unused, n1);
                DecodeDepthNormal(normalSample2, depth_unused, n2);
                
                float normalEdge = (1.0 - dot(n0, n1)) + (1.0 - dot(n0, n2));
                normalEdge *= _NormalSensitivity;
                
                return saturate(depthEdge + normalEdge);
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 uv = i.uv;
                
                float depth = Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, uv));
                float3 worldPos = _WorldSpaceCameraPos + i.ray * (depth * _ProjectionParams.z);
                float distFromPlayer = length(worldPos - _WorldSpaceCameraPos);
                
                // === PROXIMITY VISION ===
                float proximityVis = 1.0 - saturate(distFromPlayer / _ProximityRadius);
                proximityVis = pow(proximityVis, _ProximityFalloff);
                float proximityNoise = noise(worldPos.xz * 2.0 + _Time.y * 0.5) * 0.15;
                proximityVis = saturate(proximityVis + proximityNoise - 0.075);
                
                // === PULSE VISION ===
                float3 pulseOrigin = float3(_PulseOriginX, _PulseOriginY, _PulseOriginZ);
                float distFromPulse = length(worldPos - pulseOrigin);
                float pulseWavefront = abs(distFromPulse - _PulseRadius);
                
                float pulseVis = 0.0;
                if (_PulseRadius > 0.1) {
                    pulseVis = 1.0 - smoothstep(0.0, _PulseThickness, pulseWavefront);
                    float pulseFade = saturate(1.0 - (_PulseRadius / 50.0) * _PulseFadeSpeed);
                    pulseVis *= pulseFade;
                    float shimmer = noise(worldPos.xz * 5.0 + _Time.y * 2.0) * 0.3 + 0.7;
                    pulseVis *= shimmer;
                }
                
                // === MEMORY VISION (NEW!) ===
                float memoryVis = tex2D(_RevealMemoryTex, uv).r * _MemoryIntensity;
                
                // === EDGE DETECTION ===
                float edgeStrength = DetectEdges(uv);
                
                // Total visibility
                float totalVisibility = max(max(proximityVis, pulseVis), memoryVis);
                edgeStrength *= saturate(totalVisibility * 2.0);
                
                // === COMPOSE FINAL IMAGE ===
                float4 sceneColor = tex2D(_MainTex, uv);
                float luminance = dot(sceneColor.rgb, float3(0.299, 0.587, 0.114));
                float3 desaturated = lerp(sceneColor.rgb, float3(luminance, luminance, luminance), 0.8);
                
                float3 finalColor = _BgColor.rgb;
                
                // Proximity (warm, immediate)
                if (proximityVis > 0.01) {
                    float3 proximityTint = desaturated * _ProximityColor.rgb;
                    finalColor = lerp(finalColor, proximityTint, proximityVis * 0.6);
                }
                
                // Memory (fading, ghostly)
                if (memoryVis > 0.01) {
                    float3 memoryTint = desaturated * _MemoryColor.rgb;
                    finalColor = lerp(finalColor, memoryTint, memoryVis * 0.4);
                }
                
                // Pulse (bright, active)
                if (pulseVis > 0.01) {
                    float3 pulseTint = desaturated * _RevealColor.rgb * 1.5;
                    finalColor = lerp(finalColor, pulseTint, pulseVis);
                }
                
                // Edges
                if (edgeStrength > 0.1) {
                    float3 edgeContribution = _EdgeColor.rgb * _EdgeIntensity;
                    finalColor += edgeContribution * edgeStrength * totalVisibility;
                    
                    float edgeGlow = smoothstep(0.1, 0.4, edgeStrength) * _Glow;
                    finalColor += _EdgeColor.rgb * edgeGlow * totalVisibility;
                }
                
                finalColor = pow(abs(finalColor), float3(_Contrast, _Contrast, _Contrast));
                
                float2 centeredUV = uv - 0.5;
                float vignette = 1.0 - dot(centeredUV, centeredUV) * 0.5;
                finalColor *= vignette;
                
                return float4(finalColor, 1.0);
            }
            ENDCG
        }
        
        // Pass 1: Update Memory (Write revealed areas)
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float3 ray : TEXCOORD1;
            };

            sampler2D _CameraDepthTexture;
            sampler2D _RevealMemoryTex;
            
            float _PulseOriginX;
            float _PulseOriginY;
            float _PulseOriginZ;
            float _PulseRadius;
            float _PulseThickness;

            v2f vert (appdata v) {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                
                float3 viewDir = mul(unity_CameraInvProjection, float4(v.uv * 2.0 - 1.0, 0, -1)).xyz;
                o.ray = mul(unity_CameraToWorld, float4(viewDir, 0)).xyz;
                
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 uv = i.uv;
                
                // Get existing memory
                float existingMemory = tex2D(_RevealMemoryTex, uv).r;
                
                // Check if pulse is hitting this pixel
                float depth = Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, uv));
                float3 worldPos = _WorldSpaceCameraPos + i.ray * (depth * _ProjectionParams.z);
                
                float3 pulseOrigin = float3(_PulseOriginX, _PulseOriginY, _PulseOriginZ);
                float distFromPulse = length(worldPos - pulseOrigin);
                float pulseWavefront = abs(distFromPulse - _PulseRadius);
                
                float newReveal = 0.0;
                if (_PulseRadius > 0.1 && pulseWavefront < _PulseThickness) {
                    newReveal = 1.0;
                }
                
                // Combine: keep max of existing memory and new reveal
                float finalMemory = max(existingMemory, newReveal);
                
                return float4(finalMemory, finalMemory, finalMemory, 1.0);
            }
            ENDCG
        }
        
        // Pass 2: Decay Memory (Fade over time)
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _DecayAmount;

            fixed4 frag (v2f_img i) : SV_Target
            {
                float memory = tex2D(_MainTex, i.uv).r;
                memory = max(0.0, memory - _DecayAmount);
                return float4(memory, memory, memory, 1.0);
            }
            ENDCG
        }
    }
}