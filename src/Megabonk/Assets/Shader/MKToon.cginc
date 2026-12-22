// MK Toon, rebuilt from the game's own compiled shader (tools/shaderdis.py). Cel light with a gooch ramp, optional
// isotropic specular, emission, alpha clip, sine vertex animation, and the clip-space hull outline.
#include "UnityCG.cginc"
#include "Lighting.cginc"
#include "AutoLight.cginc"
sampler2D _AlbedoMap, _EmissionMap; float4 _AlbedoMap_ST;
half4 _AlbedoColor, _GoochDarkColor, _GoochBrightColor, _OutlineColor; half3 _EmissionColor, _SpecularColor;
float _AlphaCutoff, _LightThreshold, _DiffuseSmoothness, _SpecularSmoothness, _Smoothness, _SpecularIntensity, _IndirectFade;
float _OutlineSize, _OutlineNoise, _VertexAnimationIntensity; float4 _VertexAnimationFrequency;
struct vin { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; half4 color : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
float3 mkAnimate(float3 p) {
#ifdef _MK_VERTEX_ANIMATION_SINE
	float3 f = _VertexAnimationFrequency.zyx;
	p += sin((frac(round(_Time.y * f) / f) + p.zxx) * f) * _VertexAnimationIntensity;
#endif
	return p;
}
half4 mkAlbedo(float2 uv, half4 vc) {
	half4 c = _AlbedoColor;
#ifdef _MK_ALBEDO_MAP
	c *= tex2D(_AlbedoMap, uv);
#endif
#ifdef MK_VERTEX_COLOR
	c *= vc;
#endif
#ifdef _MK_ALPHA_CLIPPING
	clip(c.a - _AlphaCutoff);
#endif
	return c;
}
// Edges stay one pixel soft, as in the original
float mkStep(float t, float soft, float v) { float w = fwidth(v); return smoothstep(t - soft * 0.5 - w, t + soft * 0.5 + w, v); }

struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 wpos : TEXCOORD1; float3 n : TEXCOORD2; half3 sh : TEXCOORD3; half4 color : COLOR; UNITY_LIGHTING_COORDS(4,5) UNITY_FOG_COORDS(6) UNITY_VERTEX_OUTPUT_STEREO };
v2f vert(vin v) {
	v2f o; UNITY_INITIALIZE_OUTPUT(v2f, o); UNITY_SETUP_INSTANCE_ID(v);
	v.vertex.xyz = mkAnimate(v.vertex.xyz);
	o.pos = UnityObjectToClipPos(v.vertex); o.uv = TRANSFORM_TEX(v.uv, _AlbedoMap); o.wpos = mul(unity_ObjectToWorld, v.vertex).xyz;
	o.n = UnityObjectToWorldNormal(v.normal); o.color = v.color;
#ifdef UNITY_PASS_FORWARDBASE
	o.sh = max(0, ShadeSH9(half4(o.n, 1)));
#endif
	UNITY_TRANSFER_LIGHTING(o, v.uv); UNITY_TRANSFER_FOG(o, o.pos);
	return o;
}
half4 frag(v2f i) : SV_Target {
	half4 alb = mkAlbedo(i.uv, i.color); half3 n = normalize(i.n);
	float3 L = normalize(UnityWorldSpaceLightDir(i.wpos)), V = normalize(_WorldSpaceCameraPos - i.wpos);
	UNITY_LIGHT_ATTENUATION(atten, i, i.wpos);
	float d = saturate(dot(n, L)) * 0.5 + 0.5; d *= d;
	half3 c = alb.rgb * UNITY_INV_PI;
#ifdef _MK_SPECULAR_ISOTROPIC
	float s = pow(max(saturate(dot(n, normalize(L + V))), 1e-4), exp2(_Smoothness * 10 + 1));
	c += _SpecularColor * _SpecularIntensity * mkStep(0.5, _SpecularSmoothness, s);
#endif
	c *= _LightColor0.rgb * UNITY_PI;
#ifdef UNITY_PASS_FORWARDBASE
	c *= lerp(_GoochDarkColor.rgb, _GoochBrightColor.rgb, mkStep(_LightThreshold, _DiffuseSmoothness, d) * atten);
	half3 ind = 0;
	#ifdef _MK_ENVIRONMENT_REFLECTIONS_AMBIENT
	ind = i.sh * alb.rgb;
	#endif
	#ifdef _MK_EMISSION
		#ifdef _MK_EMISSION_MAP
		ind += _EmissionColor * tex2D(_EmissionMap, i.uv).rgb;
		#else
		ind += _EmissionColor;
		#endif
	#endif
	half lum = dot(c, half3(0.2126, 0.7152, 0.0722));
	c += ind * (lum + _IndirectFade * (1 - lum));
#else
	c *= _GoochBrightColor.rgb * mkStep(_LightThreshold, _DiffuseSmoothness, d) * atten;
#endif
#ifndef _MK_SURFACE_TYPE_TRANSPARENT
	alb.a = 1;
#endif
	half4 o = half4(c, alb.a); UNITY_APPLY_FOG(i.fogCoord, o); return o;
}

struct v2o { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; UNITY_FOG_COORDS(1) };
v2o vertOutline(vin v) {
	v2o o; UNITY_INITIALIZE_OUTPUT(v2o, o); UNITY_SETUP_INSTANCE_ID(v);
	float3 wn = mul(normalize(v.normal), (float3x3)unity_WorldToObject);
	float2 dir = normalize(mul((float3x3)UNITY_MATRIX_VP, wn)).xy / _ScreenParams.xy; float size = _OutlineSize;
#ifdef _MK_OUTLINE_NOISE
	float r = frac(sin(dot(normalize(v.vertex.xyz), float3(26246.861328, 88296.117188, 8913.5625))) * 987654.5625);
	size += _OutlineNoise * (size * r - size);
#endif
	v.vertex.xyz = mkAnimate(v.vertex.xyz); o.pos = UnityObjectToClipPos(v.vertex);
	o.pos.xy += dir * 2 * size * (1.777778 * _ScreenParams.y / _ScreenParams.x) * _ScreenParams.x * 0.00026;
	o.uv = TRANSFORM_TEX(v.uv, _AlbedoMap); o.color = v.color; UNITY_TRANSFER_FOG(o, o.pos);
	return o;
}
half4 fragOutline(v2o i) : SV_Target { half4 c = half4(_OutlineColor.rgb, mkAlbedo(i.uv, i.color).a); UNITY_APPLY_FOG(i.fogCoord, c); return c; }

struct v2s { V2F_SHADOW_CASTER; float2 uv : TEXCOORD1; };
v2s vertShadow(vin v) { v2s o; UNITY_SETUP_INSTANCE_ID(v); v.vertex.xyz = mkAnimate(v.vertex.xyz); TRANSFER_SHADOW_CASTER_NORMALOFFSET(o) o.uv = TRANSFORM_TEX(v.uv, _AlbedoMap); return o; }
half4 fragShadow(v2s i) : SV_Target { mkAlbedo(i.uv, 1); SHADOW_CASTER_FRAGMENT(i) }
