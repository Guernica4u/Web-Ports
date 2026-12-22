	SubShader {
		Tags { "RenderType"="Opaque" } LOD 200
		//@TERRAINOUTLINE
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
