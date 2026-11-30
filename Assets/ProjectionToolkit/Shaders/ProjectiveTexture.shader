Shader "ELEC328/ProjectiveTexture"
{
    Properties
    {
        _UserViewTexture ("User View Texture", 2D) = "black" {}
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        Pass
        {
            Name "ProjectiveUnlit"
            Cull Off
            ZWrite On

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

           
            TEXTURE2D(_UserViewTexture);
            SAMPLER(sampler_UserViewTexture);
            float4x4 _UserViewProjection;

            struct Attributes
            {
                float4 positionOS : POSITION;   
                UNITY_VERTEX_INPUT_INSTANCE_ID   
            };

            struct Varyings
            {
                float4 positionCS   : SV_POSITION; 
                float4 projectedPos : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO   
            };

            Varyings vert (Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);


               
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);

                output.positionCS = TransformWorldToHClip(positionWS);

                output.projectedPos = mul(_UserViewProjection, float4(positionWS, 1.0));

                return output;
            }

            half4 frag (Varyings input) : SV_Target
            {

                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float4 clip = input.projectedPos;

                float  w   = max(clip.w, 1e-5);
                float2 ndc = clip.xy / w;              

                float2 uv = ndc * 0.5 + 0.5;          

                float inFront  = step(0.0, clip.w);
                float insideX  = step(0.0, uv.x) * step(uv.x, 1.0);
                float insideY  = step(0.0, uv.y) * step(uv.y, 1.0);
                float visible  = inFront * insideX * insideY;

                half4 color = SAMPLE_TEXTURE2D(_UserViewTexture, sampler_UserViewTexture, uv);
                return half4(color.rgb * visible, 1.0);
            }
            ENDHLSL
        }
    }
}