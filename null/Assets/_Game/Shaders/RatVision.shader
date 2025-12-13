Shader "Hidden/RatVision"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _EdgeColor ("Edge Color", Color) = (0.8, 0.8, 0.8, 1)
        _BgColor ("Background Color", Color) = (0.05, 0.05, 0.05, 1)
        _SampleDistance ("Edge Width", Float) = 0.0015
        _DepthSensitivity ("Depth Sensitivity", Float) = 2.0
        _NormalSensitivity ("Normal Sensitivity", Float) = 1.5
        _ViewDistance ("View Distance", Range(0, 1)) = 0.15
        _Falloff ("Fade Softness", Range(0.01, 0.5)) = 0.08
        _NoiseScale ("Noise Scale", Float) = 50.0
        _NoiseStrength ("Noise Strength", Float) = 0.3
        _VignetteStrength ("Vignette Strength", Range(0, 1)) = 0.6
        _ChromaticAberration ("Chromatic Aberration", Float) = 0.002
        _NearBlurStart ("Near Blur Start", Range(0, 0.5)) = 0.05
        _NearBlurStrength ("Near Blur Strength", Float) = 0.5
        _TemporalNoise ("Temporal Noise", Float) = 0.1
        _DistortionStrength ("Distortion Strength", Float) = 0.02
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always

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
            };

            v2f vert (appdata v) {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            sampler2D _MainTex;
            sampler2D _CameraDepthTexture;
            sampler2D _CameraDepthNormalsTexture;
            float4 _EdgeColor;
            float4 _BgColor;
            float _SampleDistance;
            float _DepthSensitivity;
            float _NormalSensitivity;
            float _ViewDistance;
            float _Falloff;
            float _NoiseScale;
            float _NoiseStrength;
            float _VignetteStrength;
            float _ChromaticAberration;
            float _NearBlurStart;
            float _NearBlurStrength;
            float _TemporalNoise;
            float _DistortionStrength;

            // Improved hash function for noise
            float hash(float2 p)
            {
                float3 p3 = frac(float3(p.xyx) * 0.13);
                p3 += dot(p3, p3.yzx + 3.333);
                return frac((p3.x + p3.y) * p3.z);
            }

            // 2D Noise function
            float noise(float2 x)
            {
                float2 i = floor(x);
                float2 f = frac(x);
                f = f * f * (3.0 - 2.0 * f);
                
                float a = hash(i);
                float b = hash(i + float2(1.0, 0.0));
                float c = hash(i + float2(0.0, 1.0));
                float d = hash(i + float2(1.0, 1.0));
                
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            // Fractal Brownian Motion for more complex noise
            float fbm(float2 p)
            {
                float value = 0.0;
                float amplitude = 0.5;
                float frequency = 1.0;
                
                for(int i = 0; i < 4; i++)
                {
                    value += amplitude * noise(p * frequency);
                    frequency *= 2.0;
                    amplitude *= 0.5;
                }
                return value;
            }

            // Decode normals from depth-normal texture
            float3 DecodeNormal(float4 enc)
            {
                float kScale = 1.7777;
                float3 nn = enc.xyz * float3(2.0 * kScale, 2.0 * kScale, 0.0) + float3(-kScale, -kScale, 1.0);
                float g = 2.0 / dot(nn.xyz, nn.xyz);
                float3 n;
                n.xy = g * nn.xy;
                n.z = g - 1.0;
                return n;
            }

            // Sobel edge detection for depth
            float SobelDepth(float2 uv, float dist)
            {
                float d = dist * 0.5 + 0.5; // Adjust sampling based on distance
                
                float d00 = Linear01Depth(tex2D(_CameraDepthTexture, uv + float2(-_SampleDistance, -_SampleDistance) * d).r);
                float d01 = Linear01Depth(tex2D(_CameraDepthTexture, uv + float2(-_SampleDistance, 0) * d).r);
                float d02 = Linear01Depth(tex2D(_CameraDepthTexture, uv + float2(-_SampleDistance, _SampleDistance) * d).r);
                float d10 = Linear01Depth(tex2D(_CameraDepthTexture, uv + float2(0, -_SampleDistance) * d).r);
                float d12 = Linear01Depth(tex2D(_CameraDepthTexture, uv + float2(0, _SampleDistance) * d).r);
                float d20 = Linear01Depth(tex2D(_CameraDepthTexture, uv + float2(_SampleDistance, -_SampleDistance) * d).r);
                float d21 = Linear01Depth(tex2D(_CameraDepthTexture, uv + float2(_SampleDistance, 0) * d).r);
                float d22 = Linear01Depth(tex2D(_CameraDepthTexture, uv + float2(_SampleDistance, _SampleDistance) * d).r);
                
                float sobelX = d00 + 2.0 * d01 + d02 - d20 - 2.0 * d21 - d22;
                float sobelY = d00 + 2.0 * d10 + d20 - d02 - 2.0 * d12 - d22;
                
                return sqrt(sobelX * sobelX + sobelY * sobelY);
            }

            // Normal-based edge detection
            float NormalEdge(float2 uv, float dist)
            {
                float d = dist * 0.5 + 0.5;
                
                float3 n0 = DecodeNormal(tex2D(_CameraDepthNormalsTexture, uv));
                float3 n1 = DecodeNormal(tex2D(_CameraDepthNormalsTexture, uv + float2(_SampleDistance, 0) * d));
                float3 n2 = DecodeNormal(tex2D(_CameraDepthNormalsTexture, uv + float2(-_SampleDistance, 0) * d));
                float3 n3 = DecodeNormal(tex2D(_CameraDepthNormalsTexture, uv + float2(0, _SampleDistance) * d));
                float3 n4 = DecodeNormal(tex2D(_CameraDepthNormalsTexture, uv + float2(0, -_SampleDistance) * d));
                
                float edge = 0.0;
                edge += 1.0 - dot(n0, n1);
                edge += 1.0 - dot(n0, n2);
                edge += 1.0 - dot(n0, n3);
                edge += 1.0 - dot(n0, n4);
                
                return edge * 0.25;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 centeredUV = i.uv - 0.5;
                float vignetteDistance = length(centeredUV);
                
                // Add temporal animation
                float time = _Time.y;
                
                // Distortion based on noise
                float2 distortion = float2(
                    fbm(i.uv * _NoiseScale * 0.5 + time * 0.1) - 0.5,
                    fbm(i.uv * _NoiseScale * 0.5 + time * 0.1 + 100.0) - 0.5
                ) * _DistortionStrength;
                
                float2 uv = i.uv + distortion;
                uv = clamp(uv, 0.001, 0.999); // Prevent sampling outside texture
                
                // Get center depth
                float centerDepth = Linear01Depth(tex2D(_CameraDepthTexture, uv).r);
                
                // Exponential distance falloff (much harsher)
                float distanceFactor = centerDepth / _ViewDistance;
                float visibility = exp(-distanceFactor * distanceFactor * 8.0);
                visibility = smoothstep(0.0, 1.0, visibility);
                
                // Near-field blur/difficulty
                float nearBlur = smoothstep(0.0, _NearBlurStart, centerDepth) * _NearBlurStrength;
                visibility *= (1.0 - nearBlur * 0.7);
                
                // Depth-based edge detection (Sobel)
                float depthEdge = SobelDepth(uv, centerDepth) * _DepthSensitivity;
                
                // Normal-based edge detection
                float normalEdge = NormalEdge(uv, centerDepth) * _NormalSensitivity;
                
                // Combine edge detection methods
                float combinedEdge = saturate(depthEdge + normalEdge);
                float isEdge = step(0.1, combinedEdge);
                
                // Distance-dependent noise (more noise at distance)
                float noiseIntensity = _NoiseStrength * (1.0 + centerDepth * 2.0);
                float noiseValue = fbm(uv * _NoiseScale + time * 0.5) * noiseIntensity;
                
                // Temporal grain
                float grain = hash(uv * 1000.0 + time * 100.0) * _TemporalNoise;
                
                // Vignette effect (darkens edges)
                float vignette = 1.0 - vignetteDistance * vignetteDistance * _VignetteStrength * 2.0;
                vignette = saturate(vignette);
                
                // Combine all visibility factors
                visibility *= vignette;
                visibility = saturate(visibility - noiseValue - grain);
                
                // Edge brightness also affected by distance and noise
                float edgeBrightness = isEdge * visibility;
                edgeBrightness = saturate(edgeBrightness - noiseValue * 0.5);
                
                // Apply chromatic aberration to edges at distance
                float aberrationAmount = _ChromaticAberration * centerDepth;
                float edgeR = step(0.1, SobelDepth(uv + float2(aberrationAmount, 0), centerDepth) * _DepthSensitivity);
                float edgeB = step(0.1, SobelDepth(uv - float2(aberrationAmount, 0), centerDepth) * _DepthSensitivity);
                
                float4 edgeColorMod = _EdgeColor;
                edgeColorMod.r *= lerp(1.0, edgeR, centerDepth * 0.5);
                edgeColorMod.b *= lerp(1.0, edgeB, centerDepth * 0.5);
                
                // Final color with enhanced darkness
                float4 finalColor = lerp(_BgColor, edgeColorMod, edgeBrightness);
                
                // Add slight color variation based on depth (optional visual interest)
                finalColor.rgb *= 1.0 - centerDepth * 0.3;
                
                return finalColor;
            }
            ENDCG
        }
    }
}