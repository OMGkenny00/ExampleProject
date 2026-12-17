using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200004A")]
public class SaveManager : MonoBehaviour
{
	[Token(Token = "0x40001BF")]
	[FieldOffset(Offset = "0x20")]
	private string filePath;

	[Token(Token = "0x40001C0")]
	[FieldOffset(Offset = "0x28")]
	public SaveData save;

	[Token(Token = "0x40001C1")]
	[FieldOffset(Offset = "0x0")]
	private static SaveManager instance;

	[Token(Token = "0x1700003F")]
	public static SaveManager Instance
	{
		[Token(Token = "0x60001A6")]
		[Address(RVA = "0x1D81278", Offset = "0x1D80278", VA = "0x1D81278")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60001A7")]
	[Address(RVA = "0x1D9413C", Offset = "0x1D9313C", VA = "0x1D9413C")]
	private void Awake()
	{
	}

	[Token(Token = "0x60001A8")]
	[Address(RVA = "0x1D94218", Offset = "0x1D93218", VA = "0x1D94218")]
	public SaveData Load()
	{
		return null;
	}

	[Token(Token = "0x60001A9")]
	[Address(RVA = "0x1D81934", Offset = "0x1D80934", VA = "0x1D81934")]
	public void Save()
	{
	}

	[Token(Token = "0x60001AA")]
	[Address(RVA = "0x1D943E4", Offset = "0x1D933E4", VA = "0x1D943E4")]
	public SaveManager()
	{
	}
}
