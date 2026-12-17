using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000159")]
public class OVRControllerEvent : MonoBehaviour
{
	[Token(Token = "0x40009A7")]
	[FieldOffset(Offset = "0x20")]
	public OVRControllerEventData[] eventList;

	[Token(Token = "0x6000892")]
	[Address(RVA = "0x1E077FC", Offset = "0x1E067FC", VA = "0x1E077FC")]
	private void Update()
	{
	}

	[Token(Token = "0x6000893")]
	[Address(RVA = "0x1E079B4", Offset = "0x1E069B4", VA = "0x1E079B4")]
	public OVRControllerEvent()
	{
	}
}
