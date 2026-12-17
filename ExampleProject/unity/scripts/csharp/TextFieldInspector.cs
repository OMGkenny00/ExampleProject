using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000073")]
public class TextFieldInspector : MonoBehaviour
{
	[Token(Token = "0x40002CB")]
	[FieldOffset(Offset = "0x20")]
	[TextArea]
	public string text;

	[Token(Token = "0x60002AB")]
	[Address(RVA = "0x1DA043C", Offset = "0x1D9F43C", VA = "0x1DA043C")]
	public TextFieldInspector()
	{
	}
}
