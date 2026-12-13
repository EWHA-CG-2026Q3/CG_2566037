Shader "Astral/Wick"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct OutputData { float4 clip:SV_POSITION; half4 tint:COLOR; float fog:TEXCOORD0; };
            OutputData Vert(float3 p:POSITION,float2 uv:TEXCOORD0,half4 tint:COLOR)
            {
                float t=_Time.y*6+uv.y, h=uv.x;
                float pulse=.6*sin(t)+.4*sin(2.71*t);
                p.xz+=h*h*float2(.065*pulse,.037*cos(t*1.35));
                p.y+=.062*h*pulse;
                OutputData o;
                o.clip=TransformObjectToHClip(p);
                o.fog=ComputeFogFactor(o.clip.z);
                o.tint=half4(lerp(half3(4.5,3.3,1.55),tint.rgb*2.6,h)*(1+.18*pulse),.86-.58*h);
                return o;
            }
            half4 Frag(OutputData i):SV_Target { return half4(MixFog(i.tint.rgb,i.fog),i.tint.a); }
            ENDHLSL
        }
    }
}
