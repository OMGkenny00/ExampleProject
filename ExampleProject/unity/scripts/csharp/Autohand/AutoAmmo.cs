using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000C3")]
[RequireComponent(typeof(Grabbable))]
public class AutoAmmo : MonoBehaviour
{
	[Token(Token = "0x4000493")]
	[FieldOffset(Offset = "0x20")]
	public int currentAmmo;

	[Token(Token = "0x4000494")]
	[FieldOffset(Offset = "0x28")]
	public TextMeshPro ammoText;

	[Token(Token = "0x600043A")]
	[Address(RVA = "0x1DB71A4", Offset = "0x1DB61A4", VA = "0x1DB71A4")]
	private void Start()
	{
	}

	[Token(Token = "0x600043B")]
	[Address(RVA = "0x1DB7264", Offset = "0x1DB6264", VA = "0x1DB7264")]
	public bool RemoveAmmo()
	{
		return default;
	}

	[Token(Token = "0x600043C")]
	[Address(RVA = "0x1DB71AC", Offset = "0x1DB61AC", VA = "0x1DB71AC")]
	public void SetAmmo(int amount)
	{
	}

	[Token(Token = "0x600043D")]
	[Address(RVA = "0x1DB728C", Offset = "0x1DB628C", VA = "0x1DB728C")]
	public AutoAmmo()
	{
	}
}
