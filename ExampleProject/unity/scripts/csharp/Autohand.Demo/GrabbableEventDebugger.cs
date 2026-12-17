using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000190")]
[RequireComponent(typeof(Grabbable))]
public class GrabbableEventDebugger : MonoBehaviour
{
	[Token(Token = "0x6000968")]
	[Address(RVA = "0x1E125BC", Offset = "0x1E115BC", VA = "0x1E125BC")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000969")]
	[Address(RVA = "0x1E12CCC", Offset = "0x1E11CCC", VA = "0x1E12CCC")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600096A")]
	[Address(RVA = "0x1E133DC", Offset = "0x1E123DC", VA = "0x1E133DC")]
	public GrabbableEventDebugger()
	{
	}
}
