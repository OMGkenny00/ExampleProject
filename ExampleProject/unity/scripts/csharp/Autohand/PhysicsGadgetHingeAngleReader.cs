using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000D7")]
[RequireComponent(typeof(HingeJoint))]
public class PhysicsGadgetHingeAngleReader : MonoBehaviour
{
	[Token(Token = "0x4000561")]
	[FieldOffset(Offset = "0x20")]
	public bool invertValue;

	[Token(Token = "0x4000562")]
	[FieldOffset(Offset = "0x24")]
	[Tooltip("For objects slightly off center. \nThe minimum abs value required to return a value nonzero value\n - if playRange is 0.1, you have to move the gadget 10% to get a result")]
	public float playRange;

	[Token(Token = "0x4000563")]
	[FieldOffset(Offset = "0x28")]
	private HingeJoint joint;

	[Token(Token = "0x4000564")]
	[FieldOffset(Offset = "0x30")]
	protected float value;

	[Token(Token = "0x4000565")]
	[FieldOffset(Offset = "0x34")]
	private Quaternion startRot;

	[Token(Token = "0x4000566")]
	[FieldOffset(Offset = "0x44")]
	private Quaternion deltaParentRotation;

	[Token(Token = "0x600049E")]
	[Address(RVA = "0x1DBFE44", Offset = "0x1DBEE44", VA = "0x1DBFE44", Slot = "4")]
	protected virtual void Start()
	{
	}

	[Token(Token = "0x600049F")]
	[Address(RVA = "0x1DBFEC4", Offset = "0x1DBEEC4", VA = "0x1DBFEC4")]
	public float GetValue()
	{
		return default;
	}

	[Token(Token = "0x60004A0")]
	[Address(RVA = "0x1DBFFBC", Offset = "0x1DBEFBC", VA = "0x1DBFFBC")]
	public HingeJoint GetJoint()
	{
		return null;
	}

	[Token(Token = "0x60004A1")]
	[Address(RVA = "0x1DBFFC4", Offset = "0x1DBEFC4", VA = "0x1DBFFC4")]
	public PhysicsGadgetHingeAngleReader()
	{
	}
}
