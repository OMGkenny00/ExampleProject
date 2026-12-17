using System;
using Il2CppDummyDll;
using UnityEngine.Events;

namespace Autohand;

[Serializable]
[Token(Token = "0x20000F7")]
public class UnityPlacePointEvent : UnityEvent<PlacePoint, Grabbable>
{
	[Token(Token = "0x6000577")]
	[Address(RVA = "0x1DCD830", Offset = "0x1DCC830", VA = "0x1DCD830")]
	public UnityPlacePointEvent()
	{
	}
}
