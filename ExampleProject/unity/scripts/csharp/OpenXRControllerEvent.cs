using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[Token(Token = "0x2000069")]
public class OpenXRControllerEvent : MonoBehaviour
{
	[Token(Token = "0x40002AD")]
	[FieldOffset(Offset = "0x20")]
	public InputActionProperty action;

	[Token(Token = "0x40002AE")]
	[FieldOffset(Offset = "0x38")]
	public UnityEvent inputEvent;

	[Token(Token = "0x6000286")]
	[Address(RVA = "0x1D9E408", Offset = "0x1D9D408", VA = "0x1D9E408")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000287")]
	[Address(RVA = "0x1D9E4C4", Offset = "0x1D9D4C4", VA = "0x1D9E4C4")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000288")]
	[Address(RVA = "0x1D9E564", Offset = "0x1D9D564", VA = "0x1D9E564")]
	public OpenXRControllerEvent()
	{
	}
}
