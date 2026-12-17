using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace LitJson;

[Token(Token = "0x200019C")]
internal class OrderedDictionaryEnumerator : IDictionaryEnumerator, IEnumerator
{
	[Token(Token = "0x4000AF3")]
	[FieldOffset(Offset = "0x10")]
	private IEnumerator<KeyValuePair<string, JsonData>> list_enumerator;

	[Token(Token = "0x17000101")]
	public object Current
	{
		[Token(Token = "0x6000A34")]
		[Address(RVA = "0x1E1CA80", Offset = "0x1E1BA80", VA = "0x1E1CA80", Slot = "8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000102")]
	public DictionaryEntry Entry
	{
		[Token(Token = "0x6000A35")]
		[Address(RVA = "0x1E1CAE4", Offset = "0x1E1BAE4", VA = "0x1E1CAE4", Slot = "6")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000103")]
	public object Key
	{
		[Token(Token = "0x6000A36")]
		[Address(RVA = "0x1E1CBCC", Offset = "0x1E1BBCC", VA = "0x1E1CBCC", Slot = "4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000104")]
	public object Value
	{
		[Token(Token = "0x6000A37")]
		[Address(RVA = "0x1E1CC78", Offset = "0x1E1BC78", VA = "0x1E1CC78", Slot = "5")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000A38")]
	[Address(RVA = "0x1E1A964", Offset = "0x1E19964", VA = "0x1E1A964")]
	public OrderedDictionaryEnumerator(IEnumerator<KeyValuePair<string, JsonData>> enumerator)
	{
	}

	[Token(Token = "0x6000A39")]
	[Address(RVA = "0x1E1CD2C", Offset = "0x1E1BD2C", VA = "0x1E1CD2C", Slot = "7")]
	public bool MoveNext()
	{
		return default;
	}

	[Token(Token = "0x6000A3A")]
	[Address(RVA = "0x1E1CDCC", Offset = "0x1E1BDCC", VA = "0x1E1CDCC", Slot = "9")]
	public void Reset()
	{
	}
}
