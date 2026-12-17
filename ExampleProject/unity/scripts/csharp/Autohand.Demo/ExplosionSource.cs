using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000177")]
public class ExplosionSource : MonoBehaviour
{
	[Token(Token = "0x4000A5A")]
	[FieldOffset(Offset = "0x20")]
	public float radius;

	[Token(Token = "0x4000A5B")]
	[FieldOffset(Offset = "0x24")]
	public float force;

	[Token(Token = "0x6000913")]
	[Address(RVA = "0x1E0DD20", Offset = "0x1E0CD20", VA = "0x1E0DD20")]
	public void Explode(bool destroy)
	{
	}

	[Token(Token = "0x6000914")]
	[Address(RVA = "0x1E0DF0C", Offset = "0x1E0CF0C", VA = "0x1E0DF0C")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x6000915")]
	[Address(RVA = "0x1E0DF58", Offset = "0x1E0CF58", VA = "0x1E0DF58")]
	public ExplosionSource()
	{
	}
}
