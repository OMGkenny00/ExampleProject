using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000179")]
public class HandSwapper : MonoBehaviour
{
	[Token(Token = "0x4000A67")]
	[FieldOffset(Offset = "0x20")]
	public AutoHandPlayer player;

	[Token(Token = "0x4000A68")]
	[FieldOffset(Offset = "0x28")]
	public Hand fromHand;

	[Token(Token = "0x4000A69")]
	[FieldOffset(Offset = "0x30")]
	public Hand toHand;

	[Token(Token = "0x4000A6A")]
	[FieldOffset(Offset = "0x38")]
	public GameObject fromModel;

	[Token(Token = "0x4000A6B")]
	[FieldOffset(Offset = "0x40")]
	public GameObject toModel;

	[Token(Token = "0x4000A6C")]
	[FieldOffset(Offset = "0x48")]
	private bool swapped;

	[Token(Token = "0x6000921")]
	[Address(RVA = "0x1E0EF48", Offset = "0x1E0DF48", VA = "0x1E0EF48")]
	public void Swap()
	{
	}

	[Token(Token = "0x6000922")]
	[Address(RVA = "0x1E0F0DC", Offset = "0x1E0E0DC", VA = "0x1E0F0DC")]
	public HandSwapper()
	{
	}
}
