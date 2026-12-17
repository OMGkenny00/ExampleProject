using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000EB")]
[RequireComponent(typeof(Grabbable))]
public class GrabbableExtraEvents : MonoBehaviour
{
	[Token(Token = "0x400061A")]
	[FieldOffset(Offset = "0x20")]
	public UnityHandGrabEvent OnFirstGrab;

	[Token(Token = "0x400061B")]
	[FieldOffset(Offset = "0x28")]
	public UnityHandGrabEvent OnLastRelease;

	[Token(Token = "0x400061C")]
	[FieldOffset(Offset = "0x30")]
	public UnityHandGrabEvent OnTwoHandedGrab;

	[Token(Token = "0x400061D")]
	[FieldOffset(Offset = "0x38")]
	public UnityHandGrabEvent OnTwoHandedRelease;

	[Token(Token = "0x400061E")]
	[FieldOffset(Offset = "0x40")]
	private Grabbable grab;

	[Token(Token = "0x600053B")]
	[Address(RVA = "0x1DC8C60", Offset = "0x1DC7C60", VA = "0x1DC8C60")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600053C")]
	[Address(RVA = "0x1DC8E00", Offset = "0x1DC7E00", VA = "0x1DC8E00")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600053D")]
	[Address(RVA = "0x1DC8FA8", Offset = "0x1DC7FA8", VA = "0x1DC8FA8")]
	public void Grab(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x600053E")]
	[Address(RVA = "0x1DC907C", Offset = "0x1DC807C", VA = "0x1DC907C")]
	public void Release(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x600053F")]
	[Address(RVA = "0x1DC914C", Offset = "0x1DC814C", VA = "0x1DC914C")]
	public GrabbableExtraEvents()
	{
	}
}
