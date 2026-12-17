using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000187")]
public class PhysicsSliderPositionMover : PhysicsGadgetConfigurableLimitReader
{
	[Token(Token = "0x4000A8D")]
	[FieldOffset(Offset = "0x50")]
	[Header("Movement")]
	public Transform move;

	[Token(Token = "0x4000A8E")]
	[FieldOffset(Offset = "0x58")]
	[Tooltip("Acts as speed")]
	public Vector3 axis;

	[Token(Token = "0x4000A8F")]
	[FieldOffset(Offset = "0x64")]
	[Header("Range")]
	public bool useRange;

	[Token(Token = "0x4000A90")]
	[FieldOffset(Offset = "0x68")]
	public Vector3 minRange;

	[Token(Token = "0x4000A91")]
	[FieldOffset(Offset = "0x74")]
	public Vector3 maxRange;

	[Token(Token = "0x4000A92")]
	[FieldOffset(Offset = "0x80")]
	private Vector3 startPos;

	[Token(Token = "0x600094B")]
	[Address(RVA = "0x1E115F4", Offset = "0x1E105F4", VA = "0x1E115F4")]
	protected new void Start()
	{
	}

	[Token(Token = "0x600094C")]
	[Address(RVA = "0x1E11628", Offset = "0x1E10628", VA = "0x1E11628")]
	public void FixedUpdate()
	{
	}

	[Token(Token = "0x600094D")]
	[Address(RVA = "0x1E11780", Offset = "0x1E10780", VA = "0x1E11780")]
	public PhysicsSliderPositionMover()
	{
	}
}
