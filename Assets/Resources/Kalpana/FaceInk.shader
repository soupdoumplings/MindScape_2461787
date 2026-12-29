Shader "Kalpana/FaceInk"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Varyings { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
            Varyings Vert(float3 p:POSITION,float2 uv:TEXCOORD0)
            {
                Varyings o;
                o.pos=TransformObjectToHClip(p);
                o.uv=uv*2-1;
                return o;
            }
            float grain(float2 v)
            {
                float3 p=frac(v.xyx*float3(.1031,.103,.0973));
                p+=dot(p,p.yxz+33.33);
                return frac((p.x+p.y)*p.z);
            }
            float stroke(float2 p)
            {
                float grit=grain(floor(p*float2(7,109)));
                float h=abs(p.y+.032*sin(7*p.x)+.018*p.x);
                float a=1-smoothstep(.125,.21,h+.046*grit);
                return a*(1-smoothstep(.7,.94,abs(p.x)+.17*grit));
            }
            half4 Frag(Varyings i):SV_Target
            {
                float2 p=i.uv;
                float a=stroke(mul(float2x2(.72,.69,-.69,.72),p));
                float b=stroke(mul(float2x2(.77,-.64,.64,.77),p)+float2(.008,.028));
                float fleck=grain(floor(p*float2(67,97)));
                float veil=1-smoothstep(.43,.59,length(p*float2(1.12,.95))+.04*fleck);
                float3 color=lerp(float3(.02,.019,.039),float3(.16,.085,.36),a);
                color=lerp(color,float3(.29,.16,.54),b);
                return half4(color*(.81+.22*fleck),max(veil,max(a,b)));
            }
            ENDHLSL
        }
    }
}
