using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000074")]
public class TextInformation : MonoBehaviour
{
	[Token(Token = "0x40002CC")]
	[FieldOffset(Offset = "0x20")]
	public GameObject activateImage;

	[Token(Token = "0x40002CD")]
	[FieldOffset(Offset = "0x28")]
	public GameObject deactivateImage;

	[Token(Token = "0x40002CE")]
	[FieldOffset(Offset = "0x30")]
	public GameObject[] texts;

	[Token(Token = "0x40002CF")]
	[FieldOffset(Offset = "0x38")]
	private bool active;

	[Token(Token = "0x60002AC")]
	[Address(RVA = "0x1DA0444", Offset = "0x1D9F444", VA = "0x1DA0444")]
	public void ActivateText()
	{
	}

	[Token(Token = "0x60002AD")]
	[Address(RVA = "0x1DA04D8", Offset = "0x1D9F4D8", VA = "0x1DA04D8")]
	public void DeactivateText()
	{
	}

	[Token(Token = "0x60002AE")]
	[Address(RVA = "0x1DA0568", Offset = "0x1D9F568", VA = "0x1DA0568")]
	public void ToggleText()
	{
	}

	[Token(Token = "0x60002AF")]
	[Address(RVA = "0x1DA0578", Offset = "0x1D9F578", VA = "0x1DA0578")]
	public TextInformation()
	{
	}
}
