Shader "Kaima/Depth/ForceField" {
	Properties {
		_MainColor ("Main Color", Color) = (1,1,1,1)
		_RimPower ("Rim Power", Range(0, 1)) = 1
		_IntersectionPower ("Intersect Power", Range(0, 1)) = 0
	}
	SubShader {
		Tags { "Queue"="Transparent" "RenderType"="Transparent" }
		Pass {
			Blend SrcAlpha OneMinusSrcAlpha ZTest LEqual ZWrite Off Cull Off
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			#pragma multi_compile_instancing
			UNITY_INSTANCING_BUFFER_START(Props) UNITY_DEFINE_INSTANCED_PROP(half4, _MainColor) UNITY_INSTANCING_BUFFER_END(Props)
			#define P(x) UNITY_ACCESS_INSTANCED_PROP(Props, x)
			float _RimPower, _IntersectionPower; UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
			struct v2f { float4 pos : SV_POSITION; float3 n : TEXCOORD0; float3 v : TEXCOORD1; float4 sp : TEXCOORD2; UNITY_VERTEX_INPUT_INSTANCE_ID };
			v2f vert(appdata_base v) {
				v2f o; UNITY_SETUP_INSTANCE_ID(v); UNITY_TRANSFER_INSTANCE_ID(v, o); o.pos = UnityObjectToClipPos(v.vertex); o.n = UnityObjectToWorldNormal(v.normal);
				o.v = WorldSpaceViewDir(v.vertex); o.sp = ComputeScreenPos(o.pos); COMPUTE_EYEDEPTH(o.sp.z); return o;
			}
			half4 frag(v2f i) : SV_Target {
				UNITY_SETUP_INSTANCE_ID(i); float rim = 1 - abs(dot(normalize(i.n), normalize(i.v))) * _RimPower;
				float hit = (1 - (LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.sp))) - i.sp.z)) * _IntersectionPower;
				return max(hit, rim) * P(_MainColor);
			}
			ENDCG
		}
	}
}
