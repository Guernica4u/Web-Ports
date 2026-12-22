Shader "Sprites/Diffuse Emit" {
	Properties {
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_EmissionTex ("Emission Texture", 2D) = "white" {}
		_Color ("Tint", Color) = (1,1,1,1)
		_Intensity ("Intensity", Float) = 1
		[MaterialToggle] PixelSnap ("Pixel snap", Float) = 0
	}
	SubShader {
		Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
		Cull Off ZWrite Off Blend One OneMinusSrcAlpha
		CGPROGRAM
		#pragma surface surf Lambert vertex:vert nolightmap nodynlightmap keepalpha noinstancing
		sampler2D _MainTex, _EmissionTex; half4 _Color; float _Intensity;
		struct Input { float2 uv_MainTex; half4 tint; };
		void vert(inout appdata_full v, out Input o) { UNITY_INITIALIZE_OUTPUT(Input, o); o.tint = v.color * _Color; }
		void surf(Input IN, inout SurfaceOutput o) {
			half4 c = tex2D(_MainTex, IN.uv_MainTex) * IN.tint; o.Albedo = c.rgb * c.a; o.Alpha = c.a;
			o.Emission = tex2D(_EmissionTex, IN.uv_MainTex).rgb * IN.tint.rgb * _Intensity;
		}
		ENDCG
	}
	Fallback "Transparent/VertexLit"
}
