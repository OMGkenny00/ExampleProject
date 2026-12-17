using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200008F")]
public class DynamicBoneColliderBase : MonoBehaviour
{
	[Token(Token = "0x2000090")]
	public enum Direction
	{
		[Token(Token = "0x400036B")]
		X,
		[Token(Token = "0x400036C")]
		Y,
		[Token(Token = "0x400036D")]
		Z
	}

	[Token(Token = "0x2000091")]
	public enum Bound
	{
		[Token(Token = "0x400036F")]
		Outside,
		[Token(Token = "0x4000370")]
		Inside
	}

	[Token(Token = "0x4000366")]
	[FieldOffset(Offset = "0x20")]
	[Tooltip("The axis of the capsule's height.")]
	public Direction m_Direction;

	[Token(Token = "0x4000367")]
	[FieldOffset(Offset = "0x24")]
	[Tooltip("The center of the sphere or capsule, in the object's local space.")]
	public Vector3 m_Center;

	[Token(Token = "0x4000368")]
	[FieldOffset(Offset = "0x30")]
	[Tooltip("Constrain bones to outside bound or inside bound.")]
	public Bound m_Bound;

	[Token(Token = "0x17000069")]
	public int PrepareFrame
	{
		[Token(Token = "0x6000361")]
		[Address(RVA = "0x1DA8D3C", Offset = "0x1DA7D3C", VA = "0x1DA8D3C")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x6000360")]
		[Address(RVA = "0x1DA8D34", Offset = "0x1DA7D34", VA = "0x1DA8D34")]
		[CompilerGenerated]
		set
		{
		}
	}

	[Token(Token = "0x6000362")]
	[Address(RVA = "0x1DA8D44", Offset = "0x1DA7D44", VA = "0x1DA8D44", Slot = "4")]
	public virtual void Start()
	{
	}

	[Token(Token = "0x6000363")]
	[Address(RVA = "0x1DA8D48", Offset = "0x1DA7D48", VA = "0x1DA8D48", Slot = "5")]
	public virtual void Prepare()
	{
	}

	[Token(Token = "0x6000364")]
	[Address(RVA = "0x1DA8D4C", Offset = "0x1DA7D4C", VA = "0x1DA8D4C", Slot = "6")]
	public virtual bool Collide(ref Vector3 particlePosition, float particleRadius)
	{
		return default;
	}

	[Token(Token = "0x6000365")]
	[Address(RVA = "0x1DA8CD0", Offset = "0x1DA7CD0", VA = "0x1DA8CD0")]
	public DynamicBoneColliderBase()
	{
	}
}
