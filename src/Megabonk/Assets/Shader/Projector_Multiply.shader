Shader "Projector/Multiply" {
	Properties {
		_ShadowTex ("Cookie", 2D) = "gray" {}
		_FalloffTex ("FallOff", 2D) = "white" {}
	}
	SubShader {
		Tags { "Queue"="Transparent" "RenderType"="Transparent" }
		Pass {
			Blend DstColor Zero ColorMask RGB Offset -1, -1 ZTest LEqual ZWrite Off Cull Back
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			#pragma multi_compile_fog
			float4x4 unity_Projector, unity_ProjectorClip; sampler2D _ShadowTex;
			struct v2f { float4 pos : SV_POSITION; float4 uv : TEXCOORD0; float4 fall : TEXCOORD1; UNITY_FOG_COORDS(2) };
			v2f vert(float4 v : POSITION) { v2f o; o.pos = UnityObjectToClipPos(v); o.uv = mul(unity_Projector, v); o.fall = mul(unity_ProjectorClip, v); UNITY_TRANSFER_FOG(o, o.pos); return o; }
			sampler2D _FalloffTex;
			half4 frag(v2f i) : SV_Target {
				half4 s = tex2Dproj(_ShadowTex, UNITY_PROJ_COORD(i.uv)); s.a = 1 - s.a;
				half4 c = lerp(half4(1, 1, 1, 0), s, tex2Dproj(_FalloffTex, UNITY_PROJ_COORD(i.fall)).a); UNITY_APPLY_FOG_COLOR(i.fogCoord, c, half4(1, 1, 1, 1)); return c;
			}
			ENDCG
		}
	}
}
