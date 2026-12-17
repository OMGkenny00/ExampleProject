using Il2CppDummyDll;
using UnityEngine;

namespace RASCAL;

[Token(Token = "0x20000B0")]
public class ObjectThrower : MonoBehaviour
{
	[Token(Token = "0x400042D")]
	[FieldOffset(Offset = "0x20")]
	[Header("Throw Settings:")]
	public float throwforce;

	[Token(Token = "0x400042E")]
	[FieldOffset(Offset = "0x24")]
	public float lifetime;

	[Token(Token = "0x400042F")]
	[FieldOffset(Offset = "0x28")]
	public int throwRate;

	[Token(Token = "0x4000430")]
	[FieldOffset(Offset = "0x30")]
	public GameObject[] throwables;

	[Token(Token = "0x4000431")]
	[FieldOffset(Offset = "0x38")]
	private GameObject mainCam;

	[Token(Token = "0x4000432")]
	[FieldOffset(Offset = "0x40")]
	private GameObject oParent;

	[Token(Token = "0x4000433")]
	[FieldOffset(Offset = "0x48")]
	private int tt;

	[Token(Token = "0x60003EC")]
	[Address(RVA = "0x1DB2624", Offset = "0x1DB1624", VA = "0x1DB2624")]
	private void Start()
	{
	}

	[Token(Token = "0x60003ED")]
	[Address(RVA = "0x1DB26F8", Offset = "0x1DB16F8", VA = "0x1DB26F8")]
	private void Update()
	{
	}

	[Token(Token = "0x60003EE")]
	[Address(RVA = "0x1DB2B78", Offset = "0x1DB1B78", VA = "0x1DB2B78")]
	private Color RandomColor()
	{
		return default;
	}

	[Token(Token = "0x60003EF")]
	[Address(RVA = "0x1DB2BD4", Offset = "0x1DB1BD4", VA = "0x1DB2BD4")]
	public ObjectThrower()
	{
	}
}
