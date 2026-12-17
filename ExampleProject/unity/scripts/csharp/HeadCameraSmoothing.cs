using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200007D")]
public class HeadCameraSmoothing : MonoBehaviour
{
	[Token(Token = "0x40002E6")]
	[FieldOffset(Offset = "0x20")]
	public Vector3 lastPos;

	[Token(Token = "0x40002E7")]
	[FieldOffset(Offset = "0x2C")]
	public Quaternion lastRot;

	[Token(Token = "0x60002DF")]
	[Address(RVA = "0x1DA14AC", Offset = "0x1DA04AC", VA = "0x1DA14AC")]
	public void LateUpdate()
	{
	}

	[Token(Token = "0x60002E0")]
	[Address(RVA = "0x1DA14FC", Offset = "0x1DA04FC", VA = "0x1DA14FC")]
	public HeadCameraSmoothing()
	{
	}
}
