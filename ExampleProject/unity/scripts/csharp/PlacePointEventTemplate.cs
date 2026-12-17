using Autohand;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000080")]
public class PlacePointEventTemplate : MonoBehaviour
{
	[Token(Token = "0x40002EA")]
	[FieldOffset(Offset = "0x20")]
	public PlacePoint placePoint;

	[Token(Token = "0x60002FF")]
	[Address(RVA = "0x1DA2A44", Offset = "0x1DA1A44", VA = "0x1DA2A44")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000300")]
	[Address(RVA = "0x1DA2CA4", Offset = "0x1DA1CA4", VA = "0x1DA2CA4")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000301")]
	[Address(RVA = "0x1DA2F04", Offset = "0x1DA1F04", VA = "0x1DA2F04")]
	public void OnPlace(PlacePoint point, Grabbable grab)
	{
	}

	[Token(Token = "0x6000302")]
	[Address(RVA = "0x1DA2F08", Offset = "0x1DA1F08", VA = "0x1DA2F08")]
	public void OnRemove(PlacePoint point, Grabbable grab)
	{
	}

	[Token(Token = "0x6000303")]
	[Address(RVA = "0x1DA2F0C", Offset = "0x1DA1F0C", VA = "0x1DA2F0C")]
	public void OnHighlight(PlacePoint point, Grabbable grab)
	{
	}

	[Token(Token = "0x6000304")]
	[Address(RVA = "0x1DA2F10", Offset = "0x1DA1F10", VA = "0x1DA2F10")]
	public void OnStopHighlight(PlacePoint point, Grabbable grab)
	{
	}

	[Token(Token = "0x6000305")]
	[Address(RVA = "0x1DA2F14", Offset = "0x1DA1F14", VA = "0x1DA2F14")]
	public PlacePointEventTemplate()
	{
	}
}
