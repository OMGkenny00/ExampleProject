using Il2CppDummyDll;
using RASCAL;
using UnityEngine;

[Token(Token = "0x2000095")]
public class HumanoidExample : MonoBehaviour
{
	[Token(Token = "0x4000378")]
	[FieldOffset(Offset = "0x20")]
	public MouseOrbit mouseOrbit;

	[Token(Token = "0x4000379")]
	[FieldOffset(Offset = "0x28")]
	public Animator[] animators;

	[Token(Token = "0x400037A")]
	[FieldOffset(Offset = "0x30")]
	private int targetIdx;

	[Token(Token = "0x400037B")]
	[FieldOffset(Offset = "0x34")]
	private int animIdx;

	[Token(Token = "0x400037C")]
	[FieldOffset(Offset = "0x38")]
	private readonly string[] anims;

	[Token(Token = "0x600036D")]
	[Address(RVA = "0x1DA90D0", Offset = "0x1DA80D0", VA = "0x1DA90D0")]
	public void SwitchTarget(int delta)
	{
	}

	[Token(Token = "0x600036E")]
	[Address(RVA = "0x1DA9154", Offset = "0x1DA8154", VA = "0x1DA9154")]
	public void SetAnim(int delta)
	{
	}

	[Token(Token = "0x600036F")]
	[Address(RVA = "0x1DA9214", Offset = "0x1DA8214", VA = "0x1DA9214")]
	public HumanoidExample()
	{
	}
}
