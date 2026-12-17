using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000008")]
public class HandTransformLoader : MonoBehaviour
{
	[Token(Token = "0x2000009")]
	[CompilerGenerated]
	private sealed class _003CSetInitialHandPos_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000054")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000055")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000056")]
		[FieldOffset(Offset = "0x20")]
		public HandTransformLoader _003C_003E4__this;

		[Token(Token = "0x17000004")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000033")]
			[Address(RVA = "0x1D824D0", Offset = "0x1D814D0", VA = "0x1D824D0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000005")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000035")]
			[Address(RVA = "0x1D82510", Offset = "0x1D81510", VA = "0x1D82510", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000030")]
		[Address(RVA = "0x1D823A0", Offset = "0x1D813A0", VA = "0x1D823A0")]
		[DebuggerHidden]
		public _003CSetInitialHandPos_003Ed__9(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000031")]
		[Address(RVA = "0x1D823D0", Offset = "0x1D813D0", VA = "0x1D823D0", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000032")]
		[Address(RVA = "0x1D823D4", Offset = "0x1D813D4", VA = "0x1D823D4", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000034")]
		[Address(RVA = "0x1D824D8", Offset = "0x1D814D8", VA = "0x1D824D8", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x400004C")]
	[FieldOffset(Offset = "0x20")]
	private bool initStarted;

	[Token(Token = "0x400004D")]
	[FieldOffset(Offset = "0x28")]
	private PlayerManager player;

	[Token(Token = "0x400004E")]
	[FieldOffset(Offset = "0x30")]
	private Transform rHandOffset;

	[Token(Token = "0x400004F")]
	[FieldOffset(Offset = "0x38")]
	private Transform lHandOffset;

	[Token(Token = "0x4000050")]
	[FieldOffset(Offset = "0x40")]
	internal Vector3 rStartPos;

	[Token(Token = "0x4000051")]
	[FieldOffset(Offset = "0x4C")]
	internal Vector3 lStartPos;

	[Token(Token = "0x4000052")]
	[FieldOffset(Offset = "0x58")]
	internal Vector3 rStartRot;

	[Token(Token = "0x4000053")]
	[FieldOffset(Offset = "0x64")]
	internal Vector3 lStartRot;

	[Token(Token = "0x600002C")]
	[Address(RVA = "0x1D8229C", Offset = "0x1D8129C", VA = "0x1D8229C")]
	internal void Init()
	{
	}

	[Token(Token = "0x600002D")]
	[Address(RVA = "0x1D82334", Offset = "0x1D81334", VA = "0x1D82334")]
	[IteratorStateMachine(typeof(_003CSetInitialHandPos_003Ed__9))]
	private IEnumerator SetInitialHandPos()
	{
		return null;
	}

	[Token(Token = "0x600002E")]
	[Address(RVA = "0x1D81E48", Offset = "0x1D80E48", VA = "0x1D81E48")]
	internal void ApplyAllFromSave()
	{
	}

	[Token(Token = "0x600002F")]
	[Address(RVA = "0x1D823C8", Offset = "0x1D813C8", VA = "0x1D823C8")]
	public HandTransformLoader()
	{
	}
}
