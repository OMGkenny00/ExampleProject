using System;
using Il2CppDummyDll;
using RootMotion.Dynamics;
using UnityEngine;

[Token(Token = "0x2000033")]
public class AdditionalLockedJoint : MonoBehaviour
{
	[Token(Token = "0x4000134")]
	[FieldOffset(Offset = "0x20")]
	private Vector3 startLocalPos;

	[NonSerialized]
	[Token(Token = "0x4000135")]
	[FieldOffset(Offset = "0x30")]
	public PuppetMaster puppet;

	[Token(Token = "0x60000FC")]
	[Address(RVA = "0x1D8AB10", Offset = "0x1D89B10", VA = "0x1D8AB10")]
	public void Init()
	{
	}

	[Token(Token = "0x60000FD")]
	[Address(RVA = "0x1D8AC04", Offset = "0x1D89C04", VA = "0x1D8AC04")]
	private void BackPos()
	{
	}

	[Token(Token = "0x60000FE")]
	[Address(RVA = "0x1D8AC30", Offset = "0x1D89C30", VA = "0x1D8AC30")]
	public AdditionalLockedJoint()
	{
	}
}
