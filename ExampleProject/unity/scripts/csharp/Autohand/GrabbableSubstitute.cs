using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000F1")]
[RequireComponent(typeof(Grabbable))]
public class GrabbableSubstitute : MonoBehaviour
{
	[Token(Token = "0x400064A")]
	[FieldOffset(Offset = "0x20")]
	[Tooltip("Whether or not to disable this gameobject on grab")]
	public bool disableOnGrab;

	[Token(Token = "0x400064B")]
	[FieldOffset(Offset = "0x21")]
	[Tooltip("If true, the substitute will return to the this local location and turn off and the local grabbable will turn back on")]
	public bool returnOnRelease;

	[Token(Token = "0x400064C")]
	[FieldOffset(Offset = "0x28")]
	public Grabbable grabbableSubstitute;

	[Token(Token = "0x400064D")]
	[FieldOffset(Offset = "0x30")]
	private Grabbable localGrabbable;

	[Token(Token = "0x600055F")]
	[Address(RVA = "0x1DCCB10", Offset = "0x1DCBB10", VA = "0x1DCCB10")]
	private void Start()
	{
	}

	[Token(Token = "0x6000560")]
	[Address(RVA = "0x1DCCCA8", Offset = "0x1DCBCA8", VA = "0x1DCCCA8")]
	private void OnGrabOriginal(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x6000561")]
	[Address(RVA = "0x1DCCE4C", Offset = "0x1DCBE4C", VA = "0x1DCCE4C")]
	private void OnReleaseSub(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x6000562")]
	[Address(RVA = "0x1DCCFB4", Offset = "0x1DCBFB4", VA = "0x1DCCFB4")]
	public void LocalSubstitute(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x6000563")]
	[Address(RVA = "0x1DCD130", Offset = "0x1DCC130", VA = "0x1DCD130")]
	public GrabbableSubstitute()
	{
	}
}
