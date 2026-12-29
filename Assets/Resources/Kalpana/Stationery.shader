Shader "Kalpana/Stationery"
{
    Properties { _BaseColor("Pigment", Color) = (1,1,1,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
            CBUFFER_END
            struct Varyings { float4 pos:SV_POSITION; float3 world:TEXCOORD0; float3 normal:TEXCOORD1; };
            Varyings Vert(float3 vertexOS:POSITION, float3 normal:NORMAL)
            {
                Varyings o;
                o.pos = TransformObjectToHClip(vertexOS);
                o.world = TransformObjectToWorld(vertexOS);
                o.normal = TransformObjectToWorldNormal(normal);
                return o;
            }
            half4 Frag(Varyings i):SV_Target
            {
                float2 cell = floor(i.world.xz * 950);
                float grain = frac(52.982 * frac(dot(cell,float2(.06711,.00584))));
                half side = .52 + .48 * saturate(dot(i.normal,normalize(float3(-.39,1,.1))));
                half light = lerp(1.05,.78,smoothstep(-.2,.19,i.world.x));
                return half4(_BaseColor.rgb * side * light * (.94 + grain*.12),1);
            }
            ENDHLSL
        }
    }
}
