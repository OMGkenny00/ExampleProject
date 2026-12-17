using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace Autohand;

[Token(Token = "0x20000D5")]
public class PhysicsGadgetButton : PhysicsGadgetConfigurableLimitReader
{
	[Token(Token = "0x4000553")]
	[FieldOffset(Offset = "0x4C")]
	private bool pressed;

	[Token(Token = "0x4000554")]
	[FieldOffset(Offset = "0x50")]
	[Min(0.01f)]
	[Tooltip("The percentage (0-1) from the required value needed to call the event, if threshold is 0.1 OnPressed will be called at 0.9, and OnUnpressed at 0.1")]
	public float threshold;

	[Token(Token = "0x4000555")]
	[FieldOffset(Offset = "0x54")]
	public bool lockOnPressed;

	[Token(Token = "0x4000556")]
	[FieldOffset(Offset = "0x58")]
	[Space]
	public UnityEvent OnPressed;

	[Token(Token = "0x4000557")]
	[FieldOffset(Offset = "0x60")]
	public UnityEvent OnUnpressed;

	[Token(Token = "0x4000558")]
	[FieldOffset(Offset = "0x68")]
	private Vector3 startPos;

	[Token(Token = "0x4000559")]
	[FieldOffset(Offset = "0x74")]
	private Vector3 pressedPos;

	[Token(Token = "0x400055A")]
	[FieldOffset(Offset = "0x80")]
	private float pressedValue;

	[Token(Token = "0x6000494")]
	[Address(RVA = "0x1DBF994", Offset = "0x1DBE994", VA = "0x1DBF994")]
	protected new void Start()
	{
	}

	[Token(Token = "0x6000495")]
	[Address(RVA = "0x1DBFADC", Offset = "0x1DBEADC", VA = "0x1DBFADC")]
	protected void FixedUpdate()
	{
	}

	[Token(Token = "0x6000496")]
	[Address(RVA = "0x1DBFD38", Offset = "0x1DBED38", VA = "0x1DBFD38")]
	public void Pressed()
	{
	}

	[Token(Token = "0x6000497")]
	[Address(RVA = "0x1DBFD90", Offset = "0x1DBED90", VA = "0x1DBFD90")]
	public void Unpressed()
	{
	}

	[Token(Token = "0x6000498")]
	[Address(RVA = "0x1DBFDAC", Offset = "0x1DBEDAC", VA = "0x1DBFDAC")]
	public void Unlock()
	{
	}

	[Token(Token = "0x6000499")]
	[Address(RVA = "0x1DBFE08", Offset = "0x1DBEE08", VA = "0x1DBFE08")]
	public PhysicsGadgetButton()
	{
	}
}
