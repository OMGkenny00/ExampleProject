using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x2000118")]
[DefaultExecutionOrder(-100)]
public class GrabbableBase : MonoBehaviour
{
	[Token(Token = "0x2000119")]
	[CompilerGenerated]
	private sealed class _003CIgnoreGrabbableCollisionUntilNoneRoutine_003Ed__57 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40007DD")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40007DE")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40007DF")]
		[FieldOffset(Offset = "0x20")]
		public GrabbableBase _003C_003E4__this;

		[Token(Token = "0x40007E0")]
		[FieldOffset(Offset = "0x28")]
		public Grabbable other;

		[Token(Token = "0x170000A5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600070A")]
			[Address(RVA = "0x1DEAF68", Offset = "0x1DE9F68", VA = "0x1DEAF68", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170000A6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600070C")]
			[Address(RVA = "0x1DEAFA8", Offset = "0x1DE9FA8", VA = "0x1DEAFA8", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000707")]
		[Address(RVA = "0x1DE9690", Offset = "0x1DE8690", VA = "0x1DE9690")]
		[DebuggerHidden]
		public _003CIgnoreGrabbableCollisionUntilNoneRoutine_003Ed__57(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000708")]
		[Address(RVA = "0x1DEADD4", Offset = "0x1DE9DD4", VA = "0x1DEADD4", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000709")]
		[Address(RVA = "0x1DEADD8", Offset = "0x1DE9DD8", VA = "0x1DEADD8", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600070B")]
		[Address(RVA = "0x1DEAF70", Offset = "0x1DE9F70", VA = "0x1DEAF70", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x200011A")]
	[CompilerGenerated]
	private sealed class _003CIgnoreHandCollision_003Ed__63 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40007E1")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40007E2")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40007E3")]
		[FieldOffset(Offset = "0x20")]
		public GrabbableBase _003C_003E4__this;

		[Token(Token = "0x40007E4")]
		[FieldOffset(Offset = "0x28")]
		public Hand hand;

		[Token(Token = "0x40007E5")]
		[FieldOffset(Offset = "0x30")]
		public float time;

		[Token(Token = "0x170000A7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000710")]
			[Address(RVA = "0x1DEB114", Offset = "0x1DEA114", VA = "0x1DEB114", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170000A8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000712")]
			[Address(RVA = "0x1DEB154", Offset = "0x1DEA154", VA = "0x1DEB154", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600070D")]
		[Address(RVA = "0x1DE9FB0", Offset = "0x1DE8FB0", VA = "0x1DE9FB0")]
		[DebuggerHidden]
		public _003CIgnoreHandCollision_003Ed__63(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600070E")]
		[Address(RVA = "0x1DEAFB0", Offset = "0x1DE9FB0", VA = "0x1DEAFB0", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600070F")]
		[Address(RVA = "0x1DEAFB4", Offset = "0x1DE9FB4", VA = "0x1DEAFB4", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000711")]
		[Address(RVA = "0x1DEB11C", Offset = "0x1DEA11C", VA = "0x1DEB11C", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x200011B")]
	[CompilerGenerated]
	private sealed class _003CIgnoreHandCollisionUntilNoneRoutine_003Ed__62 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40007E6")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40007E7")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40007E8")]
		[FieldOffset(Offset = "0x20")]
		public GrabbableBase _003C_003E4__this;

		[Token(Token = "0x40007E9")]
		[FieldOffset(Offset = "0x28")]
		public Hand hand;

		[Token(Token = "0x40007EA")]
		[FieldOffset(Offset = "0x30")]
		public float minIgnoreTime;

		[Token(Token = "0x170000A9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000716")]
			[Address(RVA = "0x1DEB39C", Offset = "0x1DEA39C", VA = "0x1DEB39C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170000AA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000718")]
			[Address(RVA = "0x1DEB3DC", Offset = "0x1DEA3DC", VA = "0x1DEB3DC", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000713")]
		[Address(RVA = "0x1DE9EF0", Offset = "0x1DE8EF0", VA = "0x1DE9EF0")]
		[DebuggerHidden]
		public _003CIgnoreHandCollisionUntilNoneRoutine_003Ed__62(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000714")]
		[Address(RVA = "0x1DEB15C", Offset = "0x1DEA15C", VA = "0x1DEB15C", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000715")]
		[Address(RVA = "0x1DEB160", Offset = "0x1DEA160", VA = "0x1DEB160", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000717")]
		[Address(RVA = "0x1DEB3A4", Offset = "0x1DEA3A4", VA = "0x1DEB3A4", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x40007B7")]
	[FieldOffset(Offset = "0x20")]
	[AutoHeader("Grabbable", 0, 0)]
	public bool ignoreMe;

	[Token(Token = "0x40007B8")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("The physics body to connect this colliders grab to - if left empty will default to local body")]
	public Rigidbody body;

	[Token(Token = "0x40007B9")]
	[FieldOffset(Offset = "0x30")]
	[Tooltip("A copy of the mesh will be created and slighly scaled and this material will be applied to create a highlight effect with options")]
	public Material hightlightMaterial;

	[Token(Token = "0x40007BA")]
	[FieldOffset(Offset = "0x38")]
	[HideInInspector]
	public bool isGrabbable;

	[Token(Token = "0x40007BB")]
	[FieldOffset(Offset = "0x40")]
	private PlacePoint _placePoint;

	[Token(Token = "0x40007BC")]
	[FieldOffset(Offset = "0x48")]
	internal List<Collider> _grabColliders;

	[Token(Token = "0x40007BD")]
	[FieldOffset(Offset = "0x50")]
	protected Dictionary<Collider, PhysicMaterial> grabColliderMaterials;

	[Token(Token = "0x40007BE")]
	[FieldOffset(Offset = "0x58")]
	protected Dictionary<Transform, int> originalLayers;

	[Token(Token = "0x40007BF")]
	[FieldOffset(Offset = "0x60")]
	protected List<Hand> heldBy;

	[Token(Token = "0x40007C0")]
	[FieldOffset(Offset = "0x68")]
	protected List<Hand> beingGrabbedBy;

	[Token(Token = "0x40007C1")]
	[FieldOffset(Offset = "0x70")]
	protected bool hightlighting;

	[Token(Token = "0x40007C2")]
	[FieldOffset(Offset = "0x78")]
	protected GameObject highlightObj;

	[Token(Token = "0x40007C3")]
	[FieldOffset(Offset = "0x80")]
	protected PlacePoint lastPlacePoint;

	[Token(Token = "0x40007C4")]
	[FieldOffset(Offset = "0x88")]
	protected Transform originalParent;

	[Token(Token = "0x40007C5")]
	[FieldOffset(Offset = "0x90")]
	protected Vector3 lastCenterOfMassPos;

	[Token(Token = "0x40007C6")]
	[FieldOffset(Offset = "0x9C")]
	protected Quaternion lastCenterOfMassRot;

	[Token(Token = "0x40007C7")]
	[FieldOffset(Offset = "0xAC")]
	protected CollisionDetectionMode detectionMode;

	[Token(Token = "0x40007C8")]
	[FieldOffset(Offset = "0xB0")]
	protected RigidbodyInterpolation startInterpolation;

	[Token(Token = "0x40007C9")]
	[FieldOffset(Offset = "0xB4")]
	protected internal bool beingGrabbed;

	[Token(Token = "0x40007CA")]
	[FieldOffset(Offset = "0xB5")]
	protected internal bool beforeGrabFrame;

	[Token(Token = "0x40007CB")]
	[FieldOffset(Offset = "0xB6")]
	protected bool wasIsGrabbable;

	[Token(Token = "0x40007CC")]
	[FieldOffset(Offset = "0xB7")]
	protected bool beingDestroyed;

	[Token(Token = "0x40007CD")]
	[FieldOffset(Offset = "0xB8")]
	protected Dictionary<Hand, Coroutine> resetLayerRoutine;

	[Token(Token = "0x40007CE")]
	[FieldOffset(Offset = "0xC0")]
	protected Dictionary<Hand, Coroutine> ignoreWhileGrabbingRoutine;

	[Token(Token = "0x40007CF")]
	[FieldOffset(Offset = "0xC8")]
	internal List<Grabbable> jointedGrabbables;

	[Token(Token = "0x40007D0")]
	[FieldOffset(Offset = "0xD0")]
	internal List<GrabbableChild> grabChildren;

	[Token(Token = "0x40007D1")]
	[FieldOffset(Offset = "0xD8")]
	internal List<Grabbable> grabbableChildren;

	[Token(Token = "0x40007D2")]
	[FieldOffset(Offset = "0xE0")]
	internal List<Grabbable> grabbableParents;

	[Token(Token = "0x40007D3")]
	[FieldOffset(Offset = "0xE8")]
	protected List<Transform> jointedParents;

	[Token(Token = "0x40007D4")]
	[FieldOffset(Offset = "0xF0")]
	protected Dictionary<Material, List<GameObject>> highlightObjs;

	[Token(Token = "0x40007D5")]
	[FieldOffset(Offset = "0xF8")]
	protected GrabbablePoseCombiner poseCombiner;

	[Token(Token = "0x40007D6")]
	[FieldOffset(Offset = "0x100")]
	protected float lastUpdateTime;

	[Token(Token = "0x40007D7")]
	[FieldOffset(Offset = "0x104")]
	protected bool rigidbodyDeactivated;

	[Token(Token = "0x40007D8")]
	[FieldOffset(Offset = "0x108")]
	protected SaveRigidbodyData rigidbodyData;

	[Token(Token = "0x40007D9")]
	[FieldOffset(Offset = "0x130")]
	private CollisionTracker _collisionTracker;

	[Token(Token = "0x40007DA")]
	[FieldOffset(Offset = "0x138")]
	private Dictionary<Grabbable, Coroutine> ignoreGrabbableCollisions;

	[Token(Token = "0x40007DB")]
	[FieldOffset(Offset = "0x140")]
	private Dictionary<Hand, Coroutine> ignoreHandCollisions;

	[Token(Token = "0x40007DC")]
	[FieldOffset(Offset = "0x148")]
	protected Dictionary<Hand, bool> ignoringHand;

	[Token(Token = "0x170000A1")]
	public PlacePoint placePoint
	{
		[Token(Token = "0x60006E4")]
		[Address(RVA = "0x1DE8080", Offset = "0x1DE7080", VA = "0x1DE8080")]
		get
		{
			return null;
		}
		[Token(Token = "0x60006E5")]
		[Address(RVA = "0x1DE8088", Offset = "0x1DE7088", VA = "0x1DE8088")]
		protected set
		{
		}
	}

	[Token(Token = "0x170000A2")]
	public List<Collider> grabColliders
	{
		[Token(Token = "0x60006E6")]
		[Address(RVA = "0x1DE8090", Offset = "0x1DE7090", VA = "0x1DE8090")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000A3")]
	public Transform rootTransform
	{
		[Token(Token = "0x60006E7")]
		[Address(RVA = "0x1DE8098", Offset = "0x1DE7098", VA = "0x1DE8098")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000A4")]
	public CollisionTracker collisionTracker
	{
		[Token(Token = "0x60006E8")]
		[Address(RVA = "0x1DE81FC", Offset = "0x1DE71FC", VA = "0x1DE81FC")]
		get
		{
			return null;
		}
		[Token(Token = "0x60006E9")]
		[Address(RVA = "0x1DE8318", Offset = "0x1DE7318", VA = "0x1DE8318")]
		protected set
		{
		}
	}

	[Token(Token = "0x60006EA")]
	[Address(RVA = "0x1DE83BC", Offset = "0x1DE73BC", VA = "0x1DE83BC", Slot = "4")]
	public virtual void Awake()
	{
	}

	[Token(Token = "0x60006EB")]
	[Address(RVA = "0x1DE8C30", Offset = "0x1DE7C30", VA = "0x1DE8C30")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60006EC")]
	[Address(RVA = "0x1DE8C3C", Offset = "0x1DE7C3C", VA = "0x1DE8C3C", Slot = "5")]
	public virtual void HeldFixedUpdate()
	{
	}

	[Token(Token = "0x60006ED")]
	[Address(RVA = "0x1DE8CD4", Offset = "0x1DE7CD4", VA = "0x1DE8CD4", Slot = "6")]
	protected virtual void OnDisable()
	{
	}

	[Token(Token = "0x60006EE")]
	[Address(RVA = "0x1DE9088", Offset = "0x1DE8088", VA = "0x1DE9088")]
	internal void SetPlacePoint(PlacePoint point)
	{
	}

	[Token(Token = "0x60006EF")]
	[Address(RVA = "0x1DE9090", Offset = "0x1DE8090", VA = "0x1DE9090")]
	internal void SetGrabbableChild(GrabbableChild child)
	{
	}

	[Token(Token = "0x60006F0")]
	[Address(RVA = "0x1DE9174", Offset = "0x1DE8174", VA = "0x1DE9174")]
	public void DeactivateRigidbody()
	{
	}

	[Token(Token = "0x60006F1")]
	[Address(RVA = "0x1DE926C", Offset = "0x1DE826C", VA = "0x1DE926C")]
	public void ActivateRigidbody()
	{
	}

	[Token(Token = "0x60006F2")]
	[Address(RVA = "0x1DE92A8", Offset = "0x1DE82A8", VA = "0x1DE92A8")]
	internal void SetLayerRecursive(int newLayer)
	{
	}

	[Token(Token = "0x60006F3")]
	[Address(RVA = "0x1DE9410", Offset = "0x1DE8410", VA = "0x1DE9410")]
	internal void ResetOriginalLayers()
	{
	}

	[Token(Token = "0x60006F4")]
	[Address(RVA = "0x1DE958C", Offset = "0x1DE858C", VA = "0x1DE958C")]
	public void IgnoreGrabbableCollisionUntilNone(Grabbable other)
	{
	}

	[Token(Token = "0x60006F5")]
	[Address(RVA = "0x1DE9608", Offset = "0x1DE8608", VA = "0x1DE9608")]
	[IteratorStateMachine(typeof(_003CIgnoreGrabbableCollisionUntilNoneRoutine_003Ed__57))]
	protected IEnumerator IgnoreGrabbableCollisionUntilNoneRoutine(Grabbable other)
	{
		return null;
	}

	[Token(Token = "0x60006F6")]
	[Address(RVA = "0x1DE96B8", Offset = "0x1DE86B8", VA = "0x1DE96B8")]
	public bool IsGrabbableOverlapping(Grabbable other)
	{
		return default;
	}

	[Token(Token = "0x60006F7")]
	[Address(RVA = "0x1DE9B38", Offset = "0x1DE8B38", VA = "0x1DE9B38")]
	public void IgnoreGrabbableColliders(Grabbable other, bool ignore)
	{
	}

	[Token(Token = "0x60006F8")]
	[Address(RVA = "0x1DE9D98", Offset = "0x1DE8D98", VA = "0x1DE9D98")]
	public void IgnoreHandCollisionUntilNone(Hand hand, float minIgnoreTime = 1f)
	{
	}

	[Token(Token = "0x60006F9")]
	[Address(RVA = "0x1DE9E58", Offset = "0x1DE8E58", VA = "0x1DE9E58")]
	[IteratorStateMachine(typeof(_003CIgnoreHandCollisionUntilNoneRoutine_003Ed__62))]
	protected IEnumerator IgnoreHandCollisionUntilNoneRoutine(Hand hand, float minIgnoreTime)
	{
		return null;
	}

	[Token(Token = "0x60006FA")]
	[Address(RVA = "0x1DE9F18", Offset = "0x1DE8F18", VA = "0x1DE9F18")]
	[IteratorStateMachine(typeof(_003CIgnoreHandCollision_003Ed__63))]
	protected IEnumerator IgnoreHandCollision(Hand hand, float time)
	{
		return null;
	}

	[Token(Token = "0x60006FB")]
	[Address(RVA = "0x1DE7908", Offset = "0x1DE6908", VA = "0x1DE7908")]
	public void IgnoreHand(Hand hand, bool ignore, bool overrideIgnoreRoutines = false)
	{
	}

	[Token(Token = "0x60006FC")]
	[Address(RVA = "0x1DEA0B4", Offset = "0x1DE90B4", VA = "0x1DEA0B4")]
	public bool IsHandOverlapping(Hand hand)
	{
		return default;
	}

	[Token(Token = "0x60006FD")]
	[Address(RVA = "0x1DEA534", Offset = "0x1DE9534", VA = "0x1DEA534")]
	public bool GetSavedPose(out GrabbablePoseCombiner pose)
	{
		return default;
	}

	[Token(Token = "0x60006FE")]
	[Address(RVA = "0x1DEA5F0", Offset = "0x1DE95F0", VA = "0x1DEA5F0")]
	public bool HasCustomPose()
	{
		return default;
	}

	[Token(Token = "0x60006FF")]
	[Address(RVA = "0x1DEA618", Offset = "0x1DE9618", VA = "0x1DEA618")]
	public void SetPhysicsMateiral(PhysicMaterial physMat)
	{
	}

	[Token(Token = "0x6000700")]
	[Address(RVA = "0x1DEA76C", Offset = "0x1DE976C", VA = "0x1DEA76C")]
	public void ResetPhysicsMateiral()
	{
	}

	[Token(Token = "0x6000701")]
	[Address(RVA = "0x1DE87F4", Offset = "0x1DE77F4", VA = "0x1DE87F4")]
	public void SetCollidersRecursive(Transform obj)
	{
	}

	[Token(Token = "0x6000702")]
	[Address(RVA = "0x1DEA8D8", Offset = "0x1DE98D8", VA = "0x1DEA8D8")]
	protected void ResetRigidbody()
	{
	}

	[Token(Token = "0x6000703")]
	[Address(RVA = "0x1DEA974", Offset = "0x1DE9974", VA = "0x1DEA974")]
	public bool BeingDestroyed()
	{
		return default;
	}

	[Token(Token = "0x6000704")]
	[Address(RVA = "0x1DEA97C", Offset = "0x1DE997C", VA = "0x1DEA97C")]
	public void DebugBreak()
	{
	}

	[Token(Token = "0x6000705")]
	[Address(RVA = "0x1DEA980", Offset = "0x1DE9980", VA = "0x1DEA980")]
	public GrabbableBase()
	{
	}
}
