using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x200006B")]
public struct DeviceData
{
	[Token(Token = "0x40002B3")]
	[FieldOffset(Offset = "0x0")]
	public string[] deviceNames;

	[Token(Token = "0x40002B4")]
	[FieldOffset(Offset = "0x8")]
	public Vector3 position;

	[Token(Token = "0x40002B5")]
	[FieldOffset(Offset = "0x14")]
	public Vector3 rotation;

	[Token(Token = "0x600028D")]
	[Address(RVA = "0x1D9EC18", Offset = "0x1D9DC18", VA = "0x1D9EC18")]
	public DeviceData(string name, Vector3 pos, Vector3 rot)
	{
	}

	[Token(Token = "0x600028E")]
	[Address(RVA = "0x1D9ECE4", Offset = "0x1D9DCE4", VA = "0x1D9ECE4")]
	public DeviceData(string[] names, Vector3 pos, Vector3 rot)
	{
	}
}
