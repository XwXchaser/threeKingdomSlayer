// 屏幕层的「冲击模糊」：**只糊边缘，中心保持清晰**。
//
// 为什么不是全屏模糊（2026-11-17）：
//   · 本项目是竖屏 2.5D 阵型战斗，中心区域是「看敌人出招 + 读列排」的地方，
//     全屏模糊会把可读性直接糊掉（design/combat-hit-feedback-direction.md §2.5）。
//   · 像素画风对整屏模糊极敏感（会读成「画质掉了 / 掉帧」）。
//   ⇒ 做成**边缘权重**：中心 clearRadius 内像素**完全不动**，越靠屏幕边缘越糊。
//
// 实现：半分辨率可分离高斯（两趟） + 合成趟按矩形边缘遮罩 lerp。
//   半分辨率是性价比点：模糊半径翻倍但采样量只有 1/4；中心区域反正不糊，模糊质量只在边缘被看到。
//
// 使用：由 ImpactEdgeBlurEffect（Main Camera 上）驱动，强度 0 时组件整体关掉 ⇒ 零开销。
Shader "Hidden/Locus/ImpactEdgeBlur"
{
    Properties
    {
        _MainTex ("Source", 2D) = "white" {}
        _BlurTex ("Blurred", 2D) = "white" {}
    }

    CGINCLUDE
    #include "UnityCG.cginc"

    sampler2D _MainTex;
    sampler2D _BlurTex;
    float2 _BlurTexel;      // 1 / 半分辨率尺寸（C# 传入，保证两趟半径一致）
    float _BlurSize;        // 采样半径（半分辨率像素）
    float _Strength;        // 0~1
    float _ClearRadius;     // 归一化到边的距离：以内完全清晰
    float _EdgeRadius;      // 归一化到边的距离：到此完全糊满
    float _EdgeDarken;      // 边缘压暗量（0 = 不压）

    struct v2f
    {
        float4 pos : SV_POSITION;
        float2 uv : TEXCOORD0;
    };

    v2f vert (appdata_img v)
    {
        v2f o;
        o.pos = UnityObjectToClipPos(v.vertex);
        o.uv = v.texcoord;
        return o;
    }
    ENDCG

    SubShader
    {
        Cull Off ZWrite Off ZTest Always

        // Pass 0：水平 5-tap 高斯（权重和 = 1）
        Pass
        {
            Name "BlurHorizontal"
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            fixed4 frag (v2f i) : SV_Target
            {
                float2 o = float2(_BlurTexel.x, 0) * _BlurSize;
                fixed4 c  = tex2D(_MainTex, i.uv) * 0.227027;
                c += (tex2D(_MainTex, i.uv + o)   + tex2D(_MainTex, i.uv - o))   * 0.3162162;
                c += (tex2D(_MainTex, i.uv + o*2) + tex2D(_MainTex, i.uv - o*2)) * 0.0702703;
                return c;
            }
            ENDCG
        }

        // Pass 1：垂直 5-tap 高斯
        Pass
        {
            Name "BlurVertical"
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            fixed4 frag (v2f i) : SV_Target
            {
                float2 o = float2(0, _BlurTexel.y) * _BlurSize;
                fixed4 c  = tex2D(_MainTex, i.uv) * 0.227027;
                c += (tex2D(_MainTex, i.uv + o)   + tex2D(_MainTex, i.uv - o))   * 0.3162162;
                c += (tex2D(_MainTex, i.uv + o*2) + tex2D(_MainTex, i.uv - o*2)) * 0.0702703;
                return c;
            }
            ENDCG
        }

        // Pass 2：合成 —— 中心用原图，边缘用模糊图，中间按矩形距离平滑过渡
        Pass
        {
            Name "Composite"
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            fixed4 frag (v2f i) : SV_Target
            {
                // 到最近边的归一化距离：中心 0，四边 1（矩形遮罩 ⇒ 四条边得到同等对待）
                float2 nd = abs(i.uv - 0.5) * 2.0;
                float edge = max(nd.x, nd.y);
                float mask = smoothstep(_ClearRadius, max(_ClearRadius + 0.0001, _EdgeRadius), edge);
                float k = saturate(mask * _Strength);

                fixed4 sharp = tex2D(_MainTex, i.uv);
                fixed4 blur  = tex2D(_BlurTex, i.uv);

                float3 rgb = lerp(sharp.rgb, blur.rgb, k);
                // 边缘轻微压暗：让「被顶了一下」有一点点视野收缩感（0 = 只糊不暗）
                rgb *= 1.0 - _EdgeDarken * k;
                return fixed4(rgb, sharp.a);
            }
            ENDCG
        }
    }

    Fallback Off
}
