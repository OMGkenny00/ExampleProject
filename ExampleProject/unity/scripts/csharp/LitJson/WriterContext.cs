using Il2CppDummyDll;

namespace LitJson;

[Token(Token = "0x20001AE")]
internal class WriterContext
{
	[Token(Token = "0x4000B4B")]
	[FieldOffset(Offset = "0x10")]
	public int Count;

	[Token(Token = "0x4000B4C")]
	[FieldOffset(Offset = "0x14")]
	public bool InArray;

	[Token(Token = "0x4000B4D")]
	[FieldOffset(Offset = "0x15")]
	public bool InObject;

	[Token(Token = "0x4000B4E")]
	[FieldOffset(Offset = "0x16")]
	public bool ExpectingValue;

	[Token(Token = "0x4000B4F")]
	[FieldOffset(Offset = "0x18")]
	public int Padding;

	[Token(Token = "0x6000AF1")]
	[Address(RVA = "0x1E284E0", Offset = "0x1E274E0", VA = "0x1E284E0")]
	public WriterContext()
	{
	}
}
