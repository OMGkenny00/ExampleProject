using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000031")]
public class SceneWallColliderSetter : MonoBehaviour
{
	[Token(Token = "0x2000032")]
	[CompilerGenerated]
	private sealed class _003CSetBoxSizeIE_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000131")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000132")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000133")]
		[FieldOffset(Offset = "0x20")]
		public SceneWallColliderSetter _003C_003E4__this;

		[Token(Token = "0x17000020")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60000F9")]
			[Address(RVA = "0x1D8AAC8", Offset = "0x1D89AC8", VA = "0x1D8AAC8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000021")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60000FB")]
			[Address(RVA = "0x1D8AB08", Offset = "0x1D89B08", VA = "0x1D8AB08", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60000F6")]
		[Address(RVA = "0x1D8A968", Offset = "0x1D89968", VA = "0x1D8A968")]
		[DebuggerHidden]
		public _003CSetBoxSizeIE_003Ed__2(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60000F7")]
		[Address(RVA = "0x1D8A998", Offset = "0x1D89998", VA = "0x1D8A998", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60000F8")]
		[Address(RVA = "0x1D8A99C", Offset = "0x1D8999C", VA = "0x1D8A99C", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60000FA")]
		[Address(RVA = "0x1D8AAD0", Offset = "0x1D89AD0", VA = "0x1D8AAD0", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4000130")]
	[FieldOffset(Offset = "0x20")]
	private BoxCollider col;

	[Token(Token = "0x60000F3")]
	[Address(RVA = "0x1D8A88C", Offset = "0x1D8988C", VA = "0x1D8A88C")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60000F4")]
	[Address(RVA = "0x1D8A8FC", Offset = "0x1D898FC", VA = "0x1D8A8FC")]
	[IteratorStateMachine(typeof(_003CSetBoxSizeIE_003Ed__2))]
	private IEnumerator SetBoxSizeIE()
	{
		return null;
	}

	[Token(Token = "0x60000F5")]
	[Address(RVA = "0x1D8A990", Offset = "0x1D89990", VA = "0x1D8A990")]
	public SceneWallColliderSetter()
	{
	}
}
