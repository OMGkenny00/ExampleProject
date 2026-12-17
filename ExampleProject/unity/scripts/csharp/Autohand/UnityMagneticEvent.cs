using System;
using Il2CppDummyDll;
using UnityEngine.Events;

namespace Autohand;

[Serializable]
[Token(Token = "0x2000147")]
public class UnityMagneticEvent : UnityEvent<MagneticSource, MagneticBody>
{
	[Token(Token = "0x600083C")]
	[Address(RVA = "0x1E01FF0", Offset = "0x1E00FF0", VA = "0x1E01FF0")]
	public UnityMagneticEvent()
	{
	}
}
