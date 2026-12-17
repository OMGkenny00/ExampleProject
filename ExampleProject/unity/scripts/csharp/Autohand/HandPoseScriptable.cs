using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x200012B")]
[CreateAssetMenu(fileName = "AutoHand Pose", menuName = "Auto Hand/Custom Pose", order = 1)]
public class HandPoseScriptable : ScriptableObject
{
	[Token(Token = "0x400084C")]
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	public bool rightSaved;

	[Token(Token = "0x400084D")]
	[FieldOffset(Offset = "0x19")]
	[HideInInspector]
	public bool leftSaved;

	[Token(Token = "0x400084E")]
	[FieldOffset(Offset = "0x20")]
	public HandPoseData rightPose;

	[Token(Token = "0x400084F")]
	[FieldOffset(Offset = "0x58")]
	public HandPoseData leftPose;

	[Token(Token = "0x600076D")]
	[Address(RVA = "0x1DF22F0", Offset = "0x1DF12F0", VA = "0x1DF22F0")]
	public void SavePoses(HandPoseData right, HandPoseData left)
	{
	}

	[Token(Token = "0x600076E")]
	[Address(RVA = "0x1DF2364", Offset = "0x1DF1364", VA = "0x1DF2364")]
	public void SaveRightPose(HandPoseData right)
	{
	}

	[Token(Token = "0x600076F")]
	[Address(RVA = "0x1DF23A0", Offset = "0x1DF13A0", VA = "0x1DF23A0")]
	public void SaveLeftPose(HandPoseData left)
	{
	}

	[Token(Token = "0x6000770")]
	[Address(RVA = "0x1DF23E0", Offset = "0x1DF13E0", VA = "0x1DF23E0")]
	public HandPoseScriptable()
	{
	}
}
