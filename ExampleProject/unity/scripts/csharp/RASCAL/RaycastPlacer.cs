using Il2CppDummyDll;
using UnityEngine;

namespace RASCAL;

[Token(Token = "0x20000B1")]
public class RaycastPlacer : MonoBehaviour
{
	[Token(Token = "0x20000B2")]
	public delegate void HitEvent(RaycastHit hit);

	[Token(Token = "0x4000434")]
	[FieldOffset(Offset = "0x20")]
	public Transform PlaceObj;

	[Token(Token = "0x4000435")]
	[FieldOffset(Offset = "0x28")]
	public HitEvent OnHit;

	[Token(Token = "0x60003F0")]
	[Address(RVA = "0x1DB2BEC", Offset = "0x1DB1BEC", VA = "0x1DB2BEC")]
	private void Update()
	{
	}

	[Token(Token = "0x60003F1")]
	[Address(RVA = "0x1DB2DB4", Offset = "0x1DB1DB4", VA = "0x1DB2DB4")]
	public RaycastPlacer()
	{
	}
}
