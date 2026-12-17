using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x200012D")]
public class HandVelocityTracker
{
	[Token(Token = "0x4000851")]
	[FieldOffset(Offset = "0x10")]
	private HandBase hand;

	[Token(Token = "0x4000852")]
	[FieldOffset(Offset = "0x18")]
	private float minThrowVelocity;

	[Token(Token = "0x4000853")]
	[FieldOffset(Offset = "0x20")]
	protected List<VelocityTimePair> m_ThrowVelocityList;

	[Token(Token = "0x4000854")]
	[FieldOffset(Offset = "0x28")]
	protected List<VelocityTimePair> m_ThrowAngleVelocityList;

	[Token(Token = "0x4000855")]
	[FieldOffset(Offset = "0x30")]
	private float disableTime;

	[Token(Token = "0x4000856")]
	[FieldOffset(Offset = "0x34")]
	private float disableSeconds;

	[Token(Token = "0x600077A")]
	[Address(RVA = "0x1DEF0D4", Offset = "0x1DEE0D4", VA = "0x1DEF0D4")]
	public void ClearThrow()
	{
	}

	[Token(Token = "0x600077B")]
	[Address(RVA = "0x1DF28C4", Offset = "0x1DF18C4", VA = "0x1DF28C4")]
	public void Disable(float seconds)
	{
	}

	[Token(Token = "0x600077C")]
	[Address(RVA = "0x1DEC1A8", Offset = "0x1DEB1A8", VA = "0x1DEC1A8")]
	public HandVelocityTracker(HandBase hand)
	{
	}

	[Token(Token = "0x600077D")]
	[Address(RVA = "0x1DEC8B4", Offset = "0x1DEB8B4", VA = "0x1DEC8B4")]
	public void UpdateThrowing()
	{
	}

	[Token(Token = "0x600077E")]
	[Address(RVA = "0x1DF05C8", Offset = "0x1DEF5C8", VA = "0x1DF05C8")]
	public Vector3 ThrowVelocity()
	{
		return default;
	}

	[Token(Token = "0x600077F")]
	[Address(RVA = "0x1DF08CC", Offset = "0x1DEF8CC", VA = "0x1DF08CC")]
	public Vector3 ThrowAngularVelocity()
	{
		return default;
	}
}
