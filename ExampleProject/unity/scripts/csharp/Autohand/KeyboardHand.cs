using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x200012E")]
public class KeyboardHand : MonoBehaviour
{
	[Token(Token = "0x4000857")]
	[FieldOffset(Offset = "0x20")]
	public Hand hand;

	[Token(Token = "0x4000858")]
	[FieldOffset(Offset = "0x28")]
	public float speed;

	[Token(Token = "0x4000859")]
	[FieldOffset(Offset = "0x2C")]
	public float flySpeed;

	[Token(Token = "0x400085A")]
	[FieldOffset(Offset = "0x30")]
	public bool useLocal;

	[Token(Token = "0x6000780")]
	[Address(RVA = "0x1DF28F0", Offset = "0x1DF18F0", VA = "0x1DF28F0")]
	private void Update()
	{
	}

	[Token(Token = "0x6000781")]
	[Address(RVA = "0x1DF2BF8", Offset = "0x1DF1BF8", VA = "0x1DF2BF8")]
	public KeyboardHand()
	{
	}
}
