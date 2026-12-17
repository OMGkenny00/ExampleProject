using Il2CppDummyDll;
using TMPro;
using UnityEngine;

[Token(Token = "0x200004C")]
public class SliderValueSetter : MonoBehaviour
{
	[Token(Token = "0x40001C3")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private TextMeshProUGUI text;

	[Token(Token = "0x40001C4")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private int decimalPlace;

	[Token(Token = "0x60001AD")]
	[Address(RVA = "0x1D943EC", Offset = "0x1D933EC", VA = "0x1D943EC")]
	public void ChangeVal(float val)
	{
	}

	[Token(Token = "0x60001AE")]
	[Address(RVA = "0x1D944C4", Offset = "0x1D934C4", VA = "0x1D944C4")]
	public SliderValueSetter()
	{
	}
}
