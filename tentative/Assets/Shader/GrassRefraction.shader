Shader "Unlit/GrassRefraction"
{
    //マテリアルの設定項目
    Properties
    {
        _Color ("Color", Color) = (1, 1, 1, 0.5) //ガラスの基本色
        _Transparency("Transparency", Range(0, 1)) = 0.5 //透明度の強さ（０:完全透明, 1:不透明）
        _Distortion("Distortion", Range(0, 1)) = 0.1 //屈折の強さ（UVを歪ませる）
        _Reflection ("Reflection", Range(0, 1)) = 0.5 //反射の強さ（キューブマップの適応量）
        _Cube("Cubemap", CUBE) = "" {} //環境マップ（環境反射用のテクスチュア）
    }
    //メインの描画処理
    SubShader
    {
        Tags 
        { 
            "Queue" = "Transparent" //透明なオブジェクトとして描画（半透明なので、奥のものが見える）
            "RenderType" = "Transparent" //透明マテリアル用のレンダリング設定
        }

        //背景のピクセルを「_GrabTexture」にキャプチャ
        //これを利用してガラスの屈折表現を作成
        GrabPass {"_GrabTexture"} //背景をキャプチャ
        LOD 100

        Pass
        {
            //SrcAlpha→自分のピクセルのアルファ値
            //OneMinusSrcAlpha→背景のピクセルの色を調整
            Blend SrcAlpha OneMinusSrcAlpha
            //透明オブジェトの奥のものが見えるようになる（z軸）
            ZWrite off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            // make fog work
            //#pragma multi_compile_fog

            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION; //頂点座標
                float2 uv : TEXCOORD0; //UV座標（テクスチャ用）
                float3 normal : NORMAL; //法線の（反射の計算用）
            };

            struct v2f
            {
                float4 pos : SV_POSITION; //画面上の位置
                float2 uv : TEXCOORD0; //テクスチャのUV
                float3 worldNomal : Normal; //スクリーン座標（背景の取得用）
                float4 screenPos : TEXCOORD1; //ワールド空間の法線（屈折用）
                float3 worldRefl : TEXCOORD2; //反射ベクトル（環境マップ用）
            };


            fixed4 _Color;
            float _Transparency;
            float _Distortion;
            float _Reflection;
            sampler2D _GrabTexture;
            samplerCUBE _Cube;

            //頂点シェーダー
            v2f vert (appdata_t v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex); //クリップ空間へ変換（描画の準備）
                o.uv = v.uv;
                o.worldNomal = UnityObjectToWorldNormal(v.normal); //法線をワールド空間に変換
                o.screenPos = ComputeScreenPos(o.pos);
                o.worldRefl = reflect(-WorldSpaceViewDir(v.vertex), o.worldNomal); //反射ベクトルを計算
                return o;
            }

            //フラグメントシェーダー
            fixed4 frag (v2f i) : SV_Target
            {
                //背景の歪み
                float2 screenUV = i.screenPos.xy / i.screenPos.w; //スクリーンUV座標に変換
                screenUV += i.worldNomal.xy * _Distortion; //法線方向にUVを歪ませる

                //GrabPassで背景を取得する（_GrabTextureから背景色を取得）
                //screenUVの歪みにより、ガラスの屈折が再現される
                fixed4 refractedColor = tex2D(_GrabTexture, screenUV);
                //反射の計算（_Cube（環境マップ）を使って反射の色を取得
                fixed4 reflectionColor = texCUBE(_Cube, i.worldRefl);

                //lerp(a, b, t)→aとbとt1の割合でブレンド
                //屈折と反射を「_Reflection」の値で合成
                //最後に「_Transparency」の値で透明度を設定
                fixed4 col = lerp(refractedColor, _Color, _Transparency);
                col = lerp(col, _Color, _Transparency);
                col.a = _Transparency;
                // apply fog
                //UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }
    }
}
