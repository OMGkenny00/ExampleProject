using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Autohand.Demo;

[Token(Token = "0x2000163")]
public class OpenXRMover : MonoBehaviour
{
	[Token(Token = "0x40009D9")]
	[FieldOffset(Offset = "0x20")]
	[Header("Input Actions")]
	public InputActionProperty moveAction;

	[Token(Token = "0x40009DA")]
	[FieldOffset(Offset = "0x38")]
	public InputActionProperty turnAction;

	[Token(Token = "0x40009DB")]
	[FieldOffset(Offset = "0x50")]
	[Header("Body")]
	public GameObject cam;

	[Token(Token = "0x40009DC")]
	[FieldOffset(Offset = "0x58")]
	private CharacterController controller;

	[Token(Token = "0x40009DD")]
	[FieldOffset(Offset = "0x60")]
	[Header("Settings")]
	public bool snapTurning;

	[Token(Token = "0x40009DE")]
	[FieldOffset(Offset = "0x64")]
	public float turnAngle;

	[Token(Token = "0x40009DF")]
	[FieldOffset(Offset = "0x68")]
	public float heightStep;

	[Token(Token = "0x40009E0")]
	[FieldOffset(Offset = "0x6C")]
	public float minHeight;

	[Token(Token = "0x40009E1")]
	[FieldOffset(Offset = "0x70")]
	public float maxHeight;

	[Token(Token = "0x40009E2")]
	[FieldOffset(Offset = "0x74")]
	public float speed;

	[Token(Token = "0x40009E3")]
	[FieldOffset(Offset = "0x78")]
	public float gravity;

	[Token(Token = "0x40009E4")]
	[FieldOffset(Offset = "0x7C")]
	private float currentGravity;

	[Token(Token = "0x40009E5")]
	[FieldOffset(Offset = "0x80")]
	private bool turningReset;

	[Token(Token = "0x40009E6")]
	[FieldOffset(Offset = "0x81")]
	private bool heightReset;

	[Token(Token = "0x60008C5")]
	[Address(RVA = "0x1E09B68", Offset = "0x1E08B68", VA = "0x1E09B68")]
	private void Start()
	{
	}

	[Token(Token = "0x60008C6")]
	[Address(RVA = "0x1E09D10", Offset = "0x1E08D10", VA = "0x1E09D10")]
	private void Move(InputAction.CallbackContext move)
	{
	}

	[Token(Token = "0x60008C7")]
	[Address(RVA = "0x1E09E78", Offset = "0x1E08E78", VA = "0x1E09E78")]
	private void TurnAndHeight(InputAction.CallbackContext turn)
	{
	}

	[Token(Token = "0x60008C8")]
	[Address(RVA = "0x1E0A4AC", Offset = "0x1E094AC", VA = "0x1E0A4AC")]
	private void AddControllerHeight(float height)
	{
	}

	[Token(Token = "0x60008C9")]
	[Address(RVA = "0x1E0A460", Offset = "0x1E09460", VA = "0x1E0A460")]
	private void SetControllerHeight(float height)
	{
	}

	[Token(Token = "0x60008CA")]
	[Address(RVA = "0x1E0A528", Offset = "0x1E09528", VA = "0x1E0A528")]
	public OpenXRMover()
	{
	}
}
