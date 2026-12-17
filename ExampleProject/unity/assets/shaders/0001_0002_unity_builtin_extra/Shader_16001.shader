//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "Hidden/VideoDecode" {
Properties {

_MainTex ("_MainTex (A)", 2D) = "black" { }

_SecondTex ("_SecondTex (A)", 2D) = "black" { }

_ThirdTex ("_ThirdTex (A)", 2D) = "black" { }

}
SubShader {
 Pass {
 Name "YCbCr_To_RGB1"
 ZTest Always
 ZWrite Off
 Cull Off
  GpuProgramID 14680
}
 Pass {
 Name "YCbCrA_To_RGBAFull"
 ZTest Always
 ZWrite Off
 Cull Off
  GpuProgramID 82639
}
 Pass {
 Name "YCbCrA_To_RGBA"
 ZTest Always
 ZWrite Off
 Cull Off
  GpuProgramID 151179
}
 Pass {
 Name "Flip_RGBA_To_RGBA"
 ZTest Always
 ZWrite Off
 Cull Off
  GpuProgramID 213721
}
 Pass {
 Name "Flip_RGBASplit_To_RGBA"
 ZTest Always
 ZWrite Off
 Cull Off
  GpuProgramID 278738
}
 Pass {
 Name "Flip_NV12_To_RGB1"
 ZTest Always
 ZWrite Off
 Cull Off
  GpuProgramID 360795
}
 Pass {
 Name "Flip_NV12_To_RGBA"
 ZTest Always
 ZWrite Off
 Cull Off
  GpuProgramID 420573
}
 Pass {
 Name "Flip_P010_To_RGB1"
 ZTest Always
 ZWrite Off
 Cull Off
  GpuProgramID 498858
}
}
}