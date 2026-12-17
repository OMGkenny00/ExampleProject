using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000165")]
public class XRAutoHandAxisFingerBender : MonoBehaviour
{
	[Token(Token = "0x40009EB")]
	[FieldOffset(Offset = "0x20")]
	public XRHandControllerLink controller;

	[Token(Token = "0x40009EC")]
	[FieldOffset(Offset = "0x28")]
	public CommonAxis axis;

	[Token(Token = "0x40009ED")]
	[FieldOffset(Offset = "0x30")]
	[HideInInspector]
	public float[] bendOffsets;

	[Token(Token = "0x40009EE")]
	[FieldOffset(Offset = "0x38")]
	private float lastAxis;

	[Token(Token = "0x60008D0")]
	[Address(RVA = "0x1E0A870", Offset = "0x1E09870", VA = "0x1E0A870")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x60008D1")]
	[Address(RVA = "0x1E0A970", Offset = "0x1E09970", VA = "0x1E0A970")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x60008D2")]
	[Address(RVA = "0x1E0AAA0", Offset = "0x1E09AA0", VA = "0x1E0AAA0")]
	public XRAutoHandAxisFingerBender()
	{
	}
}
