Shader "Custom/Outline Fill" {
	Properties {
		[Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest", Float) = 0
		_OutlineColor ("Outline Color", Color) = (1,1,1,1)
		_OutlineWidth ("Outline Width", Range(0, 10)) = 2
	}
	SubShader {
		Tags { "Queue"="Transparent+110" "RenderType"="Transparent" "DisableBatching"="True" }
		Pass {
			Blend SrcAlpha OneMinusSrcAlpha ZTest [_ZTest] ZWrite Off Cull Off ColorMask RGB Stencil { Ref 1 Comp NotEqual }
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			half4 _OutlineColor; float _OutlineWidth;
			struct vin { float4 vertex : POSITION; float3 normal : NORMAL; float3 smooth : TEXCOORD3; };
			float4 vert(vin v) : SV_POSITION {
				float3 p = UnityObjectToViewPos(v.vertex), n = normalize(mul((float3x3)UNITY_MATRIX_IT_MV, any(v.smooth) ? v.smooth : v.normal));
				return mul(UNITY_MATRIX_P, float4(p + n * -p.z * _OutlineWidth * 0.001, 1));
			}
			half4 frag() : SV_Target { return _OutlineColor; }
			ENDCG
		}
	}
}
