	SubShader {
		Tags { "RenderType"="Opaque" } LOD 200
		//@TERRAINOUTLINE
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
