Shader "Custom/WhiteSilhouette" {
	Properties {
		_MainTex ("Texture", 2D) = "white" {}
	}
	SubShader {
		Tags { "Queue"="Overlay" "RenderType"="Transparent" }
		Pass {
			Blend SrcAlpha OneMinusSrcAlpha ZTest LEqual ZWrite On Cull Back
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
			sampler2D _MainTex; float4 _MainTex_ST;
			v2f vert(appdata_full v) { v2f o; UNITY_SETUP_INSTANCE_ID(v); UNITY_TRANSFER_INSTANCE_ID(v, o); o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord.xy; o.color = v.color; return o; }
			half4 frag(v2f i) : SV_Target { return half4(1, 1, 1, tex2D(_MainTex, i.uv).a); }
			ENDCG
		}
	}
}
