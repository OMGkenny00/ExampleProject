using Il2CppDummyDll;
using UnityEngine;

namespace RASCAL;

[Token(Token = "0x20000B7")]
public class Sticky : MonoBehaviour
{
	[Token(Token = "0x4000443")]
	[FieldOffset(Offset = "0x20")]
	private bool stuck;

	[Token(Token = "0x6000404")]
	[Address(RVA = "0x1DB3E58", Offset = "0x1DB2E58", VA = "0x1DB3E58")]
	private void OnCollisionEnter(Collision collision)
	{
	}

	[Token(Token = "0x6000405")]
	[Address(RVA = "0x1DB3FD8", Offset = "0x1DB2FD8", VA = "0x1DB3FD8")]
	public Sticky()
	{
	}
}
