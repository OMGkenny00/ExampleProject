using Autohand;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.InputSystem;

[Token(Token = "0x2000068")]
public class OpenXRAutoHandAxisFingerBender : MonoBehaviour
{
	[Token(Token = "0x40002A9")]
	[FieldOffset(Offset = "0x20")]
	public Hand hand;

	[Token(Token = "0x40002AA")]
	[FieldOffset(Offset = "0x28")]
	public InputActionProperty bendAction;

	[Token(Token = "0x40002AB")]
	[FieldOffset(Offset = "0x40")]
	[HideInInspector]
	public float[] bendOffsets;

	[Token(Token = "0x40002AC")]
	[FieldOffset(Offset = "0x48")]
	private float lastAxis;

	[Token(Token = "0x6000283")]
	[Address(RVA = "0x1D9E2E4", Offset = "0x1D9D2E4", VA = "0x1D9E2E4")]
	public void OnEnable()
	{
	}

	[Token(Token = "0x6000284")]
	[Address(RVA = "0x1D9E324", Offset = "0x1D9D324", VA = "0x1D9E324")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6000285")]
	[Address(RVA = "0x1D9E400", Offset = "0x1D9D400", VA = "0x1D9E400")]
	public OpenXRAutoHandAxisFingerBender()
	{
	}
}
