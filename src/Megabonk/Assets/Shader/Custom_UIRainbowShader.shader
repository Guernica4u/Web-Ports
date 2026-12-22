Shader "Custom/UIRainbowShader" {
	Properties {
		_MainTex ("Texture", 2D) = "white" {}
		_Speed ("Speed", Range(0.1, 10)) = 1
	}
	SubShader {
		Tags { "Queue"="Overlay+100" "RenderType"="Transparent" }
		Pass {
			Blend SrcAlpha OneMinusSrcAlpha ZTest Always ZWrite Off Cull Off
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
			sampler2D _MainTex; float4 _MainTex_ST;
			v2f vert(appdata_full v) { v2f o; UNITY_SETUP_INSTANCE_ID(v); UNITY_TRANSFER_INSTANCE_ID(v, o); o.pos = UnityObjectToClipPos(v.vertex); o.uv = TRANSFORM_TEX(v.texcoord, _MainTex); o.color = v.color; return o; }
			float _Speed;
			half4 frag(v2f i) : SV_Target {
				float t = frac(_Time.y * _Speed + i.uv.x);
				if (t < 0.16667) return half4(1, 0, 0, 1); if (t < 0.33333) return half4(1, 0.5, 0, 1); if (t < 0.5) return half4(1, 1, 0, 1);
				if (t < 0.66667) return half4(0, 1, 0, 1); if (t < 0.83333) return half4(0, 1, 1, 1); return half4(1, 0, 1, 1);
			}
			ENDCG
		}
	}
	Fallback "UI/Default"
}
