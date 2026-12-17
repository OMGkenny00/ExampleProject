using System;
using System.Reflection;
using Il2CppDummyDll;

namespace LitJson;

[Token(Token = "0x200019E")]
internal struct PropertyMetadata
{
	[Token(Token = "0x4000AF4")]
	[FieldOffset(Offset = "0x0")]
	public MemberInfo Info;

	[Token(Token = "0x4000AF5")]
	[FieldOffset(Offset = "0x8")]
	public bool IsField;

	[Token(Token = "0x4000AF6")]
	[FieldOffset(Offset = "0x10")]
	public Type Type;
}
