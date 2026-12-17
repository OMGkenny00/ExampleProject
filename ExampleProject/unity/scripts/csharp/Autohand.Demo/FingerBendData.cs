using System;
using Il2CppDummyDll;

namespace Autohand.Demo;

[Serializable]
[Token(Token = "0x2000156")]
public struct FingerBendData
{
	[Token(Token = "0x400099A")]
	[FieldOffset(Offset = "0x0")]
	public float bendValue;

	[Token(Token = "0x400099B")]
	[FieldOffset(Offset = "0x4")]
	public OVRFingerEnum finger;
}
