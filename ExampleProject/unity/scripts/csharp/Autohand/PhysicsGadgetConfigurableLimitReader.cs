using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000D6")]
[RequireComponent(typeof(ConfigurableJoint))]
public class PhysicsGadgetConfigurableLimitReader : MonoBehaviour
{
	[Token(Token = "0x400055B")]
	[FieldOffset(Offset = "0x20")]
	public bool invertValue;

	[Token(Token = "0x400055C")]
	[FieldOffset(Offset = "0x24")]
	[Tooltip("For objects slightly off center. \nThe minimum abs value required to return a value nonzero value\n - if playRange is 0.1, you have to move the gadget 10% to get a result")]
	public float playRange;

	[Token(Token = "0x400055D")]
	[FieldOffset(Offset = "0x28")]
	protected ConfigurableJoint joint;

	[Token(Token = "0x400055E")]
	[FieldOffset(Offset = "0x30")]
	protected Vector3 axisPos;

	[Token(Token = "0x400055F")]
	[FieldOffset(Offset = "0x3C")]
	private float value;

	[Token(Token = "0x4000560")]
	[FieldOffset(Offset = "0x40")]
	private Vector3 limitAxis;

	[Token(Token = "0x600049A")]
	[Address(RVA = "0x1DBF9CC", Offset = "0x1DBE9CC", VA = "0x1DBF9CC", Slot = "4")]
	protected virtual void Start()
	{
	}

	[Token(Token = "0x600049B")]
	[Address(RVA = "0x1DBFBC8", Offset = "0x1DBEBC8", VA = "0x1DBFBC8")]
	public float GetValue()
	{
		return default;
	}

	[Token(Token = "0x600049C")]
	[Address(RVA = "0x1DBFE3C", Offset = "0x1DBEE3C", VA = "0x1DBFE3C")]
	public ConfigurableJoint GetJoint()
	{
		return null;
	}

	[Token(Token = "0x600049D")]
	[Address(RVA = "0x1DBFE28", Offset = "0x1DBEE28", VA = "0x1DBFE28")]
	public PhysicsGadgetConfigurableLimitReader()
	{
	}
}
