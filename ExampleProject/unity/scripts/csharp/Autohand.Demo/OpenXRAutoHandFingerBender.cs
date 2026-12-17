using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Autohand.Demo;

[Token(Token = "0x200015F")]
public class OpenXRAutoHandFingerBender : MonoBehaviour
{
	[Token(Token = "0x40009C3")]
	[FieldOffset(Offset = "0x20")]
	public Hand hand;

	[Token(Token = "0x40009C4")]
	[FieldOffset(Offset = "0x28")]
	public InputActionProperty bendAction;

	[Token(Token = "0x40009C5")]
	[FieldOffset(Offset = "0x40")]
	public InputActionProperty unbendAction;

	[Token(Token = "0x40009C6")]
	[FieldOffset(Offset = "0x58")]
	[HideInInspector]
	public float[] bendOffsets;

	[Token(Token = "0x40009C7")]
	[FieldOffset(Offset = "0x60")]
	private bool pressed;

	[Token(Token = "0x60008A8")]
	[Address(RVA = "0x1E08490", Offset = "0x1E07490", VA = "0x1E08490")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60008A9")]
	[Address(RVA = "0x1E08610", Offset = "0x1E07610", VA = "0x1E08610")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60008AA")]
	[Address(RVA = "0x1E08740", Offset = "0x1E07740", VA = "0x1E08740")]
	private void BendAction(InputAction.CallbackContext a)
	{
	}

	[Token(Token = "0x60008AB")]
	[Address(RVA = "0x1E087D0", Offset = "0x1E077D0", VA = "0x1E087D0")]
	private void UnbendAction(InputAction.CallbackContext a)
	{
	}

	[Token(Token = "0x60008AC")]
	[Address(RVA = "0x1E0885C", Offset = "0x1E0785C", VA = "0x1E0885C")]
	public OpenXRAutoHandFingerBender()
	{
	}
}
