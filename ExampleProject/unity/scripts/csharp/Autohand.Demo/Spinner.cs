using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x200017E")]
public class Spinner : MonoBehaviour
{
	[Token(Token = "0x4000A78")]
	[FieldOffset(Offset = "0x20")]
	public Vector3 rotationSpeed;

	[Token(Token = "0x600092E")]
	[Address(RVA = "0x1E0FA04", Offset = "0x1E0EA04", VA = "0x1E0FA04")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x600092F")]
	[Address(RVA = "0x1E0FA64", Offset = "0x1E0EA64", VA = "0x1E0FA64")]
	private void Update()
	{
	}

	[Token(Token = "0x6000930")]
	[Address(RVA = "0x1E0FAC4", Offset = "0x1E0EAC4", VA = "0x1E0FAC4")]
	public Spinner()
	{
	}
}
