Shader "Kalpana/KitchenView"
{
    Properties
    {
        _Day("Afternoon", 2D) = "black" {}
        _Dusk("After lights out", 2D) = "black" {}
        _Night("Blend", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Background" }
        Pass
        {
            Cull Front
            ZWrite Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Day); SAMPLER(sampler_Day);
            TEXTURE2D(_Dusk); SAMPLER(sampler_Dusk);
            CBUFFER_START(UnityPerMaterial)
                float _Night;
            CBUFFER_END
            struct Varyings { float4 pos:SV_POSITION; float3 ray:TEXCOORD0; };
            Varyings Vert(float3 pos:POSITION)
            {
                Varyings o;
                o.pos=TransformObjectToHClip(pos);
                o.ray=TransformObjectToWorld(pos)-GetCameraPositionWS();
                return o;
            }
            half4 Frag(Varyings i):SV_Target
            {
                float3 d=normalize(i.ray);
                float2 uv=float2(.5+atan2(d.x,d.z)/(2*PI),.5+asin(clamp(d.y,-1,1))/PI);
                return lerp(SAMPLE_TEXTURE2D(_Day,sampler_Day,uv),
                            SAMPLE_TEXTURE2D(_Dusk,sampler_Dusk,uv),_Night);
            }
            ENDHLSL
        }
    }
}
