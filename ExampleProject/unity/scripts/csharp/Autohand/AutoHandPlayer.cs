using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Serialization;

namespace Autohand;

[Token(Token = "0x2000131")]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand-3.1/auto-hand-player")]
[DefaultExecutionOrder(1)]
[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(Rigidbody))]
public class AutoHandPlayer : MonoBehaviour
{
	[Token(Token = "0x2000132")]
	[CompilerGenerated]
	private sealed class _003CCheckForTrackingStart_003Ed__92 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40008B1")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40008B2")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40008B3")]
		[FieldOffset(Offset = "0x20")]
		public AutoHandPlayer _003C_003E4__this;

		[Token(Token = "0x170000BC")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60007BD")]
			[Address(RVA = "0x1DFA4A4", Offset = "0x1DF94A4", VA = "0x1DFA4A4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170000BD")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60007BF")]
			[Address(RVA = "0x1DFA4E4", Offset = "0x1DF94E4", VA = "0x1DFA4E4", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60007BA")]
		[Address(RVA = "0x1DFA274", Offset = "0x1DF9274", VA = "0x1DFA274")]
		[DebuggerHidden]
		public _003CCheckForTrackingStart_003Ed__92(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60007BB")]
		[Address(RVA = "0x1DFA29C", Offset = "0x1DF929C", VA = "0x1DFA29C", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60007BC")]
		[Address(RVA = "0x1DFA2A0", Offset = "0x1DF92A0", VA = "0x1DFA2A0", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60007BE")]
		[Address(RVA = "0x1DFA4AC", Offset = "0x1DF94AC", VA = "0x1DFA4AC", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x2000133")]
	[CompilerGenerated]
	private sealed class _003CDisableGroundingSecondsRoutine_003Ed__118 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40008B4")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40008B5")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40008B6")]
		[FieldOffset(Offset = "0x20")]
		public AutoHandPlayer _003C_003E4__this;

		[Token(Token = "0x40008B7")]
		[FieldOffset(Offset = "0x28")]
		public float seconds;

		[Token(Token = "0x170000BE")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60007C3")]
			[Address(RVA = "0x1DFA5E4", Offset = "0x1DF95E4", VA = "0x1DFA5E4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170000BF")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60007C5")]
			[Address(RVA = "0x1DFA624", Offset = "0x1DF9624", VA = "0x1DFA624", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60007C0")]
		[Address(RVA = "0x1DFA4EC", Offset = "0x1DF94EC", VA = "0x1DFA4EC")]
		[DebuggerHidden]
		public _003CDisableGroundingSecondsRoutine_003Ed__118(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60007C1")]
		[Address(RVA = "0x1DFA514", Offset = "0x1DF9514", VA = "0x1DFA514", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60007C2")]
		[Address(RVA = "0x1DFA518", Offset = "0x1DF9518", VA = "0x1DFA518", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60007C4")]
		[Address(RVA = "0x1DFA5EC", Offset = "0x1DF95EC", VA = "0x1DFA5EC", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x400085E")]
	[FieldOffset(Offset = "0x0")]
	private static bool notFound;

	[Token(Token = "0x400085F")]
	[FieldOffset(Offset = "0x8")]
	public static AutoHandPlayer _Instance;

	[Token(Token = "0x4000860")]
	[FieldOffset(Offset = "0x20")]
	[AutoHeader("Auto Hand Player", 0, 0)]
	public bool ignoreMe;

	[Token(Token = "0x4000861")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("The tracked headCamera object")]
	public Camera headCamera;

	[Token(Token = "0x4000862")]
	[FieldOffset(Offset = "0x30")]
	[Tooltip("The object that represents the forward direction movement, usually should be set as the camera or a tracked controller")]
	public Transform forwardFollow;

	[Token(Token = "0x4000863")]
	[FieldOffset(Offset = "0x38")]
	[Tooltip("This should NOT be a child of this body. This should be a GameObject that contains all the tracked objects (head/controllers)")]
	public Transform trackingContainer;

	[Token(Token = "0x4000864")]
	[FieldOffset(Offset = "0x40")]
	public Hand handRight;

	[Token(Token = "0x4000865")]
	[FieldOffset(Offset = "0x48")]
	public Hand handLeft;

	[Token(Token = "0x4000866")]
	[FieldOffset(Offset = "0x50")]
	[AutoToggleHeader("Movement", 0, 0)]
	public bool useMovement;

	[Token(Token = "0x4000867")]
	[FieldOffset(Offset = "0x54")]
	[FormerlySerializedAs("moveSpeed")]
	[EnableIf("useMovement")]
	[Tooltip("Movement speed when isGrounded")]
	public float maxMoveSpeed;

	[Token(Token = "0x4000868")]
	[FieldOffset(Offset = "0x58")]
	[EnableIf("useMovement")]
	[Tooltip("Movement acceleration when isGrounded")]
	public float moveAcceleration;

	[Token(Token = "0x4000869")]
	[FieldOffset(Offset = "0x5C")]
	[EnableIf("useMovement")]
	[Tooltip("Whether or not to use snap turning or smooth turning")]
	[Min(0f)]
	public RotationType rotationType;

	[Token(Token = "0x400086A")]
	[FieldOffset(Offset = "0x60")]
	[Tooltip("turn speed when not using snap turning - if snap turning, represents angle per snap")]
	public float snapTurnAngle;

	[Token(Token = "0x400086B")]
	[FieldOffset(Offset = "0x64")]
	public float smoothTurnSpeed;

	[Token(Token = "0x400086C")]
	[FieldOffset(Offset = "0x68")]
	[AutoToggleHeader("Height", 0, 0)]
	public bool showHeight;

	[Token(Token = "0x400086D")]
	[FieldOffset(Offset = "0x6C")]
	[ShowIf("showHeight")]
	[Tooltip("Smooths camera upward movement when stepping up")]
	public float heightSmoothSpeed;

	[Token(Token = "0x400086E")]
	[FieldOffset(Offset = "0x70")]
	[ShowIf("showHeight")]
	public float heightOffset;

	[Token(Token = "0x400086F")]
	[FieldOffset(Offset = "0x74")]
	[ShowIf("showHeight")]
	public bool crouching;

	[Token(Token = "0x4000870")]
	[FieldOffset(Offset = "0x78")]
	[ShowIf("showHeight")]
	public float crouchHeight;

	[Token(Token = "0x4000871")]
	[FieldOffset(Offset = "0x7C")]
	[ShowIf("showHeight")]
	[Tooltip("Whether or not the capsule height should be adjusted to match the headCamera height")]
	public bool autoAdjustColliderHeight;

	[Token(Token = "0x4000872")]
	[FieldOffset(Offset = "0x80")]
	[Tooltip("Minimum and maximum auto adjusted height, to adjust height without auto adjustment change capsule collider height instead")]
	[ShowIf("showHeight")]
	public Vector2 minMaxHeight;

	[Token(Token = "0x4000873")]
	[FieldOffset(Offset = "0x88")]
	[ShowIf("showHeight")]
	public bool useHeadCollision;

	[Token(Token = "0x4000874")]
	[FieldOffset(Offset = "0x8C")]
	[ShowIf("showHeight")]
	public float headRadius;

	[Token(Token = "0x4000875")]
	[FieldOffset(Offset = "0x90")]
	[AutoToggleHeader("Use Grounding", 0, 0)]
	public bool useGrounding;

	[Token(Token = "0x4000876")]
	[FieldOffset(Offset = "0x94")]
	[EnableIf("useGrounding")]
	[Min(0f)]
	[Tooltip("Maximum height that the body can step up onto")]
	public float maxStepHeight;

	[Token(Token = "0x4000877")]
	[FieldOffset(Offset = "0x98")]
	[Min(0f)]
	[Tooltip("Maximum angle the player can walk on")]
	[EnableIf("useGrounding")]
	public float maxStepAngle;

	[Token(Token = "0x4000878")]
	[FieldOffset(Offset = "0x9C")]
	[Tooltip("The layers that count as ground")]
	[EnableIf("useGrounding")]
	public LayerMask groundLayerMask;

	[Token(Token = "0x4000879")]
	[FieldOffset(Offset = "0xA0")]
	[EnableIf("useGrounding")]
	[Tooltip("Movement acceleration when isGrounded")]
	public float groundedDrag;

	[Token(Token = "0x400087A")]
	[FieldOffset(Offset = "0xA4")]
	[Tooltip("Movement acceleration when grounding is disabled")]
	public float flyingDrag;

	[Token(Token = "0x400087B")]
	[FieldOffset(Offset = "0xA8")]
	[Tooltip("Whether or not the player can use Climbable objects  (Objects with the Climbable component)")]
	[AutoToggleHeader("Enable Climbing", 0, 0)]
	public bool allowClimbing;

	[Token(Token = "0x400087C")]
	[FieldOffset(Offset = "0xA9")]
	[Tooltip("Whether or not the player move while climbing")]
	[ShowIf("allowClimbing")]
	public bool allowClimbingMovement;

	[Token(Token = "0x400087D")]
	[FieldOffset(Offset = "0xAC")]
	[Tooltip("How quickly the player can climb")]
	[ShowIf("allowClimbing")]
	public Vector3 climbingStrength;

	[Token(Token = "0x400087E")]
	[FieldOffset(Offset = "0xB8")]
	public float climbingAcceleration;

	[Token(Token = "0x400087F")]
	[FieldOffset(Offset = "0xBC")]
	public float climbingDrag;

	[Token(Token = "0x4000880")]
	[FieldOffset(Offset = "0xC0")]
	[Tooltip("Inscreases the step height while climbing up to make it easier to step up onto a surface")]
	public float climbUpStepHeightMultiplier;

	[Token(Token = "0x4000881")]
	[FieldOffset(Offset = "0xC4")]
	[AutoToggleHeader("Enable Pushing", 0, 0)]
	[Tooltip("Whether or not the player can use Pushable objects (Objects with the Pushable component)")]
	public bool allowBodyPushing;

	[Token(Token = "0x4000882")]
	[FieldOffset(Offset = "0xC8")]
	[EnableIf("allowBodyPushing")]
	[Tooltip("How quickly the player can climb")]
	public Vector3 pushingStrength;

	[Token(Token = "0x4000883")]
	[FieldOffset(Offset = "0xD4")]
	public float pushingAcceleration;

	[Token(Token = "0x4000884")]
	[FieldOffset(Offset = "0xD8")]
	public float pushingDrag;

	[Token(Token = "0x4000885")]
	[FieldOffset(Offset = "0xDC")]
	[Tooltip("Inscreases the step height while pushing up to make it easier to step up onto a surface")]
	public float pushUpStepHeightMultiplier;

	[Token(Token = "0x4000886")]
	[FieldOffset(Offset = "0xE0")]
	[Tooltip("Platforms will move the player with them. A platform is an object with the Transform component on it")]
	[AutoToggleHeader("Enable Platforming", 0, 0)]
	public bool allowPlatforms;

	[Token(Token = "0x4000887")]
	[FieldOffset(Offset = "0xE4")]
	[Tooltip("The layers that platforming will be enabled on, will not work with layers that the HandPlayer can't collide with")]
	[EnableIf("useGrounding")]
	public LayerMask platformingLayerMask;

	[Token(Token = "0x4000888")]
	[FieldOffset(Offset = "0xE8")]
	public AutoHandPlayerEvent OnSnapTurn;

	[Token(Token = "0x4000889")]
	[FieldOffset(Offset = "0xF0")]
	public AutoHandPlayerEvent OnTeleported;

	[Token(Token = "0x400088A")]
	[FieldOffset(Offset = "0xF8")]
	private float movementDeadzone;

	[Token(Token = "0x400088B")]
	[FieldOffset(Offset = "0xFC")]
	private float turnDeadzone;

	[Token(Token = "0x400088C")]
	public const string HandPlayerLayer = "HandPlayer";

	[Token(Token = "0x400088E")]
	[FieldOffset(Offset = "0x108")]
	private float turnResetzone;

	[Token(Token = "0x400088F")]
	[FieldOffset(Offset = "0x10C")]
	private float groundedOffset;

	[Token(Token = "0x4000890")]
	[FieldOffset(Offset = "0x110")]
	private bool tempDisableGrounding;

	[Token(Token = "0x4000891")]
	[FieldOffset(Offset = "0x118")]
	private HeadPhysicsFollower headPhysicsFollower;

	[Token(Token = "0x4000892")]
	[FieldOffset(Offset = "0x120")]
	private CapsuleCollider bodyCapsule;

	[Token(Token = "0x4000893")]
	[FieldOffset(Offset = "0x128")]
	private Vector3 moveDirection;

	[Token(Token = "0x4000894")]
	[FieldOffset(Offset = "0x134")]
	private float turningAxis;

	[Token(Token = "0x4000895")]
	[FieldOffset(Offset = "0x138")]
	private bool isGrounded;

	[Token(Token = "0x4000896")]
	[FieldOffset(Offset = "0x139")]
	private bool axisReset;

	[Token(Token = "0x4000897")]
	[FieldOffset(Offset = "0x13C")]
	private float playerHeight;

	[Token(Token = "0x4000898")]
	[FieldOffset(Offset = "0x140")]
	private bool lastCrouching;

	[Token(Token = "0x4000899")]
	[FieldOffset(Offset = "0x144")]
	private float lastCrouchingHeight;

	[Token(Token = "0x400089A")]
	[FieldOffset(Offset = "0x148")]
	private Vector3 targetTrackedPos;

	[Token(Token = "0x400089B")]
	[FieldOffset(Offset = "0x154")]
	private Vector3 lastUpdatePosition;

	[Token(Token = "0x400089C")]
	[FieldOffset(Offset = "0x160")]
	private bool editorSelected;

	[Token(Token = "0x400089D")]
	[FieldOffset(Offset = "0x168")]
	private Hand lastRightHand;

	[Token(Token = "0x400089E")]
	[FieldOffset(Offset = "0x170")]
	private Hand lastLeftHand;

	[Token(Token = "0x400089F")]
	[FieldOffset(Offset = "0x178")]
	private Vector3 climbAxis;

	[Token(Token = "0x40008A0")]
	[FieldOffset(Offset = "0x188")]
	private Dictionary<Hand, Climbable> climbing;

	[Token(Token = "0x40008A1")]
	[FieldOffset(Offset = "0x190")]
	private Dictionary<Pushable, Hand> pushRight;

	[Token(Token = "0x40008A2")]
	[FieldOffset(Offset = "0x198")]
	private Dictionary<Pushable, int> pushRightCount;

	[Token(Token = "0x40008A3")]
	[FieldOffset(Offset = "0x1A0")]
	private Dictionary<Pushable, Hand> pushLeft;

	[Token(Token = "0x40008A4")]
	[FieldOffset(Offset = "0x1A8")]
	private Dictionary<Pushable, int> pushLeftCount;

	[Token(Token = "0x40008A5")]
	[FieldOffset(Offset = "0x1B0")]
	private Vector3 pushAxis;

	[Token(Token = "0x40008A6")]
	[FieldOffset(Offset = "0x1BC")]
	private Vector3 lastPlatformPosition;

	[Token(Token = "0x40008A7")]
	[FieldOffset(Offset = "0x1C8")]
	private Quaternion lastPlatformRotation;

	[Token(Token = "0x40008A8")]
	[FieldOffset(Offset = "0x1D8")]
	private RaycastHit closestHit;

	[Token(Token = "0x40008A9")]
	[FieldOffset(Offset = "0x204")]
	private Vector3 targetPosOffset;

	[Token(Token = "0x40008AA")]
	[FieldOffset(Offset = "0x210")]
	private Vector3 offset;

	[Token(Token = "0x40008AB")]
	[FieldOffset(Offset = "0x21C")]
	private RaycastHit newClosestHit;

	[Token(Token = "0x40008AC")]
	[FieldOffset(Offset = "0x248")]
	private float highestPoint;

	[Token(Token = "0x40008AD")]
	[FieldOffset(Offset = "0x24C")]
	private int handPlayerMask;

	[Token(Token = "0x40008AE")]
	[FieldOffset(Offset = "0x250")]
	private bool trackingStarted;

	[Token(Token = "0x40008AF")]
	[FieldOffset(Offset = "0x254")]
	private Vector3 lastHeadPos;

	[Token(Token = "0x40008B0")]
	[FieldOffset(Offset = "0x260")]
	private Coroutine disableGroundingRoutine;

	[Token(Token = "0x170000B9")]
	public static AutoHandPlayer Instance
	{
		[Token(Token = "0x6000786")]
		[Address(RVA = "0x1DF2D58", Offset = "0x1DF1D58", VA = "0x1DF2D58")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000BA")]
	public CapsuleCollider bodyCollider
	{
		[Token(Token = "0x6000787")]
		[Address(RVA = "0x1DF2E70", Offset = "0x1DF1E70", VA = "0x1DF2E70")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000BB")]
	public Rigidbody body
	{
		[Token(Token = "0x6000788")]
		[Address(RVA = "0x1DF2E78", Offset = "0x1DF1E78", VA = "0x1DF2E78")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x6000789")]
		[Address(RVA = "0x1DF2E80", Offset = "0x1DF1E80", VA = "0x1DF2E80")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x600078A")]
	[Address(RVA = "0x1DF2E90", Offset = "0x1DF1E90", VA = "0x1DF2E90", Slot = "4")]
	public virtual void Start()
	{
	}

	[Token(Token = "0x600078B")]
	[Address(RVA = "0x1DF343C", Offset = "0x1DF243C", VA = "0x1DF343C", Slot = "5")]
	protected virtual void OnEnable()
	{
	}

	[Token(Token = "0x600078C")]
	[Address(RVA = "0x1DF3660", Offset = "0x1DF2660", VA = "0x1DF3660", Slot = "6")]
	protected virtual void OnDisable()
	{
	}

	[Token(Token = "0x600078D")]
	[Address(RVA = "0x1DF33C8", Offset = "0x1DF23C8", VA = "0x1DF33C8")]
	[IteratorStateMachine(typeof(_003CCheckForTrackingStart_003Ed__92))]
	private IEnumerator CheckForTrackingStart()
	{
		return null;
	}

	[Token(Token = "0x600078E")]
	[Address(RVA = "0x1DF394C", Offset = "0x1DF294C", VA = "0x1DF394C", Slot = "7")]
	protected virtual void OnHeadTrackingStarted()
	{
	}

	[Token(Token = "0x600078F")]
	[Address(RVA = "0x1DF3108", Offset = "0x1DF2108", VA = "0x1DF3108")]
	private void CreateHeadFollower()
	{
	}

	[Token(Token = "0x6000790")]
	[Address(RVA = "0x1DF3984", Offset = "0x1DF2984", VA = "0x1DF3984")]
	private void CheckHands()
	{
	}

	[Token(Token = "0x6000791")]
	[Address(RVA = "0x1DF345C", Offset = "0x1DF245C", VA = "0x1DF345C")]
	private void EnableHand(Hand hand)
	{
	}

	[Token(Token = "0x6000792")]
	[Address(RVA = "0x1DF3680", Offset = "0x1DF2680", VA = "0x1DF3680")]
	private void DisableHand(Hand hand)
	{
	}

	[Token(Token = "0x6000793")]
	[Address(RVA = "0x1DF3A70", Offset = "0x1DF2A70", VA = "0x1DF3A70")]
	private void OnHandGrab(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x6000794")]
	[Address(RVA = "0x1DF3B1C", Offset = "0x1DF2B1C", VA = "0x1DF3B1C")]
	private void OnHandRelease(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x6000795")]
	[Address(RVA = "0x1DF3CD4", Offset = "0x1DF2CD4", VA = "0x1DF3CD4")]
	public void IgnoreCollider(Collider col, bool ignore)
	{
	}

	[Token(Token = "0x6000796")]
	[Address(RVA = "0x1DF3D6C", Offset = "0x1DF2D6C", VA = "0x1DF3D6C", Slot = "8")]
	public virtual void Move(Vector2 axis, bool useDeadzone = true, bool useRelativeDirection = false)
	{
	}

	[Token(Token = "0x6000797")]
	[Address(RVA = "0x1DF3DF4", Offset = "0x1DF2DF4", VA = "0x1DF3DF4", Slot = "9")]
	public virtual void Turn(float turnAxis)
	{
	}

	[Token(Token = "0x6000798")]
	[Address(RVA = "0x1DF3E10", Offset = "0x1DF2E10", VA = "0x1DF3E10")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6000799")]
	[Address(RVA = "0x1DF3E54", Offset = "0x1DF2E54", VA = "0x1DF3E54", Slot = "10")]
	protected virtual void FixedUpdate()
	{
	}

	[Token(Token = "0x600079A")]
	[Address(RVA = "0x1DF4678", Offset = "0x1DF3678", VA = "0x1DF4678", Slot = "11")]
	protected virtual void UpdateRigidbody()
	{
	}

	[Token(Token = "0x600079B")]
	[Address(RVA = "0x1DF58D8", Offset = "0x1DF48D8", VA = "0x1DF58D8", Slot = "12")]
	protected virtual void UpdateTrackedObjects()
	{
	}

	[Token(Token = "0x600079C")]
	[Address(RVA = "0x1DF50AC", Offset = "0x1DF40AC", VA = "0x1DF50AC")]
	private void SyncBodyHead()
	{
	}

	[Token(Token = "0x600079D")]
	[Address(RVA = "0x1DF65E8", Offset = "0x1DF55E8", VA = "0x1DF65E8", Slot = "13")]
	protected virtual bool CanInputMove()
	{
		return default;
	}

	[Token(Token = "0x600079E")]
	[Address(RVA = "0x1DF6610", Offset = "0x1DF5610", VA = "0x1DF6610", Slot = "14")]
	protected virtual void UpdateTurn(float deltaTime)
	{
	}

	[Token(Token = "0x600079F")]
	[Address(RVA = "0x1DF6CBC", Offset = "0x1DF5CBC", VA = "0x1DF6CBC", Slot = "15")]
	protected virtual void Ground()
	{
	}

	[Token(Token = "0x60007A0")]
	[Address(RVA = "0x1DF7518", Offset = "0x1DF6518", VA = "0x1DF7518")]
	public bool IsGrounded()
	{
		return default;
	}

	[Token(Token = "0x60007A1")]
	[Address(RVA = "0x1DF7520", Offset = "0x1DF6520", VA = "0x1DF7520")]
	public void ToggleFlying()
	{
	}

	[Token(Token = "0x60007A2")]
	[Address(RVA = "0x1DF7554", Offset = "0x1DF6554", VA = "0x1DF7554", Slot = "16")]
	protected virtual void UpdatePlayerHeight()
	{
	}

	[Token(Token = "0x60007A3")]
	[Address(RVA = "0x1DF3EF8", Offset = "0x1DF2EF8", VA = "0x1DF3EF8")]
	protected void UpdatePlatform()
	{
	}

	[Token(Token = "0x60007A4")]
	[Address(RVA = "0x1DF767C", Offset = "0x1DF667C", VA = "0x1DF767C")]
	public void Jump(float jumpPower = 1f)
	{
	}

	[Token(Token = "0x60007A5")]
	[Address(RVA = "0x1DF7734", Offset = "0x1DF6734", VA = "0x1DF7734")]
	public void DisableGrounding(float seconds)
	{
	}

	[Token(Token = "0x60007A6")]
	[Address(RVA = "0x1DF7798", Offset = "0x1DF6798", VA = "0x1DF7798")]
	[IteratorStateMachine(typeof(_003CDisableGroundingSecondsRoutine_003Ed__118))]
	private IEnumerator DisableGroundingSecondsRoutine(float seconds)
	{
		return null;
	}

	[Token(Token = "0x60007A7")]
	[Address(RVA = "0x1DF781C", Offset = "0x1DF681C", VA = "0x1DF781C")]
	public void AddVelocity(Vector3 force, ForceMode mode = ForceMode.Acceleration)
	{
	}

	[Token(Token = "0x60007A8")]
	[Address(RVA = "0x1DF7838", Offset = "0x1DF6838", VA = "0x1DF7838", Slot = "17")]
	protected virtual void StartPush(Hand hand, GameObject other)
	{
	}

	[Token(Token = "0x60007A9")]
	[Address(RVA = "0x1DF7A7C", Offset = "0x1DF6A7C", VA = "0x1DF7A7C", Slot = "18")]
	protected virtual void StopPush(Hand hand, GameObject other)
	{
	}

	[Token(Token = "0x60007AA")]
	[Address(RVA = "0x1DF7C88", Offset = "0x1DF6C88", VA = "0x1DF7C88", Slot = "19")]
	protected virtual void StartGrabPush(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60007AB")]
	[Address(RVA = "0x1DF7E08", Offset = "0x1DF6E08", VA = "0x1DF7E08", Slot = "20")]
	protected virtual void EndGrabPush(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60007AC")]
	[Address(RVA = "0x1DF7F8C", Offset = "0x1DF6F8C", VA = "0x1DF7F8C", Slot = "21")]
	protected virtual void ApplyPushingForce()
	{
	}

	[Token(Token = "0x60007AD")]
	[Address(RVA = "0x1DF85A8", Offset = "0x1DF75A8", VA = "0x1DF85A8")]
	public bool IsPushing()
	{
		return default;
	}

	[Token(Token = "0x60007AE")]
	[Address(RVA = "0x1DF87E4", Offset = "0x1DF77E4", VA = "0x1DF87E4", Slot = "22")]
	protected virtual void StartClimb(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60007AF")]
	[Address(RVA = "0x1DF89D8", Offset = "0x1DF79D8", VA = "0x1DF89D8", Slot = "23")]
	protected virtual void EndClimb(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60007B0")]
	[Address(RVA = "0x1DF8B94", Offset = "0x1DF7B94", VA = "0x1DF8B94", Slot = "24")]
	protected virtual void ApplyClimbingForce()
	{
	}

	[Token(Token = "0x60007B1")]
	[Address(RVA = "0x1DF4F28", Offset = "0x1DF3F28", VA = "0x1DF4F28")]
	public bool IsClimbing()
	{
		return default;
	}

	[Token(Token = "0x60007B2")]
	[Address(RVA = "0x1DF8EA4", Offset = "0x1DF7EA4", VA = "0x1DF8EA4", Slot = "25")]
	public virtual void SetPosition(Vector3 position)
	{
	}

	[Token(Token = "0x60007B3")]
	[Address(RVA = "0x1DF8F2C", Offset = "0x1DF7F2C", VA = "0x1DF8F2C", Slot = "26")]
	public virtual void SetPosition(Vector3 position, Quaternion rotation)
	{
	}

	[Token(Token = "0x60007B4")]
	[Address(RVA = "0x1DF9564", Offset = "0x1DF8564", VA = "0x1DF9564", Slot = "27")]
	public virtual void SetRotation(Quaternion rotation)
	{
	}

	[Token(Token = "0x60007B5")]
	[Address(RVA = "0x1DF99BC", Offset = "0x1DF89BC", VA = "0x1DF99BC", Slot = "28")]
	public virtual void AddRotation(Quaternion addRotation)
	{
	}

	[Token(Token = "0x60007B6")]
	[Address(RVA = "0x1DF9D58", Offset = "0x1DF8D58", VA = "0x1DF9D58", Slot = "29")]
	public virtual void Recenter()
	{
	}

	[Token(Token = "0x60007B7")]
	[Address(RVA = "0x1DF9F50", Offset = "0x1DF8F50", VA = "0x1DF9F50")]
	public bool IsHolding(Grabbable grab)
	{
		return default;
	}

	[Token(Token = "0x60007B8")]
	[Address(RVA = "0x1DF4E94", Offset = "0x1DF3E94", VA = "0x1DF4E94")]
	private Vector3 AlterDirection(Vector3 moveAxis)
	{
		return default;
	}

	[Token(Token = "0x60007B9")]
	[Address(RVA = "0x1DFA024", Offset = "0x1DF9024", VA = "0x1DFA024")]
	public AutoHandPlayer()
	{
	}
}
