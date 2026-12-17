using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x200015D")]
public class OVRPlayerHandTrackerLink : MonoBehaviour
{
	[Token(Token = "0x40009BA")]
	[FieldOffset(Offset = "0x20")]
	public OVRAutoHandTracker handTracker;

	[Token(Token = "0x40009BB")]
	[FieldOffset(Offset = "0x28")]
	public AutoHandPlayer player;

	[Token(Token = "0x40009BC")]
	[FieldOffset(Offset = "0x30")]
	[Tooltip("Every Finger must be bent past the bendValue to trigger the event")]
	public FingerBendData[] fingerBendPast;

	[Token(Token = "0x40009BD")]
	[FieldOffset(Offset = "0x38")]
	[Tooltip("Every Finger must be bent before the bendValue to trigger the event")]
	public FingerBendData[] fingerBendBelow;

	[Token(Token = "0x40009BE")]
	[FieldOffset(Offset = "0x40")]
	private bool pressed;

	[Token(Token = "0x60008A3")]
	[Address(RVA = "0x1E08208", Offset = "0x1E07208", VA = "0x1E08208")]
	private void Update()
	{
	}

	[Token(Token = "0x60008A4")]
	[Address(RVA = "0x1E08294", Offset = "0x1E07294", VA = "0x1E08294")]
	public bool IsPressed()
	{
		return default;
	}

	[Token(Token = "0x60008A5")]
	[Address(RVA = "0x1E08394", Offset = "0x1E07394", VA = "0x1E08394")]
	public OVRPlayerHandTrackerLink()
	{
	}
}
