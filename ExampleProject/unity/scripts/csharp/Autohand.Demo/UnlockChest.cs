using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000182")]
public class UnlockChest : MonoBehaviour
{
	[Token(Token = "0x4000A7B")]
	[FieldOffset(Offset = "0x20")]
	public PlacePoint placePoint;

	[Token(Token = "0x4000A7C")]
	[FieldOffset(Offset = "0x28")]
	public HingeJoint joint;

	[Token(Token = "0x600093B")]
	[Address(RVA = "0x1E102F4", Offset = "0x1E0F2F4", VA = "0x1E102F4")]
	public void Start()
	{
	}

	[Token(Token = "0x600093C")]
	[Address(RVA = "0x1E103C8", Offset = "0x1E0F3C8", VA = "0x1E103C8")]
	public void Unlock()
	{
	}

	[Token(Token = "0x600093D")]
	[Address(RVA = "0x1E10520", Offset = "0x1E0F520", VA = "0x1E10520")]
	public void Lock()
	{
	}

	[Token(Token = "0x600093E")]
	[Address(RVA = "0x1E10654", Offset = "0x1E0F654", VA = "0x1E10654")]
	public UnlockChest()
	{
	}
}
