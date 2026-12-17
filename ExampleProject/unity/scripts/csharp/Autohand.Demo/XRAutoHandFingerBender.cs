using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000166")]
public class XRAutoHandFingerBender : MonoBehaviour
{
	[Token(Token = "0x40009EF")]
	[FieldOffset(Offset = "0x20")]
	public XRHandControllerLink controller;

	[Token(Token = "0x40009F0")]
	[FieldOffset(Offset = "0x28")]
	public CommonButton button;

	[Token(Token = "0x40009F1")]
	[FieldOffset(Offset = "0x30")]
	[HideInInspector]
	public float[] bendOffsets;

	[Token(Token = "0x40009F2")]
	[FieldOffset(Offset = "0x38")]
	private bool pressed;

	[Token(Token = "0x60008D3")]
	[Address(RVA = "0x1E0AAA8", Offset = "0x1E09AA8", VA = "0x1E0AAA8")]
	private void Update()
	{
	}

	[Token(Token = "0x60008D4")]
	[Address(RVA = "0x1E0AC54", Offset = "0x1E09C54", VA = "0x1E0AC54")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x60008D5")]
	[Address(RVA = "0x1E0AD84", Offset = "0x1E09D84", VA = "0x1E0AD84")]
	public XRAutoHandFingerBender()
	{
	}
}
