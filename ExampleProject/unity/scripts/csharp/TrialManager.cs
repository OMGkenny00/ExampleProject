using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200004F")]
public class TrialManager : MonoBehaviour
{
	[Token(Token = "0x40001D9")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject[] trialObjects;

	[Token(Token = "0x40001DA")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private GameObject[] productObjects;

	[Token(Token = "0x60001C1")]
	[Address(RVA = "0x1D956C0", Offset = "0x1D946C0", VA = "0x1D956C0")]
	private void Start()
	{
	}

	[Token(Token = "0x60001C2")]
	[Address(RVA = "0x1D957B4", Offset = "0x1D947B4", VA = "0x1D957B4")]
	public TrialManager()
	{
	}
}
