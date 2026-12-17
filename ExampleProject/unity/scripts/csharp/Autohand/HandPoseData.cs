using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Serializable]
[Token(Token = "0x2000127")]
public struct HandPoseData
{
	[Token(Token = "0x4000843")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	public Vector3 handOffset;

	[Token(Token = "0x4000844")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC")]
	public Vector3 rotationOffset;

	[Token(Token = "0x4000845")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	public Quaternion localQuaternionOffset;

	[Token(Token = "0x4000846")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	public Vector3[] posePositions;

	[Token(Token = "0x4000847")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	public Quaternion[] poseRotations;

	[Token(Token = "0x600075E")]
	[Address(RVA = "0x1DF0F78", Offset = "0x1DEFF78", VA = "0x1DF0F78")]
	public HandPoseData(Hand hand, Grabbable grabbable)
	{
	}

	[Token(Token = "0x600075F")]
	[Address(RVA = "0x1DF1524", Offset = "0x1DF0524", VA = "0x1DF1524")]
	public HandPoseData(Hand hand, Transform point)
	{
	}

	[Token(Token = "0x6000760")]
	[Address(RVA = "0x1DF1654", Offset = "0x1DF0654", VA = "0x1DF1654")]
	public HandPoseData(Hand hand)
	{
	}

	[Token(Token = "0x6000761")]
	[Address(RVA = "0x1DF1778", Offset = "0x1DF0778", VA = "0x1DF1778")]
	public HandPoseData(HandPoseData data)
	{
	}

	[Token(Token = "0x6000762")]
	[Address(RVA = "0x1DF10BC", Offset = "0x1DF00BC", VA = "0x1DF10BC")]
	public void SavePose(Hand hand, Transform relativeTo)
	{
	}

	[Token(Token = "0x6000763")]
	[Address(RVA = "0x1DF1980", Offset = "0x1DF0980", VA = "0x1DF1980")]
	public Quaternion GetRotationOffset()
	{
		return default;
	}

	[Token(Token = "0x6000764")]
	[Address(RVA = "0x1DE1DBC", Offset = "0x1DE0DBC", VA = "0x1DE1DBC")]
	public void SetPose(Hand hand, [Optional] Transform relativeTo)
	{
	}

	[Token(Token = "0x6000765")]
	[Address(RVA = "0x1DE37F4", Offset = "0x1DE27F4", VA = "0x1DE37F4")]
	public void SetFingerPose(Hand hand, [Optional] Transform relativeTo)
	{
	}

	[Token(Token = "0x6000766")]
	[Address(RVA = "0x1DF1C64", Offset = "0x1DF0C64", VA = "0x1DF1C64")]
	public void SetPosition(Hand hand, [Optional] Transform relativeTo)
	{
	}

	[Token(Token = "0x6000767")]
	[Address(RVA = "0x1DE4080", Offset = "0x1DE3080", VA = "0x1DE4080")]
	public static HandPoseData LerpPose(HandPoseData from, HandPoseData to, float point)
	{
		return default;
	}

	[Token(Token = "0x6000768")]
	[Address(RVA = "0x1DF1F18", Offset = "0x1DF0F18", VA = "0x1DF1F18")]
	public static void LerpPose(ref HandPoseData lerpPose, HandPoseData from, HandPoseData to, float point)
	{
	}
}
