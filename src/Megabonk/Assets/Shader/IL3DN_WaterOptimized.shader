Shader "IL3DN/WaterOptimized" {
	Properties {
		[NoScaleOffset] [Normal] _Normal ("Normal", 2D) = "bump" {}
		_NormalStrenght ("Normal Strenght", Range(0, 1)) = 0.5
		_Size ("Size", Range(0, 2)) = 0
		_Speed ("Speed", Range(0, 1)) = 0
		_Smoothness ("Smoothness", Range(0, 10)) = 1
		_FoamColor ("Foam Color", Color) = (0,0,0,0)
		_TopColor ("Top Color", Color) = (0,0,0,0)
		_MidColor ("Mid Color", Color) = (1,1,1,0)
		_BottomColor ("Bottom Color", Color) = (0,0,0,0)
		_WaterFalloff ("Water Falloff", Range(-1, 0)) = 0
		_EdgeReach ("Edge Reach", Range(0, 1)) = 0
		_FoamReach ("Foam Reach", Range(0, 1)) = 0
		_FoamScale ("Foam Scale", Range(0, 1)) = 0
		[HideInInspector] _texcoord ("", 2D) = "white" {}
		[HideInInspector] __dirty ("", Float) = 1
	}
	SubShader {
		Tags { "Queue"="Transparent-1" "RenderType"="Transparent" "IgnoreProjector"="True" }
		CGPROGRAM
		#pragma surface surf Standard noshadow nolightmap nodynlightmap
		#pragma target 3.0
		sampler2D _Normal; UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture); half4 _FoamColor, _TopColor, _MidColor, _BottomColor;
		float _NormalStrenght, _Size, _Speed, _Smoothness, _WaterFalloff, _EdgeReach, _FoamReach, _FoamScale;
		struct Input { float2 uv_texcoord; float3 worldPos; float4 screenPos; };
		float3 m289(float3 x) { return x - floor(x / 289.0) * 289.0; }
		float3 perm(float3 x) { return m289((x * 34 + 1) * x); }
		float snoise(float2 v) {
			const float4 C = float4(0.211324865, 0.366025404, -0.577350269, 0.024390244);
			float2 i = floor(v + dot(v, C.yy)), x0 = v - i + dot(i, C.xx), i1 = x0.x > x0.y ? float2(1, 0) : float2(0, 1);
			float4 x12 = x0.xyxy + C.xxzz; x12.xy -= i1; i = m289(i.xyy).xy;
			float3 p = perm(perm(i.y + float3(0, i1.y, 1)) + i.x + float3(0, i1.x, 1));
			float3 m = max(0.5 - float3(dot(x0, x0), dot(x12.xy, x12.xy), dot(x12.zw, x12.zw)), 0); m *= m; m *= m;
			float3 x = 2 * frac(p * C.www) - 1, h = abs(x) - 0.5, a0 = x - floor(x + 0.5); m *= 1.792842914 - 0.853734721 * (a0 * a0 + h * h);
			float3 g; g.x = a0.x * x0.x + h.x * x0.y; g.yz = a0.yz * x12.xz + h.yz * x12.yw; return 130 * dot(m, g);
		}
		void surf(Input IN, inout SurfaceOutputStandard o) {
			float2 uv = IN.uv_texcoord * _Size * 100; float s = _Time.y * _Speed;
			o.Normal = BlendNormals(UnpackScaleNormal(tex2D(_Normal, uv + s), _NormalStrenght), UnpackScaleNormal(tex2D(_Normal, uv + 1 - s), _NormalStrenght));
			float d = abs(LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(IN.screenPos))) - IN.screenPos.w), k = 1 - _FoamScale;
			float n = snoise((IN.worldPos.xz + _Time.y * float2(0.05, 0)) * k) + snoise((IN.worldPos.xz - _Time.y * float2(0.05, 0)) * 2 * k);
			float foam = ((1 - _FoamReach) * d < n) + ((1 - _EdgeReach) * d < sin(_Time.y) * 0.1 + 0.2);
			o.Albedo = saturate(lerp(_BottomColor.rgb, _MidColor.rgb, min(pow(d + 1e-5, abs(_WaterFalloff)), 1)) + _FoamColor.rgb * foam + max(1 - d, 0) * _TopColor.rgb);
			o.Smoothness = saturate(_Smoothness); o.Alpha = 1;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
