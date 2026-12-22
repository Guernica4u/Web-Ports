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
