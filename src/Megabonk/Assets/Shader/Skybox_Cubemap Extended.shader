Shader "Skybox/Cubemap Extended" {
	Properties {
		[StyledBanner(Skybox Cubemap Extended)] _SkyboxExtended ("< SkyboxExtended >", Float) = 1
		[StyledCategory(Cubemap Settings, 5, 10)] _Cubemapp ("[ Cubemapp ]", Float) = 1
		[StyledTextureSingleLine] [NoScaleOffset] _Tex ("Cubemap (HDR)", Cube) = "black" {}
		[Space(10)] _Exposure ("Cubemap Exposure", Range(0, 8)) = 1
		[Gamma] _TintColor ("Cubemap Tint Color", Color) = (0.5,0.5,0.5,1)
		_CubemapPosition ("Cubemap Position", Float) = 0
		[StyledCategory(Rotation Settings)] _Rotationn ("[ Rotationn ]", Float) = 1
		[Toggle(_ENABLEROTATION_ON)] _EnableRotation ("Enable Rotation", Float) = 0
		[IntRange] [Space(10)] _Rotation ("Rotation", Range(0, 360)) = 0
		_RotationSpeed ("Rotation Speed", Float) = 1
		[StyledCategory(Fog Settings)] _Fogg ("[ Fogg ]", Float) = 1
		[Toggle(_ENABLEFOG_ON)] _EnableFog ("Enable Fog", Float) = 0
		[StyledMessage(Info, The fog color is controlled by the fog color set in the Lighting panel., _EnableFog, 1, 10, 0)] _FogMessage ("# FogMessage", Float) = 0
		[Space(10)] _FogIntensity ("Fog Intensity", Range(0, 1)) = 1
		_FogHeight ("Fog Height", Range(0, 1)) = 1
		_FogSmoothness ("Fog Smoothness", Range(0.01, 1)) = 0.01
		_FogFill ("Fog Fill", Range(0, 1)) = 0.5
		[HideInInspector] _Tex_HDR ("DecodeInstructions", Vector) = (0,0,0,0)
		[ASEEnd] _FogPosition ("Fog Position", Float) = 0
	}
	SubShader {
		Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
		Cull Off ZWrite Off
		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma shader_feature_local _ENABLEFOG_ON
			#pragma shader_feature_local _ENABLEROTATION_ON
			#include "UnityCG.cginc"
			samplerCUBE _Tex; half4 _Tex_HDR, _TintColor; float _Exposure, _CubemapPosition, _Rotation, _RotationSpeed, _FogPosition, _FogHeight, _FogSmoothness, _FogFill, _FogIntensity;
			struct v2f { float4 pos : SV_POSITION; float3 dir : TEXCOORD0; float y : TEXCOORD1; };
			v2f vert(float4 v : POSITION) {
				v2f o; o.pos = UnityObjectToClipPos(v); o.y = v.y; float3 p = v.xyz; p.y *= lerp(1, unity_OrthoParams.y / unity_OrthoParams.x, unity_OrthoParams.w);
				#ifdef _ENABLEROTATION_ON
				float s, c; sincos(1 - (_Rotation + _RotationSpeed * _Time.y) * 0.0174533, s, c); p.xz = float2(p.x * c + p.z * s, p.z * c - p.x * s);
				#endif
				p.y -= _CubemapPosition; o.dir = p; return o;
			}
			half4 frag(v2f i) : SV_Target {
				half3 c = DecodeHDR(texCUBE(_Tex, i.dir), _Tex_HDR) * unity_ColorSpaceDouble.rgb * _TintColor.rgb * _Exposure;
				#ifdef _ENABLEFOG_ON
				float m = min(pow(abs(i.y - _FogPosition) / _FogHeight, 1 - _FogSmoothness), 1);
				c = lerp(unity_FogColor.rgb, c, lerp(1, m * (1 - _FogFill), _FogIntensity));
				#endif
				return half4(c, 0);
			}
			ENDCG
		}
	}
	Fallback "Skybox/Cubemap"
}
