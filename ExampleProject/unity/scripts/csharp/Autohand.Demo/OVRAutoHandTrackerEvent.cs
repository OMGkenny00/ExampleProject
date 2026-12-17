using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace Autohand.Demo;

[Token(Token = "0x2000157")]
public class OVRAutoHandTrackerEvent : MonoBehaviour
{
	[Token(Token = "0x400099C")]
	[FieldOffset(Offset = "0x20")]
	public OVRAutoHandTracker handTracker;

	[Token(Token = "0x400099D")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("Every Finger must be bent past the bendValue to trigger the event")]
	public FingerBendData[] fingerBendPast;

	[Token(Token = "0x400099E")]
	[FieldOffset(Offset = "0x30")]
	[Tooltip("Every Finger must be bent before the bendValue to trigger the event")]
	public FingerBendData[] fingerBendBelow;

	[Token(Token = "0x400099F")]
	[FieldOffset(Offset = "0x38")]
	public UnityEvent Pressed;

	[Token(Token = "0x40009A0")]
	[FieldOffset(Offset = "0x40")]
	public UnityEvent Released;

	[Token(Token = "0x40009A1")]
	[FieldOffset(Offset = "0x48")]
	private bool pressed;

	[Token(Token = "0x600088F")]
	[Address(RVA = "0x1E07690", Offset = "0x1E06690", VA = "0x1E07690")]
	private void Update()
	{
	}

	[Token(Token = "0x6000890")]
	[Address(RVA = "0x1E076F4", Offset = "0x1E066F4", VA = "0x1E076F4")]
	public bool IsPressed()
	{
		return default;
	}

	[Token(Token = "0x6000891")]
	[Address(RVA = "0x1E077F4", Offset = "0x1E067F4", VA = "0x1E077F4")]
	public OVRAutoHandTrackerEvent()
	{
	}
}
