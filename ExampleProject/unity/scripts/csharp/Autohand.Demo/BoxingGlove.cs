using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000173")]
public class BoxingGlove : MonoBehaviour
{
	[Token(Token = "0x4000A48")]
	[FieldOffset(Offset = "0x20")]
	public Rigidbody body;

	[Token(Token = "0x4000A49")]
	[FieldOffset(Offset = "0x28")]
	public float power;

	[Token(Token = "0x4000A4A")]
	[FieldOffset(Offset = "0x2C")]
	private float lastHitTime;

	[Token(Token = "0x4000A4B")]
	[FieldOffset(Offset = "0x30")]
	private float delay;

	[Token(Token = "0x6000905")]
	[Address(RVA = "0x1E0D10C", Offset = "0x1E0C10C", VA = "0x1E0D10C")]
	public void OnCollisionEnter(Collision collision)
	{
	}

	[Token(Token = "0x6000906")]
	[Address(RVA = "0x1E0D19C", Offset = "0x1E0C19C", VA = "0x1E0D19C")]
	public BoxingGlove()
	{
	}
}
