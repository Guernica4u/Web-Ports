Shader "Projector/AdditiveTint" {
	Properties {
		_Color ("Tint Color", Color) = (1,1,1,1)
		_Attenuation ("Falloff", Range(0, 1)) = 1
		_ShadowTex ("Cookie", 2D) = "gray" {}
	}
	SubShader {
		Tags { "Queue"="Overlay" "RenderType"="Transparent" }
		Pass {
			Blend SrcAlpha One ColorMask RGB Offset -1, -1 ZTest LEqual ZWrite Off Cull Back
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			float4x4 unity_Projector, unity_ProjectorClip; sampler2D _ShadowTex;
			struct v2f { float4 pos : SV_POSITION; float4 uv : TEXCOORD0; float4 fall : TEXCOORD1; UNITY_FOG_COORDS(2) };
			v2f vert(float4 v : POSITION) { v2f o; o.pos = UnityObjectToClipPos(v); o.uv = mul(unity_Projector, v); o.fall = mul(unity_ProjectorClip, v); UNITY_TRANSFER_FOG(o, o.pos); return o; }
			half4 _Color; float _Attenuation;
			half4 frag(v2f i) : SV_Target { return tex2Dproj(_ShadowTex, UNITY_PROJ_COORD(i.uv)).a * _Color * saturate(_Attenuation - abs(i.uv.z) + 1); }
			ENDCG
		}
	}
}
