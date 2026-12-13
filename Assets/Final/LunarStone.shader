Shader "Astral/LunarStone"
{
    Properties
    {
        _BaseMap("Stone",2D)="white"{}
        _BaseColor("Tint",Color)=(1,1,1,1)
        _RimColor("Edge",Color)=(.42,.75,1,1)
        _RimPower("Rim power",Range(1,8))=3
        _Rim("Rim intensity",Range(0,2))=.34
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
                float4 _BaseMap_ST, _RimColor; float _RimPower, _Rim;
            CBUFFER_END
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            struct Vary { float4 clip:SV_POSITION; float3 world:TEXCOORD0; float3 normalWS:TEXCOORD1; float2 uv:TEXCOORD2; float fog:TEXCOORD3; };
            Vary Vert(float3 p:POSITION,float3 n:NORMAL,float2 uv:TEXCOORD0)
            {
                Vary o;
                o.world=TransformObjectToWorld(p);
                o.clip=TransformWorldToHClip(o.world);
                o.normalWS=TransformObjectToWorldNormal(n);
                o.fog=ComputeFogFactor(o.clip.z);
                o.uv=TRANSFORM_TEX(uv,_BaseMap);
                return o;
            }
            half4 Frag(Vary i):SV_Target
            {
                Light sun=GetMainLight();
                float3 V=GetWorldSpaceNormalizeViewDir(i.world);
                float3 N=SafeNormalize(i.normalWS);
                if(dot(N,V)<0) N=-N;
                float3 L=sun.direction;
                half wrap=saturate(dot(N,L)*.5h+.5h);
                half edge=pow(1-saturate(dot(N,V)),_RimPower);
                half3 stone=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb*_BaseColor.rgb;
                half3 rgb=stone*(half3(.23,.26,.39)+sun.color*wrap*wrap)+_RimColor.rgb*edge*_Rim;
                return half4(MixFog(rgb,i.fog),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }
}
