// Custom Blinn-Phong surface shader (Built-in Render Pipeline).
// Demonstrates the lighting model explicitly:
//   final = Albedo * LightColor * max(0, N.L)                          (DIFFUSE / Lambert term)
//         + SpecColor * LightColor * pow(max(0, N.H), shininess) * gloss (SPECULAR Blinn-Phong term)
//         + Emission                                                    (glow + rim light)
// "#pragma surface surf BlinnPhong" tells Unity to use its Blinn-Phong lighting function
// (evaluated per pixel = Phong-style shading, not per vertex Gouraud).
Shader "TreasureHunt/BlinnPhongGold"
{
    Properties
    {
        _Color ("Diffuse Color", Color) = (1, 0.8, 0.2, 1)
        _MainTex ("Albedo Texture", 2D) = "white" {}
        _SpecColor ("Specular Color", Color) = (1, 0.95, 0.7, 1)
        _Shininess ("Shininess", Range(0.03, 1)) = 0.7
        _EmissionColor ("Glow Color", Color) = (0.25, 0.15, 0, 1)
        _RimColor ("Rim Color", Color) = (1, 0.9, 0.5, 1)
        _RimPower ("Rim Power", Range(0.5, 8)) = 3
        _RimStrength ("Rim Strength", Range(0, 2)) = 0.6
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 300

        CGPROGRAM
        #pragma surface surf BlinnPhong
        #pragma target 3.0

        sampler2D _MainTex;
        fixed4 _Color;
        half _Shininess;
        fixed4 _EmissionColor;
        fixed4 _RimColor;
        half _RimPower;
        half _RimStrength;

        struct Input
        {
            float2 uv_MainTex;
            float3 worldPos;
            float3 worldNormal;
        };

        void surf (Input IN, inout SurfaceOutput o)
        {
            fixed4 tex = tex2D(_MainTex, IN.uv_MainTex) * _Color;
            o.Albedo = tex.rgb;
            o.Specular = _Shininess;   // size of the highlight
            o.Gloss = 1.0;             // strength of the highlight

            // Rim lighting: brighter at grazing angles (fake magical glow)
            float3 viewDir = normalize(_WorldSpaceCameraPos - IN.worldPos);
            half rim = 1.0 - saturate(dot(viewDir, normalize(IN.worldNormal)));
            o.Emission = _EmissionColor.rgb + _RimColor.rgb * pow(rim, _RimPower) * _RimStrength;
            o.Alpha = tex.a;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
