Shader "Unlit/AlwaysOnTopUI" {
	Properties {
		_MainTex ("Texture", 2D) = "white" {}
		_Color ("Color Tint", Color) = (1,1,1,1)
	}
	SubShader {
		Tags { "Queue"="Overlay" "RenderType"="Transparent" }
		Pass {
			Blend SrcAlpha OneMinusSrcAlpha ZTest Always ZWrite Off Cull Off
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
			sampler2D _MainTex; float4 _MainTex_ST;
			v2f vert(appdata_full v) { v2f o; UNITY_SETUP_INSTANCE_ID(v); UNITY_TRANSFER_INSTANCE_ID(v, o); o.pos = UnityObjectToClipPos(v.vertex); o.uv = TRANSFORM_TEX(v.texcoord, _MainTex); o.color = v.color; return o; }
			half4 _Color;
			half4 frag(v2f i) : SV_Target { return tex2D(_MainTex, i.uv) * _Color; }
			ENDCG
		}
	}
}
