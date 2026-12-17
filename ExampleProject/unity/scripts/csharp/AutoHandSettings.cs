using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000081")]
public class AutoHandSettings : ScriptableObject
{
	[Token(Token = "0x40002EB")]
	[FieldOffset(Offset = "0x18")]
	[Tooltip("Whether the popup should be ignored on launch or not")]
	public bool ignoreSetup;

	[Token(Token = "0x40002EC")]
	[FieldOffset(Offset = "0x19")]
	public bool usingDynamicTimestep;

	[Token(Token = "0x40002ED")]
	[FieldOffset(Offset = "0x1C")]
	[Tooltip("-1 is custom, 0 is low, 1 is medium, 2 is high")]
	public float quality;

	[Token(Token = "0x6000306")]
	[Address(RVA = "0x1DA2F1C", Offset = "0x1DA1F1C", VA = "0x1DA2F1C")]
	public static void ClearSettings()
	{
	}

	[Token(Token = "0x6000307")]
	[Address(RVA = "0x1DA2F8C", Offset = "0x1DA1F8C", VA = "0x1DA2F8C")]
	public static bool UsingDynamicTimestep()
	{
		return default;
	}

	[Token(Token = "0x6000308")]
	[Address(RVA = "0x1DA2FF4", Offset = "0x1DA1FF4", VA = "0x1DA2FF4")]
	public AutoHandSettings()
	{
	}
}
