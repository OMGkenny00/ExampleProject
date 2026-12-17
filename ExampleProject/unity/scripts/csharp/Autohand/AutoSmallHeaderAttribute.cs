using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000C0")]
public class AutoSmallHeaderAttribute : PropertyAttribute
{
	[Token(Token = "0x4000484")]
	[FieldOffset(Offset = "0x10")]
	public int count;

	[Token(Token = "0x4000485")]
	[FieldOffset(Offset = "0x14")]
	public int depth;

	[Token(Token = "0x4000486")]
	[FieldOffset(Offset = "0x18")]
	public string label;

	[Token(Token = "0x4000487")]
	[FieldOffset(Offset = "0x20")]
	public string tooltip;

	[Token(Token = "0x4000488")]
	[FieldOffset(Offset = "0x28")]
	public string toggleBool;

	[Token(Token = "0x4000489")]
	[FieldOffset(Offset = "0x30")]
	public Type type;

	[Token(Token = "0x6000429")]
	[Address(RVA = "0x1DB62F0", Offset = "0x1DB52F0", VA = "0x1DB62F0")]
	public AutoSmallHeaderAttribute(string label, int count = 0, int depth = 0)
	{
	}

	[Token(Token = "0x600042A")]
	[Address(RVA = "0x1DB6334", Offset = "0x1DB5334", VA = "0x1DB6334")]
	public AutoSmallHeaderAttribute(string label, string tooltip, string toggleName, Type classType, int count = 0, int depth = 0)
	{
	}
}
