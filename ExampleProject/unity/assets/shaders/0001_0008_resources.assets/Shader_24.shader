//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "Oculus/OVRMRCameraFrame" {
Properties {

_Color ("Main Color", Color) = (1,1,1,1)

_MainTex ("Main Texture", 2D) = "white" { }

_Visible ("Visible", Range(0, 1)) = 1.0

_ChromaAlphaCutoff ("ChromaAlphaCutoff", Range(0, 1)) = 0.009999999776482582

_ChromaToleranceA ("ChromaToleranceA", Range(0, 50)) = 20.0

_ChromaToleranceB ("ChromaToleranceB", Range(0, 50)) = 15.0

_ChromaShadows ("ChromaShadows", Range(0, 1)) = 0.019999999552965164

}
SubShader {
 LOD 100
 Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
 Pass {
  LOD 100
  Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
 Cull Off
  GpuProgramID 45282
}
}
}