using System.Collections.Generic;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

[Token(Token = "0x2000065")]
public class WholeCharacterPanelManager : MonoBehaviour
{
	[Token(Token = "0x4000297")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<SaveData.Character, GameObject> charaObjDic;

	[Token(Token = "0x4000298")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private TMP_Dropdown charaDropdown;

	[Token(Token = "0x4000299")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private GameObject templatePanel;

	[Token(Token = "0x400029A")]
	[FieldOffset(Offset = "0x38")]
	private int charaCount;

	[Token(Token = "0x400029B")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Transform charaImagePanel;

	[Token(Token = "0x400029C")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private GameObject charaImageCardTemplate;

	[Token(Token = "0x6000271")]
	[Address(RVA = "0x1D9CD7C", Offset = "0x1D9BD7C", VA = "0x1D9CD7C")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000272")]
	[Address(RVA = "0x1D9D658", Offset = "0x1D9C658", VA = "0x1D9D658")]
	private void AddCharaImage(CharacterRoot root)
	{
	}

	[Token(Token = "0x6000273")]
	[Address(RVA = "0x1D9D948", Offset = "0x1D9C948", VA = "0x1D9D948")]
	public void ChangeCharacter(int val)
	{
	}

	[Token(Token = "0x6000274")]
	[Address(RVA = "0x1D9DC40", Offset = "0x1D9CC40", VA = "0x1D9DC40")]
	public WholeCharacterPanelManager()
	{
	}
}
