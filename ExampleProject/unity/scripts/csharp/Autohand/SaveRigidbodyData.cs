using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000E9")]
public struct SaveRigidbodyData
{
	[Token(Token = "0x4000611")]
	[FieldOffset(Offset = "0x0")]
	private GameObject origin;

	[Token(Token = "0x4000612")]
	[FieldOffset(Offset = "0x8")]
	private float mass;

	[Token(Token = "0x4000613")]
	[FieldOffset(Offset = "0xC")]
	private float angularDrag;

	[Token(Token = "0x4000614")]
	[FieldOffset(Offset = "0x10")]
	private float drag;

	[Token(Token = "0x4000615")]
	[FieldOffset(Offset = "0x14")]
	private bool useGravity;

	[Token(Token = "0x4000616")]
	[FieldOffset(Offset = "0x15")]
	private bool isKinematic;

	[Token(Token = "0x4000617")]
	[FieldOffset(Offset = "0x18")]
	private RigidbodyInterpolation interpolation;

	[Token(Token = "0x4000618")]
	[FieldOffset(Offset = "0x1C")]
	private CollisionDetectionMode collisionDetectionMode;

	[Token(Token = "0x4000619")]
	[FieldOffset(Offset = "0x20")]
	private RigidbodyConstraints constraints;

	[Token(Token = "0x6000537")]
	[Address(RVA = "0x1DC891C", Offset = "0x1DC791C", VA = "0x1DC891C")]
	public SaveRigidbodyData(Rigidbody from, bool removeBody = true)
	{
	}

	[Token(Token = "0x6000538")]
	[Address(RVA = "0x1DC8A44", Offset = "0x1DC7A44", VA = "0x1DC8A44")]
	public Transform GetOrigin()
	{
		return null;
	}

	[Token(Token = "0x6000539")]
	[Address(RVA = "0x1DC8A60", Offset = "0x1DC7A60", VA = "0x1DC8A60")]
	public bool IsSet()
	{
		return default;
	}

	[Token(Token = "0x600053A")]
	[Address(RVA = "0x1DC8AC0", Offset = "0x1DC7AC0", VA = "0x1DC8AC0")]
	public Rigidbody ReloadRigidbody()
	{
		return null;
	}
}
