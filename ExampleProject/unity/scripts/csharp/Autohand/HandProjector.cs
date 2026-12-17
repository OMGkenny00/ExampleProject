using Il2CppDummyDll;
using NaughtyAttributes;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x2000110")]
public class HandProjector : MonoBehaviour
{
	[Token(Token = "0x4000771")]
	[FieldOffset(Offset = "0x20")]
	[Header("References")]
	public Hand hand;

	[Token(Token = "0x4000772")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("This should be a copy of the hand with the desired visual setup for your projection hand")]
	public Hand handProjection;

	[Token(Token = "0x4000773")]
	[FieldOffset(Offset = "0x30")]
	[Tooltip("The Object(s) under your Hand that contain the MeshRenderer Component(s)")]
	public Transform[] handProjectionVisuals;

	[Token(Token = "0x4000774")]
	[FieldOffset(Offset = "0x38")]
	[Tooltip("Smoothing speed, turning too high could cause jitters")]
	public float speed;

	[Token(Token = "0x4000775")]
	[FieldOffset(Offset = "0x3C")]
	[Tooltip("If true everything in the hand Vvisuals will be disabled/hidden when projection hand is showing")]
	public bool hideHand;

	[Token(Token = "0x4000776")]
	[FieldOffset(Offset = "0x40")]
	[Tooltip("The Object(s) under your main hand (not the projection hand) that contain the MeshRenderer Component(s)")]
	[ShowIf("hideHand")]
	public Transform[] handVisuals;

	[Token(Token = "0x4000777")]
	[FieldOffset(Offset = "0x48")]
	[Tooltip("Should the projection interpolate between the hand pose and the projected grab pose based on the grip input axis")]
	public bool useGrabTransition;

	[Token(Token = "0x4000778")]
	[FieldOffset(Offset = "0x4C")]
	[Tooltip("This offsets the grab transistion by this percent when active [0-1 range]")]
	[EnableIf("useGrabTransition")]
	public float grabTransitionOffset;

	[Token(Token = "0x4000779")]
	[FieldOffset(Offset = "0x50")]
	[Tooltip("This sets the position of the hand based on its [(gripAxis + grabTransitionOffset) * grabDistanceMultiplyer] -> gripAxis is set on the HandControllerLink component on the main hand")]
	[EnableIf("useGrabTransition")]
	public float grabDistanceMultiplyer;

	[Token(Token = "0x400077A")]
	[FieldOffset(Offset = "0x54")]
	[Tooltip("This sets the pose of the hand based on its [(gripAxis + grabTransitionOffset) * grabDistanceMultiplyer] -> gripAxis is set on the HandControllerLink component on the main hand")]
	[EnableIf("useGrabTransition")]
	public float grabTransitionMultiplyer;

	[Token(Token = "0x400077B")]
	[FieldOffset(Offset = "0x58")]
	[DisableIf("useGrabTransition")]
	[Tooltip("This offsets the highlight by this percent when active [0-1 range]")]
	public float grabPercent;

	[Token(Token = "0x400077C")]
	[FieldOffset(Offset = "0x60")]
	[Header("Events")]
	public UnityHandGrabEvent OnStartProjection;

	[Token(Token = "0x400077D")]
	[FieldOffset(Offset = "0x68")]
	public UnityHandGrabEvent OnEndProjection;

	[Token(Token = "0x400077E")]
	[FieldOffset(Offset = "0x70")]
	private HandPoseData lastProjectionPose;

	[Token(Token = "0x400077F")]
	[FieldOffset(Offset = "0xA8")]
	private HandPoseData newProjectionPose;

	[Token(Token = "0x4000780")]
	[FieldOffset(Offset = "0xE0")]
	private Vector3 lastProjectionPosition;

	[Token(Token = "0x4000781")]
	[FieldOffset(Offset = "0xEC")]
	private Quaternion lastProjectionRotation;

	[Token(Token = "0x4000782")]
	[FieldOffset(Offset = "0x100")]
	private Grabbable target;

	[Token(Token = "0x4000783")]
	[FieldOffset(Offset = "0x108")]
	private float startMass;

	[Token(Token = "0x4000784")]
	[FieldOffset(Offset = "0x10C")]
	private float minGrabTime;

	[Token(Token = "0x4000785")]
	[FieldOffset(Offset = "0x110")]
	private float currAmount;

	[Token(Token = "0x4000786")]
	[FieldOffset(Offset = "0x114")]
	private bool tryingGrab;

	[Token(Token = "0x600069C")]
	[Address(RVA = "0x1DE22D0", Offset = "0x1DE12D0", VA = "0x1DE22D0")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600069D")]
	[Address(RVA = "0x1DE2820", Offset = "0x1DE1820", VA = "0x1DE2820")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600069E")]
	[Address(RVA = "0x1DE36C0", Offset = "0x1DE26C0", VA = "0x1DE36C0")]
	private void OnTriggerGrab(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x600069F")]
	[Address(RVA = "0x1DE36CC", Offset = "0x1DE26CC", VA = "0x1DE36CC")]
	private void OnBeforeGrab(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60006A0")]
	[Address(RVA = "0x1DE3898", Offset = "0x1DE2898", VA = "0x1DE3898")]
	private void OnGrab(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60006A1")]
	[Address(RVA = "0x1DE38BC", Offset = "0x1DE28BC", VA = "0x1DE38BC")]
	private void OnRelease(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60006A2")]
	[Address(RVA = "0x1DE3AF0", Offset = "0x1DE2AF0", VA = "0x1DE3AF0")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x60006A3")]
	[Address(RVA = "0x1DE3F18", Offset = "0x1DE2F18", VA = "0x1DE3F18")]
	private void OnProjectionStart(Hand projectionHand, Grabbable target)
	{
	}

	[Token(Token = "0x60006A4")]
	[Address(RVA = "0x1DE3F8C", Offset = "0x1DE2F8C", VA = "0x1DE3F8C")]
	private void OnProjectionEnd(Hand projectionHand, Grabbable target)
	{
	}

	[Token(Token = "0x60006A5")]
	[Address(RVA = "0x1DE2984", Offset = "0x1DE1984", VA = "0x1DE2984")]
	private void ShowProjection(bool show)
	{
	}

	[Token(Token = "0x60006A6")]
	[Address(RVA = "0x1DE3B50", Offset = "0x1DE2B50", VA = "0x1DE3B50")]
	private void SetTarget(Grabbable newTarget)
	{
	}

	[Token(Token = "0x60006A7")]
	[Address(RVA = "0x1DE3E58", Offset = "0x1DE2E58", VA = "0x1DE3E58")]
	private bool IsProjectionActive()
	{
		return default;
	}

	[Token(Token = "0x60006A8")]
	[Address(RVA = "0x1DE4304", Offset = "0x1DE3304", VA = "0x1DE4304")]
	public HandProjector()
	{
	}
}
