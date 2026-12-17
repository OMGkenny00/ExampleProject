using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000087")]
public class DynamicBoneDemo1 : MonoBehaviour
{
	[Token(Token = "0x4000307")]
	[FieldOffset(Offset = "0x20")]
	public GameObject m_Player;

	[Token(Token = "0x4000308")]
	[FieldOffset(Offset = "0x28")]
	private float m_weight;

	[Token(Token = "0x6000321")]
	[Address(RVA = "0x1DA3A04", Offset = "0x1DA2A04", VA = "0x1DA3A04")]
	private void Update()
	{
	}

	[Token(Token = "0x6000322")]
	[Address(RVA = "0x1DA3B48", Offset = "0x1DA2B48", VA = "0x1DA3B48")]
	private void OnGUI()
	{
	}

	[Token(Token = "0x6000323")]
	[Address(RVA = "0x1DA3EB0", Offset = "0x1DA2EB0", VA = "0x1DA3EB0")]
	public DynamicBoneDemo1()
	{
	}
}
