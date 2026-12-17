using System;
using Il2CppDummyDll;
using UnityEngine.Events;

namespace Autohand.Demo;

[Serializable]
[Token(Token = "0x2000158")]
public struct OVRControllerEventData
{
	[Token(Token = "0x40009A2")]
	[FieldOffset(Offset = "0x0")]
	public OVRInput.Controller controller;

	[Token(Token = "0x40009A3")]
	[FieldOffset(Offset = "0x4")]
	public OVRInput.Button button;

	[Token(Token = "0x40009A4")]
	[FieldOffset(Offset = "0x8")]
	public UnityEvent OnPress;

	[Token(Token = "0x40009A5")]
	[FieldOffset(Offset = "0x10")]
	public UnityEvent OnRelease;

	[Token(Token = "0x40009A6")]
	[FieldOffset(Offset = "0x18")]
	internal bool pressed;
}
