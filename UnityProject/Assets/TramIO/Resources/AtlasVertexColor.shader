Shader "TramIO/AtlasVertexColor" {
 SubShader {
  Tags { "RenderType"="Opaque" "Queue"="Geometry" }
  Pass {
   Tags { "LightMode"="SRPDefaultUnlit" }
   Cull Off ZWrite On
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   struct Input { float4 vertex : POSITION; fixed4 color : COLOR; };
   struct Varyings { float4 position : SV_POSITION; fixed4 color : COLOR; };
   Varyings vert(Input v){Varyings o;o.position=UnityObjectToClipPos(v.vertex);o.color=v.color;return o;}
   fixed4 frag(Varyings i) : SV_Target { return i.color; }
   ENDCG
  }
 }
 Fallback Off
}
