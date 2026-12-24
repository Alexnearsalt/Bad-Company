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
            #pragma shader_feature_local _ HUD_DOT
            #include "UnityCG.cginc"

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            sampler2D _MainTex;
            half _Glow, _Radius, _Grain;
            static const float DotPadding = 4.0;

            Varyings vert(appdata_full input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.uv = input.texcoord.xy;
                output.color = input.color;
                #if defined(HUD_DOT)
                    float2 corner = output.uv * 2.0 - 1.0;
                    corner.y *= _ProjectionParams.x;
                    output.position.xy += corner * (2.0 * DotPadding * output.position.w) / _ScreenParams.xy;
                #endif
                return output;
            }

            fixed4 frag(Varyings input) : SV_Target
            {
                #if defined(HUD_DOT)
                    float2 edge = (0.5 - abs(input.uv - 0.5)) / max(fwidth(input.uv), 0.0001);
                    float field = min(edge.x, edge.y) / DotPadding - 1.0;
                    float pixelWidth = 1.0 / DotPadding;
                #else
                    float field = tex2D(_MainTex, input.uv).a * 2.0 - 1.0;
                    float pixelWidth = max(fwidth(field), 0.0001);
                #endif

                half face = saturate(0.5 + field / pixelWidth);
                half fade = saturate(1.0 + field / _Radius);
                float noise = frac(52.9829189 * frac(dot(floor(input.position.xy), float2(0.06711056, 0.00583715))));
                half halo = fade * (_Glow * fade + _Grain * step(0.8, noise));
                half coverage = lerp(saturate(halo), 1.0, face);
                return fixed4(input.color.rgb, input.color.a * coverage);
            }
            ENDCG
        }
    }
}
