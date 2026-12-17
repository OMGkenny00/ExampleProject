using System;
using Il2CppDummyDll;
using UnityEngine.Events;

namespace Autohand;

[Serializable]
[Token(Token = "0x20000CB")]
public class UnityAmmoEvent : UnityEvent<AutoGun, AutoAmmo>
{
	[Token(Token = "0x600044C")]
	[Address(RVA = "0x1DB7E24", Offset = "0x1DB6E24", VA = "0x1DB7E24")]
	public UnityAmmoEvent()
	{
	}
}
