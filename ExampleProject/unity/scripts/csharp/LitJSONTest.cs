using Il2CppDummyDll;
using LitJson;
using UnityEngine;

[Token(Token = "0x2000024")]
public class LitJSONTest : MonoBehaviour
{
	[Token(Token = "0x2000025")]
	private enum Format
	{
		[Token(Token = "0x4000109")]
		Pretty,
		[Token(Token = "0x400010A")]
		Plain
	}

	[Token(Token = "0x4000104")]
	[FieldOffset(Offset = "0x20")]
	private string m_str1;

	[Token(Token = "0x4000105")]
	[FieldOffset(Offset = "0x28")]
	private JsonWriter m_PrettyWriter;

	[Token(Token = "0x4000106")]
	[FieldOffset(Offset = "0x30")]
	private Vector2 m_ScrollPos;

	[Token(Token = "0x4000107")]
	[FieldOffset(Offset = "0x38")]
	private Format m_Format;

	[Token(Token = "0x60000C5")]
	[Address(RVA = "0x1D87F68", Offset = "0x1D86F68", VA = "0x1D87F68")]
	private void Start()
	{
	}

	[Token(Token = "0x60000C6")]
	[Address(RVA = "0x1D87FE0", Offset = "0x1D86FE0", VA = "0x1D87FE0")]
	private void Update()
	{
	}

	[Token(Token = "0x60000C7")]
	[Address(RVA = "0x1D87FE4", Offset = "0x1D86FE4", VA = "0x1D87FE4")]
	private void OnGUI()
	{
	}

	[Token(Token = "0x60000C8")]
	[Address(RVA = "0x1D88364", Offset = "0x1D87364", VA = "0x1D88364")]
	private void _TestSerialInfo()
	{
	}

	[Token(Token = "0x60000C9")]
	[Address(RVA = "0x1D88490", Offset = "0x1D87490", VA = "0x1D88490")]
	public LitJSONTest()
	{
	}
}
