using Il2CppDummyDll;
using NaughtyAttributes;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000D1")]
public class GrabbablePoseAnimaion : MonoBehaviour
{
	[Token(Token = "0x40004FC")]
	[FieldOffset(Offset = "0x20")]
	public AnimationCurve animationCurve;

	[Token(Token = "0x40004FD")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("Determines the default hand value to activate this pose while it's being held")]
	public HeldAnimationDriver animationDriver;

	[Token(Token = "0x40004FE")]
	[FieldOffset(Offset = "0x2C")]
	[ShowIf("animatorDriver", HeldAnimationDriver.custom)]
	public float customValue;

	[Token(Token = "0x40004FF")]
	[FieldOffset(Offset = "0x30")]
	[Tooltip("The pose the hand will have by default")]
	[Space]
	public GrabbablePose fromPose;

	[Token(Token = "0x4000500")]
	[FieldOffset(Offset = "0x38")]
	[Tooltip("The pose the hand will move to match given the animation driver value")]
	public GrabbablePose toPose;

	[Token(Token = "0x4000501")]
	[FieldOffset(Offset = "0x40")]
	[Tooltip("Additional animations to run alongside the given driver value (good for things like a gun trigger that is separate from the hand but still needs to move with the hand during the animation)")]
	public AutoAnimation[] additionalAnimations;

	[Token(Token = "0x4000502")]
	[FieldOffset(Offset = "0x48")]
	[Space]
	private HandPoseData fromPoseData;

	[Token(Token = "0x4000503")]
	[FieldOffset(Offset = "0x80")]
	[Space]
	private HandPoseData toPoseData;

	[Token(Token = "0x4000504")]
	[FieldOffset(Offset = "0xB8")]
	private int lastPosingHandsCount;

	[Token(Token = "0x6000479")]
	[Address(RVA = "0x1DBB64C", Offset = "0x1DBA64C", VA = "0x1DBB64C")]
	public void Update()
	{
	}

	[Token(Token = "0x600047A")]
	[Address(RVA = "0x1DBB8D8", Offset = "0x1DBA8D8", VA = "0x1DBB8D8")]
	public void Animate(Hand hand)
	{
	}

	[Token(Token = "0x600047B")]
	[Address(RVA = "0x1DBBB00", Offset = "0x1DBAB00", VA = "0x1DBBB00")]
	public void Animate(Hand hand, float value)
	{
	}

	[Token(Token = "0x600047C")]
	[Address(RVA = "0x1DBBC60", Offset = "0x1DBAC60", VA = "0x1DBBC60")]
	public GrabbablePoseAnimaion()
	{
	}
}
