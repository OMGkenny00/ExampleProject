using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000ED")]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/custom-poses")]
public class GrabbablePose : MonoBehaviour
{
	[Token(Token = "0x4000625")]
	[FieldOffset(Offset = "0x20")]
	[AutoHeader("Grabbable Pose", 0, 0)]
	public bool ignoreMe;

	[Token(Token = "0x4000626")]
	[FieldOffset(Offset = "0x21")]
	public bool poseEnabled;

	[Token(Token = "0x4000627")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("Purely for organizational purposes in the editor")]
	public string poseName;

	[Token(Token = "0x4000628")]
	[FieldOffset(Offset = "0x30")]
	[Tooltip("This value must match the pose index of the a hand in order for the pose to work")]
	public int poseIndex;

	[Token(Token = "0x4000629")]
	[FieldOffset(Offset = "0x34")]
	[Tooltip("Whether or not this pose can be used by both hands at once or only one hand at a time")]
	public bool singleHanded;

	[Token(Token = "0x400062A")]
	[FieldOffset(Offset = "0x35")]
	[AutoSmallHeader("Advanced Settings", 0, 0)]
	public bool showAdvanced;

	[Token(Token = "0x400062B")]
	[FieldOffset(Offset = "0x38")]
	public float positionWeight;

	[Token(Token = "0x400062C")]
	[FieldOffset(Offset = "0x3C")]
	public float rotationWeight;

	[Token(Token = "0x400062D")]
	[FieldOffset(Offset = "0x40")]
	[Tooltip("These poses will only be enabled when this pose is active. Great for secondary poses like holding the front of a gun with your second hand, only while holding the trigger")]
	public GrabbablePose[] linkedPoses;

	[Token(Token = "0x400062E")]
	[FieldOffset(Offset = "0x48")]
	[HideInInspector]
	public bool showEditorTools;

	[Token(Token = "0x400062F")]
	[FieldOffset(Offset = "0x50")]
	[Tooltip("Scriptable options NOT REQUIRED -> Create scriptable throught [Auto Hand/Custom Pose]")]
	[HideInInspector]
	public HandPoseScriptable poseScriptable;

	[Token(Token = "0x4000630")]
	[FieldOffset(Offset = "0x58")]
	[Tooltip("Used to pose for the grabbable")]
	[HideInInspector]
	public Hand editorHand;

	[Token(Token = "0x4000631")]
	[FieldOffset(Offset = "0x60")]
	[HideInInspector]
	public HandPoseData rightPose;

	[Token(Token = "0x4000632")]
	[FieldOffset(Offset = "0x98")]
	[HideInInspector]
	public bool rightPoseSet;

	[Token(Token = "0x4000633")]
	[FieldOffset(Offset = "0xA0")]
	[HideInInspector]
	public HandPoseData leftPose;

	[Token(Token = "0x4000634")]
	[FieldOffset(Offset = "0xD8")]
	[HideInInspector]
	public bool leftPoseSet;

	[Token(Token = "0x17000083")]
	public List<Hand> posingHands
	{
		[Token(Token = "0x6000546")]
		[Address(RVA = "0x1DC9AEC", Offset = "0x1DC8AEC", VA = "0x1DC9AEC")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x6000547")]
		[Address(RVA = "0x1DC9AF4", Offset = "0x1DC8AF4", VA = "0x1DC9AF4")]
		[CompilerGenerated]
		protected set
		{
		}
	}

	[Token(Token = "0x6000548")]
	[Address(RVA = "0x1DC9AFC", Offset = "0x1DC8AFC", VA = "0x1DC9AFC", Slot = "4")]
	protected virtual void Awake()
	{
	}

	[Token(Token = "0x6000549")]
	[Address(RVA = "0x1DC9C28", Offset = "0x1DC8C28", VA = "0x1DC9C28")]
	public bool CanSetPose(Hand hand, Grabbable grab)
	{
		return default;
	}

	[Token(Token = "0x600054A")]
	[Address(RVA = "0x1DC9D08", Offset = "0x1DC8D08", VA = "0x1DC9D08", Slot = "5")]
	public virtual HandPoseData GetHandPoseData(Hand hand)
	{
		return default;
	}

	[Token(Token = "0x600054B")]
	[Address(RVA = "0x1DC9DD0", Offset = "0x1DC8DD0", VA = "0x1DC9DD0", Slot = "6")]
	public virtual void SetHandPose(Hand hand, bool isProjection = false)
	{
	}

	[Token(Token = "0x600054C")]
	[Address(RVA = "0x1DC9F68", Offset = "0x1DC8F68", VA = "0x1DC9F68", Slot = "7")]
	public virtual void CancelHandPose(Hand hand)
	{
	}

	[Token(Token = "0x600054D")]
	[Address(RVA = "0x1DCA030", Offset = "0x1DC9030", VA = "0x1DCA030")]
	public HandPoseData GetNewPoseData(Hand hand)
	{
		return default;
	}

	[Token(Token = "0x600054E")]
	[Address(RVA = "0x1DCA4F4", Offset = "0x1DC94F4", VA = "0x1DCA4F4")]
	public bool HasPose(bool left)
	{
		return default;
	}

	[Token(Token = "0x600054F")]
	[Address(RVA = "0x1DCA5A8", Offset = "0x1DC95A8", VA = "0x1DCA5A8")]
	public GrabbablePose()
	{
	}
}
