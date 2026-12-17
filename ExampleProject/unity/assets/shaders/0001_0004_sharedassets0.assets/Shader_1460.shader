//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "Shader Forge/Fire001" {
Properties {

_MaskTex ("MaskTex", 2D) = "white" { }

_FireOrigin ("FireOrigin", Float) = 0.10000000149011612

_FireSize ("FireSize", Range(0, 10)) = 4.5

_Color1 ("Color1", Color) = (1,0.475659,0.191177,1)

_Color2 ("Color2", Color) = (1,0.278702,0.0661765,1)

_Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5

}
SubShader {
 Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
 Pass {
 Name "FORWARD"
  Tags { "IGNOREPROJECTOR" = "true" "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Transparent" "RenderType" = "Transparent" "SHADOWSUPPORT" = "true" }
 ZWrite Off
  GpuProgramID 18373
}
 Pass {
 Name "FORWARD_DELTA"
  Tags { "IGNOREPROJECTOR" = "true" "LIGHTMODE" = "FORWARDADD" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
 ZWrite Off
  GpuProgramID 67257
}
 Pass {
 Name "ShadowCaster"
  Tags { "IGNOREPROJECTOR" = "true" "LIGHTMODE" = "SHADOWCASTER" "QUEUE" = "Transparent" "RenderType" = "Transparent" "SHADOWSUPPORT" = "true" }
 Offset 1.0, 1.0
  GpuProgramID 159132
}
}
Fall back "Diffuse"
CustomEditor "ShaderForgeMaterialInspector"
}