using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace LitJson;

[Token(Token = "0x20001A0")]
internal struct ObjectMetadata
{
	[Token(Token = "0x4000AFA")]
	[FieldOffset(Offset = "0x0")]
	private Type element_type;

	[Token(Token = "0x4000AFB")]
	[FieldOffset(Offset = "0x8")]
	private bool is_dictionary;

	[Token(Token = "0x4000AFC")]
	[FieldOffset(Offset = "0x10")]
	private IDictionary<string, PropertyMetadata> properties;

	[Token(Token = "0x17000108")]
	public Type ElementType
	{
		[Token(Token = "0x6000A48")]
		[Address(RVA = "0x1E1D1E0", Offset = "0x1E1C1E0", VA = "0x1E1D1E0")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000A49")]
		[Address(RVA = "0x1E1D288", Offset = "0x1E1C288", VA = "0x1E1D288")]
		set
		{
		}
	}

	[Token(Token = "0x17000109")]
	public bool IsDictionary
	{
		[Token(Token = "0x6000A4A")]
		[Address(RVA = "0x1E1D290", Offset = "0x1E1C290", VA = "0x1E1D290")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000A4B")]
		[Address(RVA = "0x1E1D298", Offset = "0x1E1C298", VA = "0x1E1D298")]
		set
		{
		}
	}

	[Token(Token = "0x1700010A")]
	public IDictionary<string, PropertyMetadata> Properties
	{
		[Token(Token = "0x6000A4C")]
		[Address(RVA = "0x1E1D2A4", Offset = "0x1E1C2A4", VA = "0x1E1D2A4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000A4D")]
		[Address(RVA = "0x1E1D2AC", Offset = "0x1E1C2AC", VA = "0x1E1D2AC")]
		set
		{
		}
	}
}
