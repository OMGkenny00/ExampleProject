//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "Unlit/WireframeShader" {
Properties {

_WireframeColor ("WireframeColor", Color) = (1,0,0,1)

_Color ("Color", Color) = (1,1,1,1)

_DistanceMultipler ("DistanceMultiplier", Range(1, 5)) = 1.0

}
SubShader {
 Pass {
  GpuProgramID 6434
}
}
}