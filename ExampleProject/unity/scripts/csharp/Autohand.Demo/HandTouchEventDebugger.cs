using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000193")]
public class HandTouchEventDebugger : MonoBehaviour
{
	[Token(Token = "0x4000AC3")]
	[FieldOffset(Offset = "0x20")]
	public HandTouchEvent touchEvent;

	[Token(Token = "0x6000990")]
	[Address(RVA = "0x1E14D44", Offset = "0x1E13D44", VA = "0x1E14D44")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000991")]
	[Address(RVA = "0x1E14EA0", Offset = "0x1E13EA0", VA = "0x1E14EA0")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000992")]
	[Address(RVA = "0x1E14FFC", Offset = "0x1E13FFC", VA = "0x1E14FFC")]
	private void StartTouch(Hand hand)
	{
	}

	[Token(Token = "0x6000993")]
	[Address(RVA = "0x1E15098", Offset = "0x1E14098", VA = "0x1E15098")]
	private void StopTouch(Hand hand)
	{
	}

	[Token(Token = "0x6000994")]
	[Address(RVA = "0x1E15134", Offset = "0x1E14134", VA = "0x1E15134")]
	public HandTouchEventDebugger()
	{
	}
}
