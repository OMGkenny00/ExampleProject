using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x2000116")]
public class OnPlaceIgnoreHands : MonoBehaviour
{
	[Token(Token = "0x40007B1")]
	[FieldOffset(Offset = "0x20")]
	public PlacePoint placePoint;

	[Token(Token = "0x40007B2")]
	[FieldOffset(Offset = "0x28")]
	public Hand[] ignoreHands;

	[Token(Token = "0x60006DD")]
	[Address(RVA = "0x1DE75D8", Offset = "0x1DE65D8", VA = "0x1DE75D8")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60006DE")]
	[Address(RVA = "0x1DE7734", Offset = "0x1DE6734", VA = "0x1DE7734")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60006DF")]
	[Address(RVA = "0x1DE7890", Offset = "0x1DE6890", VA = "0x1DE7890")]
	private void OnPlace(PlacePoint point, Grabbable grab)
	{
	}

	[Token(Token = "0x60006E0")]
	[Address(RVA = "0x1DE7F48", Offset = "0x1DE6F48", VA = "0x1DE7F48")]
	private void OnRemove(PlacePoint point, Grabbable grab)
	{
	}

	[Token(Token = "0x60006E1")]
	[Address(RVA = "0x1DE7FC0", Offset = "0x1DE6FC0", VA = "0x1DE7FC0")]
	public OnPlaceIgnoreHands()
	{
	}
}
