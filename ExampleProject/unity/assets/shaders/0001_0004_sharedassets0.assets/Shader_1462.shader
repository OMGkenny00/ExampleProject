//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "wataameya/blackout" {
Properties {

_color ("色", Color) = (0,0,0,0)

_strength ("強度(不透明度)", Range(0, 1)) = 1.0

_area ("にじみ範囲", Range(0, 1)) = 0.10000000149011612

[SToggle] _check ("有効範囲確認モード(アップロード時はOff)", Float) = 1.0

}
SubShader {
 Tags { "QUEUE" = "Overlay+6000" "VRCFallback" = "Hidden" }
 Pass {
  Tags { "QUEUE" = "Overlay+6000" "VRCFallback" = "Hidden" }
 ZTest Always
 ZWrite Off
 Cull Front
  GpuProgramID 54814
}
 Pass {
  Tags { "QUEUE" = "Overlay+6000" "VRCFallback" = "Hidden" }
 ZWrite Off
  GpuProgramID 119715
}
}
}