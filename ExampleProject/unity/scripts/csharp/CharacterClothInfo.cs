using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000051")]
public class CharacterClothInfo : MonoBehaviour
{
	[Token(Token = "0x40001DF")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	internal CharaCloth[] clothes;

	[Token(Token = "0x60001C3")]
	[Address(RVA = "0x1D957BC", Offset = "0x1D947BC", VA = "0x1D957BC")]
	public CharacterClothInfo()
	{
	}
}
