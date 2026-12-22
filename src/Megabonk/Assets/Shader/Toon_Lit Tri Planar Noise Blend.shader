Shader "Toon/Lit Tri Planar Noise Blend" {
	Properties {
		_Color ("Main Color", Color) = (0.5,0.5,0.5,1)
		_MainTex ("Top Texture", 2D) = "white" {}
		_TopTex2 ("Top Texture 2", 2D) = "white" {}
		_MainTexSide ("Side/Bottom Texture", 2D) = "white" {}
		_Ramp ("Toon Ramp (RGB)", 2D) = "gray" {}
		_Noise ("Noise", 2D) = "white" {}
		_Scale ("Top Scale", Range(-2, 2)) = 1
		_SideScale ("Side Scale", Range(-2, 2)) = 1
		_NoiseScale ("Noise Scale", Range(-2, 2)) = 1
		_TopNoiseScale ("Top Noise Scale", Range(0.001, 1)) = 0.005
		_TopTex2Intensity ("Top Texture 2 Intensity", Range(0, 1)) = 0.5
		_TopTex2BlendSize ("Top Texture 2 Blend Size", Range(0, 1)) = 0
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
		sampler2D _TopTex2; float _TopNoiseScale, _TopTex2Intensity, _TopTex2BlendSize;
		struct Input { float3 worldPos; float3 worldNormal; };
		#define TRI(t, s) (tex2D(t, p.yz * s).rgb * b.x + tex2D(t, p.xz * s).rgb * b.y + tex2D(t, p.xy * s).rgb * b.z)
		void surf(Input IN, inout SurfaceOutput o) {
			float3 p = IN.worldPos, n = IN.worldNormal, b = n * n; b *= b; b /= b.x + b.y + b.z;
			float k = smoothstep(_TopTex2Intensity - _TopTex2BlendSize * 0.5, _TopTex2Intensity + _TopTex2BlendSize * 0.5 + 1e-5, tex2D(_Noise, p.xz * _TopNoiseScale).r);
			half3 top = lerp(TRI(_MainTex, _Scale), TRI(_TopTex2, _Scale), k);
			o.Albedo = terrainMix(top, TRI(_MainTexSide, _SideScale), tex2D(_Noise, p.xz * _NoiseScale).r * 0.5 + n.y - 0.25, p);
		}
		ENDCG
	}
	Fallback "Diffuse"
}
