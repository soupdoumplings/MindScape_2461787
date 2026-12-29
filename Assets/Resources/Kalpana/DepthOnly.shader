Shader "Kalpana/TableDepth"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry-10" }
        Pass
        {
            ColorMask 0
            ZWrite On
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 Vert(float3 p:POSITION):SV_POSITION { return TransformObjectToHClip(p); }
            half4 Frag():SV_Target { return 0; }
            ENDHLSL
        }
    }
}
