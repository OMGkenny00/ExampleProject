using System;
using Il2CppDummyDll;

namespace LitJson;

[Token(Token = "0x200019F")]
internal struct ArrayMetadata
{
	[Token(Token = "0x4000AF7")]
	[FieldOffset(Offset = "0x0")]
	private Type element_type;

	[Token(Token = "0x4000AF8")]
	[FieldOffset(Offset = "0x8")]
	private bool is_array;

	[Token(Token = "0x4000AF9")]
	[FieldOffset(Offset = "0x9")]
	private bool is_list;

	[Token(Token = "0x17000105")]
	public Type ElementType
	{
		[Token(Token = "0x6000A42")]
		[Address(RVA = "0x1E1D108", Offset = "0x1E1C108", VA = "0x1E1D108")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000A43")]
		[Address(RVA = "0x1E1D1B0", Offset = "0x1E1C1B0", VA = "0x1E1D1B0")]
		set
		{
		}
	}

	[Token(Token = "0x17000106")]
	public bool IsArray
	{
		[Token(Token = "0x6000A44")]
		[Address(RVA = "0x1E1D1B8", Offset = "0x1E1C1B8", VA = "0x1E1D1B8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000A45")]
		[Address(RVA = "0x1E1D1C0", Offset = "0x1E1C1C0", VA = "0x1E1D1C0")]
		set
		{
		}
	}

	[Token(Token = "0x17000107")]
	public bool IsList
	{
		[Token(Token = "0x6000A46")]
		[Address(RVA = "0x1E1D1CC", Offset = "0x1E1C1CC", VA = "0x1E1D1CC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000A47")]
		[Address(RVA = "0x1E1D1D4", Offset = "0x1E1C1D4", VA = "0x1E1D1D4")]
		set
		{
		}
	}
}
