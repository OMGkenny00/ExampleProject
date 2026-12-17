using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Autohand.Demo;

[Token(Token = "0x2000164")]
public class OpenXRTeleporterLink : MonoBehaviour
{
	[Token(Token = "0x40009E7")]
	[FieldOffset(Offset = "0x20")]
	public Teleporter hand;

	[Token(Token = "0x40009E8")]
	[FieldOffset(Offset = "0x28")]
	public InputActionProperty startTeleportAction;

	[Token(Token = "0x40009E9")]
	[FieldOffset(Offset = "0x40")]
	public InputActionProperty finishTeleportAction;

	[Token(Token = "0x40009EA")]
	[FieldOffset(Offset = "0x58")]
	private bool teleporting;

	[Token(Token = "0x60008CB")]
	[Address(RVA = "0x1E0A544", Offset = "0x1E09544", VA = "0x1E0A544")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60008CC")]
	[Address(RVA = "0x1E0A6C4", Offset = "0x1E096C4", VA = "0x1E0A6C4")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60008CD")]
	[Address(RVA = "0x1E0A7F4", Offset = "0x1E097F4", VA = "0x1E0A7F4")]
	private void StartTeleportAction(InputAction.CallbackContext a)
	{
	}

	[Token(Token = "0x60008CE")]
	[Address(RVA = "0x1E0A83C", Offset = "0x1E0983C", VA = "0x1E0A83C")]
	private void FinishTeleportAction(InputAction.CallbackContext a)
	{
	}

	[Token(Token = "0x60008CF")]
	[Address(RVA = "0x1E0A868", Offset = "0x1E09868", VA = "0x1E0A868")]
	public OpenXRTeleporterLink()
	{
	}
}
