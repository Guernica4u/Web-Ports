	SubShader {
		Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
		Pass {
			Blend SrcAlpha OneMinusSrcAlpha ZTest LEqual ZWrite Off Cull Off
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_instancing
			#include "UnityCG.cginc"
			sampler2D _TextureSample; float4 _TextureSample_ST, _texcoord_ST; half4 _Tint; float _ExtraGlow; sampler2D _TextureSample2; float4 _TextureSample2_ST, _ScrollSpeed, _ScrollSpeed2;
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
			v2f vert(appdata_full v) { v2f o; UNITY_SETUP_INSTANCE_ID(v); o.pos = UnityObjectToClipPos(v.vertex); o.uv = TRANSFORM_TEX(v.texcoord, _texcoord); o.color = v.color; return o; }
			half4 frag(v2f i) : SV_Target {
				half4 c = tex2D(_TextureSample, TRANSFORM_TEX(i.uv, _TextureSample) + _Time.y * _ScrollSpeed.xy) * tex2D(_TextureSample2, TRANSFORM_TEX(i.uv, _TextureSample2) + _Time.y * 1.25 * _ScrollSpeed2.xy);
				return half4(c.rgb * i.color.rgb * _ExtraGlow * _Tint.rgb, saturate(c.a * i.color.a));
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
