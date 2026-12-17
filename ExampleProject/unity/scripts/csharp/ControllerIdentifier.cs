using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[Token(Token = "0x200000A")]
public class ControllerIdentifier : MonoBehaviour
{
	[Token(Token = "0x4000057")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject[] oculusPanels;

	[Token(Token = "0x4000058")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private GameObject[] vivePanels;

	[Token(Token = "0x4000059")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private GameObject[] valvePanels;

	[Token(Token = "0x400005A")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private TextMeshProUGUI controllerType;

	[Token(Token = "0x6000036")]
	[Address(RVA = "0x1D82518", Offset = "0x1D81518", VA = "0x1D82518")]
	private void Start()
	{
	}

	[Token(Token = "0x6000037")]
	[Address(RVA = "0x1D82A84", Offset = "0x1D81A84", VA = "0x1D82A84")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000038")]
	[Address(RVA = "0x1D82B28", Offset = "0x1D81B28", VA = "0x1D82B28")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000039")]
	[Address(RVA = "0x1D82BCC", Offset = "0x1D81BCC", VA = "0x1D82BCC")]
	private void OnDeviceChange(InputDevice inputDevice, InputDeviceChange inputDeviceChange)
	{
	}

	[Token(Token = "0x600003A")]
	[Address(RVA = "0x1D82698", Offset = "0x1D81698", VA = "0x1D82698")]
	private void IdentifyDevice(InputDevice inputDevice)
	{
	}

	[Token(Token = "0x600003B")]
	[Address(RVA = "0x1D82BD8", Offset = "0x1D81BD8", VA = "0x1D82BD8")]
	public ControllerIdentifier()
	{
	}
}
