using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x2000047")]
public class SaveData
{
	[Token(Token = "0x2000048")]
	public enum Character
	{
		[Token(Token = "0x40001A8")]
		Kyoko,
		[Token(Token = "0x40001A9")]
		Mayuka,
		[Token(Token = "0x40001AA")]
		Tsugumi,
		[Token(Token = "0x40001AB")]
		Sayo,
		[Token(Token = "0x40001AC")]
		Runa,
		[Token(Token = "0x40001AD")]
		Aika,
		[Token(Token = "0x40001AE")]
		Sonoha,
		[Token(Token = "0x40001AF")]
		Moka,
		[Token(Token = "0x40001B0")]
		Ichika,
		[Token(Token = "0x40001B1")]
		Mika,
		[Token(Token = "0x40001B2")]
		Seina,
		[Token(Token = "0x40001B3")]
		Saaya,
		[Token(Token = "0x40001B4")]
		Koko,
		[Token(Token = "0x40001B5")]
		Kokona,
		[Token(Token = "0x40001B6")]
		Mari,
		[Token(Token = "0x40001B7")]
		Ruina
	}

	[Token(Token = "0x2000049")]
	public enum VoiceActor
	{
		[Token(Token = "0x40001B9")]
		Kyoko,
		[Token(Token = "0x40001BA")]
		Moka,
		[Token(Token = "0x40001BB")]
		Sayo,
		[Token(Token = "0x40001BC")]
		Runa,
		[Token(Token = "0x40001BD")]
		Ichika,
		[Token(Token = "0x40001BE")]
		Seina
	}

	[Token(Token = "0x40001A0")]
	[FieldOffset(Offset = "0x10")]
	public List<string> characterCodes;

	[Token(Token = "0x40001A1")]
	[FieldOffset(Offset = "0x18")]
	public Dictionary<Character, int> orgasmCounts;

	[Token(Token = "0x40001A2")]
	[FieldOffset(Offset = "0x20")]
	public List<string> roomCodes;

	[Token(Token = "0x40001A3")]
	[FieldOffset(Offset = "0x28")]
	public float[] lHandRotOffset;

	[Token(Token = "0x40001A4")]
	[FieldOffset(Offset = "0x30")]
	public float[] lHandPosOffset;

	[Token(Token = "0x40001A5")]
	[FieldOffset(Offset = "0x38")]
	public string code;

	[Token(Token = "0x40001A6")]
	[FieldOffset(Offset = "0x40")]
	public int startupCount;

	[Token(Token = "0x60001A2")]
	[Address(RVA = "0x1D93E7C", Offset = "0x1D92E7C", VA = "0x1D93E7C")]
	public bool HaveCharacter(Character chara)
	{
		return default;
	}

	[Token(Token = "0x60001A3")]
	[Address(RVA = "0x1D93E84", Offset = "0x1D92E84", VA = "0x1D93E84")]
	public static string CharaNameJp(Character c)
	{
		return null;
	}

	[Token(Token = "0x60001A4")]
	[Address(RVA = "0x1D93FA0", Offset = "0x1D92FA0", VA = "0x1D93FA0")]
	public static VoiceActor DefaultVoice(Character c)
	{
		return default;
	}

	[Token(Token = "0x60001A5")]
	[Address(RVA = "0x1D93FC4", Offset = "0x1D92FC4", VA = "0x1D93FC4")]
	public SaveData()
	{
	}
}
