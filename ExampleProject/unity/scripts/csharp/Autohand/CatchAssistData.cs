using Il2CppDummyDll;

namespace Autohand;

[Token(Token = "0x200010E")]
internal struct CatchAssistData
{
	[Token(Token = "0x4000763")]
	[FieldOffset(Offset = "0x0")]
	public Grabbable grab;

	[Token(Token = "0x4000764")]
	[FieldOffset(Offset = "0x8")]
	public float estimatedRadius;

	[Token(Token = "0x6000692")]
	[Address(RVA = "0x1DE18B8", Offset = "0x1DE08B8", VA = "0x1DE18B8")]
	public CatchAssistData(Grabbable grab, float estimatedRadius)
	{
	}
}
