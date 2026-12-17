using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace Autohand;

[Serializable]
[Token(Token = "0x20000C8")]
public class UnityGunHitEvent : UnityEvent<AutoGun, RaycastHit>
{
	[Token(Token = "0x6000449")]
	[Address(RVA = "0x1DB7D4C", Offset = "0x1DB6D4C", VA = "0x1DB7D4C")]
	public UnityGunHitEvent()
	{
	}
}
