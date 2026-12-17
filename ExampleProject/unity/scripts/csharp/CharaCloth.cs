using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000050")]
public struct CharaCloth
{
	[Token(Token = "0x40001DB")]
	[FieldOffset(Offset = "0x0")]
	public string nameJp;

	[Token(Token = "0x40001DC")]
	[FieldOffset(Offset = "0x8")]
	public string nameEng;

	[Token(Token = "0x40001DD")]
	[FieldOffset(Offset = "0x10")]
	public SkinnedMeshRenderer[] meshes;

	[Token(Token = "0x40001DE")]
	[FieldOffset(Offset = "0x18")]
	public GameObject[] underlayObjects;
}
