using Il2CppDummyDll;
using NaughtyAttributes;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000D4")]
public class HandTouchButton : MonoBehaviour
{
	[Token(Token = "0x4000548")]
	[FieldOffset(Offset = "0x20")]
	[HideIf("startUnpress")]
	public bool startPress;

	[Token(Token = "0x4000549")]
	[FieldOffset(Offset = "0x21")]
	[HideIf("startPress")]
	public bool startUnpress;

	[Token(Token = "0x400054A")]
	[FieldOffset(Offset = "0x28")]
	public HandTouchEvent touchEvent;

	[Token(Token = "0x400054B")]
	[FieldOffset(Offset = "0x30")]
	public Transform button;

	[Token(Token = "0x400054C")]
	[FieldOffset(Offset = "0x38")]
	public Vector3 pressOffset;

	[Token(Token = "0x400054D")]
	[FieldOffset(Offset = "0x44")]
	public Color unpressColor;

	[Token(Token = "0x400054E")]
	[FieldOffset(Offset = "0x54")]
	public Color pressColor;

	[Token(Token = "0x400054F")]
	[FieldOffset(Offset = "0x64")]
	public bool toggle;

	[Token(Token = "0x4000550")]
	[FieldOffset(Offset = "0x68")]
	[Space]
	public UnityHandEvent OnPressed;

	[Token(Token = "0x4000551")]
	[FieldOffset(Offset = "0x70")]
	public UnityHandEvent OnUnpressed;

	[Token(Token = "0x4000552")]
	[FieldOffset(Offset = "0x78")]
	private bool pressed;

	[Token(Token = "0x600048C")]
	[Address(RVA = "0x1DBF4A8", Offset = "0x1DBE4A8", VA = "0x1DBF4A8")]
	private void Start()
	{
	}

	[Token(Token = "0x600048D")]
	[Address(RVA = "0x1DBF688", Offset = "0x1DBE688", VA = "0x1DBF688")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600048E")]
	[Address(RVA = "0x1DBF7E4", Offset = "0x1DBE7E4", VA = "0x1DBF7E4")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600048F")]
	[Address(RVA = "0x1DBF940", Offset = "0x1DBE940", VA = "0x1DBF940")]
	private void OnTouch(Hand hand)
	{
	}

	[Token(Token = "0x6000490")]
	[Address(RVA = "0x1DBF960", Offset = "0x1DBE960", VA = "0x1DBF960")]
	private void OnUntouch(Hand hand)
	{
	}

	[Token(Token = "0x6000491")]
	[Address(RVA = "0x1DBF4CC", Offset = "0x1DBE4CC", VA = "0x1DBF4CC")]
	private void PressButton(Hand hand)
	{
	}

	[Token(Token = "0x6000492")]
	[Address(RVA = "0x1DBF5AC", Offset = "0x1DBE5AC", VA = "0x1DBF5AC")]
	private void ReleaseButton(Hand hand)
	{
	}

	[Token(Token = "0x6000493")]
	[Address(RVA = "0x1DBF978", Offset = "0x1DBE978", VA = "0x1DBF978")]
	public HandTouchButton()
	{
	}
}
