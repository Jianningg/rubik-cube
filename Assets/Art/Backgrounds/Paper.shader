// 柔和的點陣紙背景，以螢幕座標固定圖樣。
Shader "CubeLab/Paper"
{
    SubShader
    {
        Tags { "Queue"="Background" }
        Pass
        {
            Cull Off ZWrite Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct v2f { float4 pos:SV_POSITION; float4 screen:TEXCOORD0; };
            v2f vert(float4 vertex:POSITION)
            {
                v2f o;
                o.pos=UnityObjectToClipPos(vertex);
                o.screen=ComputeScreenPos(o.pos);
                return o;
            }
            fixed4 frag(v2f i):SV_Target
            {
                float2 uv=i.screen.xy/i.screen.w;
                float2 p=uv*float2(1,_ScreenParams.y/_ScreenParams.x);
                float2 cell=frac(p*23)-0.5;
                float dots=1-smoothstep(0.026,0.05,length(cell));
                float3 base=lerp(float3(0.84,0.91,1),float3(0.99,0.98,0.94),uv.y);
                base-=float3(0.12,0.10,0.06)*dots;
                return fixed4(GammaToLinearSpace(base),1);
            }
            ENDCG
        }
    }
}
