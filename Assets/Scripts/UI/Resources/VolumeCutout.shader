Shader "Bad Company/UI/VolumeCutout"
{
    Properties
    {
        [PerRendererData] _MainTex ("Font SDF", 2D) = "white" {}
        _Progress ("Volume", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            sampler2D _MainTex;
            float _Progress;
            float _GlyphCount;
            float4 _GlyphRects[4];
            float4 _GlyphUVs[4];

            Varyings vert(appdata_full input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.uv = input.texcoord.xy;
                output.color = input.color;
                return output;
            }

            fixed4 frag(Varyings input) : SV_Target
            {
                float sdf = 0;
                [unroll]
                for (int i = 0; i < 4; i++)
                {
                    float4 rect = _GlyphRects[i];
                    if (i < _GlyphCount && all(input.uv >= rect.xy) && all(input.uv <= rect.zw))
                    {
                        float2 local = (input.uv - rect.xy) / (rect.zw - rect.xy);
                        float2 atlas = lerp(_GlyphUVs[i].xy, _GlyphUVs[i].zw, local);
                        sdf = max(sdf, tex2Dlod(_MainTex, float4(atlas, 0, 0)).a);
                    }
                }

                float width = max(fwidth(sdf), 0.0001);
                float glyph = saturate((sdf - 0.5) / width + 0.5);
                float filled = step(input.uv.x, _Progress);
                float coverage = lerp(glyph, 1.0 - glyph, filled);
                return fixed4(input.color.rgb, input.color.a * coverage);
            }
            ENDCG
        }
    }
}
