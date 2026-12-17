using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000174")]
public class CubeBreak : MonoBehaviour
{
	[Token(Token = "0x4000A4C")]
	[FieldOffset(Offset = "0x20")]
	public float force;

	[Token(Token = "0x4000A4D")]
	[FieldOffset(Offset = "0x28")]
	private Vector3[] offsets;

	[Token(Token = "0x6000907")]
	[Address(RVA = "0x1E0D1B4", Offset = "0x1E0C1B4", VA = "0x1E0D1B4")]
	[ContextMenu("Break")]
	public void Break()
	{
	}

	[Token(Token = "0x6000908")]
	[Address(RVA = "0x1E0D7B8", Offset = "0x1E0C7B8", VA = "0x1E0D7B8")]
	public CubeBreak()
	{
	}
}
