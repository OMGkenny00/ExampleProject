//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "Custom/maku" {
Properties {

_Mask ("Mask", Float) = 1.0

_Color ("Color", Color) = (1,1,1,1)

_MainTex ("Albedo (RGB)", 2D) = "white" { }

_Glossiness ("Smoothness", Range(0, 1)) = 0.5

_Metallic ("Metallic", Range(0, 1)) = 0.0

_EmissionTex ("Emission Texture", 2D) = "white" { }

_EmissionColor ("Emission Color", Color) = (0,0,0,1)

}
SubShader {
 LOD 200
 Tags { "RenderType" = "Opaque" }
 Pass {
 Name "FORWARD"
  LOD 200
  Tags { "LIGHTMODE" = "FORWARDBASE" "RenderType" = "Opaque" "SHADOWSUPPORT" = "true" }
  GpuProgramID 43551
}
 Pass {
 Name "FORWARD"
  LOD 200
  Tags { "LIGHTMODE" = "FORWARDADD" "RenderType" = "Opaque" "SHADOWSUPPORT" = "true" }
 ZWrite Off
  GpuProgramID 107490
}
 Pass {
 Name "DEFERRED"
  LOD 200
  Tags { "LIGHTMODE" = "DEFERRED" "RenderType" = "Opaque" }
  GpuProgramID 141334
}
}
Fall back "Diffuse"
}