using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000152")]
public class OVRAutoHandFingerBender : MonoBehaviour
{
	[Token(Token = "0x400096F")]
	[FieldOffset(Offset = "0x20")]
	public OVRHandControllerLink controller;

	[Token(Token = "0x4000970")]
	[FieldOffset(Offset = "0x28")]
	public OVRInput.Touch touch;

	[Token(Token = "0x4000971")]
	[FieldOffset(Offset = "0x2C")]
	public OVRInput.Button button;

	[Token(Token = "0x4000972")]
	[FieldOffset(Offset = "0x30")]
	[HideInInspector]
	public float[] bendOffsets;

	[Token(Token = "0x4000973")]
	[FieldOffset(Offset = "0x38")]
	private bool pressed;

	[Token(Token = "0x6000883")]
	[Address(RVA = "0x1E06678", Offset = "0x1E05678", VA = "0x1E06678")]
	private void Update()
	{
	}

	[Token(Token = "0x6000884")]
	[Address(RVA = "0x1E067B4", Offset = "0x1E057B4", VA = "0x1E067B4")]
	private bool Pressed()
	{
		return default;
	}

	[Token(Token = "0x6000885")]
	[Address(RVA = "0x1E068CC", Offset = "0x1E058CC", VA = "0x1E068CC")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x6000886")]
	[Address(RVA = "0x1E069FC", Offset = "0x1E059FC", VA = "0x1E069FC")]
	public OVRAutoHandFingerBender()
	{
	}
}
