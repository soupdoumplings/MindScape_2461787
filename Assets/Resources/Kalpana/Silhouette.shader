Shader "Kalpana/Silhouette"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Varyings { float4 pos:SV_POSITION; float3 n:TEXCOORD0; float3 world:TEXCOORD1; };
            Varyings Vert(float3 p:POSITION,float3 normal:NORMAL)
            {
                Varyings o;
                o.world=TransformObjectToWorld(p);
                o.n=TransformObjectToWorldNormal(normal);
                o.pos=TransformWorldToHClip(o.world);
                return o;
            }
            half4 Frag(Varyings i):SV_Target
            {
                float3 n=normalize(i.n);
                float rim=pow(1-saturate(abs(dot(n,GetWorldSpaceNormalizeViewDir(i.world)))),3.3);
                float warm=saturate(.52-.6*n.x-.21*n.z);
                float3 edge=lerp(float3(.07,.109,.18),float3(.32,.174,.086),warm);
                float3 shade=lerp(float3(.008,.009,.023),float3(.024,.023,.044),saturate(i.world.y*.61));
                return half4(shade+rim*edge*.62,1);
            }
            ENDHLSL
        }
    }
}
