Shader "Custom/Outline Mask" {
	Properties {
		[Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest", Float) = 0
	}
	SubShader {
		Tags { "Queue"="Transparent+100" "RenderType"="Transparent" }
		Pass {
			ZTest [_ZTest] ZWrite Off Cull Off ColorMask 0 Stencil { Ref 1 Pass Replace }
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			float4 vert(float4 v : POSITION) : SV_POSITION { return UnityObjectToClipPos(v); }
			half4 frag() : SV_Target { return 0; }
			ENDCG
		}
	}
}
