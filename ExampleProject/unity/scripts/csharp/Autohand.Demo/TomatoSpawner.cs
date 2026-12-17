using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000181")]
public class TomatoSpawner : MonoBehaviour
{
	[Token(Token = "0x4000A79")]
	[FieldOffset(Offset = "0x20")]
	public GameObject[] tomatoes;

	[Token(Token = "0x4000A7A")]
	[FieldOffset(Offset = "0x28")]
	private List<GameObject> copies;

	[Token(Token = "0x6000938")]
	[Address(RVA = "0x1E0FEE8", Offset = "0x1E0EEE8", VA = "0x1E0FEE8")]
	private void Start()
	{
	}

	[Token(Token = "0x6000939")]
	[Address(RVA = "0x1E10154", Offset = "0x1E0F154", VA = "0x1E10154")]
	public void SpawnTomato()
	{
	}

	[Token(Token = "0x600093A")]
	[Address(RVA = "0x1E102EC", Offset = "0x1E0F2EC", VA = "0x1E102EC")]
	public TomatoSpawner()
	{
	}
}
