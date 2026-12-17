using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000188")]
public class WheelRotator : PhysicsGadgetHingeAngleReader
{
	[Token(Token = "0x4000A93")]
	[FieldOffset(Offset = "0x58")]
	public Transform move;

	[Token(Token = "0x4000A94")]
	[FieldOffset(Offset = "0x60")]
	public Vector3 angle;

	[Token(Token = "0x4000A95")]
	[FieldOffset(Offset = "0x6C")]
	public bool useLocal;

	[Token(Token = "0x600094E")]
	[Address(RVA = "0x1E11810", Offset = "0x1E10810", VA = "0x1E11810")]
	private void Update()
	{
	}

	[Token(Token = "0x600094F")]
	[Address(RVA = "0x1E11A3C", Offset = "0x1E10A3C", VA = "0x1E11A3C")]
	public WheelRotator()
	{
	}
}
