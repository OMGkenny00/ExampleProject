using Il2CppDummyDll;

namespace LitJson;

[Token(Token = "0x20001AB")]
public enum JsonToken
{
	[Token(Token = "0x4000B2A")]
	None,
	[Token(Token = "0x4000B2B")]
	ObjectStart,
	[Token(Token = "0x4000B2C")]
	PropertyName,
	[Token(Token = "0x4000B2D")]
	ObjectEnd,
	[Token(Token = "0x4000B2E")]
	ArrayStart,
	[Token(Token = "0x4000B2F")]
	ArrayEnd,
	[Token(Token = "0x4000B30")]
	Int,
	[Token(Token = "0x4000B31")]
	Long,
	[Token(Token = "0x4000B32")]
	Double,
	[Token(Token = "0x4000B33")]
	String,
	[Token(Token = "0x4000B34")]
	Boolean,
	[Token(Token = "0x4000B35")]
	Null
}
