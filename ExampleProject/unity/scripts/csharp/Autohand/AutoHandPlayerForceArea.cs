using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x2000134")]
public class AutoHandPlayerForceArea : MonoBehaviour
{
	[Token(Token = "0x40008B8")]
	[FieldOffset(Offset = "0x20")]
	public AutoHandPlayer player;

	[Token(Token = "0x40008B9")]
	[FieldOffset(Offset = "0x28")]
	public float force;

	[Token(Token = "0x40008BA")]
	[FieldOffset(Offset = "0x2C")]
	public ForceMode forceMode;

	[Token(Token = "0x40008BB")]
	[FieldOffset(Offset = "0x30")]
	public LayerMask layers;

	[Token(Token = "0x40008BC")]
	[FieldOffset(Offset = "0x38")]
	private Collider[] colliders;

	[Token(Token = "0x60007C6")]
	[Address(RVA = "0x1DFA62C", Offset = "0x1DF962C", VA = "0x1DFA62C")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x60007C7")]
	[Address(RVA = "0x1DFAD90", Offset = "0x1DF9D90", VA = "0x1DFAD90")]
	public AutoHandPlayerForceArea()
	{
	}
}
