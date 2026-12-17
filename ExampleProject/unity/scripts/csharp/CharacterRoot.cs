using Il2CppDummyDll;
using RootMotion.Dynamics;
using UnityEngine;

[Token(Token = "0x2000034")]
public class CharacterRoot : MonoBehaviour
{
	[Token(Token = "0x4000136")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	internal SaveData.Character charaName;

	[Token(Token = "0x4000137")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	internal CharacterManager charaMgr;

	[Token(Token = "0x4000138")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	internal PuppetMaster puppet;

	[Token(Token = "0x4000139")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	internal ReactionManager reactionMgr;

	[Token(Token = "0x400013A")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	internal Animator animator;

	[Token(Token = "0x400013B")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	internal AudioSource lipTop;

	[Token(Token = "0x400013C")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	internal BreastSizeSetter breastSetter;

	[Token(Token = "0x400013D")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	internal InsertTargetBase[] insertTargets;

	[Token(Token = "0x400013E")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	internal Sprite image;

	[Token(Token = "0x400013F")]
	[FieldOffset(Offset = "0x68")]
	internal GrabCharacter grabCharacter;

	[Token(Token = "0x60000FF")]
	[Address(RVA = "0x1D7FE74", Offset = "0x1D7EE74", VA = "0x1D7FE74")]
	internal static CharacterRoot GetRoot(Transform child)
	{
		return null;
	}

	[Token(Token = "0x6000100")]
	[Address(RVA = "0x1D8AC38", Offset = "0x1D89C38", VA = "0x1D8AC38")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000101")]
	[Address(RVA = "0x1D8ACCC", Offset = "0x1D89CCC", VA = "0x1D8ACCC")]
	private void SetAdditionalJoints()
	{
	}

	[Token(Token = "0x6000102")]
	[Address(RVA = "0x1D8ADD4", Offset = "0x1D89DD4", VA = "0x1D8ADD4")]
	public CharacterRoot()
	{
	}
}
