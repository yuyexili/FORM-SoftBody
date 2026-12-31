Shader "Studio/Weave" {
Properties { _Tint("Tint",Color)=(1,1,1,1) _Mode("Mode",Float)=0 _Cull("Cull",Float)=0 _ZWrite("Depth",Float)=1 }
SubShader {
Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" "RenderType"="Opaque" }
Pass {
Blend SrcAlpha OneMinusSrcAlpha
Cull Off
ZWrite On
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
#pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
#pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
float4 _Tint;
float _Mode;
float4 _Approach;
struct V {float4 p:SV_POSITION;float3 n:TEXCOORD0;float3 uv:TEXCOORD1;float3 w:TEXCOORD2;float3 rn:TEXCOORD3;float3 flow:TEXCOORD4;float2 xy:TEXCOORD5;float2 contact:TEXCOORD6;};
V vert(float4 p:POSITION,float3 n:NORMAL,float3 uv:TEXCOORD0,float3 rn:TEXCOORD1,float3 flow:TEXCOORD2,float4 mark:COLOR){
 V o;o.contact=1-mark.rg;o.p=TransformObjectToHClip(p.xyz);o.n=TransformObjectToWorldNormal(n);o.uv=uv;o.w=TransformObjectToWorld(p.xyz);o.rn=rn;o.flow=flow;o.xy=o.p.xy/o.p.w;return o;
}
float4 frag(V i):SV_Target {
 if(_Mode>3.5){
  float2 uv=i.xy*float2(1,-1);float3 base=lerp(float3(.015,.022,.033),float3(.131,.192,.245),saturate(uv.y*.5+.5));
  float2 cell=float2(uv.x*_ScreenParams.x/_ScreenParams.y,uv.y)*5.8/(1-.31*uv.y);
  float2 dist=abs(frac(cell+.5)-.5)/max(fwidth(cell),.0001);
  return float4(base+.024*(1-smoothstep(.1,.85,min(dist.x,dist.y)))*(1-smoothstep(.64,.9,uv.y)),1);
 }
 float3 n=normalize(i.n),v=normalize(_WorldSpaceCameraPos-i.w);
 float3 col=_Tint.rgb; float a=_Tint.a;
 float rim=pow(1-saturate(abs(dot(n,v))),3);
 if(_Mode<.5){
 float3 s=smoothstep(-.13,.13,sin(i.uv*155+.3))*2-1;
 float3 w=pow(abs(i.rn),6); w/=max(.00001,w.x+w.y+w.z);
 float2 flow=smoothstep(-.14,.14,sin(i.flow.xy*159))*2-1;
 col*=.71+.188*lerp(dot(w,s.yzx*s.zxy),flow.x*flow.y,i.flow.z);
 col=lerp(col,col*float3(.95,1.01,1.03),saturate(i.contact.x));
 col*=1-.46*i.contact.y;
 }
 if(_Mode>1.5) return float4(col,.06+.048*rim);
 if(_Mode>.5) col*=1-_Approach.w*.50*smoothstep(-.4,.62,dot(n,_Approach.xyz));
 // Depth and normals come from the deformed surface, including the contact tool.
 Light key=GetMainLight(TransformWorldToShadowCoord(i.w));
 float3 l=key.direction;
 float visibility=key.shadowAttenuation;
 float2 screenUV=GetNormalizedScreenSpaceUV(i.p);
 float ao=GetScreenSpaceAmbientOcclusion(screenUV,false).indirectAmbientOcclusion;
 float wrap=saturate((dot(n,l)+.09)/1.09);
 float fill=.18+.105*(n.y+1)+.10*saturate(dot(n,normalize(float3(-.65,.24,-.62))));
 float diffuse=fill*(.38+.62*ao*ao)+.80*wrap*(.15+.85*visibility)*ao;
 float sheen=pow(saturate(dot(n,normalize(v+l))),38)*visibility;
 float3 edge=float3(.12,.155,.18)*rim*ao*(.68+.32*n.y);
 return float4(col*diffuse+edge+sheen*(_Mode>.5?.34:.115),a);
}
ENDHLSL
}
UsePass "Universal Render Pipeline/Lit/ShadowCaster"
UsePass "Universal Render Pipeline/Lit/DepthOnly"
UsePass "Universal Render Pipeline/Lit/DepthNormals"
}
}
