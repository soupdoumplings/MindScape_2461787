Shader "Mindscape/Memory Wash"
{
    Properties
    {
        _BaseMap("Paint", 2D) = "white" {}
        _BaseColor("Tint", Color) = (1,1,1,1)
        _Glow("Glow", Range(0,1)) = 0
        _Actor("Portrait", Range(0,1)) = 0
        _Cull("Cull", Float) = 2
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float _Glow, _Actor, _Cull;
            CBUFFER_END
            float _PipDream, _PipDark;
            float3 _PipLight, _PipParent;
            struct Varyings
            {
                float4 pos : SV_POSITION;
                float3 world : TEXCOORD0;
                float3 normal : TEXCOORD1;
                float2 uv : TEXCOORD2;
                float3 local : TEXCOORD3;
            };
            Varyings Vert(float3 p : POSITION, float3 n : NORMAL, float2 uv : TEXCOORD0)
            {
                Varyings o;
                o.world = TransformObjectToWorld(p);
                o.pos = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(n);
                o.uv = uv;
                o.local = p;
                return o;
            }

            float ink(float2 p)
            {
                float3 q = frac(p.xyx * float3(.1031,.1030,.0973));
                q += dot(q,q.yzx+33.33);
                return frac((q.x+q.y)*q.z);
            }

            // Staggered, feathered dabs anchored to the model, even as the camera turns.
            float stroke(float2 p)
            {
                float2 i = floor(p);
                float2 f = smoothstep(.08,.92,frac(p));
                return lerp(lerp(ink(i),ink(i+float2(1,0)),f.x),
                    lerp(ink(i+float2(0,1)),ink(i+1),f.x),f.y)-.5;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 paint = SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb * _BaseColor.rgb;
                #ifndef UNITY_COLORSPACE_GAMMA
                paint = LinearToSRGB(max(0,paint));
                #endif
                float3 p = i.world;
                float3 n = SafeNormalize(i.normal);
                float3 view = GetWorldSpaceNormalizeViewDir(p);
                float dist = distance(p,_WorldSpaceCameraPos);
                float2 paper = float2(i.local.x + .62*i.local.z, i.local.y + .24*i.local.z - .22*i.local.x);
                float k = stroke(paper * float2(5,10));
                float brush = k*.11 + stroke(paper*float2(15,70)+k)*.082 + stroke(paper*float2(43,177))*.047;
                float face = dot(n,normalize(float3(.61,.74,-.55))) + brush;
                float light = .66*smoothstep(-.26,.62,face)+.34*smoothstep(.52,.6,face);
                float rim = pow(1-saturate(dot(n,view)),3)*saturate(.42+n.y-.52*n.x);
                float edge = smoothstep(.15,.86,dot(n,normalize(float3(-.8,.5,.5))));
                float dream = _PipDream;
                float dark = _PipDark;
                float3 shade = lerp(float3(.48,.43,.65),float3(.24,.36,.64),dream);
                float3 sun = lerp(float3(1.16,1.01,.88),float3(.58,.92,1.17),dream);
                float3 col = paint*lerp(shade,sun,light) + float3(.04,.045,.11)*(1-light);
                col += brush * (.43+paint*.8);
                float3 cool = float3(.21,.58,.83);
                col += cool*(edge*.16+rim*.33)*(.5+dream*.6+_Actor*.6);
                float3 candle = float3(2.12,1.16,2.38)-p;
                float pool = saturate(.76+.35*dot(n,SafeNormalize(candle)))/(1+dot(candle,candle)*1.6);
                float3 warm = float3(1,.53,.19);
                col = lerp(col,col*float3(.39,.42,.64)+float3(.035,.03,.09),dark);
                col += (1-dream)*warm*pool*(.27+dark*.93);
                // Window light washes across the room in a sloping band.
                float beam = p.x+.61*p.y-.36*p.z;
                float wash = smoothstep(-.85,.15,beam)*smoothstep(3.75,2.75,beam)*(.75+brush);
                col += (1-dark)*(1-dream)*(wash*.15*warm + smoothstep(7.3,9.,p.z)*float3(.14,.19,.23));
                float floorMask = 1-smoothstep(0,.24,p.y);
                float2 delta = p.xz-_PipParent.xz;
                float2 table = p.xz-lerp(float2(2.1,2.45),float2(1,2),dream);
                col *= 1-floorMask*(.57*exp(-dot(delta,delta)*6)+.45*exp(-dot(table,table)*2.5));
                float3 lamp = _PipLight-p;
                col += dream * float3(.85,.53,.18)*exp(-dot(lamp,lamp)*2.85);
                col = lerp(col,col*1.08+.075*paint+.08*warm*light,_Actor);
                float bright = step(.981,paint.r)*step(.8,paint.g)*step(paint.b,.55);
                float ice = step(paint.r,.61)*step(.88,paint.g)*step(.90,paint.b);
                col = lerp(col,paint*1.28+.06,max(_Glow,max(ice,bright)*dream));
                float air = smoothstep(3,17,dist)*(1-_Actor);
                col = lerp(col,lerp(float3(.67,.47,.59),float3(.17,.46,.68),dream),air*.73);
                float2 screen = i.pos.xy/_ScaledScreenParams.xy-.5;
                col *= 1-.65*dot(screen,screen);
                col += .027*(ink(floor(i.pos.xy))-.5);
                #ifndef UNITY_COLORSPACE_GAMMA
                col = SRGBToLinear(saturate(col));
                #endif
                return half4(col,1);
            }
            ENDHLSL
        }
    }
}
