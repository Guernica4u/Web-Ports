Shader "Custom/DissolveInstanced_Cutout" {
	Properties {
		_NoiseTexture ("Noise Texture", 2D) = "white" {}
		_Color ("Color", Color) = (1,1,1,1)
		[PerRendererData] _DissolveAmount ("Dissolve Amount", Range(0, 1)) = 0
		[PerRendererData] _DisplacementStrength ("Displacement Strength", Range(0, 1)) = 0.1
	}
	SubShader {
		Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
		Pass {
			ZTest LEqual ZWrite On Cull Back
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			#pragma multi_compile_instancing
			UNITY_INSTANCING_BUFFER_START(Props) UNITY_DEFINE_INSTANCED_PROP(half4, _Color) UNITY_DEFINE_INSTANCED_PROP(float, _DissolveAmount) UNITY_DEFINE_INSTANCED_PROP(float, _DisplacementStrength) UNITY_INSTANCING_BUFFER_END(Props)
			#define P(x) UNITY_ACCESS_INSTANCED_PROP(Props, x)
			sampler2D _NoiseTexture;
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
			v2f vert(appdata_base v) {
				v2f o; UNITY_SETUP_INSTANCE_ID(v); UNITY_TRANSFER_INSTANCE_ID(v, o);
				v.vertex.xyz += v.normal * sin(v.vertex.y * 10 + P(_DissolveAmount) * 20) * P(_DisplacementStrength);
				o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord; return o;
			}
			half4 frag(v2f i) : SV_Target { UNITY_SETUP_INSTANCE_ID(i); clip(tex2D(_NoiseTexture, i.uv).r - P(_DissolveAmount)); return P(_Color); }
			ENDCG
		}
	}
	Fallback "Diffuse"
}
