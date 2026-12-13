Shader "Astral/Meadow"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct OutputData { float4 clip:SV_POSITION; half3 tint:COLOR; float fog:TEXCOORD0; };
            OutputData Vert(float3 p:POSITION, float2 wind:TEXCOORD0,half4 tint:COLOR)
            {
                float wave=sin(dot(p.xz,float2(.67,.34))+_Time.y*1.84+wind.y);
                p.xz+=wind.x*float2(.079,.031)*wave;
                OutputData o;
                o.clip=TransformObjectToHClip(p);
                o.tint=tint.rgb;
                o.fog=ComputeFogFactor(o.clip.z);
                return o;
            }
            half4 Frag(OutputData i):SV_Target { return half4(MixFog(i.tint,i.fog),1); }
            ENDHLSL
        }
    }
}
