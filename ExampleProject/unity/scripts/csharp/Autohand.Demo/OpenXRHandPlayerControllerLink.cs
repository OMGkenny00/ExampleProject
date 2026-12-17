using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Autohand.Demo;

[Token(Token = "0x2000161")]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/controller-input")]
public class OpenXRHandPlayerControllerLink : MonoBehaviour
{
	[Token(Token = "0x40009D1")]
	[FieldOffset(Offset = "0x20")]
	public AutoHandPlayer player;

	[Token(Token = "0x40009D2")]
	[FieldOffset(Offset = "0x28")]
	[Header("Input")]
	public InputActionProperty moveAxis;

	[Token(Token = "0x40009D3")]
	[FieldOffset(Offset = "0x40")]
	public InputActionProperty turnAxis;

	[Token(Token = "0x60008B7")]
	[Address(RVA = "0x1E09140", Offset = "0x1E08140", VA = "0x1E09140")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60008B8")]
	[Address(RVA = "0x1E092C0", Offset = "0x1E082C0", VA = "0x1E092C0")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60008B9")]
	[Address(RVA = "0x1E093F0", Offset = "0x1E083F0", VA = "0x1E093F0")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x60008BA")]
	[Address(RVA = "0x1E09498", Offset = "0x1E08498", VA = "0x1E09498")]
	private void Update()
	{
	}

	[Token(Token = "0x60008BB")]
	[Address(RVA = "0x1E09540", Offset = "0x1E08540", VA = "0x1E09540")]
	private void MoveAction(InputAction.CallbackContext a)
	{
	}

	[Token(Token = "0x60008BC")]
	[Address(RVA = "0x1E095B8", Offset = "0x1E085B8", VA = "0x1E095B8")]
	private void TurnAction(InputAction.CallbackContext a)
	{
	}

	[Token(Token = "0x60008BD")]
	[Address(RVA = "0x1E09628", Offset = "0x1E08628", VA = "0x1E09628")]
	public OpenXRHandPlayerControllerLink()
	{
	}
}
