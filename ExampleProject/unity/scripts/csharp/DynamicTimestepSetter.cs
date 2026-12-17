using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000078")]
public class DynamicTimestepSetter : MonoBehaviour
{
	[Token(Token = "0x2000079")]
	[CompilerGenerated]
	private sealed class _003CSlowUpdate_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40002D8")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40002D9")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40002DA")]
		[FieldOffset(Offset = "0x20")]
		public DynamicTimestepSetter _003C_003E4__this;

		[Token(Token = "0x1700005B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60002C0")]
			[Address(RVA = "0x1DA0E98", Offset = "0x1D9FE98", VA = "0x1DA0E98", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700005C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60002C2")]
			[Address(RVA = "0x1DA0ED8", Offset = "0x1D9FED8", VA = "0x1DA0ED8", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60002BD")]
		[Address(RVA = "0x1DA0C5C", Offset = "0x1D9FC5C", VA = "0x1DA0C5C")]
		[DebuggerHidden]
		public _003CSlowUpdate_003Ed__7(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60002BE")]
		[Address(RVA = "0x1DA0D50", Offset = "0x1D9FD50", VA = "0x1DA0D50", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60002BF")]
		[Address(RVA = "0x1DA0D54", Offset = "0x1D9FD54", VA = "0x1DA0D54", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60002C1")]
		[Address(RVA = "0x1DA0EA0", Offset = "0x1D9FEA0", VA = "0x1DA0EA0", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x40002D3")]
	[FieldOffset(Offset = "0x20")]
	public float slowestTimestep;

	[Token(Token = "0x40002D4")]
	[FieldOffset(Offset = "0x24")]
	public float fastestTimestep;

	[Token(Token = "0x40002D5")]
	[FieldOffset(Offset = "0x28")]
	private float[] deltaTimeList;

	[Token(Token = "0x40002D6")]
	[FieldOffset(Offset = "0x30")]
	private Coroutine slowUpdateRounte;

	[Token(Token = "0x40002D7")]
	[FieldOffset(Offset = "0x38")]
	private int id;

	[Token(Token = "0x60002B8")]
	[Address(RVA = "0x1DA0B30", Offset = "0x1D9FB30", VA = "0x1DA0B30")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60002B9")]
	[Address(RVA = "0x1DA0C48", Offset = "0x1D9FC48", VA = "0x1DA0C48")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60002BA")]
	[Address(RVA = "0x1DA0BDC", Offset = "0x1D9FBDC", VA = "0x1DA0BDC")]
	[IteratorStateMachine(typeof(_003CSlowUpdate_003Ed__7))]
	private IEnumerator SlowUpdate()
	{
		return null;
	}

	[Token(Token = "0x60002BB")]
	[Address(RVA = "0x1DA0C84", Offset = "0x1D9FC84", VA = "0x1DA0C84")]
	public float AverageDelta()
	{
		return default;
	}

	[Token(Token = "0x60002BC")]
	[Address(RVA = "0x1DA0CE0", Offset = "0x1D9FCE0", VA = "0x1DA0CE0")]
	public DynamicTimestepSetter()
	{
	}
}
