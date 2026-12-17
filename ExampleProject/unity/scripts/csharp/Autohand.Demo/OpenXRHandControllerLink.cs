using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Autohand.Demo;

[Token(Token = "0x2000160")]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/controller-input")]
public class OpenXRHandControllerLink : HandControllerLink
{
	[Token(Token = "0x40009C8")]
	[FieldOffset(Offset = "0x28")]
	public InputActionProperty grabAxis;

	[Token(Token = "0x40009C9")]
	[FieldOffset(Offset = "0x40")]
	public InputActionProperty squeezeAxis;

	[Token(Token = "0x40009CA")]
	[FieldOffset(Offset = "0x58")]
	public InputActionProperty grabAction;

	[Token(Token = "0x40009CB")]
	[FieldOffset(Offset = "0x70")]
	public InputActionProperty releaseAction;

	[Token(Token = "0x40009CC")]
	[FieldOffset(Offset = "0x88")]
	public InputActionProperty squeezeAction;

	[Token(Token = "0x40009CD")]
	[FieldOffset(Offset = "0xA0")]
	public InputActionProperty stopSqueezeAction;

	[Token(Token = "0x40009CE")]
	[FieldOffset(Offset = "0xB8")]
	public InputActionProperty hapticAction;

	[Token(Token = "0x40009CF")]
	[FieldOffset(Offset = "0xD0")]
	private bool squeezing;

	[Token(Token = "0x40009D0")]
	[FieldOffset(Offset = "0xD1")]
	private bool grabbing;

	[Token(Token = "0x60008AD")]
	[Address(RVA = "0x1E08864", Offset = "0x1E07864", VA = "0x1E08864")]
	private void Start()
	{
	}

	[Token(Token = "0x60008AE")]
	[Address(RVA = "0x1E088D8", Offset = "0x1E078D8", VA = "0x1E088D8")]
	public void OnEnable()
	{
	}

	[Token(Token = "0x60008AF")]
	[Address(RVA = "0x1E08CD8", Offset = "0x1E07CD8", VA = "0x1E08CD8")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60008B0")]
	[Address(RVA = "0x1E08EE0", Offset = "0x1E07EE0", VA = "0x1E08EE0")]
	private void Update()
	{
	}

	[Token(Token = "0x60008B1")]
	[Address(RVA = "0x1E08F78", Offset = "0x1E07F78", VA = "0x1E08F78")]
	private void Grab(InputAction.CallbackContext grab)
	{
	}

	[Token(Token = "0x60008B2")]
	[Address(RVA = "0x1E08FB4", Offset = "0x1E07FB4", VA = "0x1E08FB4")]
	private void Release(InputAction.CallbackContext grab)
	{
	}

	[Token(Token = "0x60008B3")]
	[Address(RVA = "0x1E08FEC", Offset = "0x1E07FEC", VA = "0x1E08FEC")]
	private void Squeeze(InputAction.CallbackContext grab)
	{
	}

	[Token(Token = "0x60008B4")]
	[Address(RVA = "0x1E09028", Offset = "0x1E08028", VA = "0x1E09028")]
	private void StopSqueeze(InputAction.CallbackContext grab)
	{
	}

	[Token(Token = "0x60008B5")]
	[Address(RVA = "0x1E09060", Offset = "0x1E08060", VA = "0x1E09060", Slot = "4")]
	public override void TryHapticImpulse(float duration, float amp, float freq = 10f)
	{
	}

	[Token(Token = "0x60008B6")]
	[Address(RVA = "0x1E09138", Offset = "0x1E08138", VA = "0x1E09138")]
	public OpenXRHandControllerLink()
	{
	}
}
