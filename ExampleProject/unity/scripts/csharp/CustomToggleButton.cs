using System;
using DG.Tweening;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200001F")]
public class CustomToggleButton : MonoBehaviour
{
	[Token(Token = "0x40000E5")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Image backgroundImage;

	[Token(Token = "0x40000E6")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private RectTransform handle;

	[Token(Token = "0x40000E7")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private TextMeshProUGUI label;

	[Token(Token = "0x40000E8")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	internal bool onAwakeVal;

	[NonSerialized]
	[Token(Token = "0x40000E9")]
	[FieldOffset(Offset = "0x39")]
	public bool Value;

	[Token(Token = "0x40000EA")]
	[FieldOffset(Offset = "0x3C")]
	private float handlePosX;

	[Token(Token = "0x40000EB")]
	[FieldOffset(Offset = "0x40")]
	private Sequence sequence;

	[Token(Token = "0x40000EC")]
	[FieldOffset(Offset = "0x0")]
	private static readonly Color OFF_BG_COLOR;

	[Token(Token = "0x40000ED")]
	[FieldOffset(Offset = "0x10")]
	private static readonly Color ON_BG_COLOR;

	[Token(Token = "0x40000EE")]
	private const float SWITCH_DURATION = 0.36f;

	[Token(Token = "0x60000B0")]
	[Address(RVA = "0x1D87004", Offset = "0x1D86004", VA = "0x1D87004")]
	private void Awake()
	{
	}

	[Token(Token = "0x60000B1")]
	[Address(RVA = "0x1D87010", Offset = "0x1D86010", VA = "0x1D87010")]
	private void Start()
	{
	}

	[Token(Token = "0x60000B2")]
	[Address(RVA = "0x1D8724C", Offset = "0x1D8624C", VA = "0x1D8724C")]
	public void SwitchToggle()
	{
	}

	[Token(Token = "0x60000B3")]
	[Address(RVA = "0x1D87264", Offset = "0x1D86264", VA = "0x1D87264")]
	internal void SwitchByScript(bool on)
	{
	}

	[Token(Token = "0x60000B4")]
	[Address(RVA = "0x1D87044", Offset = "0x1D86044", VA = "0x1D87044")]
	internal void UpdateToggle(float duration)
	{
	}

	[Token(Token = "0x60000B5")]
	[Address(RVA = "0x1D87274", Offset = "0x1D86274", VA = "0x1D87274")]
	public CustomToggleButton()
	{
	}
}
