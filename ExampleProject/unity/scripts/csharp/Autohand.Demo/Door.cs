using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace Autohand.Demo;

[Token(Token = "0x2000176")]
public class Door : PhysicsGadgetHingeAngleReader
{
	[Token(Token = "0x4000A4E")]
	[FieldOffset(Offset = "0x58")]
	[Header("Door should start closed")]
	public Rigidbody body;

	[Token(Token = "0x4000A4F")]
	[FieldOffset(Offset = "0x60")]
	private Vector3 closedPosition;

	[Token(Token = "0x4000A50")]
	[FieldOffset(Offset = "0x6C")]
	private Quaternion closedRotation;

	[Token(Token = "0x4000A51")]
	[FieldOffset(Offset = "0x7C")]
	[Tooltip("The door needs to reach this level of open before it can be reset")]
	public float minThreshold;

	[Token(Token = "0x4000A52")]
	[FieldOffset(Offset = "0x80")]
	public float midThreshold;

	[Token(Token = "0x4000A53")]
	[FieldOffset(Offset = "0x84")]
	[Tooltip("The door needs to reach this level of open before it can be reset")]
	public float maxThreshold;

	[Token(Token = "0x4000A54")]
	[FieldOffset(Offset = "0x88")]
	[Space]
	public UnityEvent OnMax;

	[Token(Token = "0x4000A55")]
	[FieldOffset(Offset = "0x90")]
	public UnityEvent OnMid;

	[Token(Token = "0x4000A56")]
	[FieldOffset(Offset = "0x98")]
	public UnityEvent OnMin;

	[Token(Token = "0x4000A57")]
	[FieldOffset(Offset = "0xA0")]
	private bool min;

	[Token(Token = "0x4000A58")]
	[FieldOffset(Offset = "0xA1")]
	private bool max;

	[Token(Token = "0x4000A59")]
	[FieldOffset(Offset = "0xA2")]
	private bool mid;

	[Token(Token = "0x600090B")]
	[Address(RVA = "0x1E0D900", Offset = "0x1E0C900", VA = "0x1E0D900")]
	private void Awake()
	{
	}

	[Token(Token = "0x600090C")]
	[Address(RVA = "0x1E0DA18", Offset = "0x1E0CA18", VA = "0x1E0DA18")]
	protected void FixedUpdate()
	{
	}

	[Token(Token = "0x600090D")]
	[Address(RVA = "0x1E0DB54", Offset = "0x1E0CB54", VA = "0x1E0DB54")]
	private void Max()
	{
	}

	[Token(Token = "0x600090E")]
	[Address(RVA = "0x1E0DB98", Offset = "0x1E0CB98", VA = "0x1E0DB98")]
	private void Mid()
	{
	}

	[Token(Token = "0x600090F")]
	[Address(RVA = "0x1E0DB74", Offset = "0x1E0CB74", VA = "0x1E0DB74")]
	private void Min()
	{
	}

	[Token(Token = "0x6000910")]
	[Address(RVA = "0x1E0DBBC", Offset = "0x1E0CBBC", VA = "0x1E0DBBC")]
	public void ClosedDoor()
	{
	}

	[Token(Token = "0x6000911")]
	[Address(RVA = "0x1E0DC1C", Offset = "0x1E0CC1C", VA = "0x1E0DC1C")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x6000912")]
	[Address(RVA = "0x1E0DCFC", Offset = "0x1E0CCFC", VA = "0x1E0DCFC")]
	public Door()
	{
	}
}
