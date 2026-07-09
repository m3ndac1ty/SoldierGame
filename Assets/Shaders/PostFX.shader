// Lightweight post-processing for the built-in render pipeline: threshold bloom
// plus color grading (exposure, contrast, saturation, tint) and a vignette,
// composited in a single final pass. Written to be mobile-friendly (half-res
// bloom, few taps) and to compile without any external packages.
Shader "Hidden/SoldierGame/PostFX"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }

    CGINCLUDE
    #include "UnityCG.cginc"

    sampler2D _MainTex;
    float4 _MainTex_TexelSize;

    sampler2D _BloomTex;
    float2 _BlurDir;        // texel-space blur direction
    float  _Threshold;      // bright-pass cutoff
    float  _SoftKnee;       // soft threshold knee
    float  _Intensity;      // bloom add strength

    // Grading
    float  _Exposure;
    float  _Contrast;
    float  _Saturation;
    float4 _Tint;
    float  _Vignette;       // strength
    float  _VignetteSoft;

    struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

    v2f vert (appdata_img v)
    {
        v2f o;
        o.pos = UnityObjectToClipPos(v.vertex);
        o.uv = v.texcoord;
        return o;
    }

    // ---- Prefilter: isolate bright areas with a soft knee -------------------
    float4 fragPrefilter (v2f i) : SV_Target
    {
        float3 c = tex2D(_MainTex, i.uv).rgb;
        float br = max(c.r, max(c.g, c.b));
        float knee = _Threshold * _SoftKnee + 1e-5;
        float soft = clamp(br - _Threshold + knee, 0.0, 2.0 * knee);
        soft = soft * soft / (4.0 * knee + 1e-5);
        float contrib = max(soft, br - _Threshold) / max(br, 1e-5);
        return float4(c * contrib, 1.0);
    }

    // ---- Separable Gaussian blur (9-tap) -----------------------------------
    float4 fragBlur (v2f i) : SV_Target
    {
        float2 d = _BlurDir * _MainTex_TexelSize.xy;
        float3 col = tex2D(_MainTex, i.uv).rgb * 0.227027;
        col += tex2D(_MainTex, i.uv + d * 1.3846).rgb * 0.316216;
        col += tex2D(_MainTex, i.uv - d * 1.3846).rgb * 0.316216;
        col += tex2D(_MainTex, i.uv + d * 3.2308).rgb * 0.070270;
        col += tex2D(_MainTex, i.uv - d * 3.2308).rgb * 0.070270;
        return float4(col, 1.0);
    }

    // ---- Final composite: bloom add + grade + vignette ---------------------
    float4 fragComposite (v2f i) : SV_Target
    {
        float3 c = tex2D(_MainTex, i.uv).rgb;
        float3 bloom = tex2D(_BloomTex, i.uv).rgb;
        c += bloom * _Intensity;

        // Exposure
        c *= _Exposure;

        // Contrast around mid-grey
        c = (c - 0.5) * _Contrast + 0.5;

        // Saturation
        float luma = dot(c, float3(0.299, 0.587, 0.114));
        c = lerp(float3(luma, luma, luma), c, _Saturation);

        // Tint (multiplicative)
        c *= _Tint.rgb;

        // Vignette
        float2 uv = i.uv - 0.5;
        float vig = 1.0 - smoothstep(_VignetteSoft, 0.75, length(uv));
        c *= lerp(1.0, vig, _Vignette);

        return float4(saturate(c), 1.0);
    }
    ENDCG

    SubShader
    {
        Cull Off ZWrite Off ZTest Always

        Pass // 0 prefilter
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragPrefilter
            ENDCG
        }
        Pass // 1 blur
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragBlur
            ENDCG
        }
        Pass // 2 composite
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragComposite
            ENDCG
        }
    }
    Fallback Off
}
