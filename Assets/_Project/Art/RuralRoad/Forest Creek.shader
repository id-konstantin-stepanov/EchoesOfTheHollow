Shader "Echoes/Forest Creek"
{
    Properties { _Deep ("Deep color", Color) = (0.055,0.22,0.26,1)
                 _Glint ("Surface color", Color) = (0.21,0.38,0.43,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+10" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Deep, _Glint;
            CBUFFER_END
            struct Input { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; };
            Varyings Vert(Input v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float2 p = i.positionWS.xz;
                float phase = p.y * 5 + p.x * 1.7 + _Time.y * 2.4 + sin(p.x * 1.4 - _Time.y);
                float trace = pow(saturate(sin(phase) * .5 + .5), 14) * (.5 + .5 * sin(p.x * 2.1 + p.y));
                half facing = saturate(normalize(GetCameraPositionWS() - i.positionWS).y);
                half reflection = .13 + .63 * pow(1 - facing, 3) + .2 * trace;
                return half4(lerp(_Deep.rgb, _Glint.rgb, saturate(reflection)), 1);
            }
            ENDHLSL
        }
    }
}
