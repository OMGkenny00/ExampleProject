using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Phantom.Environment.Scripts;

[Token(Token = "0x2000197")]
public class MeshPreview : MonoBehaviour
{
	[Token(Token = "0x2000198")]
	[CompilerGenerated]
	private sealed class _003CStart_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000ADD")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000ADE")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000ADF")]
		[FieldOffset(Offset = "0x20")]
		public MeshPreview _003C_003E4__this;

		[Token(Token = "0x170000DA")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60009AD")]
			[Address(RVA = "0x1E16078", Offset = "0x1E15078", VA = "0x1E16078", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170000DB")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60009AF")]
			[Address(RVA = "0x1E160B8", Offset = "0x1E150B8", VA = "0x1E160B8", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60009AA")]
		[Address(RVA = "0x1E15E38", Offset = "0x1E14E38", VA = "0x1E15E38")]
		[DebuggerHidden]
		public _003CStart_003Ed__7(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60009AB")]
		[Address(RVA = "0x1E15FC0", Offset = "0x1E14FC0", VA = "0x1E15FC0", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60009AC")]
		[Address(RVA = "0x1E15FC4", Offset = "0x1E14FC4", VA = "0x1E15FC4", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60009AE")]
		[Address(RVA = "0x1E16080", Offset = "0x1E15080", VA = "0x1E16080", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4000AD7")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string propertyName;

	[Token(Token = "0x4000AD8")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Color _baseColor;

	[Token(Token = "0x4000AD9")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private float _frequency;

	[Token(Token = "0x4000ADA")]
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	private float _amplitude;

	[Token(Token = "0x4000ADB")]
	[FieldOffset(Offset = "0x40")]
	private Material mat;

	[Token(Token = "0x4000ADC")]
	[FieldOffset(Offset = "0x48")]
	private int propertyId;

	[Token(Token = "0x60009A5")]
	[Address(RVA = "0x1E15DAC", Offset = "0x1E14DAC", VA = "0x1E15DAC")]
	private void Awake()
	{
	}

	[Token(Token = "0x60009A6")]
	[Address(RVA = "0x1E15DCC", Offset = "0x1E14DCC", VA = "0x1E15DCC")]
	[IteratorStateMachine(typeof(_003CStart_003Ed__7))]
	private IEnumerator Start()
	{
		return null;
	}

	[Token(Token = "0x60009A7")]
	[Address(RVA = "0x1E15E60", Offset = "0x1E14E60", VA = "0x1E15E60")]
	private void Update()
	{
	}

	[Token(Token = "0x60009A8")]
	[Address(RVA = "0x1E15F28", Offset = "0x1E14F28", VA = "0x1E15F28")]
	internal void DisableWire()
	{
	}

	[Token(Token = "0x60009A9")]
	[Address(RVA = "0x1E15F5C", Offset = "0x1E14F5C", VA = "0x1E15F5C")]
	public MeshPreview()
	{
	}
}
