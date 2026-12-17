//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "Hidden/VR/BlitTexArraySliceToDepth_MSAA" {
Properties {

_MainTex ("Texture", any) = "" { }

}
SubShader {
 Pass {
 ZTest Always
 Cull Off
  GpuProgramID 12796
}
}
}