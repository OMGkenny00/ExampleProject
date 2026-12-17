using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x200015A")]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/controller-input")]
public class OVRHandControllerLink : HandControllerLink
{
	[Token(Token = "0x200015B")]
	public class HapticEvent
	{
		[Token(Token = "0x40009B1")]
		[FieldOffset(Offset = "0x10")]
		private float dur;

		[Token(Token = "0x40009B2")]
		[FieldOffset(Offset = "0x14")]
		public float currDur;

		[Token(Token = "0x40009B3")]
		[FieldOffset(Offset = "0x18")]
		public float amp;

		[Token(Token = "0x40009B4")]
		[FieldOffset(Offset = "0x1C")]
		public float freq;

		[Token(Token = "0x600089E")]
		[Address(RVA = "0x1E0807C", Offset = "0x1E0707C", VA = "0x1E0807C")]
		public HapticEvent(float duration, float amp, float freq)
		{
		}

		[Token(Token = "0x600089F")]
		[Address(RVA = "0x1E07F70", Offset = "0x1E06F70", VA = "0x1E07F70")]
		public void ReduceDuration(float amount)
		{
		}

		[Token(Token = "0x60008A0")]
		[Address(RVA = "0x1E08148", Offset = "0x1E07148", VA = "0x1E08148")]
		public float TotalDuration()
		{
			return default;
		}
	}

	[Token(Token = "0x40009A8")]
	[FieldOffset(Offset = "0x28")]
	public OVRInput.Controller controller;

	[Token(Token = "0x40009A9")]
	[FieldOffset(Offset = "0x2C")]
	public OVRInput.Axis1D grabAxis;

	[Token(Token = "0x40009AA")]
	[FieldOffset(Offset = "0x30")]
	public OVRInput.Button grabButton;

	[Token(Token = "0x40009AB")]
	[FieldOffset(Offset = "0x34")]
	public OVRInput.Button squeezeButton;

	[Token(Token = "0x40009AC")]
	[FieldOffset(Offset = "0x38")]
	public OVRInput.Axis1D squeezeAxis;

	[Token(Token = "0x40009AD")]
	[FieldOffset(Offset = "0x3C")]
	[HideInInspector]
	[Range(0f, 320f)]
	public int frequency;

	[Token(Token = "0x40009AE")]
	[FieldOffset(Offset = "0x40")]
	private bool grabbing;

	[Token(Token = "0x40009AF")]
	[FieldOffset(Offset = "0x41")]
	private bool squeezing;

	[Token(Token = "0x40009B0")]
	[FieldOffset(Offset = "0x48")]
	private List<HapticEvent> hapticEvents;

	[Token(Token = "0x6000894")]
	[Address(RVA = "0x1E079BC", Offset = "0x1E069BC", VA = "0x1E079BC")]
	private void Start()
	{
	}

	[Token(Token = "0x6000895")]
	[Address(RVA = "0x1E07A30", Offset = "0x1E06A30", VA = "0x1E07A30")]
	public void Update()
	{
	}

	[Token(Token = "0x6000896")]
	[Address(RVA = "0x1E064D4", Offset = "0x1E054D4", VA = "0x1E064D4")]
	public float GetAxis(OVRInput.Axis1D axis)
	{
		return default;
	}

	[Token(Token = "0x6000897")]
	[Address(RVA = "0x1E07C18", Offset = "0x1E06C18", VA = "0x1E07C18")]
	public Vector2 GetAxis2D(OVRInput.Axis2D axis)
	{
		return default;
	}

	[Token(Token = "0x6000898")]
	[Address(RVA = "0x1E067F4", Offset = "0x1E057F4", VA = "0x1E067F4")]
	public bool ButtonPressed(OVRInput.Button button)
	{
		return default;
	}

	[Token(Token = "0x6000899")]
	[Address(RVA = "0x1E07C84", Offset = "0x1E06C84", VA = "0x1E07C84")]
	public bool ButtonPressed(OVRInput.Touch button)
	{
		return default;
	}

	[Token(Token = "0x600089A")]
	[Address(RVA = "0x1E06860", Offset = "0x1E05860", VA = "0x1E06860")]
	public bool ButtonTouched(OVRInput.Touch button)
	{
		return default;
	}

	[Token(Token = "0x600089B")]
	[Address(RVA = "0x1E07CF0", Offset = "0x1E06CF0", VA = "0x1E07CF0")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x600089C")]
	[Address(RVA = "0x1E07F80", Offset = "0x1E06F80", VA = "0x1E07F80", Slot = "4")]
	public override void TryHapticImpulse(float duration, float amp, float frequency = 10f)
	{
	}

	[Token(Token = "0x600089D")]
	[Address(RVA = "0x1E080B8", Offset = "0x1E070B8", VA = "0x1E080B8")]
	public OVRHandControllerLink()
	{
	}
}
