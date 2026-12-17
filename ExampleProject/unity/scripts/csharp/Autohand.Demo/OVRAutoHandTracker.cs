using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000153")]
[RequireComponent(typeof(OVRSkeleton))]
[DefaultExecutionOrder(1)]
public class OVRAutoHandTracker : MonoBehaviour
{
	[Token(Token = "0x4000974")]
	[FieldOffset(Offset = "0x20")]
	private OVRSkeleton skeleton;

	[Token(Token = "0x4000975")]
	[FieldOffset(Offset = "0x28")]
	private float indexBend;

	[Token(Token = "0x4000976")]
	[FieldOffset(Offset = "0x2C")]
	private float middleBend;

	[Token(Token = "0x4000977")]
	[FieldOffset(Offset = "0x30")]
	private float ringBend;

	[Token(Token = "0x4000978")]
	[FieldOffset(Offset = "0x34")]
	private float pinkyBend;

	[Token(Token = "0x4000979")]
	[FieldOffset(Offset = "0x38")]
	private float thumbBend;

	[Token(Token = "0x400097A")]
	[FieldOffset(Offset = "0x3C")]
	private Quaternion lastIndexFingerRot1;

	[Token(Token = "0x400097B")]
	[FieldOffset(Offset = "0x4C")]
	private Quaternion lastIndexFingerRot2;

	[Token(Token = "0x400097C")]
	[FieldOffset(Offset = "0x5C")]
	private Quaternion lastMiddleFingerRot1;

	[Token(Token = "0x400097D")]
	[FieldOffset(Offset = "0x6C")]
	private Quaternion lastMiddleFingerRot2;

	[Token(Token = "0x400097E")]
	[FieldOffset(Offset = "0x7C")]
	private Quaternion lastRingFingerRot1;

	[Token(Token = "0x400097F")]
	[FieldOffset(Offset = "0x8C")]
	private Quaternion lastRingFingerRot2;

	[Token(Token = "0x4000980")]
	[FieldOffset(Offset = "0x9C")]
	private Quaternion lastPinkyFingerRot1;

	[Token(Token = "0x4000981")]
	[FieldOffset(Offset = "0xAC")]
	private Quaternion lastPinkyFingerRot2;

	[Token(Token = "0x4000982")]
	[FieldOffset(Offset = "0xBC")]
	private Quaternion lastThumbFingerRot1;

	[Token(Token = "0x4000983")]
	[FieldOffset(Offset = "0xCC")]
	private Quaternion lastThumbFingerRot2;

	[Token(Token = "0x4000984")]
	[FieldOffset(Offset = "0xDC")]
	private Quaternion lastThumbFingerRot3;

	[Token(Token = "0x4000985")]
	[FieldOffset(Offset = "0xF0")]
	public Hand hand;

	[Token(Token = "0x4000986")]
	[FieldOffset(Offset = "0xF8")]
	[Header("Bend Fingers")]
	public Finger thumb;

	[Token(Token = "0x4000987")]
	[FieldOffset(Offset = "0x100")]
	public Finger index;

	[Token(Token = "0x4000988")]
	[FieldOffset(Offset = "0x108")]
	public Finger middle;

	[Token(Token = "0x4000989")]
	[FieldOffset(Offset = "0x110")]
	public Finger ring;

	[Token(Token = "0x400098A")]
	[FieldOffset(Offset = "0x118")]
	public Finger pinky;

	[Token(Token = "0x400098B")]
	[FieldOffset(Offset = "0x120")]
	[Tooltip("Allows fingers to move while holding an object")]
	[Space]
	public bool freeFingers;

	[Token(Token = "0x400098C")]
	[FieldOffset(Offset = "0x128")]
	[Header("Grab Action")]
	[Space]
	[Tooltip("The required fingers to be bent to the required finger bend to call the grab event, all of these fingers needs to be past the required bend value [Represents AND]")]
	public FingerBend[] grabFingersRequired;

	[Token(Token = "0x400098D")]
	[FieldOffset(Offset = "0x130")]
	[Tooltip("The required fingers to be bent to the required finger bend to call the squeeze event, all of these fingers needs to be past the required bend value [Represents AND]")]
	[Space]
	[Header("Squeeze Action")]
	public FingerBend[] squeezeFingersRequired;

	[Token(Token = "0x400098E")]
	[FieldOffset(Offset = "0x138")]
	private bool grabbing;

	[Token(Token = "0x400098F")]
	[FieldOffset(Offset = "0x139")]
	private bool squeezing;

	[Token(Token = "0x4000990")]
	[FieldOffset(Offset = "0x140")]
	private Rigidbody body;

	[Token(Token = "0x4000991")]
	[FieldOffset(Offset = "0x148")]
	private CollisionDetectionMode mode;

	[Token(Token = "0x6000887")]
	[Address(RVA = "0x1E06A04", Offset = "0x1E05A04", VA = "0x1E06A04")]
	public float GetFingerCurl(OVRFingerEnum finger)
	{
		return default;
	}

	[Token(Token = "0x6000888")]
	[Address(RVA = "0x1E06A64", Offset = "0x1E05A64", VA = "0x1E06A64")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000889")]
	[Address(RVA = "0x1E06B10", Offset = "0x1E05B10", VA = "0x1E06B10")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600088A")]
	[Address(RVA = "0x1E06B30", Offset = "0x1E05B30", VA = "0x1E06B30")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600088B")]
	[Address(RVA = "0x1E06BBC", Offset = "0x1E05BBC", VA = "0x1E06BBC")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x600088C")]
	[Address(RVA = "0x1E07578", Offset = "0x1E06578", VA = "0x1E07578")]
	public bool IsGrabbing()
	{
		return default;
	}

	[Token(Token = "0x600088D")]
	[Address(RVA = "0x1E075FC", Offset = "0x1E065FC", VA = "0x1E075FC")]
	public bool IsSqueezing()
	{
		return default;
	}

	[Token(Token = "0x600088E")]
	[Address(RVA = "0x1E07680", Offset = "0x1E06680", VA = "0x1E07680")]
	public OVRAutoHandTracker()
	{
	}
}
