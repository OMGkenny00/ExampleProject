using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x2000113")]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/extras/hand-touch-trigger")]
public class HandTouchEvent : MonoBehaviour
{
	[Token(Token = "0x4000797")]
	[FieldOffset(Offset = "0x20")]
	[Header("For Solid Collision")]
	[Tooltip("Whether or not first hand to enter should take ownership and be the only one to call events")]
	public bool oneHanded;

	[Token(Token = "0x4000798")]
	[FieldOffset(Offset = "0x24")]
	public HandType handType;

	[Token(Token = "0x4000799")]
	[FieldOffset(Offset = "0x28")]
	[Header("Events")]
	public UnityHandEvent HandStartTouch;

	[Token(Token = "0x400079A")]
	[FieldOffset(Offset = "0x30")]
	public UnityHandEvent HandStopTouch;

	[Token(Token = "0x400079B")]
	[FieldOffset(Offset = "0x38")]
	public HandEvent HandStartTouchEvent;

	[Token(Token = "0x400079C")]
	[FieldOffset(Offset = "0x40")]
	public HandEvent HandStopTouchEvent;

	[Token(Token = "0x400079D")]
	[FieldOffset(Offset = "0x48")]
	private List<Hand> hands;

	[Token(Token = "0x60006BA")]
	[Address(RVA = "0x1DE5754", Offset = "0x1DE4754", VA = "0x1DE5754")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60006BB")]
	[Address(RVA = "0x1DE59F8", Offset = "0x1DE49F8", VA = "0x1DE59F8")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60006BC")]
	[Address(RVA = "0x1DE5B40", Offset = "0x1DE4B40", VA = "0x1DE5B40")]
	public void Touch(Hand hand)
	{
	}

	[Token(Token = "0x60006BD")]
	[Address(RVA = "0x1DE5C9C", Offset = "0x1DE4C9C", VA = "0x1DE5C9C")]
	public void Untouch(Hand hand)
	{
	}

	[Token(Token = "0x60006BE")]
	[Address(RVA = "0x1DE5DFC", Offset = "0x1DE4DFC", VA = "0x1DE5DFC")]
	public HandTouchEvent()
	{
	}
}
