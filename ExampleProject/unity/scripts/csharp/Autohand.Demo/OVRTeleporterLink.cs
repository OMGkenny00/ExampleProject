using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x200015E")]
public class OVRTeleporterLink : MonoBehaviour
{
	[Token(Token = "0x40009BF")]
	[FieldOffset(Offset = "0x20")]
	public Teleporter teleport;

	[Token(Token = "0x40009C0")]
	[FieldOffset(Offset = "0x28")]
	public OVRInput.Controller controller;

	[Token(Token = "0x40009C1")]
	[FieldOffset(Offset = "0x2C")]
	public OVRInput.Button teleportButton;

	[Token(Token = "0x40009C2")]
	[FieldOffset(Offset = "0x30")]
	private bool aiming;

	[Token(Token = "0x60008A6")]
	[Address(RVA = "0x1E0839C", Offset = "0x1E0739C", VA = "0x1E0839C")]
	public void FixedUpdate()
	{
	}

	[Token(Token = "0x60008A7")]
	[Address(RVA = "0x1E08488", Offset = "0x1E07488", VA = "0x1E08488")]
	public OVRTeleporterLink()
	{
	}
}
