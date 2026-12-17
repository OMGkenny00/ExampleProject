//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "Oculus/Underlay Impostor" {
Properties {

_Color ("Color", Color) = (1,1,1,1)

_MainTex ("Albedo (RGB)", 2D) = "white" { }

_Glossiness ("Smoothness", Range(0, 1)) = 0.5

_Metallic ("Metallic", Range(0, 1)) = 0.0

}
SubShader {
 LOD 200
 Tags { "QUEUE" = "Geometry+1" "RenderType" = "Opaque" }
 Pass {
 Name "FORWARD"
  LOD 200
  Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry+1" "RenderType" = "Opaque" "SHADOWSUPPORT" = "true" }
  GpuProgramID 20618
}
 Pass {
 Name "FORWARD"
  LOD 200
  Tags { "LIGHTMODE" = "FORWARDADD" "QUEUE" = "Geometry+1" "RenderType" = "Opaque" "SHADOWSUPPORT" = "true" }
 ZWrite Off
  GpuProgramID 99865
}
 Pass {
 Name "DEFERRED"
  LOD 200
  Tags { "LIGHTMODE" = "DEFERRED" "QUEUE" = "Geometry+1" "RenderType" = "Opaque" }
  GpuProgramID 152353
}
}
Fall back "Diffuse"
}