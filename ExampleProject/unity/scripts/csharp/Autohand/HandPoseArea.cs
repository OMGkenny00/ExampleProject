using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x200010F")]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/custom-poses#hand-pose-areas")]
public class HandPoseArea : MonoBehaviour
{
	[Token(Token = "0x4000765")]
	[FieldOffset(Offset = "0x20")]
	public string poseName;

	[Token(Token = "0x4000766")]
	[FieldOffset(Offset = "0x28")]
	public int poseIndex;

	[Token(Token = "0x4000767")]
	[FieldOffset(Offset = "0x2C")]
	public float transitionTime;

	[Token(Token = "0x4000768")]
	[FieldOffset(Offset = "0x30")]
	[Header("Events")]
	public UnityHandEvent OnHandEnter;

	[Token(Token = "0x4000769")]
	[FieldOffset(Offset = "0x38")]
	public UnityHandEvent OnHandExit;

	[Token(Token = "0x400076A")]
	[FieldOffset(Offset = "0x40")]
	[Tooltip("Scriptable options NOT REQUIRED (will be saved locally instead if empty) -> Create scriptable throught [Auto Hand/Custom Pose]")]
	[HideInInspector]
	public HandPoseScriptable poseScriptable;

	[Token(Token = "0x400076B")]
	[FieldOffset(Offset = "0x48")]
	[HideInInspector]
	public HandPoseData rightPose;

	[Token(Token = "0x400076C")]
	[FieldOffset(Offset = "0x80")]
	[HideInInspector]
	public bool rightPoseSet;

	[Token(Token = "0x400076D")]
	[FieldOffset(Offset = "0x88")]
	[HideInInspector]
	public HandPoseData leftPose;

	[Token(Token = "0x400076E")]
	[FieldOffset(Offset = "0xC0")]
	[HideInInspector]
	public bool leftPoseSet;

	[Token(Token = "0x400076F")]
	[FieldOffset(Offset = "0xC8")]
	internal HandPoseArea[] poseAreas;

	[Token(Token = "0x4000770")]
	[FieldOffset(Offset = "0xD0")]
	private List<Hand> posingHands;

	[Token(Token = "0x6000693")]
	[Address(RVA = "0x1DE18E0", Offset = "0x1DE08E0", VA = "0x1DE18E0")]
	private void Start()
	{
	}

	[Token(Token = "0x6000694")]
	[Address(RVA = "0x1DE1938", Offset = "0x1DE0938", VA = "0x1DE1938")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000695")]
	[Address(RVA = "0x1DE1A2C", Offset = "0x1DE0A2C", VA = "0x1DE1A2C")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000696")]
	[Address(RVA = "0x1DE1B84", Offset = "0x1DE0B84", VA = "0x1DE1B84")]
	private void HandEnter(Hand hand)
	{
	}

	[Token(Token = "0x6000697")]
	[Address(RVA = "0x1DE1C30", Offset = "0x1DE0C30", VA = "0x1DE1C30")]
	private void HandExit(Hand hand)
	{
	}

	[Token(Token = "0x6000698")]
	[Address(RVA = "0x1DE1C88", Offset = "0x1DE0C88", VA = "0x1DE1C88", Slot = "4")]
	public virtual HandPoseData GetHandPoseData(bool left)
	{
		return default;
	}

	[Token(Token = "0x6000699")]
	[Address(RVA = "0x1DE1D48", Offset = "0x1DE0D48", VA = "0x1DE1D48")]
	public void SetHandPose(Hand hand)
	{
	}

	[Token(Token = "0x600069A")]
	[Address(RVA = "0x1DE20EC", Offset = "0x1DE10EC", VA = "0x1DE20EC")]
	public bool HasPose(bool left)
	{
		return default;
	}

	[Token(Token = "0x600069B")]
	[Address(RVA = "0x1DE21A0", Offset = "0x1DE11A0", VA = "0x1DE21A0")]
	public HandPoseArea()
	{
	}
}
