using Il2CppDummyDll;

namespace LitJson;

[Token(Token = "0x20001B0")]
internal class FsmContext
{
	[Token(Token = "0x4000B5B")]
	[FieldOffset(Offset = "0x10")]
	public bool Return;

	[Token(Token = "0x4000B5C")]
	[FieldOffset(Offset = "0x14")]
	public int NextState;

	[Token(Token = "0x4000B5D")]
	[FieldOffset(Offset = "0x18")]
	public Lexer L;

	[Token(Token = "0x4000B5E")]
	[FieldOffset(Offset = "0x20")]
	public int StateStack;

	[Token(Token = "0x6000B14")]
	[Address(RVA = "0x1E28DE8", Offset = "0x1E27DE8", VA = "0x1E28DE8")]
	public FsmContext()
	{
	}
}
