using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x200018B")]
public class TextChanger : MonoBehaviour
{
	[Token(Token = "0x200018C")]
	[CompilerGenerated]
	private sealed class _003CChangeText_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000A9D")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000A9E")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000A9F")]
		[FieldOffset(Offset = "0x20")]
		public TextChanger _003C_003E4__this;

		[Token(Token = "0x170000D8")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600095C")]
			[Address(RVA = "0x1E11DF8", Offset = "0x1E10DF8", VA = "0x1E11DF8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170000D9")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600095E")]
			[Address(RVA = "0x1E11E38", Offset = "0x1E10E38", VA = "0x1E11E38", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000959")]
		[Address(RVA = "0x1E11C98", Offset = "0x1E10C98", VA = "0x1E11C98")]
		[DebuggerHidden]
		public _003CChangeText_003Ed__5(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600095A")]
		[Address(RVA = "0x1E11D24", Offset = "0x1E10D24", VA = "0x1E11D24", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600095B")]
		[Address(RVA = "0x1E11D28", Offset = "0x1E10D28", VA = "0x1E11D28", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600095D")]
		[Address(RVA = "0x1E11E00", Offset = "0x1E10E00", VA = "0x1E11E00", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4000A9A")]
	[FieldOffset(Offset = "0x20")]
	public TextMeshPro text;

	[Token(Token = "0x4000A9B")]
	[FieldOffset(Offset = "0x28")]
	private Coroutine changing;

	[Token(Token = "0x4000A9C")]
	[FieldOffset(Offset = "0x30")]
	private Coroutine hide;

	[Token(Token = "0x6000954")]
	[Address(RVA = "0x1E11C24", Offset = "0x1E10C24", VA = "0x1E11C24")]
	public void UpdateText(string newText, float upTime)
	{
	}

	[Token(Token = "0x6000955")]
	[Address(RVA = "0x1E11C28", Offset = "0x1E10C28", VA = "0x1E11C28")]
	public void UpdateText(string newText)
	{
	}

	[Token(Token = "0x6000956")]
	[Address(RVA = "0x1E11C2C", Offset = "0x1E10C2C", VA = "0x1E11C2C")]
	[IteratorStateMachine(typeof(_003CChangeText_003Ed__5))]
	private IEnumerator ChangeText(float seconds, string newText)
	{
		return null;
	}

	[Token(Token = "0x6000957")]
	[Address(RVA = "0x1E11CC0", Offset = "0x1E10CC0", VA = "0x1E11CC0")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000958")]
	[Address(RVA = "0x1E11D1C", Offset = "0x1E10D1C", VA = "0x1E11D1C")]
	public TextChanger()
	{
	}
}
