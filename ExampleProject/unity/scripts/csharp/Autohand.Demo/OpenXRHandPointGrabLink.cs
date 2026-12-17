using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Autohand.Demo;

[Token(Token = "0x2000162")]
public class OpenXRHandPointGrabLink : MonoBehaviour
{
	[Token(Token = "0x40009D4")]
	[FieldOffset(Offset = "0x20")]
	public HandDistanceGrabber pointGrab;

	[Token(Token = "0x40009D5")]
	[FieldOffset(Offset = "0x28")]
	public InputActionProperty pointAction;

	[Token(Token = "0x40009D6")]
	[FieldOffset(Offset = "0x40")]
	public InputActionProperty stopPointAction;

	[Token(Token = "0x40009D7")]
	[FieldOffset(Offset = "0x58")]
	public InputActionProperty selectAction;

	[Token(Token = "0x40009D8")]
	[FieldOffset(Offset = "0x70")]
	public InputActionProperty stopSelectAction;

	[Token(Token = "0x60008BE")]
	[Address(RVA = "0x1E09630", Offset = "0x1E08630", VA = "0x1E09630")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60008BF")]
	[Address(RVA = "0x1E098D8", Offset = "0x1E088D8", VA = "0x1E098D8")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60008C0")]
	[Address(RVA = "0x1E09AE0", Offset = "0x1E08AE0", VA = "0x1E09AE0")]
	private void OnPoint(InputAction.CallbackContext e)
	{
	}

	[Token(Token = "0x60008C1")]
	[Address(RVA = "0x1E09B00", Offset = "0x1E08B00", VA = "0x1E09B00")]
	private void OnStopPoint(InputAction.CallbackContext e)
	{
	}

	[Token(Token = "0x60008C2")]
	[Address(RVA = "0x1E09B20", Offset = "0x1E08B20", VA = "0x1E09B20")]
	private void OnSelect(InputAction.CallbackContext e)
	{
	}

	[Token(Token = "0x60008C3")]
	[Address(RVA = "0x1E09B40", Offset = "0x1E08B40", VA = "0x1E09B40")]
	private void OnDeselect(InputAction.CallbackContext e)
	{
	}

	[Token(Token = "0x60008C4")]
	[Address(RVA = "0x1E09B60", Offset = "0x1E08B60", VA = "0x1E09B60")]
	public OpenXRHandPointGrabLink()
	{
	}
}
