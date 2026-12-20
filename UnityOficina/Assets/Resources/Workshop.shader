Shader "Oficina/VertexPaint" {
 Properties {
    _Color ("Cor", Color) = (1,1,1,1)
    _MainTex ("Mapa",2D)="white"{}
    _Glossiness ("Brilho",Range(0,1))=0.12
    _Metallic ("Metal",Range(0,1))=0
    _EmissionColor ("Luz", Color)=(0,0,0,0)
 }
 SubShader {
    Tags {"RenderType"="Opaque"}
    Cull Off
    CGPROGRAM
    #pragma surface surf Standard fullforwardshadows addshadow
    #pragma target 3.0
    sampler2D _MainTex;
    fixed4 _Color;
    half _Glossiness, _Metallic;
    half4 _EmissionColor;
    struct Input {float2 uv_MainTex; float4 color : COLOR;};
    void surf(Input IN,inout SurfaceOutputStandard o){
        o.Albedo=tex2D(_MainTex, IN.uv_MainTex).rgb*IN.color.rgb*_Color.rgb;
        o.Metallic=_Metallic;
        o.Smoothness=_Glossiness;
        o.Emission=_EmissionColor.rgb;
        o.Alpha=1;
    }
    ENDCG
 }
 Fallback "Diffuse"
}
