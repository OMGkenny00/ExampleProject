using System;
using Il2CppDummyDll;
using UnityEngine.Events;

namespace Autohand;

[Serializable]
[Token(Token = "0x20000C9")]
public class UnityGunEvent : UnityEvent<AutoGun>
{
	[Token(Token = "0x600044A")]
	[Address(RVA = "0x1DB7D94", Offset = "0x1DB6D94", VA = "0x1DB7D94")]
	public UnityGunEvent()
	{
	}
}
