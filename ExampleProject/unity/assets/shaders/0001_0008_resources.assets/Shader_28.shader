//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "Oculus/Texture2D Blit" {
Properties {

_MainTex ("Base (RGB) Trans (A)", 2D) = "white" { }

_premultiply ("Pre-multiply alpha", Float) = 0.0

_flip ("Y-Flip", Float) = 0.0

}
SubShader {
 Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
 Pass {
  Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
 ZWrite Off
  GpuProgramID 2697
}
}
}