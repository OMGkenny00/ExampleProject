using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000021")]
public class IndexLaycast : MonoBehaviour
{
	[Token(Token = "0x2000022")]
	[CompilerGenerated]
	private sealed class _003CChangeLayer_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40000F6")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40000F7")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40000F8")]
		[FieldOffset(Offset = "0x20")]
		public IndexLaycast _003C_003E4__this;

		[Token(Token = "0x17000017")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60000C1")]
			[Address(RVA = "0x1D879B0", Offset = "0x1D869B0", VA = "0x1D879B0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000018")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60000C3")]
			[Address(RVA = "0x1D879F0", Offset = "0x1D869F0", VA = "0x1D879F0", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60000BE")]
		[Address(RVA = "0x1D8741C", Offset = "0x1D8641C", VA = "0x1D8741C")]
		[DebuggerHidden]
		public _003CChangeLayer_003Ed__9(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60000BF")]
		[Address(RVA = "0x1D87908", Offset = "0x1D86908", VA = "0x1D87908", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60000C0")]
		[Address(RVA = "0x1D8790C", Offset = "0x1D8690C", VA = "0x1D8790C", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60000C2")]
		[Address(RVA = "0x1D879B8", Offset = "0x1D869B8", VA = "0x1D879B8", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x40000EF")]
	[FieldOffset(Offset = "0x20")]
	private LineRenderer line;

	[Token(Token = "0x40000F0")]
	[FieldOffset(Offset = "0x28")]
	private readonly string buttonTagName;

	[Token(Token = "0x40000F1")]
	[FieldOffset(Offset = "0x30")]
	private bool raycastHitting;

	[Token(Token = "0x40000F2")]
	[FieldOffset(Offset = "0x34")]
	private int uiLayerMask;

	[Token(Token = "0x40000F3")]
	[FieldOffset(Offset = "0x38")]
	public UnityCanvasPointerEvent StartPoint;

	[Token(Token = "0x40000F4")]
	[FieldOffset(Offset = "0x40")]
	private Button hittingButton;

	[Token(Token = "0x40000F5")]
	[FieldOffset(Offset = "0x48")]
	private float pushDelayTime;

	[Token(Token = "0x60000B8")]
	[Address(RVA = "0x1D87328", Offset = "0x1D86328", VA = "0x1D87328")]
	private void Start()
	{
	}

	[Token(Token = "0x60000B9")]
	[Address(RVA = "0x1D87390", Offset = "0x1D86390", VA = "0x1D87390")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60000BA")]
	[Address(RVA = "0x1D873B0", Offset = "0x1D863B0", VA = "0x1D873B0")]
	[IteratorStateMachine(typeof(_003CChangeLayer_003Ed__9))]
	private IEnumerator ChangeLayer()
	{
		return null;
	}

	[Token(Token = "0x60000BB")]
	[Address(RVA = "0x1D87444", Offset = "0x1D86444", VA = "0x1D87444")]
	private void Update()
	{
	}

	[Token(Token = "0x60000BC")]
	[Address(RVA = "0x1D876F8", Offset = "0x1D866F8", VA = "0x1D876F8")]
	private void OnTriggerEnter(Collider other)
	{
	}

	[Token(Token = "0x60000BD")]
	[Address(RVA = "0x1D878B0", Offset = "0x1D868B0", VA = "0x1D878B0")]
	public IndexLaycast()
	{
	}
}
