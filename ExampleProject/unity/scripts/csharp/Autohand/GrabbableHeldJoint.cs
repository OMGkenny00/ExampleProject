using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000CF")]
[DefaultExecutionOrder(10)]
[RequireComponent(typeof(Grabbable))]
public class GrabbableHeldJoint : MonoBehaviour
{
	[Token(Token = "0x40004E1")]
	[FieldOffset(Offset = "0x20")]
	[Tooltip("The grabbable that this grabbable is connected to")]
	public Grabbable connectedGrabbable;

	[Token(Token = "0x40004E2")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("Offsets the center of this joint")]
	public Vector3 pivotOffset;

	[Token(Token = "0x40004E3")]
	[FieldOffset(Offset = "0x34")]
	[Tooltip("This will multiply the hands strength while holding this grabbable to give it more or less positional priority while holding this joint as a second hand (good to reduce when you dont want this joint having movement priority while being held)")]
	public float heldMassScale;

	[Token(Token = "0x40004E4")]
	[FieldOffset(Offset = "0x38")]
	[Space]
	[Tooltip("The maximum distance this joint is allowed to move in the local positive x-axis")]
	public float xMaxLimit;

	[Token(Token = "0x40004E5")]
	[FieldOffset(Offset = "0x3C")]
	[Tooltip("The maximum distance this joint is allowed to move in the local negative x-axis")]
	public float xMinLimit;

	[Token(Token = "0x40004E6")]
	[FieldOffset(Offset = "0x40")]
	[Tooltip("This will force the joint back into its center position based on the given spring strength while not being held along this axis")]
	public float xSpring;

	[Token(Token = "0x40004E7")]
	[FieldOffset(Offset = "0x44")]
	[Space]
	[Tooltip("The maximum distance this joint is allowed to move in the local positive y-axis")]
	public float yMaxLimit;

	[Token(Token = "0x40004E8")]
	[FieldOffset(Offset = "0x48")]
	[Tooltip("The maximum distance this joint is allowed to move in the local negative y-axis")]
	public float yMinLimit;

	[Token(Token = "0x40004E9")]
	[FieldOffset(Offset = "0x4C")]
	[Tooltip("This will force the joint back into its center position based on the given spring strength while not being held along this axis")]
	public float ySpring;

	[Token(Token = "0x40004EA")]
	[FieldOffset(Offset = "0x50")]
	[Space]
	[Tooltip("The maximum distance this joint is allowed to move in the local positive z-axis")]
	public float zMaxLimit;

	[Token(Token = "0x40004EB")]
	[FieldOffset(Offset = "0x54")]
	[Tooltip("The maximum distance this joint is allowed to move in the local negative z-axis")]
	public float zMinLimit;

	[Token(Token = "0x40004EC")]
	[FieldOffset(Offset = "0x58")]
	[Tooltip("This will force the joint back into its center position based on the given spring strength while not being held along this axis")]
	public float zSpring;

	[Token(Token = "0x40004ED")]
	[FieldOffset(Offset = "0x5C")]
	[Space]
	[Range(0f, 1f)]
	[Tooltip("The percentage from the min/max distance needed to trigger the event, good for creating a buffer for the event to trigger slightly before the max range to help prevent missed event")]
	public float eventOffset;

	[Token(Token = "0x40004EE")]
	[FieldOffset(Offset = "0x60")]
	public UnityHandGrabEvent OnMinDistanceEvent;

	[Token(Token = "0x40004EF")]
	[FieldOffset(Offset = "0x68")]
	public UnityHandGrabEvent OnMaxDistanceEvent;

	[Token(Token = "0x40004F0")]
	[FieldOffset(Offset = "0x70")]
	private bool triggeredMaxEvent;

	[Token(Token = "0x40004F1")]
	[FieldOffset(Offset = "0x71")]
	private bool triggeredMinEvent;

	[Token(Token = "0x40004F2")]
	[FieldOffset(Offset = "0x74")]
	private Vector3 handLocalPosition;

	[Token(Token = "0x40004F3")]
	[FieldOffset(Offset = "0x80")]
	private Vector3 localPosition;

	[Token(Token = "0x40004F4")]
	[FieldOffset(Offset = "0x8C")]
	private Vector3 localTargetPosition;

	[Token(Token = "0x40004F5")]
	[FieldOffset(Offset = "0x98")]
	private Grabbable grabbable;

	[Token(Token = "0x40004F6")]
	[FieldOffset(Offset = "0xA0")]
	private Vector3 localOrigin;

	[Token(Token = "0x40004F7")]
	[FieldOffset(Offset = "0xB0")]
	private Hand jointHand;

	[Token(Token = "0x6000470")]
	[Address(RVA = "0x1DBACBC", Offset = "0x1DB9CBC", VA = "0x1DBACBC")]
	public void Awake()
	{
	}

	[Token(Token = "0x6000471")]
	[Address(RVA = "0x1DBAEE0", Offset = "0x1DB9EE0", VA = "0x1DBAEE0")]
	public void ResetOrigin()
	{
	}

	[Token(Token = "0x6000472")]
	[Address(RVA = "0x1DBAF54", Offset = "0x1DB9F54", VA = "0x1DBAF54")]
	internal void OnGrabbed(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x6000473")]
	[Address(RVA = "0x1DBAFAC", Offset = "0x1DB9FAC", VA = "0x1DBAFAC")]
	private void OnReleased(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x6000474")]
	[Address(RVA = "0x1DBB008", Offset = "0x1DBA008", VA = "0x1DBB008")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x6000475")]
	[Address(RVA = "0x1DB9AAC", Offset = "0x1DB8AAC", VA = "0x1DB9AAC")]
	public void SetJointMax()
	{
	}

	[Token(Token = "0x6000476")]
	[Address(RVA = "0x1DB9A24", Offset = "0x1DB8A24", VA = "0x1DB9A24")]
	public void SetJointMin()
	{
	}

	[Token(Token = "0x6000477")]
	[Address(RVA = "0x1DBB00C", Offset = "0x1DBA00C", VA = "0x1DBB00C")]
	public void UpdateJoint()
	{
	}

	[Token(Token = "0x6000478")]
	[Address(RVA = "0x1DBB630", Offset = "0x1DBA630", VA = "0x1DBB630")]
	public GrabbableHeldJoint()
	{
	}
}
