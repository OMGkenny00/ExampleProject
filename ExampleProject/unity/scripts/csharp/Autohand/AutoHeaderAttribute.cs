using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000BE")]
public class AutoHeaderAttribute : PropertyAttribute
{
	[Token(Token = "0x4000479")]
	[FieldOffset(Offset = "0x10")]
	public int count;

	[Token(Token = "0x400047A")]
	[FieldOffset(Offset = "0x14")]
	public int depth;

	[Token(Token = "0x400047B")]
	[FieldOffset(Offset = "0x18")]
	public string label;

	[Token(Token = "0x400047C")]
	[FieldOffset(Offset = "0x20")]
	public string tooltip;

	[Token(Token = "0x400047D")]
	[FieldOffset(Offset = "0x28")]
	public string toggleBool;

	[Token(Token = "0x400047E")]
	[FieldOffset(Offset = "0x30")]
	public Type type;

	[Token(Token = "0x6000425")]
	[Address(RVA = "0x1DB61E4", Offset = "0x1DB51E4", VA = "0x1DB61E4")]
	public AutoHeaderAttribute(string label, int count = 0, int depth = 0)
	{
	}

	[Token(Token = "0x6000426")]
	[Address(RVA = "0x1DB6228", Offset = "0x1DB5228", VA = "0x1DB6228")]
	public AutoHeaderAttribute(string label, string tooltip, string toggleName, Type classType, int count = 0, int depth = 0)
	{
	}
}
