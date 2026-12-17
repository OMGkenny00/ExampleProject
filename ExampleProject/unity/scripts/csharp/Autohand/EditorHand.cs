using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x2000117")]
public class EditorHand : MonoBehaviour
{
	[Token(Token = "0x40007B3")]
	[FieldOffset(Offset = "0x20")]
	public bool useEditorGUI;

	[Token(Token = "0x40007B4")]
	[FieldOffset(Offset = "0x28")]
	public GrabbablePose grabbablePose;

	[Token(Token = "0x40007B5")]
	[FieldOffset(Offset = "0x30")]
	public HandPoseArea grabbablePoseArea;

	[Token(Token = "0x40007B6")]
	[FieldOffset(Offset = "0x38")]
	private Hand _hand;

	[Token(Token = "0x170000A0")]
	public Hand hand
	{
		[Token(Token = "0x60006E2")]
		[Address(RVA = "0x1DE7FC8", Offset = "0x1DE6FC8", VA = "0x1DE7FC8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60006E3")]
	[Address(RVA = "0x1DE8070", Offset = "0x1DE7070", VA = "0x1DE8070")]
	public EditorHand()
	{
	}
}
