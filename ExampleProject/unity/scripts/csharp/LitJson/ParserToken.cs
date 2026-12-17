using Il2CppDummyDll;

namespace LitJson;

[Token(Token = "0x20001B3")]
internal enum ParserToken
{
	[Token(Token = "0x4000B6E")]
	None = 65536,
	[Token(Token = "0x4000B6F")]
	Number,
	[Token(Token = "0x4000B70")]
	True,
	[Token(Token = "0x4000B71")]
	False,
	[Token(Token = "0x4000B72")]
	Null,
	[Token(Token = "0x4000B73")]
	CharSeq,
	[Token(Token = "0x4000B74")]
	Char,
	[Token(Token = "0x4000B75")]
	Text,
	[Token(Token = "0x4000B76")]
	Object,
	[Token(Token = "0x4000B77")]
	ObjectPrime,
	[Token(Token = "0x4000B78")]
	Pair,
	[Token(Token = "0x4000B79")]
	PairRest,
	[Token(Token = "0x4000B7A")]
	Array,
	[Token(Token = "0x4000B7B")]
	ArrayPrime,
	[Token(Token = "0x4000B7C")]
	Value,
	[Token(Token = "0x4000B7D")]
	ValueRest,
	[Token(Token = "0x4000B7E")]
	String,
	[Token(Token = "0x4000B7F")]
	End,
	[Token(Token = "0x4000B80")]
	Epsilon
}
