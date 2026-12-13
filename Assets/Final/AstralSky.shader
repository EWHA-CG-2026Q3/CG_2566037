Shader "Astral/EveningSky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct SkyData { float4 pos : SV_POSITION; float3 ray : TEXCOORD0; };
            SkyData Vert(float3 p : POSITION)
            {
                SkyData o;
                o.pos=TransformObjectToHClip(p);
                o.ray=p;
                return o;
            }
            float Hash(float3 p)
            {
                p=frac(p*float3(.1031,.1030,.0973));
                p+=dot(p,p.yzx+33.33);
                return frac((p.x+p.y)*p.z);
            }
            float Stars(float3 ray,float scale)
            {
                float3 p=ray*scale;
                float3 cell=floor(p);
                float seed=Hash(cell);
                float3 offset=float3(Hash(cell+17),Hash(cell+41),Hash(cell+79));
                float d=length(frac(p)-.23-.54*offset);
                return smoothstep(.84,1,seed)*(1-smoothstep(.014,.094,d));
            }
            half4 Frag(SkyData i) : SV_Target
            {
                float3 ray=normalize(i.ray);
                float v=saturate(ray.y);
                float band=dot(ray,normalize(float3(.31,.71,-.63)));
                float3 sky=lerp(unity_FogColor.rgb,float3(.005,.007,.031),smoothstep(0,.78,v));
                sky+=smoothstep(0,.24,v)*exp(-band*band*13)*float3(.043,.019,.088);
                float stars=Stars(ray,62)*2.2+Stars(ray,123)*.85;
                return half4(sky+smoothstep(.025,.16,v)*stars*float3(.63,.82,1),1);
            }
            ENDHLSL
        }
    }
}
