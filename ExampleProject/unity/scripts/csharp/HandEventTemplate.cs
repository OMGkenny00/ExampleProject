using Autohand;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200007E")]
public class HandEventTemplate : MonoBehaviour
{
	[Token(Token = "0x40002E8")]
	[FieldOffset(Offset = "0x20")]
	public Hand hand;

	[Token(Token = "0x60002E1")]
	[Address(RVA = "0x1DA1504", Offset = "0x1DA0504", VA = "0x1DA1504")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60002E2")]
	[Address(RVA = "0x1DA19E8", Offset = "0x1DA09E8", VA = "0x1DA19E8")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60002E3")]
	[Address(RVA = "0x1DA1EC4", Offset = "0x1DA0EC4", VA = "0x1DA1EC4")]
	private void OnBeforeGrabbed(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60002E4")]
	[Address(RVA = "0x1DA1EC8", Offset = "0x1DA0EC8", VA = "0x1DA1EC8")]
	private void OnGrabbed(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60002E5")]
	[Address(RVA = "0x1DA1ECC", Offset = "0x1DA0ECC", VA = "0x1DA1ECC")]
	private void OnBeforeReleased(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60002E6")]
	[Address(RVA = "0x1DA1ED0", Offset = "0x1DA0ED0", VA = "0x1DA1ED0")]
	private void OnReleased(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60002E7")]
	[Address(RVA = "0x1DA1ED4", Offset = "0x1DA0ED4", VA = "0x1DA1ED4")]
	private void OnForcedRelease(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60002E8")]
	[Address(RVA = "0x1DA1ED8", Offset = "0x1DA0ED8", VA = "0x1DA1ED8")]
	private void OnGrabJointBreak(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60002E9")]
	[Address(RVA = "0x1DA1EDC", Offset = "0x1DA0EDC", VA = "0x1DA1EDC")]
	private void OnHighlight(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60002EA")]
	[Address(RVA = "0x1DA1EE0", Offset = "0x1DA0EE0", VA = "0x1DA1EE0")]
	private void OnStopHighlight(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60002EB")]
	[Address(RVA = "0x1DA1EE4", Offset = "0x1DA0EE4", VA = "0x1DA1EE4")]
	private void OnSqueezed(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60002EC")]
	[Address(RVA = "0x1DA1EE8", Offset = "0x1DA0EE8", VA = "0x1DA1EE8")]
	private void OnUnsqueezed(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60002ED")]
	[Address(RVA = "0x1DA1EEC", Offset = "0x1DA0EEC", VA = "0x1DA1EEC")]
	private void OnTriggerGrab(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60002EE")]
	[Address(RVA = "0x1DA1EF0", Offset = "0x1DA0EF0", VA = "0x1DA1EF0")]
	private void OnTriggerRelease(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60002EF")]
	[Address(RVA = "0x1DA1EF4", Offset = "0x1DA0EF4", VA = "0x1DA1EF4")]
	private void OnHandCollisionStart(Hand hand, GameObject other)
	{
	}

	[Token(Token = "0x60002F0")]
	[Address(RVA = "0x1DA1EF8", Offset = "0x1DA0EF8", VA = "0x1DA1EF8")]
	private void OnHandCollisionStop(Hand hand, GameObject other)
	{
	}

	[Token(Token = "0x60002F1")]
	[Address(RVA = "0x1DA1EFC", Offset = "0x1DA0EFC", VA = "0x1DA1EFC")]
	private void OnHandTriggerStart(Hand hand, GameObject other)
	{
	}

	[Token(Token = "0x60002F2")]
	[Address(RVA = "0x1DA1F00", Offset = "0x1DA0F00", VA = "0x1DA1F00")]
	private void OnHandTriggerStop(Hand hand, GameObject other)
	{
	}

	[Token(Token = "0x60002F3")]
	[Address(RVA = "0x1DA1F04", Offset = "0x1DA0F04", VA = "0x1DA1F04")]
	public HandEventTemplate()
	{
	}
}
