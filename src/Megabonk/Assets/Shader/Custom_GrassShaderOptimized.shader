Shader "Custom/GrassShaderOptimized" {
	Properties {
		_MainTex ("Texture", 2D) = "white" {}
		_Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
		_BottomColor ("Bottom Color", Color) = (0.1,0.5,0.1,1)
		_TopColor ("Top Color", Color) = (0.5,1,0.5,1)
		_WindStrength ("Wind Strength", Range(0, 1)) = 0.2
		_WindSpeed ("Wind Speed", Range(0, 10)) = 2
		_WindFrequency ("Wind Frequency", Range(0, 10)) = 1.5
		_RenderDistance ("Render Distance", Float) = 100
		_PlayerPos ("Player Position", Vector) = (0,0,0,0)
	}
	// The original read each blade's matrix from a StructuredBuffer, which WebGL2 has not got: ordinary instancing here
	SubShader {
		Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
		Pass {
			Blend SrcAlpha OneMinusSrcAlpha Cull Off
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fog
			#pragma multi_compile_instancing
			#include "UnityCG.cginc"
			sampler2D _MainTex; half4 _BottomColor, _TopColor; float _Cutoff, _WindStrength, _WindSpeed, _WindFrequency, _RenderDistance; float3 _PlayerPos;
			struct v2f { float4 pos : SV_POSITION; float3 uvh : TEXCOORD0; UNITY_FOG_COORDS(1) };
			v2f vert(appdata_base v) {
				v2f o; UNITY_SETUP_INSTANCE_ID(v); float3 w = mul(unity_ObjectToWorld, float4(v.vertex.xyz, 1)).xyz;
				bool far = distance(w.xz, _PlayerPos.xz) > _RenderDistance; float t = _WindSpeed * _Time.y;
				w.xz += sin(w.x * _WindFrequency + t) * cos(w.z * _WindFrequency + t) * _WindStrength * smoothstep(0.3, 1, v.vertex.y);
				o.pos = far ? 0 : UnityWorldToClipPos(w); o.uvh = float3(v.texcoord.xy, v.vertex.y); UNITY_TRANSFER_FOG(o, o.pos); return o;
			}
			half4 frag(v2f i) : SV_Target { half4 c = tex2D(_MainTex, i.uvh.xy); clip(c.a - _Cutoff); c.rgb *= lerp(_BottomColor.rgb, _TopColor.rgb, i.uvh.z); UNITY_APPLY_FOG(i.fogCoord, c); return c; }
			ENDCG
		}
	}
}
