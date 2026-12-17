using System;
using Il2CppDummyDll;

namespace Autohand.Demo;

[Serializable]
[Token(Token = "0x2000155")]
public struct FingerBend
{
	[Token(Token = "0x4000998")]
	[FieldOffset(Offset = "0x0")]
	public float amount;

	[Token(Token = "0x4000999")]
	[FieldOffset(Offset = "0x4")]
	public OVRFingerEnum finger;
}
