Shader "Unlit/MapWithFog" {
	Properties {
		_MainTex ("Map", 2D) = "white" {}
		_FogTex ("Fog Mask", 2D) = "white" {}
		_FogNoise ("Fog Noise", 2D) = "gray" {}
		_FogColor ("Fog Color", Color) = (0,0,0,1)
		_FogIntensity ("Fog Intensity", Range(0, 1)) = 0.6
		_FogSpeed ("Fog Scroll Speed", Vector) = (0.02,0.01,0,0)
	}
	SubShader {
		Tags { "Queue"="Transparent+50" "RenderType"="Transparent" }
		Pass {
			Blend SrcAlpha OneMinusSrcAlpha ZTest Always ZWrite Off Cull Back
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
			sampler2D _MainTex; float4 _MainTex_ST;
			v2f vert(appdata_full v) { v2f o; UNITY_SETUP_INSTANCE_ID(v); UNITY_TRANSFER_INSTANCE_ID(v, o); o.pos = UnityObjectToClipPos(v.vertex); o.uv = TRANSFORM_TEX(v.texcoord, _MainTex); o.color = v.color; return o; }
			sampler2D _FogTex, _FogNoise; half4 _FogColor; float _FogIntensity; float4 _FogSpeed;
			half4 frag(v2f i) : SV_Target {
				half3 fog = tex2D(_FogNoise, i.uv + _FogSpeed.xy * _Time.y).r * 0.1 + _FogColor.rgb; half seen = tex2D(_FogTex, i.uv).r;
				return half4(lerp(lerp(fog, tex2D(_MainTex, i.uv).rgb, seen), _FogColor.rgb, (1 - seen) * _FogIntensity), 1);
			}
			ENDCG
		}
	}
}
