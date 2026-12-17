using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000006")]
public class HandTransformAdjuster : MonoBehaviour
{
	[Token(Token = "0x2000007")]
	[CompilerGenerated]
	private sealed class _003CSetHandPos_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000049")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400004A")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x400004B")]
		[FieldOffset(Offset = "0x20")]
		public HandTransformAdjuster _003C_003E4__this;

		[Token(Token = "0x17000002")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000029")]
			[Address(RVA = "0x1D82254", Offset = "0x1D81254", VA = "0x1D82254", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000003")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600002B")]
			[Address(RVA = "0x1D82294", Offset = "0x1D81294", VA = "0x1D82294", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000026")]
		[Address(RVA = "0x1D814C4", Offset = "0x1D804C4", VA = "0x1D814C4")]
		[DebuggerHidden]
		public _003CSetHandPos_003Ed__16(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000027")]
		[Address(RVA = "0x1D821C0", Offset = "0x1D811C0", VA = "0x1D821C0", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000028")]
		[Address(RVA = "0x1D821C4", Offset = "0x1D811C4", VA = "0x1D821C4", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600002A")]
		[Address(RVA = "0x1D8225C", Offset = "0x1D8125C", VA = "0x1D8225C", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x400003A")]
	[FieldOffset(Offset = "0x20")]
	private PlayerManager player;

	[Token(Token = "0x400003B")]
	[FieldOffset(Offset = "0x28")]
	private SaveManager saveMgr;

	[Token(Token = "0x400003C")]
	[FieldOffset(Offset = "0x30")]
	private Transform rHandOffset;

	[Token(Token = "0x400003D")]
	[FieldOffset(Offset = "0x38")]
	private Transform lHandOffset;

	[Token(Token = "0x400003E")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Slider pxSlider;

	[Token(Token = "0x400003F")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private Slider pySlider;

	[Token(Token = "0x4000040")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private Slider pzSlider;

	[Token(Token = "0x4000041")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private Slider rxSlider;

	[Token(Token = "0x4000042")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private Slider rySlider;

	[Token(Token = "0x4000043")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private Slider rzSlider;

	[Token(Token = "0x4000044")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private HandTransformLoader loader;

	[Token(Token = "0x4000045")]
	[FieldOffset(Offset = "0x78")]
	private bool initDone;

	[Token(Token = "0x4000046")]
	[FieldOffset(Offset = "0x79")]
	private bool panelOn;

	[Token(Token = "0x4000047")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	private GameObject mainPanel;

	[Token(Token = "0x4000048")]
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	private GameObject panel;

	[Token(Token = "0x6000018")]
	[Address(RVA = "0x1D8119C", Offset = "0x1D8019C", VA = "0x1D8119C")]
	private void Start()
	{
	}

	[Token(Token = "0x6000019")]
	[Address(RVA = "0x1D81458", Offset = "0x1D80458", VA = "0x1D81458")]
	[IteratorStateMachine(typeof(_003CSetHandPos_003Ed__16))]
	private IEnumerator SetHandPos()
	{
		return null;
	}

	[Token(Token = "0x600001A")]
	[Address(RVA = "0x1D814EC", Offset = "0x1D804EC", VA = "0x1D814EC")]
	private void InitSliderVal()
	{
	}

	[Token(Token = "0x600001B")]
	[Address(RVA = "0x1D81684", Offset = "0x1D80684", VA = "0x1D81684")]
	public void AdjustXpos(TextMeshProUGUI label)
	{
	}

	[Token(Token = "0x600001C")]
	[Address(RVA = "0x1D81A10", Offset = "0x1D80A10", VA = "0x1D81A10")]
	public void AdjustYpos(TextMeshProUGUI label)
	{
	}

	[Token(Token = "0x600001D")]
	[Address(RVA = "0x1D81AE4", Offset = "0x1D80AE4", VA = "0x1D81AE4")]
	public void AdjustZpos(TextMeshProUGUI label)
	{
	}

	[Token(Token = "0x600001E")]
	[Address(RVA = "0x1D81BB8", Offset = "0x1D80BB8", VA = "0x1D81BB8")]
	public void AdjustRotX(TextMeshProUGUI label)
	{
	}

	[Token(Token = "0x600001F")]
	[Address(RVA = "0x1D81C88", Offset = "0x1D80C88", VA = "0x1D81C88")]
	public void AdjustRotY(TextMeshProUGUI label)
	{
	}

	[Token(Token = "0x6000020")]
	[Address(RVA = "0x1D81D5C", Offset = "0x1D80D5C", VA = "0x1D81D5C")]
	public void AdjustRotZ(TextMeshProUGUI label)
	{
	}

	[Token(Token = "0x6000021")]
	[Address(RVA = "0x1D81754", Offset = "0x1D80754", VA = "0x1D81754")]
	public void ApplyToLeftHand()
	{
	}

	[Token(Token = "0x6000022")]
	[Address(RVA = "0x1D81E30", Offset = "0x1D80E30", VA = "0x1D81E30")]
	public void ApplyToRightHand()
	{
	}

	[Token(Token = "0x6000023")]
	[Address(RVA = "0x1D81FF8", Offset = "0x1D80FF8", VA = "0x1D81FF8")]
	public void SwitchWindow()
	{
	}

	[Token(Token = "0x6000024")]
	[Address(RVA = "0x1D820F4", Offset = "0x1D810F4", VA = "0x1D820F4")]
	public void ResetAllVal()
	{
	}

	[Token(Token = "0x6000025")]
	[Address(RVA = "0x1D821B8", Offset = "0x1D811B8", VA = "0x1D821B8")]
	public HandTransformAdjuster()
	{
	}
}
