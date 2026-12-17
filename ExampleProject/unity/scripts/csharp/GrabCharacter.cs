using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Autohand;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000056")]
public class GrabCharacter : MonoBehaviour
{
	[Token(Token = "0x2000057")]
	[CompilerGenerated]
	private sealed class _003CEnableHandCollidersIE_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400021B")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400021C")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x400021D")]
		[FieldOffset(Offset = "0x20")]
		public Hand hand;

		[Token(Token = "0x400021E")]
		[FieldOffset(Offset = "0x28")]
		public GrabCharacter _003C_003E4__this;

		[Token(Token = "0x17000045")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60001F8")]
			[Address(RVA = "0x1D98858", Offset = "0x1D97858", VA = "0x1D98858", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000046")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60001FA")]
			[Address(RVA = "0x1D98898", Offset = "0x1D97898", VA = "0x1D98898", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60001F5")]
		[Address(RVA = "0x1D98744", Offset = "0x1D97744", VA = "0x1D98744")]
		[DebuggerHidden]
		public _003CEnableHandCollidersIE_003Ed__20(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60001F6")]
		[Address(RVA = "0x1D98774", Offset = "0x1D97774", VA = "0x1D98774", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60001F7")]
		[Address(RVA = "0x1D98778", Offset = "0x1D97778", VA = "0x1D98778", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60001F9")]
		[Address(RVA = "0x1D98860", Offset = "0x1D97860", VA = "0x1D98860", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x2000058")]
	[CompilerGenerated]
	private sealed class _003CUpCapsulePos_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400021F")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000220")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000221")]
		[FieldOffset(Offset = "0x20")]
		public GrabCharacter _003C_003E4__this;

		[Token(Token = "0x4000222")]
		[FieldOffset(Offset = "0x28")]
		private float _003Ci_003E5__2;

		[Token(Token = "0x17000047")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60001FE")]
			[Address(RVA = "0x1D98A0C", Offset = "0x1D97A0C", VA = "0x1D98A0C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000048")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000200")]
			[Address(RVA = "0x1D98A4C", Offset = "0x1D97A4C", VA = "0x1D98A4C", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60001FB")]
		[Address(RVA = "0x1D985D0", Offset = "0x1D975D0", VA = "0x1D985D0")]
		[DebuggerHidden]
		public _003CUpCapsulePos_003Ed__16(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60001FC")]
		[Address(RVA = "0x1D988A0", Offset = "0x1D978A0", VA = "0x1D988A0", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60001FD")]
		[Address(RVA = "0x1D988A4", Offset = "0x1D978A4", VA = "0x1D988A4", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60001FF")]
		[Address(RVA = "0x1D98A14", Offset = "0x1D97A14", VA = "0x1D98A14", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x400020E")]
	[FieldOffset(Offset = "0x20")]
	private Transform charaT;

	[Token(Token = "0x400020F")]
	[FieldOffset(Offset = "0x28")]
	private Transform charaHip;

	[Token(Token = "0x4000210")]
	[FieldOffset(Offset = "0x30")]
	internal bool isActive;

	[Token(Token = "0x4000211")]
	[FieldOffset(Offset = "0x31")]
	internal bool isStartFrame;

	[Token(Token = "0x4000212")]
	[FieldOffset(Offset = "0x32")]
	internal bool isChangingMotion;

	[Token(Token = "0x4000213")]
	[FieldOffset(Offset = "0x33")]
	private bool isGoingup;

	[Token(Token = "0x4000214")]
	[FieldOffset(Offset = "0x38")]
	private Transform floor;

	[Token(Token = "0x4000215")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private float yOffset;

	[Token(Token = "0x4000216")]
	[FieldOffset(Offset = "0x44")]
	private bool lHandGrabbing;

	[Token(Token = "0x4000217")]
	[FieldOffset(Offset = "0x45")]
	private bool rHandGrabbing;

	[Token(Token = "0x4000218")]
	[FieldOffset(Offset = "0x48")]
	private CapsuleCollider col;

	[Token(Token = "0x4000219")]
	[FieldOffset(Offset = "0x50")]
	private Rigidbody rig;

	[Token(Token = "0x400021A")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private bool dbgActivate;

	[Token(Token = "0x60001EC")]
	[Address(RVA = "0x1D97E18", Offset = "0x1D96E18", VA = "0x1D97E18")]
	private bool IsGrabbed()
	{
		return default;
	}

	[Token(Token = "0x60001ED")]
	[Address(RVA = "0x1D97E38", Offset = "0x1D96E38", VA = "0x1D97E38")]
	private void Start()
	{
	}

	[Token(Token = "0x60001EE")]
	[Address(RVA = "0x1D98084", Offset = "0x1D97084", VA = "0x1D98084")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x60001EF")]
	[Address(RVA = "0x1D98564", Offset = "0x1D97564", VA = "0x1D98564")]
	[IteratorStateMachine(typeof(_003CUpCapsulePos_003Ed__16))]
	private IEnumerator UpCapsulePos()
	{
		return null;
	}

	[Token(Token = "0x60001F0")]
	[Address(RVA = "0x1D983C0", Offset = "0x1D973C0", VA = "0x1D983C0")]
	private void CharaToGrabCapsule()
	{
	}

	[Token(Token = "0x60001F1")]
	[Address(RVA = "0x1D985F8", Offset = "0x1D975F8", VA = "0x1D985F8")]
	private void OnGrab(Hand hand, Grabbable _)
	{
	}

	[Token(Token = "0x60001F2")]
	[Address(RVA = "0x1D98658", Offset = "0x1D97658", VA = "0x1D98658")]
	private void OnRelease(Hand hand, Grabbable _)
	{
	}

	[Token(Token = "0x60001F3")]
	[Address(RVA = "0x1D986BC", Offset = "0x1D976BC", VA = "0x1D986BC")]
	[IteratorStateMachine(typeof(_003CEnableHandCollidersIE_003Ed__20))]
	private IEnumerator EnableHandCollidersIE(Hand hand)
	{
		return null;
	}

	[Token(Token = "0x60001F4")]
	[Address(RVA = "0x1D9876C", Offset = "0x1D9776C", VA = "0x1D9876C")]
	public GrabCharacter()
	{
	}
}
