using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.XR;

namespace Autohand.Demo;

[Token(Token = "0x200016B")]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/controller-input")]
public class XRHandControllerLink : HandControllerLink
{
	[Token(Token = "0x4000A0D")]
	[FieldOffset(Offset = "0x28")]
	public CommonButton grabButton;

	[Token(Token = "0x4000A0E")]
	[FieldOffset(Offset = "0x2C")]
	[Tooltip("This axis will bend all the fingers on the hand -> replaced with finger bender scripts")]
	public CommonAxis grabAxis;

	[Token(Token = "0x4000A0F")]
	[FieldOffset(Offset = "0x30")]
	public CommonAxis squeezeAxis;

	[Token(Token = "0x4000A10")]
	[FieldOffset(Offset = "0x34")]
	public CommonButton squeezeButton;

	[Token(Token = "0x4000A11")]
	[FieldOffset(Offset = "0x38")]
	private XRNode role;

	[Token(Token = "0x4000A12")]
	[FieldOffset(Offset = "0x3C")]
	private bool squeezing;

	[Token(Token = "0x4000A13")]
	[FieldOffset(Offset = "0x3D")]
	private bool grabbing;

	[Token(Token = "0x4000A14")]
	[FieldOffset(Offset = "0x40")]
	private InputDevice device;

	[Token(Token = "0x4000A15")]
	[FieldOffset(Offset = "0x50")]
	private List<InputDevice> devices;

	[Token(Token = "0x60008D8")]
	[Address(RVA = "0x1E0AE10", Offset = "0x1E09E10", VA = "0x1E0AE10")]
	private void Start()
	{
	}

	[Token(Token = "0x60008D9")]
	[Address(RVA = "0x1E0AEEC", Offset = "0x1E09EEC", VA = "0x1E0AEEC")]
	private void Update()
	{
	}

	[Token(Token = "0x60008DA")]
	[Address(RVA = "0x1E0B2B8", Offset = "0x1E0A2B8", VA = "0x1E0B2B8")]
	public List<InputDevice> Devices()
	{
		return null;
	}

	[Token(Token = "0x60008DB")]
	[Address(RVA = "0x1E0ABF4", Offset = "0x1E09BF4", VA = "0x1E0ABF4")]
	public bool ButtonPressed(CommonButton button)
	{
		return default;
	}

	[Token(Token = "0x60008DC")]
	[Address(RVA = "0x1E0A91C", Offset = "0x1E0991C", VA = "0x1E0A91C")]
	public float GetAxis(CommonAxis axis)
	{
		return default;
	}

	[Token(Token = "0x60008DD")]
	[Address(RVA = "0x1E0B32C", Offset = "0x1E0A32C", VA = "0x1E0B32C")]
	public Vector2 GetAxis2D(Common2DAxis axis)
	{
		return default;
	}

	[Token(Token = "0x60008DE")]
	[Address(RVA = "0x1E0B424", Offset = "0x1E0A424", VA = "0x1E0B424", Slot = "4")]
	public override void TryHapticImpulse(float duration, float amp, float freq = 0f)
	{
	}

	[Token(Token = "0x60008DF")]
	[Address(RVA = "0x1E0B0BC", Offset = "0x1E0A0BC", VA = "0x1E0B0BC")]
	public static InputFeatureUsage<bool> GetCommonButton(CommonButton button)
	{
		return default;
	}

	[Token(Token = "0x60008E0")]
	[Address(RVA = "0x1E0B2C0", Offset = "0x1E0A2C0", VA = "0x1E0B2C0")]
	public static InputFeatureUsage<float> GetCommonAxis(CommonAxis axis)
	{
		return default;
	}

	[Token(Token = "0x60008E1")]
	[Address(RVA = "0x1E0B3B8", Offset = "0x1E0A3B8", VA = "0x1E0B3B8")]
	public static InputFeatureUsage<Vector2> GetCommon2DAxis(Common2DAxis axis)
	{
		return default;
	}

	[Token(Token = "0x60008E2")]
	[Address(RVA = "0x1E0B5CC", Offset = "0x1E0A5CC", VA = "0x1E0B5CC")]
	public XRHandControllerLink()
	{
	}
}
