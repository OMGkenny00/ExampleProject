using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000BF")]
public class AutoLineAttribute : PropertyAttribute
{
	[Token(Token = "0x400047F")]
	[FieldOffset(Offset = "0x10")]
	public int count;

	[Token(Token = "0x4000480")]
	[FieldOffset(Offset = "0x14")]
	public int depth;

	[Token(Token = "0x4000481")]
	[FieldOffset(Offset = "0x18")]
	public string tooltip;

	[Token(Token = "0x4000482")]
	[FieldOffset(Offset = "0x20")]
	public string toggleBool;

	[Token(Token = "0x4000483")]
	[FieldOffset(Offset = "0x28")]
	public Type type;

	[Token(Token = "0x6000427")]
	[Address(RVA = "0x1DB6280", Offset = "0x1DB5280", VA = "0x1DB6280")]
	public AutoLineAttribute(int count = 0, int depth = 0)
	{
	}

	[Token(Token = "0x6000428")]
	[Address(RVA = "0x1DB62AC", Offset = "0x1DB52AC", VA = "0x1DB62AC")]
	public AutoLineAttribute(string tooltip, string toggleName, Type classType, int count = 0, int depth = 0)
	{
	}
}
