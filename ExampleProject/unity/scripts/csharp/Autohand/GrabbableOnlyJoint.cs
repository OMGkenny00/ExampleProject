using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000EC")]
[RequireComponent(typeof(Grabbable))]
public class GrabbableOnlyJoint : MonoBehaviour
{
	[Token(Token = "0x400061F")]
	[FieldOffset(Offset = "0x20")]
	public Grabbable jointedGrabbable;

	[Token(Token = "0x4000620")]
	[FieldOffset(Offset = "0x28")]
	public bool resetOnRelease;

	[Token(Token = "0x4000621")]
	[FieldOffset(Offset = "0x30")]
	private Grabbable localGrabbable;

	[Token(Token = "0x4000622")]
	[FieldOffset(Offset = "0x38")]
	private Joint freezeJoint;

	[Token(Token = "0x4000623")]
	[FieldOffset(Offset = "0x40")]
	private Vector3 localStartPosition;

	[Token(Token = "0x4000624")]
	[FieldOffset(Offset = "0x4C")]
	private Quaternion localStartRotation;

	[Token(Token = "0x6000540")]
	[Address(RVA = "0x1DC9154", Offset = "0x1DC8154", VA = "0x1DC9154")]
	private void Start()
	{
	}

	[Token(Token = "0x6000541")]
	[Address(RVA = "0x1DC9548", Offset = "0x1DC8548", VA = "0x1DC9548")]
	private void OnGrab(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x6000542")]
	[Address(RVA = "0x1DC95EC", Offset = "0x1DC85EC", VA = "0x1DC95EC")]
	private void OnRelease(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x6000543")]
	[Address(RVA = "0x1DC97F8", Offset = "0x1DC87F8", VA = "0x1DC97F8")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6000544")]
	[Address(RVA = "0x1DC996C", Offset = "0x1DC896C", VA = "0x1DC996C")]
	private void CreateJoint()
	{
	}

	[Token(Token = "0x6000545")]
	[Address(RVA = "0x1DC9ADC", Offset = "0x1DC8ADC", VA = "0x1DC9ADC")]
	public GrabbableOnlyJoint()
	{
	}
}
