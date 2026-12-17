using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000E5")]
[DefaultExecutionOrder(1)]
public class GrabbableChild : MonoBehaviour
{
	[Token(Token = "0x40005FE")]
	[FieldOffset(Offset = "0x20")]
	public Grabbable grabParent;

	[Token(Token = "0x6000523")]
	[Address(RVA = "0x1DC80B0", Offset = "0x1DC70B0", VA = "0x1DC80B0")]
	private void Start()
	{
	}

	[Token(Token = "0x6000524")]
	[Address(RVA = "0x1DC81E8", Offset = "0x1DC71E8", VA = "0x1DC81E8")]
	public GrabbableChild()
	{
	}
}
