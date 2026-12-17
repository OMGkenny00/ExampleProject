using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000170")]
public class AutoArrow : MonoBehaviour
{
	[Token(Token = "0x4000A28")]
	[FieldOffset(Offset = "0x20")]
	public float minPenetrationVelocity;

	[Token(Token = "0x4000A29")]
	[FieldOffset(Offset = "0x24")]
	public float maxPenetrationVelocity;

	[Token(Token = "0x4000A2A")]
	[FieldOffset(Offset = "0x28")]
	public float minPenetrationDistance;

	[Token(Token = "0x4000A2B")]
	[FieldOffset(Offset = "0x2C")]
	public float maxPenetrationDistance;

	[Token(Token = "0x4000A2C")]
	[FieldOffset(Offset = "0x30")]
	public float impactForceMultiplier;

	[Token(Token = "0x4000A2D")]
	[FieldOffset(Offset = "0x38")]
	public Grabbable grabbable;

	[Token(Token = "0x4000A2E")]
	[FieldOffset(Offset = "0x40")]
	private Grabbable hitGrabbable;

	[Token(Token = "0x4000A30")]
	[FieldOffset(Offset = "0x50")]
	private Vector3 direction;

	[Token(Token = "0x4000A31")]
	[FieldOffset(Offset = "0x5C")]
	private float currforce;

	[Token(Token = "0x170000D5")]
	public AutoBow firedBow
	{
		[Token(Token = "0x60008ED")]
		[Address(RVA = "0x1E0BAD0", Offset = "0x1E0AAD0", VA = "0x1E0BAD0")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x60008EE")]
		[Address(RVA = "0x1E0BAD8", Offset = "0x1E0AAD8", VA = "0x1E0BAD8")]
		[CompilerGenerated]
		internal set
		{
		}
	}

	[Token(Token = "0x60008EF")]
	[Address(RVA = "0x1E0BAE0", Offset = "0x1E0AAE0", VA = "0x1E0BAE0")]
	public void FireArrow(float force, Grabbable arrowGrab, AutoBow firedBow)
	{
	}

	[Token(Token = "0x60008F0")]
	[Address(RVA = "0x1E0BB5C", Offset = "0x1E0AB5C", VA = "0x1E0BB5C")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60008F1")]
	[Address(RVA = "0x1E0BC34", Offset = "0x1E0AC34", VA = "0x1E0BC34")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60008F2")]
	[Address(RVA = "0x1E0BD0C", Offset = "0x1E0AD0C", VA = "0x1E0BD0C")]
	private void OnGrabbed(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60008F3")]
	[Address(RVA = "0x1E0BD70", Offset = "0x1E0AD70", VA = "0x1E0BD70")]
	public void FixedUpdate()
	{
	}

	[Token(Token = "0x60008F4")]
	[Address(RVA = "0x1E0C080", Offset = "0x1E0B080", VA = "0x1E0C080")]
	public void OnCollisionEnter(Collision collision)
	{
	}

	[Token(Token = "0x60008F5")]
	[Address(RVA = "0x1E0C3E4", Offset = "0x1E0B3E4", VA = "0x1E0C3E4")]
	public AutoArrow()
	{
	}
}
