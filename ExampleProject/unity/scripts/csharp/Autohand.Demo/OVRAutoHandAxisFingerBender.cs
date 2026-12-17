using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000151")]
public class OVRAutoHandAxisFingerBender : MonoBehaviour
{
	[Token(Token = "0x400096B")]
	[FieldOffset(Offset = "0x20")]
	public OVRHandControllerLink controller;

	[Token(Token = "0x400096C")]
	[FieldOffset(Offset = "0x28")]
	public OVRInput.Axis1D axis;

	[Token(Token = "0x400096D")]
	[FieldOffset(Offset = "0x30")]
	[HideInInspector]
	public float[] bendOffsets;

	[Token(Token = "0x400096E")]
	[FieldOffset(Offset = "0x38")]
	private float lastAxis;

	[Token(Token = "0x6000880")]
	[Address(RVA = "0x1E06428", Offset = "0x1E05428", VA = "0x1E06428")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6000881")]
	[Address(RVA = "0x1E06540", Offset = "0x1E05540", VA = "0x1E06540")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x6000882")]
	[Address(RVA = "0x1E06670", Offset = "0x1E05670", VA = "0x1E06670")]
	public OVRAutoHandAxisFingerBender()
	{
	}
}
