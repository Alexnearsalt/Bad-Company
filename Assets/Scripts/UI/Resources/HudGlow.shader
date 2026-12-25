Shader "Bad Company/UI/HudGlow"
{
    Properties
    {
        [NoScaleOffset] _MainTex ("Font SDF", 2D) = "white" {}
        [Toggle(HUD_DOT)] _Dot ("Crosshair Dot", Float) = 0
        _Glow ("Glow", Range(0, 1)) = 0.12
        _Radius ("Radius", Range(0.05, 0.8)) = 0.8
        _Grain ("Grain", Range(0, 1)) = 0.18
        [HideInInspector] _Padding ("Padding", Float) = 8
        [HideInInspector] _CullMode ("Cull Mode", Float) = 0
        [HideInInspector] _PerspectiveFilter ("Perspective Filter", Float) = 0
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull [_CullMode]
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_local _ HUD_DOT HUD_SLOT_FRAME HUD_SLOT_ICON
            #include "UnityCG.cginc"

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 corner : TEXCOORD1;
                fixed4 color : COLOR;
            };

            sampler2D _MainTex;
            half _Glow, _Radius, _Grain;
            static const half StrokeIntensity = 1.35;
            static const float DotPadding = 8.0;

            float2 grainPadding()
            {
                return float2(12.0, 6.0) * _Radius * (_ScreenParams.y / 1080.0);
            }

            Varyings vert(appdata_full input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.uv = input.texcoord.xy;
                output.color = input.color;
                #if defined(HUD_DOT)
                    output.corner = output.uv * 2.0 - 1.0;
                    float2 padding = float2(DotPadding, DotPadding);
                #else
                    float2 local = input.texcoord.w != 0.0 ? input.texcoord1.xy : output.uv;
                    output.corner = local * 2.0 - 1.0;
                    float2 padding = grainPadding();
                #endif
                float2 direction = output.corner * float2(1.0, _ProjectionParams.x);
                output.position.xy += direction * padding * (2.0 * output.position.w) / _ScreenParams.xy;
                return output;
            }

            float streakNoise(float2 pixel)
            {
                float row = floor(pixel.y);
                float x = pixel.x / 9.0 + frac(row * 0.618034);
                float2 cells = floor(x) + float2(0.0, 1.0);
                float2 values = frac(52.9829189 * frac(cells * 0.06711056 + row * 0.00583715));
                return lerp(values.x, values.y, smoothstep(0.0, 1.0, frac(x)));
            }

            float fineStroke(float x, float row)
            {
                float seed = frac(row * 0.1031);
                seed = frac(seed * (seed + 33.33));
                float cell = x * lerp(0.019, 0.068, seed) + frac(seed * 47.1);
                float intensity = frac(52.9829189 * frac(floor(cell) * 0.06711056 + seed));
                float taper = 1.0 - abs(frac(cell) * 2.0 - 1.0);
                return taper * (0.25 + 0.75 * intensity);
            }

            #if defined(HUD_SLOT_FRAME) || defined(HUD_SLOT_ICON)
            half slotAlpha(float2 uv)
            {
                float2 edge = min(uv, 1.0 - uv);
                return tex2D(_MainTex, uv).a * step(0.0, min(edge.x, edge.y));
            }

            half slotMask(float2 source, float2 span, float row)
            {
                float2 reach = span * grainPadding() * 0.5;
                float2 shift = reach * (frac(float2(row, floor(row * 0.5)) * float2(0.618, 0.414)) - 0.5);
                float2 uv = source * 0.5 + 0.5 + shift;
                float2 a = float2(reach.x * 0.55, 0.0);
                float2 b = float2(0.0, reach.y * 0.65);
                half samples = slotAlpha(uv + a) + slotAlpha(uv - a)
                             + slotAlpha(uv + b) + slotAlpha(uv - b);
                #if defined(HUD_SLOT_FRAME)
                    float2 key = (source - float2(0.0, -0.664)) / float2(0.19, 0.28);
                    half label = 1.0 - smoothstep(0.2, 1.0, dot(key, key));
                    return max(label * 0.7, saturate(samples * 0.48));
                #else
                    return saturate(samples * 0.75);
                #endif
            }
            #endif

            fixed4 frag(Varyings input) : SV_Target
            {
                #if defined(HUD_DOT)
                    float2 size = rcp(max(fwidth(input.uv), 0.0001));
                    float2 edge = (0.5 - abs(input.uv - 0.5)) * size - DotPadding;
                    float isLine = step(3.0 * size.y, size.x);
                    edge.y += isLine * max(0.0, DotPadding + 1.0 - size.y * 0.5);
                    float field = min(edge.x, edge.y);
                    float pixelWidth = 1.0;
                #else
                    float2 span = max(fwidth(input.corner), 0.00001);
                    float2 inner = max(1.0 - span * grainPadding(), 0.001);
                    float2 source = input.corner / inner;
                    float2 uv = input.uv + (clamp(source, -1.0, 1.0) - input.corner) * fwidth(input.uv) / span;
                    float field = tex2D(_MainTex, uv).a * 2.0 - 1.0;
                    float pixelWidth = max(fwidth(field), 0.0001);
                #endif

                half face = saturate(0.5 + field / pixelWidth);
                #if defined(HUD_DOT)
                    float noise = frac(52.9829189 * frac(dot(floor(input.position.xy), float2(0.06711056, 0.00583715))));
                    half fade = saturate(1.0 + field / (4.0 * _Radius));
                    half halo = fade * (_Glow * fade + _Grain * step(0.8, noise));
                    if (isLine > 0.0)
                    {
                        half glow = saturate(1.0 + field / (DotPadding * _Radius));
                        halo = glow * glow * (2.5 * _Glow + _Grain * StrokeIntensity * streakNoise(input.position.xy));
                    }
                #else
                    face *= step(max(abs(source.x), abs(source.y)), 1.0);
                    float x = input.position.x * (1080.0 / _ScreenParams.y);
                    float row = floor(input.position.y);
                    half stroke = fineStroke(x, row);
                    half adjacent = max(fineStroke(x, row - 1.0), fineStroke(x, row + 1.0));
                    half streak = StrokeIntensity * stroke * (0.44 + 0.56 * smoothstep(0.0, 0.25, stroke - adjacent));
                    #if defined(HUD_SLOT_FRAME) || defined(HUD_SLOT_ICON)
                        half mask = slotMask(source, span / inner, row);
                        half halo = mask * (_Glow * 0.035 + _Grain * 0.52 * streak);
                    #else
                        half2 fade = 1.0 - smoothstep(float2(0.08, 0.3), float2(1.0, 1.0), abs(input.corner));
                        half halo = fade.x * fade.y * (_Glow * 0.012 + _Grain * 0.26 * streak);
                    #endif
                #endif
                half coverage = lerp(saturate(halo), 1.0, face);
                return fixed4(input.color.rgb, input.color.a * coverage);
            }
            ENDCG
        }
    }
}
