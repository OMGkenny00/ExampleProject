using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Serializable]
[Token(Token = "0x200011F")]
public struct VelocityTimePair
{
	[Token(Token = "0x40007F7")]
	[FieldOffset(Offset = "0x0")]
	public float time;

	[Token(Token = "0x40007F8")]
	[FieldOffset(Offset = "0x4")]
	public Vector3 velocity;
}
