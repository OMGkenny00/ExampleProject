using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x200018E")]
public class TextPlacePointEvent : MonoBehaviour
{
	[Token(Token = "0x4000AA3")]
	[FieldOffset(Offset = "0x20")]
	public TextChanger changer;

	[Token(Token = "0x4000AA4")]
	[FieldOffset(Offset = "0x28")]
	public PlacePoint point;

	[Token(Token = "0x4000AA5")]
	[FieldOffset(Offset = "0x30")]
	public float fadeTime;

	[Token(Token = "0x4000AA6")]
	[FieldOffset(Offset = "0x38")]
	[TextArea]
	public string placeMessage;

	[Token(Token = "0x4000AA7")]
	[FieldOffset(Offset = "0x40")]
	[TextArea]
	public string highlightMessage;

	[Token(Token = "0x6000962")]
	[Address(RVA = "0x1E12038", Offset = "0x1E11038", VA = "0x1E12038")]
	private void Start()
	{
	}

	[Token(Token = "0x6000963")]
	[Address(RVA = "0x1E12244", Offset = "0x1E11244", VA = "0x1E12244")]
	private void OnGrab(PlacePoint hand, Grabbable grab)
	{
	}

	[Token(Token = "0x6000964")]
	[Address(RVA = "0x1E1225C", Offset = "0x1E1125C", VA = "0x1E1225C")]
	private void OnHighlight(PlacePoint hand, Grabbable grab)
	{
	}

	[Token(Token = "0x6000965")]
	[Address(RVA = "0x1E12274", Offset = "0x1E11274", VA = "0x1E12274")]
	public TextPlacePointEvent()
	{
	}
}
