using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000EF")]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/custom-poses#advanced-grabbable-pose")]
public class GrabbablePoseAdvanced : GrabbablePose
{
	[Token(Token = "0x4000638")]
	[FieldOffset(Offset = "0xE8")]
	[Tooltip("Usually this can be left empty, used to create a different center point if the objects transform isn't ceneterd for the prefered rotation/movement axis")]
	public Transform centerObject;

	[Token(Token = "0x4000639")]
	[FieldOffset(Offset = "0xF0")]
	[Space]
	[Tooltip("You want this set so the disc gizmo is around the axis you want the hand to rotate, or that the line is straight through the axis you want to move")]
	public Vector3 up;

	[Token(Token = "0x400063A")]
	[FieldOffset(Offset = "0xFC")]
	[Tooltip("Whether or not to automatically allow for the opposite direction pose to be automatically applied (I.E. Should I be able to grab my hammer only with the head facing up, or in both directions?)")]
	[Space]
	public bool useInvertPose;

	[Token(Token = "0x400063B")]
	[FieldOffset(Offset = "0x100")]
	[Tooltip("The minimum angle rotation around the included directions")]
	[Space]
	public int minAngle;

	[Token(Token = "0x400063C")]
	[FieldOffset(Offset = "0x104")]
	[Tooltip("The maximum angle rotation around the included directions")]
	public int maxAngle;

	[Token(Token = "0x400063D")]
	[FieldOffset(Offset = "0x108")]
	[Space]
	[Tooltip("The minimum distance allowed from the saved posed along the included directions")]
	public float maxRange;

	[Token(Token = "0x400063E")]
	[FieldOffset(Offset = "0x10C")]
	[Tooltip("The maximum distance allowed from the saved posed along the included directions")]
	public float minRange;

	[Token(Token = "0x400063F")]
	[FieldOffset(Offset = "0x110")]
	[Tooltip("Helps test pose by setting the angle of the editor hand, REQUIRES GIZMOS ENABLED")]
	[Header("Requires Gizmos Enabled")]
	public int testAngle;

	[Token(Token = "0x4000640")]
	[FieldOffset(Offset = "0x114")]
	[Tooltip("Helps test pose by setting the range position of the editor hand, REQUIRES GIZMOS ENABLED")]
	public float testRange;

	[Token(Token = "0x4000641")]
	[FieldOffset(Offset = "0x118")]
	private int lastAngle;

	[Token(Token = "0x4000642")]
	[FieldOffset(Offset = "0x11C")]
	private float lastRange;

	[Token(Token = "0x4000643")]
	[FieldOffset(Offset = "0x120")]
	private Vector3 pregrabPos;

	[Token(Token = "0x4000644")]
	[FieldOffset(Offset = "0x12C")]
	private Quaternion pregrabRot;

	[Token(Token = "0x4000645")]
	[FieldOffset(Offset = "0x140")]
	private Transform tempContainer;

	[Token(Token = "0x4000646")]
	[FieldOffset(Offset = "0x148")]
	private Transform handMatch;

	[Token(Token = "0x4000647")]
	[FieldOffset(Offset = "0x150")]
	private Transform getTransform;

	[Token(Token = "0x6000552")]
	[Address(RVA = "0x1DCA790", Offset = "0x1DC9790", VA = "0x1DCA790", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6000553")]
	[Address(RVA = "0x1DCA7D4", Offset = "0x1DC97D4", VA = "0x1DCA7D4", Slot = "5")]
	public override HandPoseData GetHandPoseData(Hand hand)
	{
		return default;
	}

	[Token(Token = "0x6000554")]
	[Address(RVA = "0x1DCABB0", Offset = "0x1DC9BB0", VA = "0x1DCABB0")]
	public Quaternion GetClosestRotation(Hand hand, Vector3 up, bool addInverse)
	{
		return default;
	}

	[Token(Token = "0x6000555")]
	[Address(RVA = "0x1DCB858", Offset = "0x1DCA858", VA = "0x1DCB858")]
	public Vector3 GetClosestPosition(Vector3 up)
	{
		return default;
	}

	[Token(Token = "0x6000556")]
	[Address(RVA = "0x1DCBC28", Offset = "0x1DCAC28", VA = "0x1DCBC28")]
	public HandPoseData GetHandPoseData(Hand hand, int angle, float range)
	{
		return default;
	}

	[Token(Token = "0x6000557")]
	[Address(RVA = "0x1DCAB30", Offset = "0x1DC9B30", VA = "0x1DCAB30")]
	private Transform GetTransform()
	{
		return null;
	}

	[Token(Token = "0x6000558")]
	[Address(RVA = "0x1DCBF80", Offset = "0x1DCAF80", VA = "0x1DCBF80")]
	public GrabbablePoseAdvanced()
	{
	}
}
