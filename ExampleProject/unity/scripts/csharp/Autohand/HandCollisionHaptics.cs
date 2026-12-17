using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x2000106")]
[RequireComponent(typeof(Hand))]
public class HandCollisionHaptics : MonoBehaviour
{
	[Token(Token = "0x2000107")]
	[CompilerGenerated]
	private sealed class _003CHapticPlayBuffer_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000726")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000727")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000728")]
		[FieldOffset(Offset = "0x20")]
		public HandCollisionHaptics _003C_003E4__this;

		[Token(Token = "0x4000729")]
		[FieldOffset(Offset = "0x28")]
		public float time;

		[Token(Token = "0x17000099")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600065B")]
			[Address(RVA = "0x1DDE16C", Offset = "0x1DDD16C", VA = "0x1DDE16C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700009A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600065D")]
			[Address(RVA = "0x1DDE1AC", Offset = "0x1DDD1AC", VA = "0x1DDE1AC", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000658")]
		[Address(RVA = "0x1DDDFE8", Offset = "0x1DDCFE8", VA = "0x1DDDFE8")]
		[DebuggerHidden]
		public _003CHapticPlayBuffer_003Ed__15(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000659")]
		[Address(RVA = "0x1DDE09C", Offset = "0x1DDD09C", VA = "0x1DDE09C", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600065A")]
		[Address(RVA = "0x1DDE0A0", Offset = "0x1DDD0A0", VA = "0x1DDE0A0", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600065C")]
		[Address(RVA = "0x1DDE174", Offset = "0x1DDD174", VA = "0x1DDE174", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x2000108")]
	[CompilerGenerated]
	private sealed class _003CPlayBuffer_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400072A")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400072B")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x400072C")]
		[FieldOffset(Offset = "0x20")]
		public HandCollisionHaptics _003C_003E4__this;

		[Token(Token = "0x1700009B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000661")]
			[Address(RVA = "0x1DDE284", Offset = "0x1DDD284", VA = "0x1DDE284", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700009C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000663")]
			[Address(RVA = "0x1DDE2C4", Offset = "0x1DDD2C4", VA = "0x1DDE2C4", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600065E")]
		[Address(RVA = "0x1DDDFC0", Offset = "0x1DDCFC0", VA = "0x1DDDFC0")]
		[DebuggerHidden]
		public _003CPlayBuffer_003Ed__14(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600065F")]
		[Address(RVA = "0x1DDE1B4", Offset = "0x1DDD1B4", VA = "0x1DDE1B4", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000660")]
		[Address(RVA = "0x1DDE1B8", Offset = "0x1DDD1B8", VA = "0x1DDE1B8", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000662")]
		[Address(RVA = "0x1DDE28C", Offset = "0x1DDD28C", VA = "0x1DDE28C", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x400071B")]
	[FieldOffset(Offset = "0x20")]
	[Tooltip("The layers that cause the sound to play")]
	public LayerMask collisionTriggers;

	[Token(Token = "0x400071C")]
	[FieldOffset(Offset = "0x24")]
	public float hapticAmp;

	[Token(Token = "0x400071D")]
	[FieldOffset(Offset = "0x28")]
	public float velocityAmp;

	[Token(Token = "0x400071E")]
	[FieldOffset(Offset = "0x2C")]
	public float repeatDelay;

	[Token(Token = "0x400071F")]
	[FieldOffset(Offset = "0x30")]
	public float maxDuration;

	[Token(Token = "0x4000720")]
	[FieldOffset(Offset = "0x38")]
	[Tooltip("Source to play sound from")]
	public AnimationCurve velocityAmpCurve;

	[Token(Token = "0x4000721")]
	[FieldOffset(Offset = "0x40")]
	[Tooltip("Source to play sound from")]
	public AnimationCurve velocityDurationCurve;

	[Token(Token = "0x4000722")]
	[FieldOffset(Offset = "0x48")]
	private Hand hand;

	[Token(Token = "0x4000723")]
	[FieldOffset(Offset = "0x50")]
	private Rigidbody body;

	[Token(Token = "0x4000724")]
	[FieldOffset(Offset = "0x58")]
	private bool canPlay;

	[Token(Token = "0x4000725")]
	[FieldOffset(Offset = "0x60")]
	private Coroutine playRoutine;

	[Token(Token = "0x6000652")]
	[Address(RVA = "0x1DDDBA0", Offset = "0x1DDCBA0", VA = "0x1DDDBA0")]
	private void Start()
	{
	}

	[Token(Token = "0x6000653")]
	[Address(RVA = "0x1DDDCC8", Offset = "0x1DDCCC8", VA = "0x1DDDCC8")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000654")]
	[Address(RVA = "0x1DDDCDC", Offset = "0x1DDCCDC", VA = "0x1DDDCDC")]
	private void OnCollisionEnter(Collision collision)
	{
	}

	[Token(Token = "0x6000655")]
	[Address(RVA = "0x1DDDF54", Offset = "0x1DDCF54", VA = "0x1DDDF54")]
	[IteratorStateMachine(typeof(_003CPlayBuffer_003Ed__14))]
	private IEnumerator PlayBuffer()
	{
		return null;
	}

	[Token(Token = "0x6000656")]
	[Address(RVA = "0x1DDDC4C", Offset = "0x1DDCC4C", VA = "0x1DDDC4C")]
	[IteratorStateMachine(typeof(_003CHapticPlayBuffer_003Ed__15))]
	private IEnumerator HapticPlayBuffer(float time)
	{
		return null;
	}

	[Token(Token = "0x6000657")]
	[Address(RVA = "0x1DDE010", Offset = "0x1DDD010", VA = "0x1DDE010")]
	public HandCollisionHaptics()
	{
	}
}
