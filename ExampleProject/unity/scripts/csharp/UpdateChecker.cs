using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Networking;

[Token(Token = "0x2000028")]
public class UpdateChecker : MonoBehaviour
{
	[Token(Token = "0x2000029")]
	private struct JsonTop
	{
		[Token(Token = "0x4000114")]
		[FieldOffset(Offset = "0x0")]
		public string range;

		[Token(Token = "0x4000115")]
		[FieldOffset(Offset = "0x8")]
		public string majorDimension;

		[Token(Token = "0x4000116")]
		[FieldOffset(Offset = "0x10")]
		public string[][] values;
	}

	[Token(Token = "0x200002A")]
	[CompilerGenerated]
	private sealed class _003CGetData_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000117")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000118")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000119")]
		[FieldOffset(Offset = "0x20")]
		public UpdateChecker _003C_003E4__this;

		[Token(Token = "0x400011A")]
		[FieldOffset(Offset = "0x28")]
		private UnityWebRequest _003Creq_003E5__2;

		[Token(Token = "0x1700001B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60000DC")]
			[Address(RVA = "0x1D894C0", Offset = "0x1D884C0", VA = "0x1D894C0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700001C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60000DE")]
			[Address(RVA = "0x1D89500", Offset = "0x1D88500", VA = "0x1D89500", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60000D9")]
		[Address(RVA = "0x1D88D10", Offset = "0x1D87D10", VA = "0x1D88D10")]
		[DebuggerHidden]
		public _003CGetData_003Ed__3(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60000DA")]
		[Address(RVA = "0x1D88D40", Offset = "0x1D87D40", VA = "0x1D88D40", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60000DB")]
		[Address(RVA = "0x1D88D44", Offset = "0x1D87D44", VA = "0x1D88D44", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60000DD")]
		[Address(RVA = "0x1D894C8", Offset = "0x1D884C8", VA = "0x1D894C8", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4000113")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject rowTemplate;

	[Token(Token = "0x60000D6")]
	[Address(RVA = "0x1D88C84", Offset = "0x1D87C84", VA = "0x1D88C84")]
	[ContextMenu("Test")]
	private void Start()
	{
	}

	[Token(Token = "0x60000D7")]
	[Address(RVA = "0x1D88CA4", Offset = "0x1D87CA4", VA = "0x1D88CA4")]
	[IteratorStateMachine(typeof(_003CGetData_003Ed__3))]
	private IEnumerator GetData()
	{
		return null;
	}

	[Token(Token = "0x60000D8")]
	[Address(RVA = "0x1D88D38", Offset = "0x1D87D38", VA = "0x1D88D38")]
	public UpdateChecker()
	{
	}
}
