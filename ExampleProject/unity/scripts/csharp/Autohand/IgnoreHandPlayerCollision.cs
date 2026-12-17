using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x2000138")]
public class IgnoreHandPlayerCollision : MonoBehaviour
{
	[Token(Token = "0x40008CC")]
	[FieldOffset(Offset = "0x20")]
	public List<Collider> colliders;

	[Token(Token = "0x60007D7")]
	[Address(RVA = "0x1DFBF6C", Offset = "0x1DFAF6C", VA = "0x1DFBF6C")]
	private void Start()
	{
	}

	[Token(Token = "0x60007D8")]
	[Address(RVA = "0x1DFBF70", Offset = "0x1DFAF70", VA = "0x1DFBF70")]
	public void ActivateIgnoreCollision()
	{
	}

	[Token(Token = "0x60007D9")]
	[Address(RVA = "0x1DFC0D0", Offset = "0x1DFB0D0", VA = "0x1DFC0D0")]
	public void DeactivateIgnoreCollision()
	{
	}

	[Token(Token = "0x60007DA")]
	[Address(RVA = "0x1DFC230", Offset = "0x1DFB230", VA = "0x1DFC230")]
	public IgnoreHandPlayerCollision()
	{
	}
}
