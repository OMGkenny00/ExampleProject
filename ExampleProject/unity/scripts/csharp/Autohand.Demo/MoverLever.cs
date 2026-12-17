using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000186")]
public class MoverLever : PhysicsGadgetHingeAngleReader
{
	[Token(Token = "0x4000A8A")]
	[FieldOffset(Offset = "0x58")]
	public Transform move;

	[Token(Token = "0x4000A8B")]
	[FieldOffset(Offset = "0x60")]
	public Vector3 axis;

	[Token(Token = "0x4000A8C")]
	[FieldOffset(Offset = "0x6C")]
	public float speed;

	[Token(Token = "0x6000949")]
	[Address(RVA = "0x1E11424", Offset = "0x1E10424", VA = "0x1E11424")]
	private void Update()
	{
	}

	[Token(Token = "0x600094A")]
	[Address(RVA = "0x1E115E4", Offset = "0x1E105E4", VA = "0x1E115E4")]
	public MoverLever()
	{
	}
}
