Shader "S23/Toon Ink" {
 Properties {
  _Tint("Tint", Color) = (1,1,1,1)
  _MainTex("Texture", 2D) = "white" {}
  _Width("Outline width", Float) = 0.015
 }
 SubShader {
  Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
  HLSLINCLUDE
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
  TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
  CBUFFER_START(UnityPerMaterial)
  float4 _Tint; float _Width;
  CBUFFER_END
  struct Input { float4 pos:POSITION; float3 normal:NORMAL; float4 color:COLOR; float2 uv:TEXCOORD0; };
  struct Output { float4 pos:SV_POSITION; float3 normal:TEXCOORD0; float4 color:COLOR; float2 uv:TEXCOORD1; };
  Output Surface(Input i) {
   Output o; o.pos=TransformObjectToHClip(i.pos.xyz); o.normal=TransformObjectToWorldNormal(i.normal);
   o.color=i.color; o.uv=i.uv; return o;
  }
  half4 Shade(Output i, bool front:SV_IsFrontFace):SV_Target {
   Light light=GetMainLight();
   float n=dot(normalize(i.normal)*(front?1:-1),light.direction);
   float band=n>0.55?1:(n>0.05?0.78:0.55);
   return half4(SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv).rgb*_Tint.rgb*i.color.rgb*band,1);
  }
  float4 Expand(Input i):SV_POSITION { return TransformObjectToHClip(i.pos.xyz+i.normal*_Width); }
  half4 Ink():SV_Target { return half4(0.055,0.075,0.05,1); }
  ENDHLSL
  Pass {
   Name "Surface" Tags { "LightMode"="UniversalForwardOnly" } Cull Off
   HLSLPROGRAM
   #pragma vertex Surface
   #pragma fragment Shade
   ENDHLSL
  }
  Pass {
   Name "Ink" Tags { "LightMode"="SRPDefaultUnlit" } Cull Front ZWrite Off
   HLSLPROGRAM
   #pragma vertex Expand
   #pragma fragment Ink
   ENDHLSL
  }
 }
}
