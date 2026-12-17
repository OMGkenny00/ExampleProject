//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "Window" {
Properties {

_Mask ("Mask", Float) = 1.0

}
SubShader {
 Tags { "QUEUE" = "Geometry-2" "RenderType" = "Opaque" }
 Pass {
  Tags { "QUEUE" = "Geometry-2" "RenderType" = "Opaque" }
 ZWrite Off
  GpuProgramID 37850
}
}
}