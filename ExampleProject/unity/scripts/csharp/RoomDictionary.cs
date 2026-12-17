using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x200001A")]
public struct RoomDictionary
{
	[Token(Token = "0x40000CB")]
	[FieldOffset(Offset = "0x0")]
	public RoomChanger.Rooms room;

	[Token(Token = "0x40000CC")]
	[FieldOffset(Offset = "0x8")]
	public GameObject roomObj;
}
