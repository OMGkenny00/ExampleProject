using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.XR.Management;

[Token(Token = "0x2000045")]
public class PlayerSelector : MonoBehaviour
{
	[Token(Token = "0x2000046")]
	internal enum PlayerMode
	{
		[Token(Token = "0x400019D")]
		FollowPluginSetting,
		[Token(Token = "0x400019E")]
		OpenXR,
		[Token(Token = "0x400019F")]
		OVR
	}

	[Token(Token = "0x4000195")]
	[FieldOffset(Offset = "0x0")]
	private static PlayerSelector ins;

	[Token(Token = "0x4000196")]
	[FieldOffset(Offset = "0x8")]
	internal static XRLoader xrLoader;

	[Token(Token = "0x4000197")]
	[FieldOffset(Offset = "0x10")]
	internal static PluginProvider pluginProvider;

	[Token(Token = "0x4000198")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private PlayerMode debugMode;

	[Token(Token = "0x4000199")]
	[FieldOffset(Offset = "0x14")]
	private static PlayerMode playerMode;

	[Token(Token = "0x400019A")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private GameObject[] openXRObjects;

	[Token(Token = "0x400019B")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private GameObject[] questObjects;

	[Token(Token = "0x1700003E")]
	public static PlayerSelector Ins
	{
		[Token(Token = "0x600019D")]
		[Address(RVA = "0x1D93640", Offset = "0x1D92640", VA = "0x1D93640")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600019E")]
	[Address(RVA = "0x1D9381C", Offset = "0x1D9281C", VA = "0x1D9381C")]
	private void Awake()
	{
	}

	[Token(Token = "0x600019F")]
	[Address(RVA = "0x1D93834", Offset = "0x1D92834", VA = "0x1D93834")]
	private void SetPlayerMode()
	{
	}

	[Token(Token = "0x60001A0")]
	[Address(RVA = "0x1D93D7C", Offset = "0x1D92D7C", VA = "0x1D93D7C")]
	private void SetPlayer()
	{
	}

	[Token(Token = "0x60001A1")]
	[Address(RVA = "0x1D93E74", Offset = "0x1D92E74", VA = "0x1D93E74")]
	public PlayerSelector()
	{
	}
}
