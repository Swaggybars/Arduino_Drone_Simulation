Shader "SpaceTrial/OrbitSky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Varyings { float4 pos : SV_POSITION; float3 ray : TEXCOORD0; };
            Varyings Vert(float4 pos : POSITION)
            {
                Varyings o;
                o.pos = TransformObjectToHClip(pos.xyz);
                o.ray = pos.xyz;
                return o;
            }

            float Star(float3 ray, float density)
            {
                float3 p = ray * density;
                float3 id = floor(p);
                float random = frac(sin(dot(id, float3(42.1, 79.8, 33.5))) * 4375.8);
                return step(.975, random) * (1 - smoothstep(.02, .125, length(frac(p) - .5)));
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 ray = normalize(i.ray);
                float height = max(0, ray.y);
                float3 horizon = float3(.28,.16,.39);
                float3 sky = lerp(float3(.008,.012,.055), horizon, exp(-height * 6));
                sky += float3(.5,.17,.09) * exp(-height * 16) * saturate(.4 - ray.x);
                sky += (.7 * Star(ray, 70) + .35 * Star(ray, 138)) * smoothstep(.02,.21,height);

                // A crescent planet above the launch apron.
                float3 axis = normalize(float3(-.48,.19,1));
                float r = length(ray - axis) / .145;
                float3 normal = (ray - axis) / .145 - axis * sqrt(saturate(1 - r*r));
                float light = saturate(dot(normal, normalize(float3(1,.65,.45))));
                float3 planet = float3(.065,.048,.17) + float3(.42,.18,.33) * light;
                planet += pow(saturate(r), 7) * float3(.52,.34,.65) * light;
                sky = lerp(planet, sky, smoothstep(.991,1,r));
                sky += exp(-abs(r - 1) * 17) * float3(.22,.14,.46);
                return half4(sky, 1);
            }
            ENDHLSL
        }
    }
}