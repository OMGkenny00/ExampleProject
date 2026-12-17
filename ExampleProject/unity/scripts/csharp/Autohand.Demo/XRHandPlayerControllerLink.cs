using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x200016C")]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/controller-input")]
public class XRHandPlayerControllerLink : MonoBehaviour
{
	[Token(Token = "0x4000A16")]
	[FieldOffset(Offset = "0x20")]
	public XRHandControllerLink moveController;

	[Token(Token = "0x4000A17")]
	[FieldOffset(Offset = "0x28")]
	public XRHandControllerLink turnController;

	[Token(Token = "0x4000A18")]
	[FieldOffset(Offset = "0x30")]
	public AutoHandPlayer player;

	[Token(Token = "0x4000A19")]
	[FieldOffset(Offset = "0x38")]
	[Header("Input")]
	public Common2DAxis moveAxis;

	[Token(Token = "0x4000A1A")]
	[FieldOffset(Offset = "0x3C")]
	public Common2DAxis turnAxis;

	[Token(Token = "0x60008E3")]
	[Address(RVA = "0x1E0B664", Offset = "0x1E0A664", VA = "0x1E0B664")]
	private void Update()
	{
	}

	[Token(Token = "0x60008E4")]
	[Address(RVA = "0x1E0B6D4", Offset = "0x1E0A6D4", VA = "0x1E0B6D4")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x60008E5")]
	[Address(RVA = "0x1E0B714", Offset = "0x1E0A714", VA = "0x1E0B714")]
	public XRHandPlayerControllerLink()
	{
	}
}
