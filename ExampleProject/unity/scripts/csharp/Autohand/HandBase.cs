using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Serialization;

namespace Autohand;

[Token(Token = "0x2000124")]
[RequireComponent(typeof(Rigidbody))]
[DefaultExecutionOrder(10)]
public class HandBase : MonoBehaviour
{
	[Token(Token = "0x40007F9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[AutoHeader("AUTO HAND", 0, 0)]
	public bool ignoreMe;

	[Token(Token = "0x40007FA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	public Finger[] fingers;

	[Token(Token = "0x40007FB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	[Tooltip("An empty GameObject that should be placed on the surface of the center of the palm")]
	public Transform palmTransform;

	[Token(Token = "0x40007FC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	[FormerlySerializedAs("isLeft")]
	[Tooltip("Whether this is the left (on) or right (off) hand")]
	public bool left;

	[Token(Token = "0x40007FD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
	[Min(0.01f)]
	[Tooltip("Maximum distance for pickup")]
	[Space]
	public float reachDistance;

	[Token(Token = "0x40007FE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	[AutoToggleHeader("Enable Movement", 0, 0, tooltip = "Whether or not to enable the hand's Rigidbody Physics movement")]
	public bool enableMovement;

	[Token(Token = "0x40007FF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	[EnableIf("enableMovement")]
	[Tooltip("Follow target, the hand will always try to match this transforms position with rigidbody movements")]
	public Transform follow;

	[Token(Token = "0x4000800")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	[EnableIf("enableMovement")]
	[Tooltip("Returns hand to the target after this distance [helps just in case it gets stuck]")]
	[Min(0f)]
	public float maxFollowDistance;

	[Token(Token = "0x4000801")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x54")]
	[EnableIf("enableMovement")]
	[Tooltip("Amplifier for applied velocity on released object")]
	[Min(0f)]
	public float throwPower;

	[Token(Token = "0x4000802")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	[HideInInspector]
	public bool advancedFollowSettings;

	[Token(Token = "0x4000803")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x59")]
	[Tooltip("Turn this on when you want to animate the hand or use other IK Drivers")]
	[AutoToggleHeader("Enable Auto Posing", 0, 0, tooltip = "Auto Posing will override Unity Animations -- This will disable all the Auto Hand IK, including animations from: finger sway, pose areas, finger bender scripts (runtime Auto Posing will still work)")]
	public bool enableIK;

	[Token(Token = "0x4000804")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
	[EnableIf("enableIK")]
	[Tooltip("How much the fingers sway from the velocity")]
	public float swayStrength;

	[Token(Token = "0x4000805")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	[EnableIf("enableIK")]
	[Tooltip("This will offset each fingers bend (0 is no bend, 1 is full bend)")]
	public float gripOffset;

	[NonSerialized]
	[Token(Token = "0x4000806")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x64")]
	[Min(0f)]
	[Tooltip("The maximum allowed velocity of the hand")]
	public float maxVelocity;

	[NonSerialized]
	[Token(Token = "0x4000807")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
	[Min(0f)]
	[Tooltip("Follow target speed (Can cause jittering if turned too high - recommend increasing drag with speed)")]
	public float followPositionStrength;

	[NonSerialized]
	[Token(Token = "0x4000808")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
	[HideInInspector]
	public float startDrag;

	[NonSerialized]
	[Token(Token = "0x4000809")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
	[Tooltip("Follow target rotation speed (Can cause jittering if turned too high - recommend increasing angular drag with speed)")]
	[Min(0f)]
	[HideInInspector]
	public float followRotationStrength;

	[NonSerialized]
	[Token(Token = "0x400080A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x74")]
	[HideInInspector]
	public float startAngularDrag;

	[NonSerialized]
	[Token(Token = "0x400080B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
	[Tooltip("After this many seconds velocity data within a 'throw window' will be tossed out. (This allows you to get only use acceeleration data from the last 'x' seconds of the throw.)")]
	[HideInInspector]
	public float throwVelocityExpireTime;

	[NonSerialized]
	[Token(Token = "0x400080C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
	[Tooltip("After this many seconds velocity data within a 'throw window' will be tossed out. (This allows you to get only use acceeleration data from the last 'x' seconds of the throw.)")]
	[HideInInspector]
	public float throwAngularVelocityExpireTime;

	[NonSerialized]
	[Token(Token = "0x400080D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
	[HideInInspector]
	[Tooltip("Increase for closer finger tip results / Decrease for less physics checks - The number of steps the fingers take when bending to grab something")]
	public int fingerBendSteps;

	[NonSerialized]
	[Token(Token = "0x400080E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x84")]
	[HideInInspector]
	public float sphereCastRadius;

	[Token(Token = "0x400080F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
	[HideInInspector]
	public bool usingPoseAreas;

	[Token(Token = "0x4000810")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
	[HideInInspector]
	public QueryTriggerInteraction queryTriggerInteraction;

	[Token(Token = "0x4000811")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x90")]
	private Grabbable HoldingObj;

	[Token(Token = "0x4000812")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x98")]
	private Grabbable _lookingAtObj;

	[Token(Token = "0x4000813")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
	private Transform _moveTo;

	[Token(Token = "0x4000814")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
	private Rigidbody _body;

	[Token(Token = "0x4000815")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
	private Vector3 _grabPositionOffset;

	[Token(Token = "0x4000816")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xBC")]
	private Quaternion _grabRotationOffset;

	[Token(Token = "0x4000817")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
	private CollisionTracker _collisionTracker;

	[Token(Token = "0x4000818")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
	protected GrabbablePose _grabPose;

	[NonSerialized]
	[Token(Token = "0x4000819")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
	[HideInInspector]
	public ConfigurableJoint heldJoint;

	[Token(Token = "0x400081D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
	protected float gripAxis;

	[Token(Token = "0x400081E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xFC")]
	protected float squeezeAxis;

	[Token(Token = "0x400081F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x100")]
	protected Coroutine handAnimateRoutine;

	[Token(Token = "0x4000820")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x108")]
	protected HandPoseData preHandPoseAreaPose;

	[Token(Token = "0x4000821")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x140")]
	internal List<Collider> handColliders;

	[Token(Token = "0x4000822")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x148")]
	private Transform _handGrabPoint;

	[Token(Token = "0x4000823")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x150")]
	private Transform _localGrabbablePoint;

	[Token(Token = "0x4000824")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x158")]
	internal int handLayers;

	[Token(Token = "0x4000825")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x15C")]
	internal int handIgnoreCollisionLayers;

	[Token(Token = "0x4000826")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x160")]
	protected Collider palmCollider;

	[Token(Token = "0x4000827")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x168")]
	protected RaycastHit highlightHit;

	[Token(Token = "0x4000828")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x198")]
	protected HandVelocityTracker velocityTracker;

	[Token(Token = "0x4000829")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
	protected Transform palmChild;

	[Token(Token = "0x400082A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
	protected Vector3 lastFrameFollowPos;

	[Token(Token = "0x400082B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1B4")]
	protected Quaternion lastFrameFollowRot;

	[Token(Token = "0x400082C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1C4")]
	protected bool ignoreMoveFrame;

	[Token(Token = "0x400082D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
	protected Vector3 followVel;

	[Token(Token = "0x400082E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1D4")]
	protected Vector3 followAngularVel;

	[Token(Token = "0x400082F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
	internal bool allowUpdateMovement;

	[Token(Token = "0x4000830")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
	protected Vector3[] updatePositionTracked;

	[Token(Token = "0x4000831")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
	protected List<RaycastHit> closestHits;

	[Token(Token = "0x4000832")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1F8")]
	protected List<Grabbable> closestGrabs;

	[Token(Token = "0x4000833")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x200")]
	protected int tryMaxDistanceCount;

	[Token(Token = "0x4000834")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x204")]
	protected Vector3 lastFollowPosition;

	[Token(Token = "0x4000835")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x210")]
	protected Vector3 lastFollowRotation;

	[Token(Token = "0x4000836")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x21C")]
	protected int noCollisionFrames;

	[Token(Token = "0x4000837")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x220")]
	protected int collisionFrames;

	[Token(Token = "0x4000838")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x224")]
	protected bool prerendered;

	[Token(Token = "0x4000839")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x228")]
	protected Vector3 preRenderPos;

	[Token(Token = "0x400083A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x234")]
	protected Quaternion preRenderRot;

	[Token(Token = "0x400083B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x244")]
	protected float currGrip;

	[Token(Token = "0x400083C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x248")]
	protected bool usingDynamicTimestep;

	[Token(Token = "0x400083D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x24C")]
	private float lastMoveToDistance;

	[Token(Token = "0x400083E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x250")]
	private Collider[] handHighlightNonAlloc;

	[Token(Token = "0x400083F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x258")]
	private float fingerSwayVel;

	[Token(Token = "0x170000AB")]
	public Grabbable holdingObj
	{
		[Token(Token = "0x6000723")]
		[Address(RVA = "0x1DEB580", Offset = "0x1DEA580", VA = "0x1DEB580")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000724")]
		[Address(RVA = "0x1DEB588", Offset = "0x1DEA588", VA = "0x1DEB588")]
		internal set
		{
		}
	}

	[Token(Token = "0x170000AC")]
	public Grabbable lookingAtObj
	{
		[Token(Token = "0x6000725")]
		[Address(RVA = "0x1DEB590", Offset = "0x1DEA590", VA = "0x1DEB590")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000726")]
		[Address(RVA = "0x1DEB598", Offset = "0x1DEA598", VA = "0x1DEB598")]
		protected set
		{
		}
	}

	[Token(Token = "0x170000AD")]
	public Transform moveTo
	{
		[Token(Token = "0x6000727")]
		[Address(RVA = "0x1DEB5A0", Offset = "0x1DEA5A0", VA = "0x1DEB5A0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000AE")]
	public Rigidbody body
	{
		[Token(Token = "0x6000728")]
		[Address(RVA = "0x1DE263C", Offset = "0x1DE163C", VA = "0x1DE263C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000729")]
		[Address(RVA = "0x1DE26E4", Offset = "0x1DE16E4", VA = "0x1DE26E4")]
		internal set
		{
		}
	}

	[Token(Token = "0x170000AF")]
	public Vector3 grabPositionOffset
	{
		[Token(Token = "0x600072A")]
		[Address(RVA = "0x1DEB6D8", Offset = "0x1DEA6D8", VA = "0x1DEB6D8")]
		get
		{
			return default;
		}
		[Token(Token = "0x600072B")]
		[Address(RVA = "0x1DEB6E4", Offset = "0x1DEA6E4", VA = "0x1DEB6E4")]
		internal set
		{
		}
	}

	[Token(Token = "0x170000B0")]
	public Quaternion grabRotationOffset
	{
		[Token(Token = "0x600072C")]
		[Address(RVA = "0x1DEB6F0", Offset = "0x1DEA6F0", VA = "0x1DEB6F0")]
		get
		{
			return default;
		}
		[Token(Token = "0x600072D")]
		[Address(RVA = "0x1DEB6FC", Offset = "0x1DEA6FC", VA = "0x1DEB6FC")]
		internal set
		{
		}
	}

	[Token(Token = "0x170000B1")]
	public bool disableIK
	{
		[Token(Token = "0x600072E")]
		[Address(RVA = "0x1DEB708", Offset = "0x1DEA708", VA = "0x1DEB708")]
		get
		{
			return default;
		}
		[Token(Token = "0x600072F")]
		[Address(RVA = "0x1DE2704", Offset = "0x1DE1704", VA = "0x1DE2704")]
		set
		{
		}
	}

	[Token(Token = "0x170000B2")]
	public CollisionTracker collisionTracker
	{
		[Token(Token = "0x6000730")]
		[Address(RVA = "0x1DEB718", Offset = "0x1DEA718", VA = "0x1DEB718")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000731")]
		[Address(RVA = "0x1DEB7D0", Offset = "0x1DEA7D0", VA = "0x1DEB7D0")]
		protected set
		{
		}
	}

	[Token(Token = "0x170000B3")]
	protected GrabbablePose grabPose
	{
		[Token(Token = "0x6000732")]
		[Address(RVA = "0x1DEB870", Offset = "0x1DEA870", VA = "0x1DEB870")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000733")]
		[Address(RVA = "0x1DEB878", Offset = "0x1DEA878", VA = "0x1DEB878")]
		set
		{
		}
	}

	[Token(Token = "0x170000B4")]
	public bool grabbing
	{
		[Token(Token = "0x6000734")]
		[Address(RVA = "0x1DEB97C", Offset = "0x1DEA97C", VA = "0x1DEB97C")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x6000735")]
		[Address(RVA = "0x1DEB984", Offset = "0x1DEA984", VA = "0x1DEB984")]
		[CompilerGenerated]
		protected set
		{
		}
	}

	[Token(Token = "0x170000B5")]
	public bool squeezing
	{
		[Token(Token = "0x6000736")]
		[Address(RVA = "0x1DEB990", Offset = "0x1DEA990", VA = "0x1DEB990")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x6000737")]
		[Address(RVA = "0x1DEB998", Offset = "0x1DEA998", VA = "0x1DEB998")]
		[CompilerGenerated]
		protected set
		{
		}
	}

	[Token(Token = "0x170000B6")]
	public HandPoseArea handPoseArea
	{
		[Token(Token = "0x6000738")]
		[Address(RVA = "0x1DEB9A4", Offset = "0x1DEA9A4", VA = "0x1DEB9A4")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x6000739")]
		[Address(RVA = "0x1DEB9AC", Offset = "0x1DEA9AC", VA = "0x1DEB9AC")]
		[CompilerGenerated]
		protected set
		{
		}
	}

	[Token(Token = "0x170000B7")]
	internal Transform handGrabPoint
	{
		[Token(Token = "0x600073A")]
		[Address(RVA = "0x1DEB9B4", Offset = "0x1DEA9B4", VA = "0x1DEB9B4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000B8")]
	internal Transform localGrabbablePoint
	{
		[Token(Token = "0x600073B")]
		[Address(RVA = "0x1DEBACC", Offset = "0x1DEAACC", VA = "0x1DEBACC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600073C")]
	[Address(RVA = "0x1DEBC20", Offset = "0x1DEAC20", VA = "0x1DEBC20", Slot = "4")]
	protected virtual void Awake()
	{
	}

	[Token(Token = "0x600073D")]
	[Address(RVA = "0x1DEC268", Offset = "0x1DEB268", VA = "0x1DEC268", Slot = "5")]
	protected virtual void OnEnable()
	{
	}

	[Token(Token = "0x600073E")]
	[Address(RVA = "0x1DEC2FC", Offset = "0x1DEB2FC", VA = "0x1DEC2FC", Slot = "6")]
	protected virtual void OnDisable()
	{
	}

	[Token(Token = "0x600073F")]
	[Address(RVA = "0x1DEC36C", Offset = "0x1DEB36C", VA = "0x1DEC36C", Slot = "7")]
	protected virtual void OnDestroy()
	{
	}

	[Token(Token = "0x6000740")]
	[Address(RVA = "0x1DEC4FC", Offset = "0x1DEB4FC", VA = "0x1DEC4FC", Slot = "8")]
	protected virtual void FixedUpdate()
	{
	}

	[Token(Token = "0x6000741")]
	[Address(RVA = "0x1DECDB0", Offset = "0x1DEBDB0", VA = "0x1DECDB0", Slot = "9")]
	protected virtual void Update()
	{
	}

	[Token(Token = "0x6000742")]
	[Address(RVA = "0x1DED47C", Offset = "0x1DEC47C", VA = "0x1DED47C", Slot = "10")]
	public virtual void OnPreRender()
	{
	}

	[Token(Token = "0x6000743")]
	[Address(RVA = "0x1DED5E4", Offset = "0x1DEC5E4", VA = "0x1DED5E4", Slot = "11")]
	public virtual void OnPostRender()
	{
	}

	[Token(Token = "0x6000744")]
	[Address(RVA = "0x1DED6E0", Offset = "0x1DEC6E0", VA = "0x1DED6E0", Slot = "12")]
	protected virtual void CreateJoint(Grabbable grab, float breakForce, float breakTorque)
	{
	}

	[Token(Token = "0x6000745")]
	[Address(RVA = "0x1DEDB44", Offset = "0x1DECB44", VA = "0x1DEDB44", Slot = "13")]
	protected virtual void MoveTo(float deltaTime)
	{
	}

	[Token(Token = "0x6000746")]
	[Address(RVA = "0x1DEE1CC", Offset = "0x1DED1CC", VA = "0x1DEE1CC", Slot = "14")]
	protected virtual void TorqueTo(float deltaTime)
	{
	}

	[Token(Token = "0x6000747")]
	[Address(RVA = "0x1DEE5BC", Offset = "0x1DED5BC", VA = "0x1DEE5BC", Slot = "15")]
	public virtual void SetHandLocation(Vector3 pos, Quaternion rot)
	{
	}

	[Token(Token = "0x6000748")]
	[Address(RVA = "0x1DEF138", Offset = "0x1DEE138", VA = "0x1DEF138", Slot = "16")]
	public virtual void SetHandLocation(Vector3 pos)
	{
	}

	[Token(Token = "0x6000749")]
	[Address(RVA = "0x1DEF1C4", Offset = "0x1DEE1C4", VA = "0x1DEF1C4")]
	public void ResetHandLocation()
	{
	}

	[Token(Token = "0x600074A")]
	[Address(RVA = "0x1DECDB8", Offset = "0x1DEBDB8", VA = "0x1DECDB8")]
	public void SetMoveTo(bool ignoreHeld = false)
	{
	}

	[Token(Token = "0x600074B")]
	[Address(RVA = "0x1DE4000", Offset = "0x1DE3000", VA = "0x1DE4000")]
	public bool CanGrab(Grabbable grab)
	{
		return default;
	}

	[Token(Token = "0x600074C")]
	[Address(RVA = "0x1DEF254", Offset = "0x1DEE254", VA = "0x1DEF254")]
	public float GetTriggerAxis()
	{
		return default;
	}

	[Token(Token = "0x600074D")]
	[Address(RVA = "0x1DEF25C", Offset = "0x1DEE25C", VA = "0x1DEF25C", Slot = "17")]
	protected virtual Vector3 HandClosestHit(out RaycastHit closestHit, out Grabbable grabbable, float dist, int layerMask, [Optional] Grabbable target)
	{
		return default;
	}

	[Token(Token = "0x600074E")]
	[Address(RVA = "0x1DEFF40", Offset = "0x1DEEF40", VA = "0x1DEFF40")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x600074F")]
	[Address(RVA = "0x1DEFFB4", Offset = "0x1DEEFB4", VA = "0x1DEFFB4")]
	public bool IsPosing()
	{
		return default;
	}

	[Token(Token = "0x6000750")]
	[Address(RVA = "0x1DF006C", Offset = "0x1DEF06C", VA = "0x1DF006C", Slot = "18")]
	protected virtual void UpdateFingers(float deltaTime)
	{
	}

	[Token(Token = "0x6000751")]
	[Address(RVA = "0x1DECD04", Offset = "0x1DEBD04", VA = "0x1DECD04")]
	public int CollisionCount()
	{
		return default;
	}

	[Token(Token = "0x6000752")]
	[Address(RVA = "0x1DE9FD8", Offset = "0x1DE8FD8", VA = "0x1DE9FD8")]
	public void HandIgnoreCollider(Collider collider, bool ignore)
	{
	}

	[Token(Token = "0x6000753")]
	[Address(RVA = "0x1DF03B0", Offset = "0x1DEF3B0", VA = "0x1DF03B0")]
	public void SetLayerRecursive(Transform obj, int newLayer)
	{
	}

	[Token(Token = "0x6000754")]
	[Address(RVA = "0x1DEC288", Offset = "0x1DEB288", VA = "0x1DEC288")]
	protected void SetHandCollidersRecursive(Transform obj)
	{
	}

	[Token(Token = "0x6000755")]
	[Address(RVA = "0x1DF05B0", Offset = "0x1DEF5B0", VA = "0x1DF05B0")]
	public Vector3 ThrowVelocity()
	{
		return default;
	}

	[Token(Token = "0x6000756")]
	[Address(RVA = "0x1DF08B4", Offset = "0x1DEF8B4", VA = "0x1DF08B4")]
	public Vector3 ThrowAngularVelocity()
	{
		return default;
	}

	[Token(Token = "0x6000757")]
	[Address(RVA = "0x1DE42FC", Offset = "0x1DE32FC", VA = "0x1DE42FC")]
	public bool IsGrabbing()
	{
		return default;
	}

	[Token(Token = "0x6000758")]
	[Address(RVA = "0x1DF0BBC", Offset = "0x1DEFBBC", VA = "0x1DF0BBC")]
	public bool IsHolding()
	{
		return default;
	}

	[Token(Token = "0x6000759")]
	[Address(RVA = "0x1DF0C1C", Offset = "0x1DEFC1C", VA = "0x1DF0C1C")]
	public static int GetHandsLayerMask()
	{
		return default;
	}

	[Token(Token = "0x600075A")]
	[Address(RVA = "0x1DF0CEC", Offset = "0x1DEFCEC", VA = "0x1DF0CEC")]
	public HandBase()
	{
	}
}
