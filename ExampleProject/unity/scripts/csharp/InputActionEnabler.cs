using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.InputSystem;

[Token(Token = "0x2000067")]
public class InputActionEnabler : MonoBehaviour
{
	[Token(Token = "0x40002A8")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private InputActionAsset m_ActionAsset;

	[Token(Token = "0x17000058")]
	public InputActionAsset actionAsset
	{
		[Token(Token = "0x600027F")]
		[Address(RVA = "0x1D9E248", Offset = "0x1D9D248", VA = "0x1D9E248")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000280")]
		[Address(RVA = "0x1D9E250", Offset = "0x1D9D250", VA = "0x1D9E250")]
		set
		{
		}
	}

	[Token(Token = "0x6000281")]
	[Address(RVA = "0x1D9E258", Offset = "0x1D9D258", VA = "0x1D9E258")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000282")]
	[Address(RVA = "0x1D9E2DC", Offset = "0x1D9D2DC", VA = "0x1D9E2DC")]
	public InputActionEnabler()
	{
	}
}
