using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20000AA")]
public class SetMeshColliderToEmitterPak : MonoBehaviour
{
	[Token(Token = "0x4000412")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Transform[] characters;

	[Token(Token = "0x4000413")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private List<MeshCollider> meshColliders;

	[Token(Token = "0x4000414")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private List<Collider> extraColliders;

	[Token(Token = "0x4000415")]
	[FieldOffset(Offset = "0x38")]
	private float deltaTime;

	[Token(Token = "0x60003D8")]
	[Address(RVA = "0x1DB0F9C", Offset = "0x1DAFF9C", VA = "0x1DB0F9C")]
	private void GetColliders()
	{
	}

	[Token(Token = "0x60003D9")]
	[Address(RVA = "0x1DB1010", Offset = "0x1DB0010", VA = "0x1DB1010")]
	private void GetChildren(Transform obj)
	{
	}

	[Token(Token = "0x60003DA")]
	[Address(RVA = "0x1DB1420", Offset = "0x1DB0420", VA = "0x1DB1420")]
	private void SetColliders()
	{
	}

	[Token(Token = "0x60003DB")]
	[Address(RVA = "0x1DB19E8", Offset = "0x1DB09E8", VA = "0x1DB19E8")]
	private void Update()
	{
	}

	[Token(Token = "0x60003DC")]
	[Address(RVA = "0x1DB1ABC", Offset = "0x1DB0ABC", VA = "0x1DB1ABC")]
	public SetMeshColliderToEmitterPak()
	{
	}
}
