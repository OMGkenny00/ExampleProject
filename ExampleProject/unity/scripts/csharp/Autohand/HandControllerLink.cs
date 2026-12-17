using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x2000109")]
public class HandControllerLink : MonoBehaviour
{
	[Token(Token = "0x400072D")]
	[FieldOffset(Offset = "0x0")]
	public static HandControllerLink handLeft;

	[Token(Token = "0x400072E")]
	[FieldOffset(Offset = "0x8")]
	public static HandControllerLink handRight;

	[Token(Token = "0x400072F")]
	[FieldOffset(Offset = "0x20")]
	public Hand hand;

	[Token(Token = "0x6000664")]
	[Address(RVA = "0x1DDE2CC", Offset = "0x1DDD2CC", VA = "0x1DDE2CC", Slot = "4")]
	public virtual void TryHapticImpulse(float duration, float amp, float freq = 10f)
	{
	}

	[Token(Token = "0x6000665")]
	[Address(RVA = "0x1DDE2D0", Offset = "0x1DDD2D0", VA = "0x1DDE2D0")]
	public HandControllerLink()
	{
	}
}
