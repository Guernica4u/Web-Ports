Shader "UI/AnimatedOutline" {
	Properties {
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_Color ("Outline Color", Color) = (1,1,1,1)
		_BackgroundColor ("Background Color", Color) = (0,0,0,0)
		_Thickness ("Outline Thickness (normalized 0–1)", Range(0.001, 5)) = 0.02
		_TrailLength ("Trail Length", Range(0.01, 1)) = 0.1
		_Speed ("Trail Speed", Float) = 1
		_RectSize ("UI Element Size (pixels)", Vector) = (100,100,0,0)
	}
	SubShader {
		Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
		Pass {
			Blend SrcAlpha OneMinusSrcAlpha ZTest Always ZWrite Off Cull Off
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
			sampler2D _MainTex; float4 _MainTex_ST;
			v2f vert(appdata_full v) { v2f o; UNITY_SETUP_INSTANCE_ID(v); UNITY_TRANSFER_INSTANCE_ID(v, o); o.pos = UnityObjectToClipPos(v.vertex); o.uv = TRANSFORM_TEX(v.texcoord, _MainTex); o.color = v.color; return o; }
			half4 _Color; float _Thickness, _TrailLength, _Speed; float4 _RectSize;
			half4 frag(v2f i) : SV_Target {
				float2 t = _Thickness / _RectSize.xy, u = i.uv, e = min(u, 1 - u) / t; clip(1 - min(e.x, e.y));
				float2 f = saturate((u - t) / (1 - 2 * t)); float at; // how far round the frame this pixel is: top, right, bottom, left
				if (u.y >= 1 - t.y) at = f.x * 0.25; else if (u.x >= 1 - t.x) at = 0.25 + (1 - f.y) * 0.25; else if (u.y <= t.y) at = 0.5 + (1 - f.x) * 0.25; else at = 0.75 + f.y * 0.25;
				at = min(at, 0.999); float back = frac(frac(_Speed * _Time.y) - at); // distance behind the head of the trail
				return _Color * (saturate(1 - back / _TrailLength) * 0.8 + 0.2);
			}
			ENDCG
		}
	}
}
