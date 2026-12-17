using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000FA")]
[DefaultExecutionOrder(-5)]
public class WeightlessFollower : MonoBehaviour
{
	[Token(Token = "0x4000691")]
	[FieldOffset(Offset = "0x20")]
	[HideInInspector]
	public Transform follow1;

	[Token(Token = "0x4000692")]
	[FieldOffset(Offset = "0x28")]
	[HideInInspector]
	public Transform follow2;

	[Token(Token = "0x4000693")]
	[FieldOffset(Offset = "0x30")]
	[HideInInspector]
	public Hand hand1;

	[Token(Token = "0x4000694")]
	[FieldOffset(Offset = "0x38")]
	[HideInInspector]
	public Hand hand2;

	[Token(Token = "0x4000695")]
	[FieldOffset(Offset = "0x40")]
	public Dictionary<Hand, Transform> heldMoveTo;

	[Token(Token = "0x4000696")]
	[FieldOffset(Offset = "0x48")]
	[HideInInspector]
	public float followPositionStrength;

	[Token(Token = "0x4000697")]
	[FieldOffset(Offset = "0x4C")]
	[HideInInspector]
	public float followRotationStrength;

	[Token(Token = "0x4000698")]
	[FieldOffset(Offset = "0x50")]
	[HideInInspector]
	public float maxVelocity;

	[Token(Token = "0x4000699")]
	[FieldOffset(Offset = "0x58")]
	[HideInInspector]
	public Grabbable grab;

	[Token(Token = "0x400069A")]
	[FieldOffset(Offset = "0x60")]
	private Transform _pivot;

	[Token(Token = "0x400069B")]
	[FieldOffset(Offset = "0x68")]
	internal Rigidbody body;

	[Token(Token = "0x400069C")]
	[FieldOffset(Offset = "0x70")]
	private Transform moveTo;

	[Token(Token = "0x400069D")]
	[FieldOffset(Offset = "0x78")]
	private float startMass;

	[Token(Token = "0x400069E")]
	[FieldOffset(Offset = "0x7C")]
	private float startDrag;

	[Token(Token = "0x400069F")]
	[FieldOffset(Offset = "0x80")]
	private float startAngleDrag;

	[Token(Token = "0x40006A0")]
	[FieldOffset(Offset = "0x84")]
	private float startHandMass;

	[Token(Token = "0x40006A1")]
	[FieldOffset(Offset = "0x88")]
	private float startHandDrag;

	[Token(Token = "0x40006A2")]
	[FieldOffset(Offset = "0x8C")]
	private float startHandAngleDrag;

	[Token(Token = "0x40006A3")]
	[FieldOffset(Offset = "0x90")]
	private bool useGravity;

	[Token(Token = "0x40006A4")]
	[FieldOffset(Offset = "0x94")]
	private Vector3 lastPos;

	[Token(Token = "0x40006A5")]
	[FieldOffset(Offset = "0xA0")]
	private Vector3[] velocities;

	[Token(Token = "0x40006A6")]
	[FieldOffset(Offset = "0xA8")]
	private Vector3 lastRotation;

	[Token(Token = "0x40006A7")]
	[FieldOffset(Offset = "0xB8")]
	private Vector3[] angularVelocities;

	[Token(Token = "0x40006A8")]
	[FieldOffset(Offset = "0xC0")]
	private int velI;

	[Token(Token = "0x40006A9")]
	[FieldOffset(Offset = "0xC4")]
	protected bool ignoreMoveFrame;

	[Token(Token = "0x40006AA")]
	[FieldOffset(Offset = "0xC8")]
	private int noCollisionFrames;

	[Token(Token = "0x1700008B")]
	public Transform pivot
	{
		[Token(Token = "0x6000597")]
		[Address(RVA = "0x1DCEC34", Offset = "0x1DCDC34", VA = "0x1DCEC34")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700008C")]
	private Vector3 velocity
	{
		[Token(Token = "0x6000598")]
		[Address(RVA = "0x1DCED6C", Offset = "0x1DCDD6C", VA = "0x1DCED6C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700008D")]
	private Vector3 angularVelocity
	{
		[Token(Token = "0x6000599")]
		[Address(RVA = "0x1DCEE20", Offset = "0x1DCDE20", VA = "0x1DCEE20")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x600059A")]
	[Address(RVA = "0x1DCEED4", Offset = "0x1DCDED4", VA = "0x1DCEED4")]
	public void Start()
	{
	}

	[Token(Token = "0x600059B")]
	[Address(RVA = "0x1DCEFDC", Offset = "0x1DCDFDC", VA = "0x1DCEFDC", Slot = "4")]
	public virtual void Set(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x600059C")]
	[Address(RVA = "0x1DCFA28", Offset = "0x1DCEA28", VA = "0x1DCFA28")]
	private void OnHandReleased(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x600059D")]
	[Address(RVA = "0x1DCFDDC", Offset = "0x1DCEDDC", VA = "0x1DCFDDC", Slot = "5")]
	public virtual void FixedUpdate()
	{
	}

	[Token(Token = "0x600059E")]
	[Address(RVA = "0x1DD0308", Offset = "0x1DCF308", VA = "0x1DD0308", Slot = "6")]
	protected virtual void Update()
	{
	}

	[Token(Token = "0x600059F")]
	[Address(RVA = "0x1DD0638", Offset = "0x1DCF638", VA = "0x1DD0638")]
	protected void SetMoveTo()
	{
	}

	[Token(Token = "0x60005A0")]
	[Address(RVA = "0x1DD0AC4", Offset = "0x1DCFAC4", VA = "0x1DD0AC4")]
	private void OnDrawGizmos()
	{
	}

	[Token(Token = "0x60005A1")]
	[Address(RVA = "0x1DD0DC8", Offset = "0x1DCFDC8", VA = "0x1DD0DC8", Slot = "7")]
	protected virtual void MoveTo(float deltaTime)
	{
	}

	[Token(Token = "0x60005A2")]
	[Address(RVA = "0x1DD1258", Offset = "0x1DD0258", VA = "0x1DD1258", Slot = "8")]
	protected virtual void TorqueTo(float deltaTime)
	{
	}

	[Token(Token = "0x60005A3")]
	[Address(RVA = "0x1DD02EC", Offset = "0x1DCF2EC", VA = "0x1DD02EC")]
	private int CollisionCount()
	{
		return default;
	}

	[Token(Token = "0x60005A4")]
	[Address(RVA = "0x1DCFAE8", Offset = "0x1DCEAE8", VA = "0x1DCFAE8")]
	public void RemoveFollow(Hand hand, Transform follow)
	{
	}

	[Token(Token = "0x60005A5")]
	[Address(RVA = "0x1DD1684", Offset = "0x1DD0684", VA = "0x1DD1684")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60005A6")]
	[Address(RVA = "0x1DD18F8", Offset = "0x1DD08F8", VA = "0x1DD18F8")]
	public WeightlessFollower()
	{
	}
}
