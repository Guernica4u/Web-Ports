Shader "BadDog/BGForceField" {
	Properties {
		[HDR] _EmissionColor ("Emission Color", Color) = (0.5,0.5,0.5,0)
		_Metallic ("Metallic", Range(0, 1)) = 0
		_Smoothness ("Smoothness", Range(0, 1)) = 0.5
		_DepthOffset ("Depth Offset", Float) = 0.5
		_FresnelPower ("Fresnel Power", Float) = 1
		_ScrollSpeed ("Scroll Speed", Float) = 1
		_PatternTex ("Pattern Tex", 2D) = "white" {}
		_PatternOffsetU ("Pattern Offset U", Float) = 0.1
		_PatternOffsetV ("Pattern Offset V", Float) = 0.1
		_AlphaStrength ("Alpha Strength", Range(0, 10)) = 1
	}
	SubShader {
		Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
		Cull Off ZWrite Off
		CGPROGRAM
		#pragma surface surf Standard alpha:fade nolightmap nodynlightmap noshadow
		#pragma target 3.0
		sampler2D _PatternTex; UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture); half4 _EmissionColor;
		float _Metallic, _Smoothness, _DepthOffset, _FresnelPower, _ScrollSpeed, _PatternOffsetU, _PatternOffsetV, _AlphaStrength;
		struct Input { float2 uv_PatternTex; float3 viewDir; float4 screenPos; };
		void surf(Input IN, inout SurfaceOutputStandard o) {
			float edge = pow(1 - saturate(abs(dot(normalize(IN.viewDir), o.Normal))), _FresnelPower);
			float depth = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(IN.screenPos))) - IN.screenPos.w;
			half4 p = tex2D(_PatternTex, IN.uv_PatternTex + float2(_PatternOffsetU, _PatternOffsetV) * _Time.y * _ScrollSpeed);
			o.Metallic = _Metallic; o.Smoothness = _Smoothness; o.Emission = _EmissionColor.rgb;
			o.Alpha = saturate(max(edge, 1 - saturate(depth / max(_DepthOffset, 1e-3))) * p.r * _AlphaStrength);
		}
		ENDCG
	}
	Fallback "Diffuse"
}
