using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200008E")]
[AddComponentMenu("Dynamic Bone/Dynamic Bone Collider")]
public class DynamicBoneCollider : DynamicBoneColliderBase
{
	[Token(Token = "0x400035D")]
	[FieldOffset(Offset = "0x38")]
	[Tooltip("The radius of the sphere or capsule.")]
	public float m_Radius;

	[Token(Token = "0x400035E")]
	[FieldOffset(Offset = "0x3C")]
	[Tooltip("The height of the capsule.")]
	public float m_Height;

	[Token(Token = "0x400035F")]
	[FieldOffset(Offset = "0x40")]
	[Tooltip("The other radius of the capsule.")]
	public float m_Radius2;

	[Token(Token = "0x4000360")]
	[FieldOffset(Offset = "0x44")]
	private float m_ScaledRadius;

	[Token(Token = "0x4000361")]
	[FieldOffset(Offset = "0x48")]
	private float m_ScaledRadius2;

	[Token(Token = "0x4000362")]
	[FieldOffset(Offset = "0x4C")]
	private Vector3 m_C0;

	[Token(Token = "0x4000363")]
	[FieldOffset(Offset = "0x58")]
	private Vector3 m_C1;

	[Token(Token = "0x4000364")]
	[FieldOffset(Offset = "0x64")]
	private float m_C01Distance;

	[Token(Token = "0x4000365")]
	[FieldOffset(Offset = "0x68")]
	private int m_CollideType;

	[Token(Token = "0x6000354")]
	[Address(RVA = "0x1DA7FA8", Offset = "0x1DA6FA8", VA = "0x1DA7FA8")]
	private void OnValidate()
	{
	}

	[Token(Token = "0x6000355")]
	[Address(RVA = "0x1DA7FCC", Offset = "0x1DA6FCC", VA = "0x1DA7FCC", Slot = "5")]
	public override void Prepare()
	{
	}

	[Token(Token = "0x6000356")]
	[Address(RVA = "0x1DA8354", Offset = "0x1DA7354", VA = "0x1DA8354", Slot = "6")]
	public override bool Collide(ref Vector3 particlePosition, float particleRadius)
	{
		return default;
	}

	[Token(Token = "0x6000357")]
	[Address(RVA = "0x1DA8464", Offset = "0x1DA7464", VA = "0x1DA8464")]
	private static bool OutsideSphere(ref Vector3 particlePosition, float particleRadius, Vector3 sphereCenter, float sphereRadius)
	{
		return default;
	}

	[Token(Token = "0x6000358")]
	[Address(RVA = "0x1DA84D4", Offset = "0x1DA74D4", VA = "0x1DA84D4")]
	private static bool InsideSphere(ref Vector3 particlePosition, float particleRadius, Vector3 sphereCenter, float sphereRadius)
	{
		return default;
	}

	[Token(Token = "0x6000359")]
	[Address(RVA = "0x1DA8534", Offset = "0x1DA7534", VA = "0x1DA8534")]
	private static bool OutsideCapsule(ref Vector3 particlePosition, float particleRadius, Vector3 capsuleP0, Vector3 capsuleP1, float capsuleRadius, float dirlen)
	{
		return default;
	}

	[Token(Token = "0x600035A")]
	[Address(RVA = "0x1DA86A8", Offset = "0x1DA76A8", VA = "0x1DA86A8")]
	private static bool InsideCapsule(ref Vector3 particlePosition, float particleRadius, Vector3 capsuleP0, Vector3 capsuleP1, float capsuleRadius, float dirlen)
	{
		return default;
	}

	[Token(Token = "0x600035B")]
	[Address(RVA = "0x1DA87FC", Offset = "0x1DA77FC", VA = "0x1DA87FC")]
	private static bool OutsideCapsule2(ref Vector3 particlePosition, float particleRadius, Vector3 capsuleP0, Vector3 capsuleP1, float capsuleRadius0, float capsuleRadius1, float dirlen)
	{
		return default;
	}

	[Token(Token = "0x600035C")]
	[Address(RVA = "0x1DA89C8", Offset = "0x1DA79C8", VA = "0x1DA89C8")]
	private static bool InsideCapsule2(ref Vector3 particlePosition, float particleRadius, Vector3 capsuleP0, Vector3 capsuleP1, float capsuleRadius0, float capsuleRadius1, float dirlen)
	{
		return default;
	}

	[Token(Token = "0x600035D")]
	[Address(RVA = "0x1DA8B74", Offset = "0x1DA7B74", VA = "0x1DA8B74")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x600035E")]
	[Address(RVA = "0x1DA8C44", Offset = "0x1DA7C44", VA = "0x1DA8C44")]
	private static void DrawCapsule(Vector3 c0, Vector3 c1, float radius0, float radius1)
	{
	}

	[Token(Token = "0x600035F")]
	[Address(RVA = "0x1DA8CC4", Offset = "0x1DA7CC4", VA = "0x1DA8CC4")]
	public DynamicBoneCollider()
	{
	}
}
