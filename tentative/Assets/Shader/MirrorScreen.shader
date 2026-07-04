Shader "Unlit/MirrorScreen"
{
    Properties
    {
        //float型のプロパティ定義。minからmaxまでのスライダーをインスペクタに表示する
        _ReflectionStrength("Reflection Strength", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent"}
        LOD 100

        Pass
        {
            //ポリゴンの可リングの設定
            Cull off
            //デプスバッファ書き込みモードを設定
            ZWrite off
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            //頂点シェーダ
            #pragma vertex vert
            //フラグメントシェーダ
            #pragma fragment frag
            // make fog work
            #pragma multi_compile_fog

            #include "UnityCG.cginc"

            //構造体を定義
            struct appdata_t
            {
                //位置座標
                float4 vertex : POSITION;
                //テクスチャ座標
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                //位置座標
                float4 pos : SV_POSITION;
                //テクスチャ座標
                float2 uv : TEXCOORD0;
                //テクスチャ座標
                float4 screenPos : TEXCOORD1;
            };

            sampler2D _MainTex;
            float4 _ReflectionStrength;

            v2f vert (appdata_t v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.screenPos = ComputeScreenPos(o.pos);
                UNITY_TRANSFER_FOG(o,o.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                //スクリーン座標をUV座標に変換
                float2 screenUV = i.screenPos.xy / i.screenPos.w;
                //x軸反転（鏡の効果）
                screenUV.x = 1.0 - screenUV.x;
                //画面の色を取得
                fixed4 screenColor = tex2D(_MainTex, screenUV);
                // apply fog
                UNITY_APPLY_FOG(i.fogCoord, col);
                return screenColor * _ReflectionStrength;
            }
            ENDCG
        }
    }
}
