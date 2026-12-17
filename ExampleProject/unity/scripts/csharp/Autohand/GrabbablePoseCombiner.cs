using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000F0")]
public class GrabbablePoseCombiner : MonoBehaviour
{
	[Token(Token = "0x4000648")]
	[FieldOffset(Offset = "0x20")]
	public List<GrabbablePose> poses;

	[Token(Token = "0x4000649")]
	[FieldOffset(Offset = "0x28")]
	private HandPoseData pose;

	[Token(Token = "0x6000559")]
	[Address(RVA = "0x1DCBFE4", Offset = "0x1DCAFE4", VA = "0x1DCBFE4")]
	public bool CanSetPose(Hand hand, Grabbable grab)
	{
		return default;
	}

	[Token(Token = "0x600055A")]
	[Address(RVA = "0x1DCC1A8", Offset = "0x1DCB1A8", VA = "0x1DCC1A8")]
	public void AddPose(GrabbablePose pose)
	{
	}

	[Token(Token = "0x600055B")]
	[Address(RVA = "0x1DCC28C", Offset = "0x1DCB28C", VA = "0x1DCC28C")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x600055C")]
	[Address(RVA = "0x1DCC34C", Offset = "0x1DCB34C", VA = "0x1DCC34C")]
	public GrabbablePose GetClosestPose(Hand hand, Grabbable grab)
	{
		return null;
	}

	[Token(Token = "0x600055D")]
	[Address(RVA = "0x1DCCA40", Offset = "0x1DCBA40", VA = "0x1DCCA40")]
	internal int PoseCount()
	{
		return default;
	}

	[Token(Token = "0x600055E")]
	[Address(RVA = "0x1DCCA88", Offset = "0x1DCBA88", VA = "0x1DCCA88")]
	public GrabbablePoseCombiner()
	{
	}
}
