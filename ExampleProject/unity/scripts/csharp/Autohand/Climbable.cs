using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x2000136")]
[RequireComponent(typeof(Grabbable))]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/auto-hand-player#climbing")]
public class Climbable : MonoBehaviour
{
	[Token(Token = "0x40008BF")]
	[FieldOffset(Offset = "0x20")]
	public Vector3 axis;

	[Token(Token = "0x40008C0")]
	[FieldOffset(Offset = "0x30")]
	public Stabber stabber;

	[Token(Token = "0x60007CA")]
	[Address(RVA = "0x1DFAECC", Offset = "0x1DF9ECC", VA = "0x1DFAECC")]
	private void Start()
	{
	}

	[Token(Token = "0x60007CB")]
	[Address(RVA = "0x1DFB178", Offset = "0x1DFA178", VA = "0x1DFB178")]
	public Climbable()
	{
	}
}
