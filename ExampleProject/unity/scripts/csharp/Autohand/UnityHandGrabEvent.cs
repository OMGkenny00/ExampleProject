using System;
using Il2CppDummyDll;
using UnityEngine.Events;

namespace Autohand;

[Serializable]
[Token(Token = "0x2000122")]
public class UnityHandGrabEvent : UnityEvent<Hand, Grabbable>
{
	[Token(Token = "0x6000721")]
	[Address(RVA = "0x1DE4D38", Offset = "0x1DE3D38", VA = "0x1DE4D38")]
	public UnityHandGrabEvent()
	{
	}
}
