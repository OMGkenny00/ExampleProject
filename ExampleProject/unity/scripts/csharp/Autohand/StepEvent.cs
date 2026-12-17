using System;
using Il2CppDummyDll;
using UnityEngine.Events;

namespace Autohand;

[Serializable]
[Token(Token = "0x20000D9")]
public struct StepEvent
{
	[Token(Token = "0x4000570")]
	[FieldOffset(Offset = "0x0")]
	public int step;

	[Token(Token = "0x4000571")]
	[FieldOffset(Offset = "0x8")]
	public UnityEvent OnStepEnter;

	[Token(Token = "0x4000572")]
	[FieldOffset(Offset = "0x10")]
	public UnityEvent OnStepExit;
}
