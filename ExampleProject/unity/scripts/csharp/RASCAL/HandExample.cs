using Il2CppDummyDll;
using UnityEngine;

namespace RASCAL;

[Token(Token = "0x20000AE")]
public class HandExample : MonoBehaviour
{
	[Token(Token = "0x400041D")]
	[FieldOffset(Offset = "0x20")]
	public GameObject ballSpawner;

	[Token(Token = "0x400041E")]
	[FieldOffset(Offset = "0x28")]
	public GameObject pSys;

	[Token(Token = "0x60003E3")]
	[Address(RVA = "0x1DB1E9C", Offset = "0x1DB0E9C", VA = "0x1DB1E9C")]
	public void SwitchToBalls()
	{
	}

	[Token(Token = "0x60003E4")]
	[Address(RVA = "0x1DB1ED4", Offset = "0x1DB0ED4", VA = "0x1DB1ED4")]
	public void SwitchToParticles()
	{
	}

	[Token(Token = "0x60003E5")]
	[Address(RVA = "0x1DB1F0C", Offset = "0x1DB0F0C", VA = "0x1DB1F0C")]
	public HandExample()
	{
	}
}
