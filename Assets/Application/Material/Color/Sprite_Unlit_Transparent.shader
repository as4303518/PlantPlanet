Shader "Sprites/SpriteRetroTint"
{
    Properties
    {
        _MainTex       ("Sprite Texture", 2D) = "white" {}
        _TintColor     ("Tint Color", Color)  = (1,1,1,1)
        _Saturation    ("Saturation",   Range(0,2)) = 1
        _SepiaStrength ("Sepia",        Range(0,1)) = 0
        _NoiseAmount   ("Noise",        Range(0,1)) = 0
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent"
               "IgnoreProjector"="True"  "CanUseSpriteAtlas"="True" }
        Pass
        {
            Name "FORWARD"
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Off
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct ㄥ
            {
                float4 vertex : POSITION;
                float2 uv     : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv  : TEXCOORD0;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _TintColor;
                float  _Saturation;
                float  _SepiaStrength;
                float  _NoiseAmount;
            CBUFFER_END

            // --- utility ----------------------------------------------------
            float3 ApplySaturation(float3 rgb, float sat)
            {
                float gray = dot(rgb, float3(0.2126, 0.7152, 0.0722)); // luminance
                return lerp(float3(gray,gray,gray), rgb, sat);
            }

            float3 ApplySepia(float3 rgb, float strength)
            {
                float3 sep = float3(
                    dot(rgb, float3(0.393, 0.769, 0.189)),
                    dot(rgb, float3(0.349, 0.686, 0.168)),
                    dot(rgb, float3(0.272, 0.534, 0.131)));
                return lerp(rgb, sep, strength);
            }

            float RandomNoise(float2 uv)
            {
                // simple hash‑based noise (no texture)
                float2 p = floor(uv * 800);           // adjust scale to taste
                return frac(sin(dot(p, float2(12.9898,78.233))) * 43758.5453);
            }
            // ----------------------------------------------------------------

            v2f vert(appdata IN)
            {
                v2f OUT;
                OUT.pos = TransformObjectToHClip(IN.vertex.xyz);
                OUT.uv  = TRANSFORM_TEX(IN.uv, _MainTex);
                return OUT;
            }

            half4 frag(v2f IN) : SV_Target
            {
                half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);

                // 基本著色
                float3 col = tex.rgb * _TintColor.rgb;
                float  a   = tex.a  * _TintColor.a;

                // 飽和度
                col = ApplySaturation(col, _Saturation);

                // Sepia
                col = ApplySepia(col, _SepiaStrength);

                // 噪點
                if (_NoiseAmount > 0.001)
                {
                    float n = RandomNoise(IN.uv) * _NoiseAmount;
                    col += (n - 0.5) * 0.1;       // ±0.05 亮度偏移
                }

                return half4(col, a);
            }
            ENDHLSL
        }
    }
    FallBack "Sprites/Default"
}
