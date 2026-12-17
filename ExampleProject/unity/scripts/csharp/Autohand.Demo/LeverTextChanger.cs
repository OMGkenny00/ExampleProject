using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000189")]
public class LeverTextChanger : MonoBehaviour
{
	[Token(Token = "0x4000A96")]
	[FieldOffset(Offset = "0x20")]
	public TextMeshPro text;

	[Token(Token = "0x4000A97")]
	[FieldOffset(Offset = "0x28")]
	public PhysicsGadgetHingeAngleReader sliderReader;

	[Token(Token = "0x6000950")]
	[Address(RVA = "0x1E11A44", Offset = "0x1E10A44", VA = "0x1E11A44")]
	private void Update()
	{
	}

	[Token(Token = "0x6000951")]
	[Address(RVA = "0x1E11B2C", Offset = "0x1E10B2C", VA = "0x1E11B2C")]
	public LeverTextChanger()
	{
	}
}
