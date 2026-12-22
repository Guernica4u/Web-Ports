Shader "Custom/MinimapIconInstancedCutoutColor" {
	Properties {
		_MainTex ("Texture", 2D) = "white" {}
		_Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
		_Color ("Color Tint", Color) = (1,1,1,1)
	}
	SubShader {
		Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
		Pass {
			Blend One OneMinusSrcAlpha ZTest LEqual ZWrite On Cull Off
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			#pragma multi_compile_instancing
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
			sampler2D _MainTex; float4 _MainTex_ST;
			v2f vert(appdata_full v) { v2f o; UNITY_SETUP_INSTANCE_ID(v); UNITY_TRANSFER_INSTANCE_ID(v, o); o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord.xy; o.color = v.color; return o; }
			UNITY_INSTANCING_BUFFER_START(Props) UNITY_DEFINE_INSTANCED_PROP(half4, _Color) UNITY_DEFINE_INSTANCED_PROP(float, _Cutoff) UNITY_INSTANCING_BUFFER_END(Props)
			#define P(x) UNITY_ACCESS_INSTANCED_PROP(Props, x)
			half4 frag(v2f i) : SV_Target { UNITY_SETUP_INSTANCE_ID(i); half4 c = tex2D(_MainTex, i.uv); clip(c.a - P(_Cutoff)); return c * P(_Color); }
			ENDCG
		}
	}
}
