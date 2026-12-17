using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace Autohand;

[Serializable]
[Token(Token = "0x2000144")]
public class UnityCanvasPointerEvent : UnityEvent<Vector3, GameObject>
{
	[Token(Token = "0x600082B")]
	[Address(RVA = "0x1E00A34", Offset = "0x1DFFA34", VA = "0x1E00A34")]
	public UnityCanvasPointerEvent()
	{
	}
}
