Shader "Custom/GridSpiralTransitionWithTransparency" {
	Properties {
		_MainTex ("Texture", 2D) = "white" {}
		_BlockSize ("Block Size", Float) = 0.1
		_Progress ("Transition Progress", Range(0, 1)) = 0
	}
	SubShader {
		Tags { "Queue"="Overlay+101" "RenderType"="Transparent" }
		Pass {
			Blend SrcAlpha OneMinusSrcAlpha ZTest Always ZWrite Off Cull Back
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
			sampler2D _MainTex; float4 _MainTex_ST;
			v2f vert(appdata_full v) { v2f o; UNITY_SETUP_INSTANCE_ID(v); UNITY_TRANSFER_INSTANCE_ID(v, o); o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord.xy; o.color = v.color; return o; }
			float _BlockSize, _Progress;
			half4 frag(v2f i) : SV_Target {
				float n = ceil(1 / _BlockSize); float2 c = floor(i.uv * n); float r = min(min(c.x, c.y), min(n - 1 - c.x, n - 1 - c.y)), m = n - 1 - 2 * r, k = 4 * r * (n - r);
				k += c.y == r ? c.x - r : c.x == n - 1 - r ? m + c.y - r : c.y == n - 1 - r ? 2 * m + (n - 1 - r - c.x) : 3 * m + (n - 1 - r - c.y);
				return half4(0, 0, 0, k < n * n * _Progress);
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
