using Autohand;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200007F")]
[RequireComponent(typeof(PlacePoint))]
public class PlacePointEventDebugger : MonoBehaviour
{
	[Token(Token = "0x40002E9")]
	[FieldOffset(Offset = "0x20")]
	private PlacePoint placePoint;

	[Token(Token = "0x60002F4")]
	[Address(RVA = "0x1DA1F0C", Offset = "0x1DA0F0C", VA = "0x1DA1F0C")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60002F5")]
	[Address(RVA = "0x1DA21B4", Offset = "0x1DA11B4", VA = "0x1DA21B4")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60002F6")]
	[Address(RVA = "0x1DA245C", Offset = "0x1DA145C", VA = "0x1DA245C")]
	public PlacePointEventDebugger()
	{
	}
}
