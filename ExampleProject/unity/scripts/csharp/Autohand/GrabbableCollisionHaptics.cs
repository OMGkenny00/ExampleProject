using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000E6")]
[RequireComponent(typeof(Grabbable))]
public class GrabbableCollisionHaptics : MonoBehaviour
{
	[Token(Token = "0x20000E7")]
	[CompilerGenerated]
	private sealed class _003CHapticPlayBuffer_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400060A")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400060B")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x400060C")]
		[FieldOffset(Offset = "0x20")]
		public GrabbableCollisionHaptics _003C_003E4__this;

		[Token(Token = "0x400060D")]
		[FieldOffset(Offset = "0x28")]
		public float time;

		[Token(Token = "0x1700007F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600052E")]
			[Address(RVA = "0x1DC87BC", Offset = "0x1DC77BC", VA = "0x1DC87BC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000080")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000530")]
			[Address(RVA = "0x1DC87FC", Offset = "0x1DC77FC", VA = "0x1DC87FC", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600052B")]
		[Address(RVA = "0x1DC8638", Offset = "0x1DC7638", VA = "0x1DC8638")]
		[DebuggerHidden]
		public _003CHapticPlayBuffer_003Ed__15(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600052C")]
		[Address(RVA = "0x1DC86EC", Offset = "0x1DC76EC", VA = "0x1DC86EC", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600052D")]
		[Address(RVA = "0x1DC86F0", Offset = "0x1DC76F0", VA = "0x1DC86F0", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600052F")]
		[Address(RVA = "0x1DC87C4", Offset = "0x1DC77C4", VA = "0x1DC87C4", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x20000E8")]
	[CompilerGenerated]
	private sealed class _003CPlayBuffer_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400060E")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400060F")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000610")]
		[FieldOffset(Offset = "0x20")]
		public GrabbableCollisionHaptics _003C_003E4__this;

		[Token(Token = "0x17000081")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000534")]
			[Address(RVA = "0x1DC88D4", Offset = "0x1DC78D4", VA = "0x1DC88D4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000082")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000536")]
			[Address(RVA = "0x1DC8914", Offset = "0x1DC7914", VA = "0x1DC8914", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000531")]
		[Address(RVA = "0x1DC8610", Offset = "0x1DC7610", VA = "0x1DC8610")]
		[DebuggerHidden]
		public _003CPlayBuffer_003Ed__14(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000532")]
		[Address(RVA = "0x1DC8804", Offset = "0x1DC7804", VA = "0x1DC8804", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000533")]
		[Address(RVA = "0x1DC8808", Offset = "0x1DC7808", VA = "0x1DC8808", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000535")]
		[Address(RVA = "0x1DC88DC", Offset = "0x1DC78DC", VA = "0x1DC88DC", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x40005FF")]
	[FieldOffset(Offset = "0x20")]
	[Tooltip("The layers that cause the sound to play")]
	public LayerMask collisionTriggers;

	[Token(Token = "0x4000600")]
	[FieldOffset(Offset = "0x24")]
	public float hapticAmp;

	[Token(Token = "0x4000601")]
	[FieldOffset(Offset = "0x28")]
	public float velocityAmp;

	[Token(Token = "0x4000602")]
	[FieldOffset(Offset = "0x2C")]
	public float repeatDelay;

	[Token(Token = "0x4000603")]
	[FieldOffset(Offset = "0x30")]
	public float maxDuration;

	[Token(Token = "0x4000604")]
	[FieldOffset(Offset = "0x38")]
	[Tooltip("Source to play sound from")]
	public AnimationCurve velocityAmpCurve;

	[Token(Token = "0x4000605")]
	[FieldOffset(Offset = "0x40")]
	[Tooltip("Source to play sound from")]
	public AnimationCurve velocityDurationCurve;

	[Token(Token = "0x4000606")]
	[FieldOffset(Offset = "0x48")]
	private Grabbable grab;

	[Token(Token = "0x4000607")]
	[FieldOffset(Offset = "0x50")]
	private Rigidbody body;

	[Token(Token = "0x4000608")]
	[FieldOffset(Offset = "0x58")]
	private bool canPlay;

	[Token(Token = "0x4000609")]
	[FieldOffset(Offset = "0x60")]
	private Coroutine playRoutine;

	[Token(Token = "0x6000525")]
	[Address(RVA = "0x1DC81F0", Offset = "0x1DC71F0", VA = "0x1DC81F0")]
	private void Start()
	{
	}

	[Token(Token = "0x6000526")]
	[Address(RVA = "0x1DC8318", Offset = "0x1DC7318", VA = "0x1DC8318")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000527")]
	[Address(RVA = "0x1DC832C", Offset = "0x1DC732C", VA = "0x1DC832C")]
	private void OnCollisionEnter(Collision collision)
	{
	}

	[Token(Token = "0x6000528")]
	[Address(RVA = "0x1DC85A4", Offset = "0x1DC75A4", VA = "0x1DC85A4")]
	[IteratorStateMachine(typeof(_003CPlayBuffer_003Ed__14))]
	private IEnumerator PlayBuffer()
	{
		return null;
	}

	[Token(Token = "0x6000529")]
	[Address(RVA = "0x1DC829C", Offset = "0x1DC729C", VA = "0x1DC829C")]
	[IteratorStateMachine(typeof(_003CHapticPlayBuffer_003Ed__15))]
	private IEnumerator HapticPlayBuffer(float time)
	{
		return null;
	}

	[Token(Token = "0x600052A")]
	[Address(RVA = "0x1DC8660", Offset = "0x1DC7660", VA = "0x1DC8660")]
	public GrabbableCollisionHaptics()
	{
	}
}
