using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace Autohand.Demo;

[Token(Token = "0x2000167")]
public class XRControllerEvent : MonoBehaviour
{
	[Token(Token = "0x40009F3")]
	[FieldOffset(Offset = "0x20")]
	public XRHandControllerLink link;

	[Token(Token = "0x40009F4")]
	[FieldOffset(Offset = "0x28")]
	public CommonButton button;

	[Token(Token = "0x40009F5")]
	[FieldOffset(Offset = "0x30")]
	public UnityEvent Pressed;

	[Token(Token = "0x40009F6")]
	[FieldOffset(Offset = "0x38")]
	public UnityEvent Released;

	[Token(Token = "0x40009F7")]
	[FieldOffset(Offset = "0x40")]
	private bool pressed;

	[Token(Token = "0x60008D6")]
	[Address(RVA = "0x1E0AD8C", Offset = "0x1E09D8C", VA = "0x1E0AD8C")]
	private void Update()
	{
	}

	[Token(Token = "0x60008D7")]
	[Address(RVA = "0x1E0AE08", Offset = "0x1E09E08", VA = "0x1E0AE08")]
	public XRControllerEvent()
	{
	}
}
