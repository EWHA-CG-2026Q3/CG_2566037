Shader "Astral/OrreryMetal"
{
    Properties
    {
        _BaseColor("Gold",Color)=(.88,.52,.18,1)
        _SpecColorAstral("Highlight",Color)=(1,.87,.56,1)
        _Shine("Blinn exponent",Range(4,160))=56
        _Glow("Incandescence",Range(0,2))=.48
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _SpecColorAstral; float _Shine, _Glow;
            CBUFFER_END
            
            struct Vary { float4 clip:SV_POSITION; float3 world:TEXCOORD0; float3 normalWS:TEXCOORD1; float2 uv:TEXCOORD2; float fog:TEXCOORD3; };
            Vary Vert(float3 p:POSITION,float3 n:NORMAL,float2 uv:TEXCOORD0)
            {
                Vary o;
                o.world=TransformObjectToWorld(p);
                o.clip=TransformWorldToHClip(o.world);
                o.normalWS=TransformObjectToWorldNormal(n);
                o.fog=ComputeFogFactor(o.clip.z);
                o.uv=uv;
                return o;
            }
            half4 Frag(Vary i):SV_Target
            {
                Light sun=GetMainLight();
                float3 V=GetWorldSpaceNormalizeViewDir(i.world);
                float3 N=SafeNormalize(i.normalWS);
                if(dot(N,V)<0) N=-N;
                float3 L=sun.direction;
                half lit=saturate(dot(N,L));
                float3 H=SafeNormalize(L+V);
                half spec=pow(saturate(dot(N,H)),_Shine)*smoothstep(0,.14,lit);
                half3 rgb=_BaseColor.rgb*(.16+lit*sun.color+_Glow*half3(1,.77,.47))
                         +sun.color*_SpecColorAstral.rgb*spec*3.4;
                return half4(MixFog(rgb,i.fog),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }
}
