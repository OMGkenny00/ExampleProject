using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x200018D")]
public class TextGrabEvent : MonoBehaviour
{
	[Token(Token = "0x4000AA0")]
	[FieldOffset(Offset = "0x20")]
	public TextChanger changer;

	[Token(Token = "0x4000AA1")]
	[FieldOffset(Offset = "0x28")]
	public Grabbable grab;

	[Token(Token = "0x4000AA2")]
	[FieldOffset(Offset = "0x30")]
	[TextArea]
	public string message;

	[Token(Token = "0x600095F")]
	[Address(RVA = "0x1E11E40", Offset = "0x1E10E40", VA = "0x1E11E40")]
	private void Start()
	{
	}

	[Token(Token = "0x6000960")]
	[Address(RVA = "0x1E1202C", Offset = "0x1E1102C", VA = "0x1E1202C")]
	private void OnGrab(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x6000961")]
	[Address(RVA = "0x1E12030", Offset = "0x1E11030", VA = "0x1E12030")]
	public TextGrabEvent()
	{
	}
}
