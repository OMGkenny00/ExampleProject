using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000C1")]
public class AutoToggleHeaderAttribute : PropertyAttribute
{
	[Token(Token = "0x400048A")]
	[FieldOffset(Offset = "0x10")]
	public int count;

	[Token(Token = "0x400048B")]
	[FieldOffset(Offset = "0x14")]
	public int depth;

	[Token(Token = "0x400048C")]
	[FieldOffset(Offset = "0x18")]
	public string label;

	[Token(Token = "0x400048D")]
	[FieldOffset(Offset = "0x20")]
	public string tooltip;

	[Token(Token = "0x400048E")]
	[FieldOffset(Offset = "0x28")]
	public string toggleBool;

	[Token(Token = "0x400048F")]
	[FieldOffset(Offset = "0x30")]
	public Type type;

	[Token(Token = "0x600042B")]
	[Address(RVA = "0x1DB638C", Offset = "0x1DB538C", VA = "0x1DB638C")]
	public AutoToggleHeaderAttribute(string label, int count = 0, int depth = 0)
	{
	}

	[Token(Token = "0x600042C")]
	[Address(RVA = "0x1DB63D0", Offset = "0x1DB53D0", VA = "0x1DB63D0")]
	public AutoToggleHeaderAttribute(string label, string tooltip, string toggleName, Type classType, int count = 0, int depth = 0)
	{
	}
}
