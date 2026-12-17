using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x200016D")]
public class XRHandPointGrabLink : MonoBehaviour
{
	[Token(Token = "0x4000A1B")]
	[FieldOffset(Offset = "0x20")]
	public HandDistanceGrabber pointGrab;

	[Token(Token = "0x4000A1C")]
	[FieldOffset(Offset = "0x28")]
	public XRHandControllerLink link;

	[Token(Token = "0x4000A1D")]
	[FieldOffset(Offset = "0x30")]
	[Header("Input")]
	public CommonButton pointInput;

	[Token(Token = "0x4000A1E")]
	[FieldOffset(Offset = "0x34")]
	public CommonButton selectInput;

	[Token(Token = "0x4000A1F")]
	[FieldOffset(Offset = "0x38")]
	private bool pointing;

	[Token(Token = "0x4000A20")]
	[FieldOffset(Offset = "0x39")]
	private bool selecting;

	[Token(Token = "0x60008E6")]
	[Address(RVA = "0x1E0B71C", Offset = "0x1E0A71C", VA = "0x1E0B71C")]
	private void Update()
	{
	}

	[Token(Token = "0x60008E7")]
	[Address(RVA = "0x1E0B80C", Offset = "0x1E0A80C", VA = "0x1E0B80C")]
	public XRHandPointGrabLink()
	{
	}
}
