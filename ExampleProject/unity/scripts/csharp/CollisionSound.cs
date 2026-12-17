using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000083")]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/extras/collision-sounds")]
public class CollisionSound : MonoBehaviour
{
	[Token(Token = "0x2000084")]
	[CompilerGenerated]
	private sealed class _003CSoundPlayBuffer_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40002FB")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40002FC")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40002FD")]
		[FieldOffset(Offset = "0x20")]
		public CollisionSound _003C_003E4__this;

		[Token(Token = "0x17000065")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000316")]
			[Address(RVA = "0x1DA383C", Offset = "0x1DA283C", VA = "0x1DA383C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000066")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000318")]
			[Address(RVA = "0x1DA387C", Offset = "0x1DA287C", VA = "0x1DA387C", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000313")]
		[Address(RVA = "0x1DA36AC", Offset = "0x1DA26AC", VA = "0x1DA36AC")]
		[DebuggerHidden]
		public _003CSoundPlayBuffer_003Ed__13(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000314")]
		[Address(RVA = "0x1DA376C", Offset = "0x1DA276C", VA = "0x1DA376C", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000315")]
		[Address(RVA = "0x1DA3770", Offset = "0x1DA2770", VA = "0x1DA3770", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000317")]
		[Address(RVA = "0x1DA3844", Offset = "0x1DA2844", VA = "0x1DA3844", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x2000085")]
	[CompilerGenerated]
	private sealed class _003CSoundPlayBuffer_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40002FE")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40002FF")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000300")]
		[FieldOffset(Offset = "0x20")]
		public CollisionSound _003C_003E4__this;

		[Token(Token = "0x4000301")]
		[FieldOffset(Offset = "0x28")]
		public float time;

		[Token(Token = "0x17000067")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600031C")]
			[Address(RVA = "0x1DA3954", Offset = "0x1DA2954", VA = "0x1DA3954", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000068")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600031E")]
			[Address(RVA = "0x1DA3994", Offset = "0x1DA2994", VA = "0x1DA3994", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000319")]
		[Address(RVA = "0x1DA36D4", Offset = "0x1DA26D4", VA = "0x1DA36D4")]
		[DebuggerHidden]
		public _003CSoundPlayBuffer_003Ed__14(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600031A")]
		[Address(RVA = "0x1DA3884", Offset = "0x1DA2884", VA = "0x1DA3884", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600031B")]
		[Address(RVA = "0x1DA3888", Offset = "0x1DA2888", VA = "0x1DA3888", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600031D")]
		[Address(RVA = "0x1DA395C", Offset = "0x1DA295C", VA = "0x1DA395C", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x40002F1")]
	[FieldOffset(Offset = "0x20")]
	[Tooltip("The layers that cause the sound to play")]
	public LayerMask collisionTriggers;

	[Token(Token = "0x40002F2")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("Source to play sound from")]
	public AudioSource source;

	[Token(Token = "0x40002F3")]
	[FieldOffset(Offset = "0x30")]
	[Tooltip("Source to play sound from")]
	public AudioClip clip;

	[Token(Token = "0x40002F4")]
	[FieldOffset(Offset = "0x38")]
	[Tooltip("Source to play sound from")]
	[Space]
	public AnimationCurve velocityVolumeCurve;

	[Token(Token = "0x40002F5")]
	[FieldOffset(Offset = "0x40")]
	public float volumeAmp;

	[Token(Token = "0x40002F6")]
	[FieldOffset(Offset = "0x44")]
	public float velocityAmp;

	[Token(Token = "0x40002F7")]
	[FieldOffset(Offset = "0x48")]
	public float soundRepeatDelay;

	[Token(Token = "0x40002F8")]
	[FieldOffset(Offset = "0x50")]
	private Rigidbody body;

	[Token(Token = "0x40002F9")]
	[FieldOffset(Offset = "0x58")]
	private bool canPlaySound;

	[Token(Token = "0x40002FA")]
	[FieldOffset(Offset = "0x60")]
	private Coroutine playSoundRoutine;

	[Token(Token = "0x600030D")]
	[Address(RVA = "0x1DA3208", Offset = "0x1DA2208", VA = "0x1DA3208")]
	private void Start()
	{
	}

	[Token(Token = "0x600030E")]
	[Address(RVA = "0x1DA32F8", Offset = "0x1DA22F8", VA = "0x1DA32F8")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600030F")]
	[Address(RVA = "0x1DA330C", Offset = "0x1DA230C", VA = "0x1DA330C")]
	private void OnCollisionEnter(Collision collision)
	{
	}

	[Token(Token = "0x6000310")]
	[Address(RVA = "0x1DA3640", Offset = "0x1DA2640", VA = "0x1DA3640")]
	[IteratorStateMachine(typeof(_003CSoundPlayBuffer_003Ed__13))]
	private IEnumerator SoundPlayBuffer()
	{
		return null;
	}

	[Token(Token = "0x6000311")]
	[Address(RVA = "0x1DA327C", Offset = "0x1DA227C", VA = "0x1DA327C")]
	[IteratorStateMachine(typeof(_003CSoundPlayBuffer_003Ed__14))]
	private IEnumerator SoundPlayBuffer(float time)
	{
		return null;
	}

	[Token(Token = "0x6000312")]
	[Address(RVA = "0x1DA36FC", Offset = "0x1DA26FC", VA = "0x1DA36FC")]
	public CollisionSound()
	{
	}
}
