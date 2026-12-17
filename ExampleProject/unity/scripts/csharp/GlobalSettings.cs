using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200003F")]
public class GlobalSettings : MonoBehaviour
{
	[Token(Token = "0x400016D")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private bool debugInstance;

	[Token(Token = "0x400016E")]
	[FieldOffset(Offset = "0x21")]
	[SerializeField]
	private bool _isTrial;

	[Token(Token = "0x400016F")]
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	private TargetPlatform _platform;

	[Token(Token = "0x4000170")]
	[FieldOffset(Offset = "0x0")]
	internal static bool isTrial;

	[Token(Token = "0x4000171")]
	[FieldOffset(Offset = "0x4")]
	internal static TargetPlatform platform;

	[Token(Token = "0x4000172")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Space]
	private bool updateValues;

	[Token(Token = "0x6000159")]
	[Address(RVA = "0x1D91190", Offset = "0x1D90190", VA = "0x1D91190")]
	private void Awake()
	{
	}

	[Token(Token = "0x600015A")]
	[Address(RVA = "0x1D911F0", Offset = "0x1D901F0", VA = "0x1D911F0")]
	private void Update()
	{
	}

	[Token(Token = "0x600015B")]
	[Address(RVA = "0x1D91204", Offset = "0x1D90204", VA = "0x1D91204")]
	public GlobalSettings()
	{
	}
}
