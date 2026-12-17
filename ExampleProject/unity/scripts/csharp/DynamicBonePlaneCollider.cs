using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000092")]
[AddComponentMenu("Dynamic Bone/Dynamic Bone Plane Collider")]
public class DynamicBonePlaneCollider : DynamicBoneColliderBase
{
	[Token(Token = "0x4000371")]
	[FieldOffset(Offset = "0x38")]
	private Plane m_Plane;

	[Token(Token = "0x6000366")]
	[Address(RVA = "0x1DA8D54", Offset = "0x1DA7D54", VA = "0x1DA8D54")]
	private void OnValidate()
	{
	}

	[Token(Token = "0x6000367")]
	[Address(RVA = "0x1DA8D58", Offset = "0x1DA7D58", VA = "0x1DA8D58", Slot = "5")]
	public override void Prepare()
	{
	}

	[Token(Token = "0x6000368")]
	[Address(RVA = "0x1DA8F28", Offset = "0x1DA7F28", VA = "0x1DA8F28", Slot = "6")]
	public override bool Collide(ref Vector3 particlePosition, float particleRadius)
	{
		return default;
	}

	[Token(Token = "0x6000369")]
	[Address(RVA = "0x1DA8F94", Offset = "0x1DA7F94", VA = "0x1DA8F94")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x600036A")]
	[Address(RVA = "0x1DA903C", Offset = "0x1DA803C", VA = "0x1DA903C")]
	public DynamicBonePlaneCollider()
	{
	}
}
