Shader "Custom/FogOfWarPost_GpuProj"
{
    Properties
    {
        _FogColor ("Fog Color", Color) = (0,0,0,0.85)
        _Radius   ("Clear Radius", Float) = 35
        _Softness ("Edge Softness", Float) = 3
        _Center   ("Fog Center", Vector) = (0,0,0,0)
        _MainTex  ("Base", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);

            float4 _FogColor;
            float  _Radius;
            float  _Softness;
            float3 _Center;

            float4x4 _InvProj;     // 脚本传入（GL.GetGPUProjectionMatrix(...).inverse）
            float4x4 _CamToWorld;  // 脚本传入 cam.cameraToWorldMatrix

            // 屏幕UV + 线性深度  ->  视空间坐标
            float3 ReconstructViewPos(float2 uv, float eyeDepth)
            {
                // NDC: [0,1]→[-1,1]，z=1（在远平面方向）
                float4 ndc = float4(uv * 2.0 - 1.0, 1.0, 1.0);
                // 逆投影得到一个视空间向量，再单位化作为方向
                float4 view = mul(_InvProj, ndc);
                view /= view.w;
                float3 dirVS = normalize(view.xyz);
                // 线性深度是"眼空间前向距离"，乘方向即可得到视空间位置
                return dirVS * eyeDepth;
            }

            fixed4 frag (v2f_img i) : SV_Target
            {
                // 1) 深度
                float rawDepth = SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, i.uv);
                // 天空或无几何：直接原图
                if (rawDepth >= 0.99999) return tex2D(_MainTex, i.uv);

                // 2) 线性化（Unity 适配正/反向Z）
                float eyeDepth = LinearEyeDepth(rawDepth);

                // 3) 视空间 -> 世界空间
                float3 viewPos  = ReconstructViewPos(i.uv, eyeDepth);
                float3 worldPos = mul(_CamToWorld, float4(viewPos, 1)).xyz;

                // 4) XZ 平面距离 -> 透明度
                float dist = distance(worldPos.xz, _Center.xz);
                float t = saturate((dist - _Radius) / max(_Softness, 1e-5));

                // 5) 混合
                fixed4 col = tex2D(_MainTex, i.uv);
                col.rgb = lerp(col.rgb, _FogColor.rgb, t * _FogColor.a);
                return col;
            }
            ENDCG
        }
    }
}
