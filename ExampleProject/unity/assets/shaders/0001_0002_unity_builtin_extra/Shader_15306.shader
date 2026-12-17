//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "Hidden/VR/BlitTexArraySliceToDepth" {
Properties {

_MainTex ("Texture", any) = "" { }

}
SubShader {
 Pass {
 ZTest Always
 Cull Off
  GpuProgramID 23541
}
}
}