using System.Collections.Generic;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000063")]
public class SpecificCharaPanelManager : MonoBehaviour
{
	[Token(Token = "0x4000274")]
	[FieldOffset(Offset = "0x20")]
	private GameObject generatedCharacter;

	[Token(Token = "0x4000275")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	internal SaveData.Character character;

	[Token(Token = "0x4000276")]
	[FieldOffset(Offset = "0x30")]
	internal GameObject characterPrefab;

	[Token(Token = "0x4000277")]
	[FieldOffset(Offset = "0x38")]
	private CharacterManager charaMgr;

	[Token(Token = "0x4000278")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private CustomToggleButton onOffSwitch;

	[Token(Token = "0x4000279")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private AudioClip pressClip;

	[Token(Token = "0x400027A")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private AudioClip unpressClip;

	[Token(Token = "0x400027B")]
	[FieldOffset(Offset = "0x58")]
	[Header("服 関連")]
	[SerializeField]
	private Button clothButton;

	[Token(Token = "0x400027C")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private GameObject clothSubPanel;

	[Token(Token = "0x400027D")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private GameObject specificClothTemplate;

	[Token(Token = "0x400027E")]
	[FieldOffset(Offset = "0x70")]
	private List<CustomToggleButton> clothButtons;

	[Token(Token = "0x400027F")]
	[FieldOffset(Offset = "0x78")]
	[Header("サイズ 関連")]
	[SerializeField]
	private GameObject sizeRow;

	[Token(Token = "0x4000280")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	private Slider sizeSlider;

	[Token(Token = "0x4000281")]
	[FieldOffset(Offset = "0x88")]
	[Header("おっぱい 関連")]
	[SerializeField]
	private GameObject breastRowSizable;

	[Token(Token = "0x4000282")]
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	private GameObject breastRowNonSizable;

	[Token(Token = "0x4000283")]
	[FieldOffset(Offset = "0x98")]
	private GameObject breastRow;

	[Token(Token = "0x4000284")]
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	private Slider breastSlider;

	[Token(Token = "0x4000285")]
	[FieldOffset(Offset = "0xA8")]
	[Header("自動ピストン 関連")]
	[SerializeField]
	private GameObject pistonRow;

	[Token(Token = "0x4000286")]
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	private CustomToggleButton autoPistonToggle;

	[Token(Token = "0x4000287")]
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	private GameObject[] pistonRelateParts;

	[Token(Token = "0x4000288")]
	[FieldOffset(Offset = "0xC0")]
	[SerializeField]
	private Slider pistonSpeedSlider;

	[Token(Token = "0x4000289")]
	[FieldOffset(Offset = "0xC8")]
	[Header("モード 関連")]
	[SerializeField]
	private GameObject modeRow;

	[Token(Token = "0x400028A")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private TMP_Dropdown modeDropdown;

	[Token(Token = "0x400028B")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private TMP_Dropdown motionDropdown;

	[Token(Token = "0x400028C")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private GameObject[] modeRelateParts;

	[Token(Token = "0x400028D")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private Slider motionSpeedSlider;

	[Token(Token = "0x400028E")]
	[FieldOffset(Offset = "0xF0")]
	[Header("声関連")]
	[SerializeField]
	private GameObject voiceRow;

	[Token(Token = "0x400028F")]
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	private TMP_Dropdown voiceDrop;

	[Token(Token = "0x4000290")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	private Slider pitchSlider;

	[Token(Token = "0x4000291")]
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	[Header("絶頂度関連")]
	private GameObject orgasmRow;

	[Token(Token = "0x4000292")]
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	private Slider orgasmSlider;

	[Token(Token = "0x4000293")]
	[FieldOffset(Offset = "0x118")]
	[Header("Look At")]
	[SerializeField]
	private GameObject lookAtRow;

	[Token(Token = "0x6000258")]
	[Address(RVA = "0x1D9B3C4", Offset = "0x1D9A3C4", VA = "0x1D9B3C4")]
	private void Start()
	{
	}

	[Token(Token = "0x6000259")]
	[Address(RVA = "0x1D9B3CC", Offset = "0x1D9A3CC", VA = "0x1D9B3CC")]
	private void DispRows(bool on)
	{
	}

	[Token(Token = "0x600025A")]
	[Address(RVA = "0x1D9B4B8", Offset = "0x1D9A4B8", VA = "0x1D9B4B8")]
	internal void Intialize()
	{
	}

	[Token(Token = "0x600025B")]
	[Address(RVA = "0x1D9B598", Offset = "0x1D9A598", VA = "0x1D9B598")]
	private void GenClothSubPlane()
	{
	}

	[Token(Token = "0x600025C")]
	[Address(RVA = "0x1D9B974", Offset = "0x1D9A974", VA = "0x1D9B974")]
	private void InitVoiceDrop()
	{
	}

	[Token(Token = "0x600025D")]
	[Address(RVA = "0x1D9BDE0", Offset = "0x1D9ADE0", VA = "0x1D9BDE0")]
	private void InitModeDrop()
	{
	}

	[Token(Token = "0x600025E")]
	[Address(RVA = "0x1D9C13C", Offset = "0x1D9B13C", VA = "0x1D9C13C")]
	public void GenCharacter()
	{
	}

	[Token(Token = "0x600025F")]
	[Address(RVA = "0x1D9C630", Offset = "0x1D9B630", VA = "0x1D9C630")]
	private void ResetPanelVals()
	{
	}

	[Token(Token = "0x6000260")]
	[Address(RVA = "0x1D9C7E8", Offset = "0x1D9B7E8", VA = "0x1D9C7E8")]
	public void SwitchClothSubPanel()
	{
	}

	[Token(Token = "0x6000261")]
	[Address(RVA = "0x1D9C81C", Offset = "0x1D9B81C", VA = "0x1D9C81C")]
	public void Nude()
	{
	}

	[Token(Token = "0x6000262")]
	[Address(RVA = "0x1D9C978", Offset = "0x1D9B978", VA = "0x1D9C978")]
	public void SwitchCloth(CustomToggleButton button)
	{
	}

	[Token(Token = "0x6000263")]
	[Address(RVA = "0x1D9CA2C", Offset = "0x1D9BA2C", VA = "0x1D9CA2C")]
	public void ChangeWholeSize(float val)
	{
	}

	[Token(Token = "0x6000264")]
	[Address(RVA = "0x1D9CA54", Offset = "0x1D9BA54", VA = "0x1D9CA54")]
	public void ChangeBreastSize(float val)
	{
	}

	[Token(Token = "0x6000265")]
	[Address(RVA = "0x1D9CA6C", Offset = "0x1D9BA6C", VA = "0x1D9CA6C")]
	public void SwitchAutoPiston()
	{
	}

	[Token(Token = "0x6000266")]
	[Address(RVA = "0x1D9CAF8", Offset = "0x1D9BAF8", VA = "0x1D9CAF8")]
	public void ChangePistonSpeed(float val)
	{
	}

	[Token(Token = "0x6000267")]
	[Address(RVA = "0x1D9CB14", Offset = "0x1D9BB14", VA = "0x1D9CB14")]
	public void ChangeMode(int val)
	{
	}

	[Token(Token = "0x6000268")]
	[Address(RVA = "0x1D9CB94", Offset = "0x1D9BB94", VA = "0x1D9CB94")]
	public void ChangeMotion(int val)
	{
	}

	[Token(Token = "0x6000269")]
	[Address(RVA = "0x1D9CBAC", Offset = "0x1D9BBAC", VA = "0x1D9CBAC")]
	public void ChangeMotionSpeed(float val)
	{
	}

	[Token(Token = "0x600026A")]
	[Address(RVA = "0x1D9CBC4", Offset = "0x1D9BBC4", VA = "0x1D9CBC4")]
	public void ChangeVoice(int val)
	{
	}

	[Token(Token = "0x600026B")]
	[Address(RVA = "0x1D9CD0C", Offset = "0x1D9BD0C", VA = "0x1D9CD0C")]
	public void ChangeVoicePitch(float val)
	{
	}

	[Token(Token = "0x600026C")]
	[Address(RVA = "0x1D9CD30", Offset = "0x1D9BD30", VA = "0x1D9CD30")]
	public void ChangeOrgasmLevel(float val)
	{
	}

	[Token(Token = "0x600026D")]
	[Address(RVA = "0x1D9CD4C", Offset = "0x1D9BD4C", VA = "0x1D9CD4C")]
	public void SwitchLookAt(CustomToggleButton button)
	{
	}

	[Token(Token = "0x600026E")]
	[Address(RVA = "0x1D9CD6C", Offset = "0x1D9BD6C", VA = "0x1D9CD6C")]
	public SpecificCharaPanelManager()
	{
	}
}
