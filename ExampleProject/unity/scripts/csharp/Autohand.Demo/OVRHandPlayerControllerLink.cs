using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x200015C")]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/controller-input")]
public class OVRHandPlayerControllerLink : MonoBehaviour
{
	[Token(Token = "0x40009B5")]
	[FieldOffset(Offset = "0x20")]
	public AutoHandPlayer player;

	[Token(Token = "0x40009B6")]
	[FieldOffset(Offset = "0x28")]
	public OVRInput.Controller moveController;

	[Token(Token = "0x40009B7")]
	[FieldOffset(Offset = "0x2C")]
	public OVRInput.Axis2D moveAxis;

	[Token(Token = "0x40009B8")]
	[FieldOffset(Offset = "0x30")]
	public OVRInput.Controller turnController;

	[Token(Token = "0x40009B9")]
	[FieldOffset(Offset = "0x34")]
	public OVRInput.Axis2D turnAxis;

	[Token(Token = "0x60008A1")]
	[Address(RVA = "0x1E08150", Offset = "0x1E07150", VA = "0x1E08150")]
	public void Update()
	{
	}

	[Token(Token = "0x60008A2")]
	[Address(RVA = "0x1E08200", Offset = "0x1E07200", VA = "0x1E08200")]
	public OVRHandPlayerControllerLink()
	{
	}
}
