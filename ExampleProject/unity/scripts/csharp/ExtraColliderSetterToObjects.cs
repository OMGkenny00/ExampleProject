using System.Collections.Generic;
using Il2CppDummyDll;
using MagicaCloth2;
using UnityEngine;

[Token(Token = "0x200003C")]
public class ExtraColliderSetterToObjects : MonoBehaviour
{
	[Token(Token = "0x4000161")]
	[FieldOffset(Offset = "0x20")]
	private bool initialized;

	[Token(Token = "0x4000162")]
	[FieldOffset(Offset = "0x28")]
	private GameObject[] hands;

	[Token(Token = "0x4000163")]
	[FieldOffset(Offset = "0x30")]
	private MagicaCloth[] toMagicas;

	[Token(Token = "0x600014F")]
	[Address(RVA = "0x1D900CC", Offset = "0x1D8F0CC", VA = "0x1D900CC")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000150")]
	[Address(RVA = "0x1D901BC", Offset = "0x1D8F1BC", VA = "0x1D901BC")]
	private void SetMagicaColliders()
	{
	}

	[Token(Token = "0x6000151")]
	[Address(RVA = "0x1D905EC", Offset = "0x1D8F5EC", VA = "0x1D905EC")]
	[ContextMenu("Set Magica Colliders To MagicaCloth")]
	public void SetHandMagicaColliders()
	{
	}

	[Token(Token = "0x6000152")]
	[Address(RVA = "0x1D9051C", Offset = "0x1D8F51C", VA = "0x1D9051C")]
	private List<GameObject> GetAll(GameObject[] parents)
	{
		return null;
	}

	[Token(Token = "0x6000153")]
	[Address(RVA = "0x1D90940", Offset = "0x1D8F940", VA = "0x1D90940")]
	private void GetChildren(GameObject obj, ref List<GameObject> allChildren)
	{
	}

	[Token(Token = "0x6000154")]
	[Address(RVA = "0x1D90D08", Offset = "0x1D8FD08", VA = "0x1D90D08")]
	public ExtraColliderSetterToObjects()
	{
	}
}
