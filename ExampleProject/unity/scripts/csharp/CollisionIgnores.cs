using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000082")]
public class CollisionIgnores : MonoBehaviour
{
	[Token(Token = "0x40002EE")]
	[FieldOffset(Offset = "0x20")]
	public bool disableOnStart;

	[Token(Token = "0x40002EF")]
	[FieldOffset(Offset = "0x28")]
	public Collider[] cols1;

	[Token(Token = "0x40002F0")]
	[FieldOffset(Offset = "0x30")]
	public Collider[] cols2;

	[Token(Token = "0x6000309")]
	[Address(RVA = "0x1DA300C", Offset = "0x1DA200C", VA = "0x1DA300C")]
	private void Start()
	{
	}

	[Token(Token = "0x600030A")]
	[Address(RVA = "0x1DA3104", Offset = "0x1DA2104", VA = "0x1DA3104")]
	public void EnableCollisions()
	{
	}

	[Token(Token = "0x600030B")]
	[Address(RVA = "0x1DA3010", Offset = "0x1DA2010", VA = "0x1DA3010")]
	public void DisableCollisions()
	{
	}

	[Token(Token = "0x600030C")]
	[Address(RVA = "0x1DA31F8", Offset = "0x1DA21F8", VA = "0x1DA31F8")]
	public CollisionIgnores()
	{
	}
}
