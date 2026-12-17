using Il2CppDummyDll;
using NaughtyAttributes;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000E0")]
[RequireComponent(typeof(Grabbable))]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/grabbable/distance-grabbinghttps://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/grabbable/distance-grabbing")]
public class DistanceGrabbable : MonoBehaviour
{
	[Token(Token = "0x40005AA")]
	[FieldOffset(Offset = "0x20")]
	[AutoHeader("Distance Grabbable", 0, 0)]
	public bool ignoreMe;

	[Token(Token = "0x40005AB")]
	[FieldOffset(Offset = "0x21")]
	[Header("Pull")]
	public bool instantPull;

	[Token(Token = "0x40005AC")]
	[FieldOffset(Offset = "0x24")]
	public DistanceGrabType grabType;

	[Token(Token = "0x40005AD")]
	[FieldOffset(Offset = "0x28")]
	[Range(0.4f, 1.1f)]
	[Tooltip("Use this to adjust the angle of the arch that the gameobject follows while shooting towards your hand.")]
	[ShowIf("grabType", DistanceGrabType.Velocity)]
	public float archMultiplier;

	[Token(Token = "0x40005AE")]
	[FieldOffset(Offset = "0x2C")]
	[ShowIf("grabType", DistanceGrabType.Velocity)]
	[Tooltip("Slow down or speed up gravitation to your liking.")]
	public float gravitationVelocity;

	[Token(Token = "0x40005AF")]
	[FieldOffset(Offset = "0x30")]
	[Header("Rotation")]
	[Tooltip("This enables rotation which makes the gameobject orient to the rotation of you hand as it moves through the air. All below rotation variables have no use when this is false.")]
	[ShowIf("grabType", DistanceGrabType.Velocity)]
	public bool rotate;

	[Token(Token = "0x40005B0")]
	[FieldOffset(Offset = "0x34")]
	[Tooltip("Speed that the object orients to the rotation of your hand.")]
	[ShowIf("grabType", DistanceGrabType.Velocity)]
	public float rotationSpeed;

	[Token(Token = "0x40005B1")]
	[FieldOffset(Offset = "0x38")]
	[Tooltip("Whether or not to ignore all highlights including default highlights on HandPointGrab")]
	[AutoToggleHeader("Enable Highlighting", 0, 0)]
	public bool ignoreHighlights;

	[Token(Token = "0x40005B2")]
	[FieldOffset(Offset = "0x40")]
	[Tooltip("Highlight targeted material to use - defaults to HandPointGrab materials if none")]
	[EnableIf("ignoreHighlights")]
	public Material targetedMaterial;

	[Token(Token = "0x40005B3")]
	[FieldOffset(Offset = "0x48")]
	[Tooltip("Highlight selected material to use - defaults to HandPointGrab materials if none")]
	[EnableIf("ignoreHighlights")]
	public Material selectedMaterial;

	[Token(Token = "0x40005B4")]
	[FieldOffset(Offset = "0x50")]
	[AutoToggleHeader("Show Events", 0, 0)]
	public bool showEvents;

	[Token(Token = "0x40005B5")]
	[FieldOffset(Offset = "0x58")]
	[ShowIf("showEvents")]
	public UnityHandGrabEvent OnPull;

	[Token(Token = "0x40005B6")]
	[FieldOffset(Offset = "0x60")]
	[ShowIf("showEvents")]
	[Tooltip("Called when the object has been targeted/aimed at by the pointer")]
	[Space]
	public UnityHandGrabEvent StartTargeting;

	[Token(Token = "0x40005B7")]
	[FieldOffset(Offset = "0x68")]
	[ShowIf("showEvents")]
	public UnityHandGrabEvent StopTargeting;

	[Token(Token = "0x40005B8")]
	[FieldOffset(Offset = "0x70")]
	[Space]
	[Tooltip("Called when the object has been selected before being pulled or flicked")]
	[ShowIf("showEvents")]
	public UnityHandGrabEvent StartSelecting;

	[Token(Token = "0x40005B9")]
	[FieldOffset(Offset = "0x78")]
	[ShowIf("showEvents")]
	public UnityHandGrabEvent StopSelecting;

	[Token(Token = "0x40005BA")]
	[FieldOffset(Offset = "0x80")]
	public HandGrabEvent OnPullCanceled;

	[Token(Token = "0x40005BB")]
	[FieldOffset(Offset = "0x88")]
	internal Grabbable grabbable;

	[Token(Token = "0x40005BC")]
	[FieldOffset(Offset = "0x90")]
	private Transform target;

	[Token(Token = "0x40005BD")]
	[FieldOffset(Offset = "0x98")]
	private Vector3 calculatedNecessaryVelocity;

	[Token(Token = "0x40005BE")]
	[FieldOffset(Offset = "0xA4")]
	private bool gravitationEnabled;

	[Token(Token = "0x40005BF")]
	[FieldOffset(Offset = "0xA5")]
	private bool gravitationMethodBegun;

	[Token(Token = "0x40005C0")]
	[FieldOffset(Offset = "0xA6")]
	private bool pullStarted;

	[Token(Token = "0x40005C1")]
	[FieldOffset(Offset = "0xA8")]
	private Rigidbody body;

	[Token(Token = "0x40005C2")]
	[FieldOffset(Offset = "0xB0")]
	private float timePassedSincePull;

	[Token(Token = "0x40005C3")]
	[FieldOffset(Offset = "0xB4")]
	private Vector3 lastGravitationVelocity;

	[Token(Token = "0x60004D7")]
	[Address(RVA = "0x1DC24C4", Offset = "0x1DC14C4", VA = "0x1DC24C4")]
	private void Start()
	{
	}

	[Token(Token = "0x60004D8")]
	[Address(RVA = "0x1DC25F0", Offset = "0x1DC15F0", VA = "0x1DC25F0")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x60004D9")]
	[Address(RVA = "0x1DC2774", Offset = "0x1DC1774", VA = "0x1DC2774")]
	private void FollowHandRotation()
	{
	}

	[Token(Token = "0x60004DA")]
	[Address(RVA = "0x1DC2854", Offset = "0x1DC1854", VA = "0x1DC2854")]
	private void GravitateTowardsHand()
	{
	}

	[Token(Token = "0x60004DB")]
	[Address(RVA = "0x1DC26AC", Offset = "0x1DC16AC", VA = "0x1DC26AC")]
	private void InitialVelocityPushToHand()
	{
	}

	[Token(Token = "0x60004DC")]
	[Address(RVA = "0x1DC2ADC", Offset = "0x1DC1ADC", VA = "0x1DC2ADC")]
	private void OnCollisionEnter(Collision collision)
	{
	}

	[Token(Token = "0x60004DD")]
	[Address(RVA = "0x1DC2A1C", Offset = "0x1DC1A1C", VA = "0x1DC2A1C")]
	private Vector3 CalculateTrajectoryVelocity(Vector3 origin, Vector3 target, float t)
	{
		return default;
	}

	[Token(Token = "0x60004DE")]
	[Address(RVA = "0x1DC2B40", Offset = "0x1DC1B40", VA = "0x1DC2B40")]
	public void SetTarget(Transform theObject)
	{
	}

	[Token(Token = "0x60004DF")]
	[Address(RVA = "0x1DC2B1C", Offset = "0x1DC1B1C", VA = "0x1DC2B1C")]
	public void CancelTarget()
	{
	}

	[Token(Token = "0x60004E0")]
	[Address(RVA = "0x1DC2B64", Offset = "0x1DC1B64", VA = "0x1DC2B64")]
	public DistanceGrabbable()
	{
	}
}
