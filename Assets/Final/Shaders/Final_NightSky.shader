Shader "Final/NightSky"
{
    Properties
    {
        _Horizon ("Horizon", Color) = (0.13, 0.14, 0.30, 1)
        _Top ("Top", Color) = (0.015, 0.02, 0.08, 1)
        _Violet ("Violet Band", Color) = (0.22, 0.10, 0.28, 1)
        _MoonDir ("Moon Direction", Vector) = (-0.18, 0.28, 0.94, 0)
        _MoonSize ("Moon Size", Range(0.01, 0.15)) = 0.045
        [HDR] _MoonColor ("Moon Color", Color) = (2.2, 2.0, 1.5, 1)
    }
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            float4 _Horizon, _Top, _Violet, _MoonDir, _MoonColor;
            float _MoonSize;

            struct Attributes { float3 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 dir : TEXCOORD0; };

            Varyings vert(Attributes input)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(input.positionOS);
                o.dir = input.positionOS;
                return o;
            }

            float Hash(float3 p)
            {
                return frac(sin(dot(p, float3(12.9898, 78.233, 37.719))) * 43758.5453);
            }

            float4 frag(Varyings input) : SV_Target
            {
                float3 d = normalize(input.dir);
                float h = saturate(d.y);
                float3 color = lerp(_Horizon.rgb, _Top.rgb, pow(h, 0.55));

                float band = exp(-pow((d.y - 0.35 - 0.25 * d.x) * 6.0, 2.0));
                color += _Violet.rgb * band * 0.5;

                float3 cell = floor(d * 140.0);
                float3 offset = frac(d * 140.0) - 0.5;
                float star = step(0.985, Hash(cell)) * saturate(1.0 - length(offset) * 2.2);
                float twinkle = 0.7 + 0.3 * sin(_Time.y * 2.0 + Hash(cell + 3.0) * 6.28);
                color += star * twinkle * 1.6 * step(0.02, d.y);

                float dist = distance(d, normalize(_MoonDir.xyz));
                float disk = smoothstep(_MoonSize, _MoonSize * 0.9, dist);
                float halo = exp(-dist * 9.0) * 0.25;
                color += _MoonColor.rgb * halo * 0.35;
                color = lerp(color, _MoonColor.rgb, disk);
                return float4(color, 1);
            }
            ENDHLSL
        }
    }
}
