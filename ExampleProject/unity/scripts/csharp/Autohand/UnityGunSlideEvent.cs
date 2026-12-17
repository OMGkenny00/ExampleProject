using System;
using Il2CppDummyDll;
using UnityEngine.Events;

namespace Autohand;

[Serializable]
[Token(Token = "0x20000CA")]
public class UnityGunSlideEvent : UnityEvent<AutoGun, SlideLoadType>
{
	[Token(Token = "0x600044B")]
	[Address(RVA = "0x1DB7DDC", Offset = "0x1DB6DDC", VA = "0x1DB7DDC")]
	public UnityGunSlideEvent()
	{
	}
}
