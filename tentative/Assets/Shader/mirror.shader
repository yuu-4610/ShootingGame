Shader "Unlit/mirror"
{
    Properties
    {
        _Color ("Color", Color) = (1, 1, 1, 0.5) //透明度付きのいろ
        _Smoothness("Transparency", Range(0, 1)) = 0.5
        _Alpha("Alpha", Range(0, 1)) = 0
        //_MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags 
        { 
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            //"RenderType"="Opaque" 
        }
        LOD 100

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha //アルファブレンド
            ZWrite off //透明オブジェクトが奥を隠さないように

            CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag
            // make fog work
            #pragma multi_compile_fog

            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            fixed4 _Color;
            float _Transparency;

            v2f vert (appdata_t v) {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = _Color;
                col.a = _Transparency; //透明度設定
                return col;
                //return col;
            }
            ENDCG
        }
    }

    FallBack "Standard"
}
