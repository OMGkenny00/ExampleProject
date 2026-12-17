using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace Autohand;

[Serializable]
[Token(Token = "0x20000DC")]
[DefaultExecutionOrder(100)]
public class UnityDispenserEvent : UnityEvent<DispenserPoint, Grabbable>
{
	[Token(Token = "0x60004C8")]
	[Address(RVA = "0x1DC11D0", Offset = "0x1DC01D0", VA = "0x1DC11D0")]
	public UnityDispenserEvent()
	{
	}
}
