using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200006A")]
[DefaultExecutionOrder(-10000)]
public class XRProviderPicker : MonoBehaviour
{
	[Token(Token = "0x40002AF")]
	[FieldOffset(Offset = "0x20")]
	public string providerName;

	[Token(Token = "0x40002B0")]
	[FieldOffset(Offset = "0x28")]
	public XRHandOffset enableMe;

	[Token(Token = "0x40002B1")]
	[FieldOffset(Offset = "0x30")]
	public XRHandOffset disableMe;

	[Token(Token = "0x40002B2")]
	[FieldOffset(Offset = "0x38")]
	private bool hasProvider;

	[Token(Token = "0x600028B")]
	[Address(RVA = "0x1D9E594", Offset = "0x1D9D594", VA = "0x1D9E594")]
	private void Start()
	{
	}

	[Token(Token = "0x600028C")]
	[Address(RVA = "0x1D9EBC0", Offset = "0x1D9DBC0", VA = "0x1D9EBC0")]
	public XRProviderPicker()
	{
	}
}
