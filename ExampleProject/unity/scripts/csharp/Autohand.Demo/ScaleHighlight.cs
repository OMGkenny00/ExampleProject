using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x200017D")]
public class ScaleHighlight : MonoBehaviour
{
	[Token(Token = "0x4000A76")]
	[FieldOffset(Offset = "0x20")]
	public Vector3 highlighScale;

	[Token(Token = "0x4000A77")]
	[FieldOffset(Offset = "0x2C")]
	public Vector3 normalScale;

	[Token(Token = "0x600092B")]
	[Address(RVA = "0x1E0F9A4", Offset = "0x1E0E9A4", VA = "0x1E0F9A4")]
	public void Highlight()
	{
	}

	[Token(Token = "0x600092C")]
	[Address(RVA = "0x1E0F9D0", Offset = "0x1E0E9D0", VA = "0x1E0F9D0")]
	public void HighlightStop()
	{
	}

	[Token(Token = "0x600092D")]
	[Address(RVA = "0x1E0F9FC", Offset = "0x1E0E9FC", VA = "0x1E0F9FC")]
	public ScaleHighlight()
	{
	}
}
