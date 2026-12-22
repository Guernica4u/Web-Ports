Shader "Archanor VFX/Retro Arsenal/TextGlow" {
	Properties {
		_TextureSample ("Texture Sample", 2D) = "white" {}
		_PanningTexture ("Panning Texture", 2D) = "white" {}
		_CenterGlow ("Center Glow", Range(1, 5)) = 1
		_Speed ("Speed", Vector) = (0,4,0,0)
		[HideInInspector] _texcoord ("", 2D) = "white" {}
		[HideInInspector] __dirty ("", Float) = 1
	}
	SubShader {
		Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
		Pass {
			Blend SrcAlpha OneMinusSrcAlpha ZTest LEqual ZWrite Off Cull Off
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_instancing
			#include "UnityCG.cginc"
			sampler2D _TextureSample; float4 _TextureSample_ST, _texcoord_ST; sampler2D _PanningTexture; float4 _Speed; float _CenterGlow;
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
			v2f vert(appdata_full v) { v2f o; UNITY_SETUP_INSTANCE_ID(v); o.pos = UnityObjectToClipPos(v.vertex); o.uv = TRANSFORM_TEX(v.texcoord, _texcoord); o.color = v.color; return o; }
			half4 frag(v2f i) : SV_Target {
				half4 c = tex2D(_TextureSample, TRANSFORM_TEX(i.uv, _TextureSample)); half3 g = tex2D(_PanningTexture, i.uv * 16 + _Time.y * _Speed.xy).rgb * _CenterGlow * i.color.rgb + 2;
				return half4(g * c.rgb * i.color.rgb, c.a);
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
