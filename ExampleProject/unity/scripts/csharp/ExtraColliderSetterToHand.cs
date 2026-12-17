using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200003B")]
public class ExtraColliderSetterToHand : MonoBehaviour
{
	[Token(Token = "0x400015D")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject[] parentObjects;

	[Token(Token = "0x400015E")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private string excludeLayerName;

	[Token(Token = "0x400015F")]
	[FieldOffset(Offset = "0x30")]
	private int excludeLayer;

	[Token(Token = "0x4000160")]
	[FieldOffset(Offset = "0x38")]
	private CapsuleCollider fromCollider;

	[Token(Token = "0x600014A")]
	[Address(RVA = "0x1D8F6F4", Offset = "0x1D8E6F4", VA = "0x1D8F6F4")]
	[ContextMenu("Copy Unity CapsuleColliders To Magica2 Colliders in Chilren")]
	public void CopyMagicaColliderInChildren()
	{
	}

	[Token(Token = "0x600014B")]
	[Address(RVA = "0x1D8FAFC", Offset = "0x1D8EAFC", VA = "0x1D8FAFC")]
	[ContextMenu("Delete Magica Colliders in Chilren")]
	public void DeleteMagicaClothColliderInChildren()
	{
	}

	[Token(Token = "0x600014C")]
	[Address(RVA = "0x1D8FA1C", Offset = "0x1D8EA1C", VA = "0x1D8FA1C")]
	private List<GameObject> GetAll(GameObject[] parents)
	{
		return null;
	}

	[Token(Token = "0x600014D")]
	[Address(RVA = "0x1D8FCC8", Offset = "0x1D8ECC8", VA = "0x1D8FCC8")]
	private void GetChildren(GameObject obj, ref List<GameObject> allChildren)
	{
	}

	[Token(Token = "0x600014E")]
	[Address(RVA = "0x1D900C4", Offset = "0x1D8F0C4", VA = "0x1D900C4")]
	public ExtraColliderSetterToHand()
	{
	}
}
