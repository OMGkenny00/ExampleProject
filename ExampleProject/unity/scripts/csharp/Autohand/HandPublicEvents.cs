using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x2000111")]
public class HandPublicEvents : MonoBehaviour
{
	[Token(Token = "0x4000787")]
	[FieldOffset(Offset = "0x20")]
	public Hand hand;

	[Token(Token = "0x4000788")]
	[FieldOffset(Offset = "0x28")]
	public UnityHandGrabEvent OnBeforeGrab;

	[Token(Token = "0x4000789")]
	[FieldOffset(Offset = "0x30")]
	public UnityHandGrabEvent OnGrab;

	[Token(Token = "0x400078A")]
	[FieldOffset(Offset = "0x38")]
	public UnityHandGrabEvent OnRelease;

	[Token(Token = "0x400078B")]
	[FieldOffset(Offset = "0x40")]
	public UnityHandGrabEvent OnForceRelease;

	[Token(Token = "0x400078C")]
	[FieldOffset(Offset = "0x48")]
	public UnityHandGrabEvent OnSqueeze;

	[Token(Token = "0x400078D")]
	[FieldOffset(Offset = "0x50")]
	public UnityHandGrabEvent OnUnsqueeze;

	[Token(Token = "0x400078E")]
	[FieldOffset(Offset = "0x58")]
	public UnityHandGrabEvent OnHighlight;

	[Token(Token = "0x400078F")]
	[FieldOffset(Offset = "0x60")]
	public UnityHandGrabEvent OnStopHighlight;

	[Token(Token = "0x60006A9")]
	[Address(RVA = "0x1DE4324", Offset = "0x1DE3324", VA = "0x1DE4324")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60006AA")]
	[Address(RVA = "0x1DE4548", Offset = "0x1DE3548", VA = "0x1DE4548")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60006AB")]
	[Address(RVA = "0x1DE476C", Offset = "0x1DE376C", VA = "0x1DE476C")]
	public void OnBeforeGrabEvent(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60006AC")]
	[Address(RVA = "0x1DE47E0", Offset = "0x1DE37E0", VA = "0x1DE47E0")]
	public void OnGrabEvent(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60006AD")]
	[Address(RVA = "0x1DE4854", Offset = "0x1DE3854", VA = "0x1DE4854")]
	public void OnReleaseEvent(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60006AE")]
	[Address(RVA = "0x1DE48C8", Offset = "0x1DE38C8", VA = "0x1DE48C8")]
	public void OnSqueezeEvent(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60006AF")]
	[Address(RVA = "0x1DE493C", Offset = "0x1DE393C", VA = "0x1DE493C")]
	public void OnUnsqueezeEvent(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60006B0")]
	[Address(RVA = "0x1DE49B0", Offset = "0x1DE39B0", VA = "0x1DE49B0")]
	public void OnHighlightEvent(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60006B1")]
	[Address(RVA = "0x1DE4A24", Offset = "0x1DE3A24", VA = "0x1DE4A24")]
	public void OnStopHighlightEvent(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60006B2")]
	[Address(RVA = "0x1DE4A98", Offset = "0x1DE3A98", VA = "0x1DE4A98")]
	public void OnForceReleaseEvent(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60006B3")]
	[Address(RVA = "0x1DE4B0C", Offset = "0x1DE3B0C", VA = "0x1DE4B0C")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x60006B4")]
	[Address(RVA = "0x1DE4BF0", Offset = "0x1DE3BF0", VA = "0x1DE4BF0")]
	public HandPublicEvents()
	{
	}
}
