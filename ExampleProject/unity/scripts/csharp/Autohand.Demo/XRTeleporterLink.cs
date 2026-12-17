using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.XR;

namespace Autohand.Demo;

[Token(Token = "0x200016F")]
public class XRTeleporterLink : MonoBehaviour
{
	[Token(Token = "0x4000A22")]
	[FieldOffset(Offset = "0x20")]
	public Teleporter hand;

	[Token(Token = "0x4000A23")]
	[FieldOffset(Offset = "0x28")]
	public XRNode role;

	[Token(Token = "0x4000A24")]
	[FieldOffset(Offset = "0x2C")]
	public CommonButton button;

	[Token(Token = "0x4000A25")]
	[FieldOffset(Offset = "0x30")]
	private bool teleporting;

	[Token(Token = "0x4000A26")]
	[FieldOffset(Offset = "0x38")]
	private InputDevice device;

	[Token(Token = "0x4000A27")]
	[FieldOffset(Offset = "0x48")]
	private List<InputDevice> devices;

	[Token(Token = "0x60008EA")]
	[Address(RVA = "0x1E0B940", Offset = "0x1E0A940", VA = "0x1E0B940")]
	private void Start()
	{
	}

	[Token(Token = "0x60008EB")]
	[Address(RVA = "0x1E0B9BC", Offset = "0x1E0A9BC", VA = "0x1E0B9BC")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x60008EC")]
	[Address(RVA = "0x1E0BAC8", Offset = "0x1E0AAC8", VA = "0x1E0BAC8")]
	public XRTeleporterLink()
	{
	}
}
