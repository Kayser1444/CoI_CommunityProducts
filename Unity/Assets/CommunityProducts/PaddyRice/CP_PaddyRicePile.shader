Shader "CommunityProducts/Paddy Rice Pile"
{
    Properties
    {
        _AlbedoTex ("Albedo", 2D) = "white" {}
        _NormalsTex ("Normal", 2D) = "bump" {}
        _SmoothMetalTex ("Smoothness and Metalness", 2D) = "black" {}
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        CGPROGRAM
        #pragma surface surf Standard
        #pragma target 3.0
        sampler2D _AlbedoTex;
        sampler2D _NormalsTex;
        sampler2D _SmoothMetalTex;
        struct Input { float2 uv_AlbedoTex; };
        void surf(Input input, inout SurfaceOutputStandard output)
        {
            float2 uv = input.uv_AlbedoTex;
            float4 smoothMetal = tex2D(_SmoothMetalTex, uv);
            output.Albedo = tex2D(_AlbedoTex, uv).rgb;
            output.Normal = UnpackNormal(tex2D(_NormalsTex, uv));
            output.Smoothness = smoothMetal.a;
            output.Metallic = smoothMetal.r;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
