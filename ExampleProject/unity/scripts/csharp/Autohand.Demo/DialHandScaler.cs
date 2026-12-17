using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000184")]
public class DialHandScaler : PhysicsGadgetHingeAngleReader
{
	[Token(Token = "0x4000A81")]
	[FieldOffset(Offset = "0x58")]
	public Hand hand;

	[Token(Token = "0x4000A82")]
	[FieldOffset(Offset = "0x60")]
	public Vector3 minScale;

	[Token(Token = "0x4000A83")]
	[FieldOffset(Offset = "0x6C")]
	public Vector3 maxScale;

	[Token(Token = "0x4000A84")]
	[FieldOffset(Offset = "0x78")]
	private float startReach;

	[Token(Token = "0x4000A85")]
	[FieldOffset(Offset = "0x7C")]
	private Vector3 startScale;

	[Token(Token = "0x4000A86")]
	[FieldOffset(Offset = "0x88")]
	private float[] fingersStartScale;

	[Token(Token = "0x4000A87")]
	[FieldOffset(Offset = "0x90")]
	private Vector3 lastHandScale;

	[Token(Token = "0x6000944")]
	[Address(RVA = "0x1E10F70", Offset = "0x1E0FF70", VA = "0x1E10F70")]
	protected new void Start()
	{
	}

	[Token(Token = "0x6000945")]
	[Address(RVA = "0x1E110A4", Offset = "0x1E100A4", VA = "0x1E110A4")]
	private void Update()
	{
	}

	[Token(Token = "0x6000946")]
	[Address(RVA = "0x1E11368", Offset = "0x1E10368", VA = "0x1E11368")]
	public DialHandScaler()
	{
	}
}
