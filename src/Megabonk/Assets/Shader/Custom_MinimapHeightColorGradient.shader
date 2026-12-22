Shader "Custom/MinimapHeightColorGradient" {
	Properties {
		_Color ("Color", Color) = (1,1,1,1)
		_MaxColor ("Color in Maxmal", Color) = (0,0,0,0)
		_MinDistance ("Min Distance", Float) = 100
		_MaxDistance ("Max Distance", Float) = 1000
	}
	SubShader {
		Tags { "Queue"="Background" "RenderType"="Opaque" "LightMode"="Always" }
		Pass {
			ZTest LEqual ZWrite Off Cull Back
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			half4 _Color, _MaxColor; float _MinDistance, _MaxDistance;
			struct v2f { float4 pos : SV_POSITION; float y : TEXCOORD0; half4 color : COLOR; half3 sh : TEXCOORD1; };
			v2f vert(appdata_full v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.y = mul(unity_ObjectToWorld, v.vertex).y; o.color = v.color; o.sh = max(0, ShadeSH9(half4(UnityObjectToWorldNormal(v.normal), 1))); return o; }
			half4 frag(v2f i) : SV_Target { half3 c = lerp(_Color.rgb, _MaxColor.rgb, (i.y - _MinDistance) / (_MaxDistance - _MinDistance)) * i.color.rgb; return half4(c * i.sh + c, 1); }
			ENDCG
		}
	}
	Fallback "Diffuse"
}
