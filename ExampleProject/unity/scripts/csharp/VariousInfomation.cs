using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000064")]
public class VariousInfomation : MonoBehaviour
{
	[Token(Token = "0x4000294")]
	[FieldOffset(Offset = "0x20")]
	public CharacterRoot[] characterPrefabs;

	[Token(Token = "0x4000295")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	internal string[] motionDropNames;

	[Token(Token = "0x4000296")]
	[FieldOffset(Offset = "0x0")]
	private static VariousInfomation instance;

	[Token(Token = "0x17000057")]
	public static VariousInfomation Instance
	{
		[Token(Token = "0x600026F")]
		[Address(RVA = "0x1D9BF5C", Offset = "0x1D9AF5C", VA = "0x1D9BF5C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000270")]
	[Address(RVA = "0x1D9CD74", Offset = "0x1D9BD74", VA = "0x1D9CD74")]
	public VariousInfomation()
	{
	}
}
