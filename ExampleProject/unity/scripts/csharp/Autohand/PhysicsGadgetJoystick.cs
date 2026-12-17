using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000D8")]
[RequireComponent(typeof(ConfigurableJoint))]
public class PhysicsGadgetJoystick : MonoBehaviour
{
	[Token(Token = "0x4000567")]
	[FieldOffset(Offset = "0x20")]
	private ConfigurableJoint joint;

	[Token(Token = "0x4000568")]
	[FieldOffset(Offset = "0x28")]
	public bool invertX;

	[Token(Token = "0x4000569")]
	[FieldOffset(Offset = "0x29")]
	public bool invertY;

	[Token(Token = "0x400056A")]
	[FieldOffset(Offset = "0x2C")]
	[Tooltip("For objects slightly off center. \nThe minimum abs value required to return a value nonzero value\n - if playRange is 0.1, you have to move the gadget 10% to get a result")]
	public float playRange;

	[Token(Token = "0x400056B")]
	[FieldOffset(Offset = "0x30")]
	private Vector2 xRange;

	[Token(Token = "0x400056C")]
	[FieldOffset(Offset = "0x38")]
	private Vector2 zRange;

	[Token(Token = "0x400056D")]
	[FieldOffset(Offset = "0x40")]
	private Vector2 value;

	[Token(Token = "0x400056E")]
	[FieldOffset(Offset = "0x48")]
	private Vector3 jointRotation;

	[Token(Token = "0x400056F")]
	[FieldOffset(Offset = "0x58")]
	private Rigidbody body;

	[Token(Token = "0x60004A2")]
	[Address(RVA = "0x1DBFFD8", Offset = "0x1DBEFD8", VA = "0x1DBFFD8")]
	private void Start()
	{
	}

	[Token(Token = "0x60004A3")]
	[Address(RVA = "0x1DC0068", Offset = "0x1DBF068", VA = "0x1DC0068")]
	public void FixedUpdate()
	{
	}

	[Token(Token = "0x60004A4")]
	[Address(RVA = "0x1DC0168", Offset = "0x1DBF168", VA = "0x1DC0168")]
	public Vector2 GetValue()
	{
		return default;
	}

	[Token(Token = "0x60004A5")]
	[Address(RVA = "0x1DC01D4", Offset = "0x1DBF1D4", VA = "0x1DC01D4")]
	public PhysicsGadgetJoystick()
	{
	}
}
