Shader "Toon/Lit Tri Planar Normal" {
	Properties {
		_Color ("Main Color", Color) = (0.5,0.5,0.5,1)
		_MainTex ("Top Texture", 2D) = "white" {}
		_NormalT ("Top Normal", 2D) = "bump" {}
		_MainTexSide ("Side/Bottom Texture", 2D) = "white" {}
		_Normal ("Side/Bottom Normal", 2D) = "bump" {}
		_Ramp ("Toon Ramp (RGB)", 2D) = "gray" {}
		_Noise ("Noise", 2D) = "white" {}
		_Scale ("Top Scale", Range(-2, 2)) = 1
		_SideScale ("Side Scale", Range(-2, 2)) = 1
		_NoiseScale ("Noise Scale", Range(-2, 2)) = 1
		_TopSpread ("TopSpread", Range(-2, 2)) = 1
		_EdgeWidth ("EdgeWidth", Range(0, 0.5)) = 1
		_EdgeColor ("Edge Color", Color) = (0.5,0.5,0.5,1)
		_BelowYTexture ("Below Y Texture", 2D) = "white" {}
		_BelowYBlend ("Below Y Blend Range", Range(0.01, 5)) = 1
		_BelowYThreshold ("Below Y Threshold", Float) = 0
		_OutlineWidth ("Outline Width", Range(0.001, 0.1)) = 0.02
		_OutlineColor ("Outline Color", Color) = (0,0,0,1)
	}
	SubShader {
		Tags { "RenderType"="Opaque" } LOD 200
		Pass {
			Name "OUTLINE" Cull Front ColorMask RGB
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fog
			#pragma multi_compile_instancing
			#include "UnityCG.cginc"
			float _OutlineWidth; half4 _OutlineColor;
			struct v2f { float4 pos : SV_POSITION; UNITY_FOG_COORDS(0) };
			v2f vert(appdata_base v) { v2f o; UNITY_SETUP_INSTANCE_ID(v); v.vertex.xyz += UnityObjectToWorldNormal(v.normal) * _OutlineWidth; o.pos = UnityObjectToClipPos(v.vertex); UNITY_TRANSFER_FOG(o, o.pos); return o; }
			half4 frag(v2f i) : SV_Target { half4 c = _OutlineColor; UNITY_APPLY_FOG(i.fogCoord, c); return c; }
			ENDCG
		}
		CGPROGRAM
		#pragma surface surf ToonRamp nolightmap nodynlightmap
		#pragma target 3.0
		#include "ToonTerrain.cginc"
		sampler2D _NormalT, _Normal;
		struct Input { float3 worldPos; float3 worldNormal; INTERNAL_DATA };
		#define TRI(t, s, f) lerp(lerp(f(tex2D(t, p.xy * s)), f(tex2D(t, p.zy * s)), b.x), f(tex2D(t, p.zx * s)), b.y)
		half3 asIs(half4 c) { return c.rgb; }
		void surf(Input IN, inout SurfaceOutput o) {
			float3 p = IN.worldPos, n = WorldNormalVector(IN, float3(0, 0, 1)); float2 b = n.xy * 1.4; b *= b; b = min(b * b, 1);
			half3 noise = TRI(_Noise, _NoiseScale, asIs);
			float w = dot(noise * 0.5 + noise.yyy + half3(0, 0, 1), n.yyy);
			half3 nt = TRI(_NormalT, _Scale, UnpackNormal), ns = TRI(_Normal, _SideScale, UnpackNormal);
			o.Normal = w >= _TopSpread ? nt : ns;
			o.Albedo = terrainMix(TRI(_MainTex, _Scale, asIs), TRI(_MainTexSide, _SideScale, asIs), w, p);
		}
		ENDCG
	}
	Fallback "Diffuse"
}
