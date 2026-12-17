using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000062")]
public class SexVoiceSet : MonoBehaviour
{
	[Token(Token = "0x4000269")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	internal SaveData.VoiceActor actor;

	[Token(Token = "0x400026A")]
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	internal float gain;

	[Token(Token = "0x400026B")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	internal AudioClip[] comeInAudios;

	[Token(Token = "0x400026C")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	internal AudioClip[] leaveAudios;

	[Token(Token = "0x400026D")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	internal AudioClip[] kissingClip;

	[Token(Token = "0x400026E")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	internal AudioClip[] blowJobClip;

	[Token(Token = "0x400026F")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	internal AudioClip[] insertedClip;

	[Token(Token = "0x4000270")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	internal AudioClip[] oneShotClip;

	[Token(Token = "0x4000271")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	internal AudioClip[] orgasmClip;

	[Token(Token = "0x4000272")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	internal AudioClip breathClip;

	[Token(Token = "0x4000273")]
	[FieldOffset(Offset = "0x0")]
	private static SexVoiceSet voiceSet;

	[Token(Token = "0x6000256")]
	[Address(RVA = "0x1D96A80", Offset = "0x1D95A80", VA = "0x1D96A80")]
	internal static SexVoiceSet GetVoiceSet(SaveData.VoiceActor actor)
	{
		return null;
	}

	[Token(Token = "0x6000257")]
	[Address(RVA = "0x1D9B3BC", Offset = "0x1D9A3BC", VA = "0x1D9B3BC")]
	public SexVoiceSet()
	{
	}
}
