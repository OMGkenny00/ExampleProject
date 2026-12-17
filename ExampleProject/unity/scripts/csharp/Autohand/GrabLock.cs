using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000F4")]
[RequireComponent(typeof(Grabbable))]
public class GrabLock : MonoBehaviour
{
	[Token(Token = "0x4000659")]
	[FieldOffset(Offset = "0x20")]
	[Header("Use this script to prevent grabbable release")]
	[Header("Hand.Released() must be called elsewhere")]
	public UnityHandGrabEvent OnGrabPressed;

	[Token(Token = "0x6000572")]
	[Address(RVA = "0x1DCD7E0", Offset = "0x1DCC7E0", VA = "0x1DCD7E0")]
	public GrabLock()
	{
	}
}
