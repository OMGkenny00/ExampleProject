using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x2000104")]
public class HandClippingGuard : MonoBehaviour
{
	[Token(Token = "0x2000105")]
	[CompilerGenerated]
	private sealed class _003CGuard_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000717")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000718")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000719")]
		[FieldOffset(Offset = "0x20")]
		public Hand hand;

		[Token(Token = "0x400071A")]
		[FieldOffset(Offset = "0x28")]
		public HandClippingGuard _003C_003E4__this;

		[Token(Token = "0x17000097")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600064F")]
			[Address(RVA = "0x1DDDB58", Offset = "0x1DDCB58", VA = "0x1DDDB58", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000098")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000651")]
			[Address(RVA = "0x1DDDB98", Offset = "0x1DDCB98", VA = "0x1DDDB98", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600064C")]
		[Address(RVA = "0x1DDD880", Offset = "0x1DDC880", VA = "0x1DDD880")]
		[DebuggerHidden]
		public _003CGuard_003Ed__10(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600064D")]
		[Address(RVA = "0x1DDD8BC", Offset = "0x1DDC8BC", VA = "0x1DDD8BC", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600064E")]
		[Address(RVA = "0x1DDD8C0", Offset = "0x1DDC8C0", VA = "0x1DDD8C0", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000650")]
		[Address(RVA = "0x1DDDB60", Offset = "0x1DDCB60", VA = "0x1DDDB60", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4000710")]
	[FieldOffset(Offset = "0x20")]
	public Hand hand;

	[Token(Token = "0x4000711")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("This should be a sphere collider that covers the hand (similar, but seperate from the recommended trigger sphere collider)")]
	public SphereCollider collisionGuard;

	[Token(Token = "0x4000712")]
	[FieldOffset(Offset = "0x30")]
	public Transform body;

	[Token(Token = "0x4000713")]
	[FieldOffset(Offset = "0x38")]
	public float guardTime;

	[Token(Token = "0x4000714")]
	[FieldOffset(Offset = "0x3C")]
	private Vector3 grabPoint;

	[Token(Token = "0x4000715")]
	[FieldOffset(Offset = "0x48")]
	private bool runProtection;

	[Token(Token = "0x4000716")]
	[FieldOffset(Offset = "0x50")]
	private Coroutine guardRoutine;

	[Token(Token = "0x6000647")]
	[Address(RVA = "0x1DDD5B0", Offset = "0x1DDC5B0", VA = "0x1DDD5B0")]
	private void Start()
	{
	}

	[Token(Token = "0x6000648")]
	[Address(RVA = "0x1DDD694", Offset = "0x1DDC694", VA = "0x1DDD694")]
	private void BeforeGrab(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x6000649")]
	[Address(RVA = "0x1DDD7B8", Offset = "0x1DDC7B8", VA = "0x1DDD7B8")]
	private void OnRelease(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x600064A")]
	[Address(RVA = "0x1DDD7F8", Offset = "0x1DDC7F8", VA = "0x1DDD7F8")]
	[IteratorStateMachine(typeof(_003CGuard_003Ed__10))]
	private IEnumerator Guard(Hand hand)
	{
		return null;
	}

	[Token(Token = "0x600064B")]
	[Address(RVA = "0x1DDD8A8", Offset = "0x1DDC8A8", VA = "0x1DDD8A8")]
	public HandClippingGuard()
	{
	}
}
