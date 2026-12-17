using System;
using Il2CppDummyDll;
using UnityEngine.Events;

namespace Autohand;

[Serializable]
[Token(Token = "0x2000123")]
public class UnityHandEvent : UnityEvent<Hand>
{
	[Token(Token = "0x6000722")]
	[Address(RVA = "0x1DE2288", Offset = "0x1DE1288", VA = "0x1DE2288")]
	public UnityHandEvent()
	{
	}
}
