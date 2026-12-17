using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000070")]
public class PlatformMover : MonoBehaviour
{
	[Token(Token = "0x2000071")]
	[CompilerGenerated]
	private sealed class _003CMove_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40002C6")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40002C7")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40002C8")]
		[FieldOffset(Offset = "0x20")]
		public PlatformMover _003C_003E4__this;

		[Token(Token = "0x40002C9")]
		[FieldOffset(Offset = "0x28")]
		private float _003CtimePassed_003E5__2;

		[Token(Token = "0x17000059")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60002A6")]
			[Address(RVA = "0x1DA0390", Offset = "0x1D9F390", VA = "0x1DA0390", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700005A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60002A8")]
			[Address(RVA = "0x1DA03D0", Offset = "0x1D9F3D0", VA = "0x1DA03D0", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60002A3")]
		[Address(RVA = "0x1DA00F0", Offset = "0x1D9F0F0", VA = "0x1DA00F0")]
		[DebuggerHidden]
		public _003CMove_003Ed__4(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60002A4")]
		[Address(RVA = "0x1DA0128", Offset = "0x1D9F128", VA = "0x1DA0128", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60002A5")]
		[Address(RVA = "0x1DA012C", Offset = "0x1D9F12C", VA = "0x1DA012C", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60002A7")]
		[Address(RVA = "0x1DA0398", Offset = "0x1D9F398", VA = "0x1DA0398", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x40002C3")]
	[FieldOffset(Offset = "0x20")]
	public Vector3 toRange;

	[Token(Token = "0x40002C4")]
	[FieldOffset(Offset = "0x2C")]
	public float time;

	[Token(Token = "0x40002C5")]
	[FieldOffset(Offset = "0x30")]
	private Vector3 startPos;

	[Token(Token = "0x60002A0")]
	[Address(RVA = "0x1DA0040", Offset = "0x1D9F040", VA = "0x1DA0040")]
	private void Start()
	{
	}

	[Token(Token = "0x60002A1")]
	[Address(RVA = "0x1DA0084", Offset = "0x1D9F084", VA = "0x1DA0084")]
	[IteratorStateMachine(typeof(_003CMove_003Ed__4))]
	private IEnumerator Move()
	{
		return null;
	}

	[Token(Token = "0x60002A2")]
	[Address(RVA = "0x1DA0118", Offset = "0x1D9F118", VA = "0x1DA0118")]
	public PlatformMover()
	{
	}
}
