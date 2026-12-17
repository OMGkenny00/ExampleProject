using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000192")]
[RequireComponent(typeof(Hand))]
public class HandEventDebugger : MonoBehaviour
{
	[Token(Token = "0x4000AC1")]
	[FieldOffset(Offset = "0x20")]
	public bool showSqueezeEvents;

	[Token(Token = "0x4000AC2")]
	[FieldOffset(Offset = "0x21")]
	public bool showHighlightEvents;

	[Token(Token = "0x600097D")]
	[Address(RVA = "0x1E13D94", Offset = "0x1E12D94", VA = "0x1E13D94")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600097E")]
	[Address(RVA = "0x1E14044", Offset = "0x1E13044", VA = "0x1E14044")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600097F")]
	[Address(RVA = "0x1E142F4", Offset = "0x1E132F4", VA = "0x1E142F4")]
	public HandEventDebugger()
	{
	}
}
