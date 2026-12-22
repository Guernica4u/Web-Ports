// Both terrain shaders' shared parts, rebuilt from the compiled originals
sampler2D _MainTex, _MainTexSide, _Ramp, _Noise, _BelowYTexture; half4 _Color, _EdgeColor;
float _Scale, _SideScale, _NoiseScale, _TopSpread, _EdgeWidth, _BelowYBlend, _BelowYThreshold;
half4 LightingToonRamp(SurfaceOutput s, half3 lightDir, half atten) {
	half3 ramp = tex2D(_Ramp, (dot(s.Normal, lightDir) * 0.5 + 0.5).xx).rgb;
	return half4(s.Albedo * _LightColor0.rgb * ramp * (atten * 2), 1);
}
half3 terrainMix(half3 top, half3 side, float w, float3 wp) {
	half t = smoothstep(0, _EdgeWidth, w - _TopSpread);
	half3 c = top * t + side * (1 - t) + t * _EdgeColor.rgb * (1 - t);
	half below = 1 - smoothstep(_BelowYThreshold - _BelowYBlend * 0.5, _BelowYThreshold + _BelowYBlend * 0.5, wp.y);
	return lerp(c, tex2D(_BelowYTexture, wp.xz * _Scale).rgb, below) * _Color.rgb;
}
