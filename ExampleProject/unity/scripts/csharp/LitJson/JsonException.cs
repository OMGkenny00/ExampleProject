using System;
using Il2CppDummyDll;

namespace LitJson;

[Token(Token = "0x200019D")]
public class JsonException : ApplicationException
{
	[Token(Token = "0x6000A3B")]
	[Address(RVA = "0x1E1CE70", Offset = "0x1E1BE70", VA = "0x1E1CE70")]
	public JsonException()
	{
	}

	[Token(Token = "0x6000A3C")]
	[Address(RVA = "0x1E1CE78", Offset = "0x1E1BE78", VA = "0x1E1CE78")]
	internal JsonException(ParserToken token)
	{
	}

	[Token(Token = "0x6000A3D")]
	[Address(RVA = "0x1E1CF14", Offset = "0x1E1BF14", VA = "0x1E1CF14")]
	internal JsonException(ParserToken token, Exception inner_exception)
	{
	}

	[Token(Token = "0x6000A3E")]
	[Address(RVA = "0x1E1CFB8", Offset = "0x1E1BFB8", VA = "0x1E1CFB8")]
	internal JsonException(int c)
	{
	}

	[Token(Token = "0x6000A3F")]
	[Address(RVA = "0x1E1D054", Offset = "0x1E1C054", VA = "0x1E1D054")]
	internal JsonException(int c, Exception inner_exception)
	{
	}

	[Token(Token = "0x6000A40")]
	[Address(RVA = "0x1E1D0F8", Offset = "0x1E1C0F8", VA = "0x1E1D0F8")]
	public JsonException(string message)
	{
	}

	[Token(Token = "0x6000A41")]
	[Address(RVA = "0x1E1D100", Offset = "0x1E1C100", VA = "0x1E1D100")]
	public JsonException(string message, Exception inner_exception)
	{
	}
}
