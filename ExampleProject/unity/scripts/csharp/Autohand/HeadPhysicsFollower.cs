using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x2000137")]
[RequireComponent(typeof(Rigidbody))]
public class HeadPhysicsFollower : MonoBehaviour
{
	[Token(Token = "0x40008C1")]
	[FieldOffset(Offset = "0x20")]
	[Header("References")]
	public Camera headCamera;

	[Token(Token = "0x40008C2")]
	[FieldOffset(Offset = "0x28")]
	public Transform trackingContainer;

	[Token(Token = "0x40008C3")]
	[FieldOffset(Offset = "0x30")]
	public Transform followBody;

	[Token(Token = "0x40008C4")]
	[FieldOffset(Offset = "0x38")]
	[Header("Follow Settings")]
	public float followStrength;

	[Token(Token = "0x40008C5")]
	[FieldOffset(Offset = "0x40")]
	[Tooltip("The maximum allowed distance from the body for the headCamera to still move")]
	internal SphereCollider headCollider;

	[Token(Token = "0x40008C6")]
	[FieldOffset(Offset = "0x48")]
	private Vector3 startHeadPos;

	[Token(Token = "0x40008C7")]
	[FieldOffset(Offset = "0x54")]
	private bool started;

	[Token(Token = "0x40008C8")]
	[FieldOffset(Offset = "0x58")]
	private Transform _moveTo;

	[Token(Token = "0x40008C9")]
	[FieldOffset(Offset = "0x60")]
	internal Rigidbody body;

	[Token(Token = "0x40008CA")]
	[FieldOffset(Offset = "0x68")]
	private CollisionTracker collisionTracker;

	[Token(Token = "0x40008CB")]
	[FieldOffset(Offset = "0x70")]
	private float lastUpdateTime;

	[Token(Token = "0x170000C0")]
	private Transform moveTo
	{
		[Token(Token = "0x60007CE")]
		[Address(RVA = "0x1DFB1F0", Offset = "0x1DFA1F0", VA = "0x1DFB1F0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60007CF")]
	[Address(RVA = "0x1DFB380", Offset = "0x1DFA380", VA = "0x1DFB380")]
	public void Start()
	{
	}

	[Token(Token = "0x60007D0")]
	[Address(RVA = "0x1DFB594", Offset = "0x1DFA594", VA = "0x1DFB594")]
	internal void Init()
	{
	}

	[Token(Token = "0x60007D1")]
	[Address(RVA = "0x1DFB778", Offset = "0x1DFA778", VA = "0x1DFB778")]
	protected void FixedUpdate()
	{
	}

	[Token(Token = "0x60007D2")]
	[Address(RVA = "0x1DFB860", Offset = "0x1DFA860", VA = "0x1DFB860")]
	public bool Started()
	{
		return default;
	}

	[Token(Token = "0x60007D3")]
	[Address(RVA = "0x1DFB868", Offset = "0x1DFA868", VA = "0x1DFB868", Slot = "4")]
	internal virtual void MoveTo()
	{
	}

	[Token(Token = "0x60007D4")]
	[Address(RVA = "0x1DFBA94", Offset = "0x1DFAA94", VA = "0x1DFBA94", Slot = "5")]
	protected virtual void Update()
	{
	}

	[Token(Token = "0x60007D5")]
	[Address(RVA = "0x1DFBEFC", Offset = "0x1DFAEFC", VA = "0x1DFBEFC")]
	public int CollisionCount()
	{
		return default;
	}

	[Token(Token = "0x60007D6")]
	[Address(RVA = "0x1DFBF5C", Offset = "0x1DFAF5C", VA = "0x1DFBF5C")]
	public HeadPhysicsFollower()
	{
	}
}
