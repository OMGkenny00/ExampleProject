using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x2000115")]
public class HandTriggerAreaEvents : MonoBehaviour
{
	[Token(Token = "0x400079E")]
	[FieldOffset(Offset = "0x20")]
	[Header("Trigger Events Settings")]
	[Tooltip("Whether or not first hand to enter should take ownership and be the only one to call events")]
	public bool oneHanded;

	[Token(Token = "0x400079F")]
	[FieldOffset(Offset = "0x24")]
	public HandType handType;

	[Token(Token = "0x40007A0")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("Whether or not to call the release event if exiting while grab event activated")]
	public bool exitTriggerRelease;

	[Token(Token = "0x40007A1")]
	[FieldOffset(Offset = "0x29")]
	[Tooltip("Whether or not to call the release event if exiting while grab event activated")]
	public bool exitTriggerUnsqueeze;

	[Token(Token = "0x40007A2")]
	[FieldOffset(Offset = "0x30")]
	[Header("Events")]
	public UnityHandEvent HandEnter;

	[Token(Token = "0x40007A3")]
	[FieldOffset(Offset = "0x38")]
	public UnityHandEvent HandExit;

	[Token(Token = "0x40007A4")]
	[FieldOffset(Offset = "0x40")]
	public UnityHandEvent HandGrab;

	[Token(Token = "0x40007A5")]
	[FieldOffset(Offset = "0x48")]
	public UnityHandEvent HandRelease;

	[Token(Token = "0x40007A6")]
	[FieldOffset(Offset = "0x50")]
	public UnityHandEvent HandSqueeze;

	[Token(Token = "0x40007A7")]
	[FieldOffset(Offset = "0x58")]
	public UnityHandEvent HandUnsqueeze;

	[Token(Token = "0x40007A8")]
	[FieldOffset(Offset = "0x60")]
	public HandEvent HandEnterEvent;

	[Token(Token = "0x40007A9")]
	[FieldOffset(Offset = "0x68")]
	public HandEvent HandExitEvent;

	[Token(Token = "0x40007AA")]
	[FieldOffset(Offset = "0x70")]
	public HandEvent HandGrabEvent;

	[Token(Token = "0x40007AB")]
	[FieldOffset(Offset = "0x78")]
	public HandEvent HandReleaseEvent;

	[Token(Token = "0x40007AC")]
	[FieldOffset(Offset = "0x80")]
	public HandEvent HandSqueezeEvent;

	[Token(Token = "0x40007AD")]
	[FieldOffset(Offset = "0x88")]
	public HandEvent HandUnsqueezeEvent;

	[Token(Token = "0x40007AE")]
	[FieldOffset(Offset = "0x90")]
	private List<Hand> hands;

	[Token(Token = "0x40007AF")]
	[FieldOffset(Offset = "0x98")]
	private bool grabbing;

	[Token(Token = "0x40007B0")]
	[FieldOffset(Offset = "0x99")]
	private bool squeezing;

	[Token(Token = "0x60006C7")]
	[Address(RVA = "0x1DE5FCC", Offset = "0x1DE4FCC", VA = "0x1DE5FCC", Slot = "4")]
	protected virtual void OnEnable()
	{
	}

	[Token(Token = "0x60006C8")]
	[Address(RVA = "0x1DE6368", Offset = "0x1DE5368", VA = "0x1DE6368", Slot = "5")]
	protected virtual void OnDisable()
	{
	}

	[Token(Token = "0x60006C9")]
	[Address(RVA = "0x1DE6720", Offset = "0x1DE5720", VA = "0x1DE6720", Slot = "6")]
	protected virtual void Update()
	{
	}

	[Token(Token = "0x60006CA")]
	[Address(RVA = "0x1DE689C", Offset = "0x1DE589C", VA = "0x1DE689C", Slot = "7")]
	public virtual void Enter(Hand hand)
	{
	}

	[Token(Token = "0x60006CB")]
	[Address(RVA = "0x1DE69F8", Offset = "0x1DE59F8", VA = "0x1DE69F8", Slot = "8")]
	public virtual void Exit(Hand hand)
	{
	}

	[Token(Token = "0x60006CC")]
	[Address(RVA = "0x1DE6C9C", Offset = "0x1DE5C9C", VA = "0x1DE6C9C", Slot = "9")]
	public virtual void Grab(Hand hand)
	{
	}

	[Token(Token = "0x60006CD")]
	[Address(RVA = "0x1DE6DB0", Offset = "0x1DE5DB0", VA = "0x1DE6DB0", Slot = "10")]
	public virtual void Release(Hand hand)
	{
	}

	[Token(Token = "0x60006CE")]
	[Address(RVA = "0x1DE6EC0", Offset = "0x1DE5EC0", VA = "0x1DE6EC0", Slot = "11")]
	public virtual void Squeeze(Hand hand)
	{
	}

	[Token(Token = "0x60006CF")]
	[Address(RVA = "0x1DE7004", Offset = "0x1DE6004", VA = "0x1DE7004", Slot = "12")]
	public virtual void Unsqueeze(Hand hand)
	{
	}

	[Token(Token = "0x60006D0")]
	[Address(RVA = "0x1DE7140", Offset = "0x1DE6140", VA = "0x1DE7140")]
	public HandTriggerAreaEvents()
	{
	}
}
