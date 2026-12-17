using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200002C")]
public class SceneMeshInfo : MonoBehaviour
{
	[Token(Token = "0x400011D")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Transform sceneMeshParent;

	[NonSerialized]
	[Token(Token = "0x400011E")]
	[FieldOffset(Offset = "0x28")]
	internal Transform floor;

	[NonSerialized]
	[Token(Token = "0x400011F")]
	[FieldOffset(Offset = "0x30")]
	internal Transform globalMesh;

	[Token(Token = "0x4000120")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Transform oldRoomFloor;

	[Token(Token = "0x4000121")]
	[FieldOffset(Offset = "0x0")]
	private static SceneMeshInfo instance;

	[Token(Token = "0x1700001D")]
	public static SceneMeshInfo Instance
	{
		[Token(Token = "0x60000E3")]
		[Address(RVA = "0x1D89614", Offset = "0x1D88614", VA = "0x1D89614")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60000E4")]
	[Address(RVA = "0x1D89908", Offset = "0x1D88908", VA = "0x1D89908")]
	private void Update()
	{
	}

	[Token(Token = "0x60000E5")]
	[Address(RVA = "0x1D89EA4", Offset = "0x1D88EA4", VA = "0x1D89EA4")]
	public SceneMeshInfo()
	{
	}
}
