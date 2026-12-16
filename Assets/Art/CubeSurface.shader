// 固定在相機左上方的柔光，讓六種貼紙在每個視角都容易辨識。
Shader "CubeLab/CubeSurface"
{
    Properties { _Color ("Color", Color) = (1,1,1,1) }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            struct v2f { float4 pos : SV_POSITION; half light : TEXCOORD0; };
            v2f vert(float4 vertex : POSITION, float3 normal : NORMAL)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(vertex);
                half3 viewNormal = mul((float3x3)UNITY_MATRIX_V, UnityObjectToWorldNormal(normal));
                o.light = 0.60h + 0.55h * saturate(dot(viewNormal, half3(-0.35h, 0.75h, 0.56h)));
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                return fixed4(_Color.rgb * i.light, 1);
            }
            ENDCG
        }
    }
}
