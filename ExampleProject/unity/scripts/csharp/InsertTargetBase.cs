using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200000D")]
public abstract class InsertTargetBase : MonoBehaviour
{
	[Token(Token = "0x400005E")]
	[FieldOffset(Offset = "0x20")]
	internal bool inserted;

	[Token(Token = "0x400005F")]
	[FieldOffset(Offset = "0x28")]
	internal ReactionManager reaction;

	[Token(Token = "0x4000060")]
	[FieldOffset(Offset = "0x30")]
	internal OtimpoManager otimpoMgr;

	[Token(Token = "0x4000061")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	protected ParticleSystem emitter;

	[Token(Token = "0x6000047")]
	internal abstract void StartInserted();

	[Token(Token = "0x6000048")]
	internal abstract void EndInserted();

	[Token(Token = "0x6000049")]
	internal abstract void Ejaculated();

	[Token(Token = "0x600004A")]
	internal abstract float GetPistonLength();

	[Token(Token = "0x600004B")]
	[Address(RVA = "0x1D831C8", Offset = "0x1D821C8", VA = "0x1D831C8")]
	protected InsertTargetBase()
	{
	}
}
