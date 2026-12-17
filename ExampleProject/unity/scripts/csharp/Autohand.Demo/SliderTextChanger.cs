using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x200018A")]
public class SliderTextChanger : MonoBehaviour
{
	[Token(Token = "0x4000A98")]
	[FieldOffset(Offset = "0x20")]
	public TextMeshPro text;

	[Token(Token = "0x4000A99")]
	[FieldOffset(Offset = "0x28")]
	public PhysicsGadgetConfigurableLimitReader sliderReader;

	[Token(Token = "0x6000952")]
	[Address(RVA = "0x1E11B34", Offset = "0x1E10B34", VA = "0x1E11B34")]
	private void Update()
	{
	}

	[Token(Token = "0x6000953")]
	[Address(RVA = "0x1E11C1C", Offset = "0x1E10C1C", VA = "0x1E11C1C")]
	public SliderTextChanger()
	{
	}
}
