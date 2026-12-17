using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using NaughtyAttributes;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000F8")]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/place-point")]
public class PlacePoint : MonoBehaviour
{
	[Token(Token = "0x20000F9")]
	[CompilerGenerated]
	private sealed class _003CCheckPlaceObjectLoop_003Ed__60 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400068D")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400068E")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x400068F")]
		[FieldOffset(Offset = "0x20")]
		public PlacePoint _003C_003E4__this;

		[Token(Token = "0x4000690")]
		[FieldOffset(Offset = "0x28")]
		private float _003Cscale_003E5__2;

		[Token(Token = "0x17000089")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000594")]
			[Address(RVA = "0x1DCEBEC", Offset = "0x1DCDBEC", VA = "0x1DCEBEC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700008A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000596")]
			[Address(RVA = "0x1DCEC2C", Offset = "0x1DCDC2C", VA = "0x1DCEC2C", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000591")]
		[Address(RVA = "0x1DCE9CC", Offset = "0x1DCD9CC", VA = "0x1DCE9CC")]
		[DebuggerHidden]
		public _003CCheckPlaceObjectLoop_003Ed__60(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000592")]
		[Address(RVA = "0x1DCE9F4", Offset = "0x1DCD9F4", VA = "0x1DCE9F4", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000593")]
		[Address(RVA = "0x1DCE9F8", Offset = "0x1DCD9F8", VA = "0x1DCE9F8", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000595")]
		[Address(RVA = "0x1DCEBF4", Offset = "0x1DCDBF4", VA = "0x1DCEBF4", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x400065D")]
	[FieldOffset(Offset = "0x20")]
	[AutoHeader("Place Point", 0, 0)]
	public bool ignoreMe;

	[Token(Token = "0x400065E")]
	[FieldOffset(Offset = "0x21")]
	[AutoSmallHeader("Place Settings", 0, 0)]
	public bool showPlaceSettings;

	[Token(Token = "0x400065F")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("Snaps an object to the point at start, leave empty for no target")]
	public Grabbable startPlaced;

	[Token(Token = "0x4000660")]
	[FieldOffset(Offset = "0x30")]
	[Tooltip("This will make the point place the object as soon as it enters the radius, instead of on release")]
	public Transform placedOffset;

	[Token(Token = "0x4000661")]
	[FieldOffset(Offset = "0x38")]
	[Tooltip("The radius of the place point (relative to scale)")]
	public float placeRadius;

	[Token(Token = "0x4000662")]
	[FieldOffset(Offset = "0x3C")]
	[Tooltip("The local offset of the enter radius of the place point (not the offset of the placement)")]
	public Vector3 radiusOffset;

	[Token(Token = "0x4000663")]
	[FieldOffset(Offset = "0x48")]
	[Tooltip("This will make the point place the object as soon as it enters the radius, instead of on release")]
	[Space]
	public bool parentOnPlace;

	[Token(Token = "0x4000664")]
	[FieldOffset(Offset = "0x49")]
	[Tooltip("This will make the point place the object as soon as it enters the radius, instead of on release")]
	public bool forcePlace;

	[Token(Token = "0x4000665")]
	[FieldOffset(Offset = "0x4A")]
	[Tooltip("If true and will force hand to release on place when force place is called. If false the hand will attempt to keep the connection to the held object (but can still break due to max distances/break forces)")]
	public bool forceHandRelease;

	[Token(Token = "0x4000666")]
	[FieldOffset(Offset = "0x4B")]
	[Space]
	[Tooltip("Whether or not the placed object should be disabled on placement (this will hide the placed object and leave the place point active for a new object)")]
	public bool destroyObjectOnPlace;

	[Token(Token = "0x4000667")]
	[FieldOffset(Offset = "0x4C")]
	[Tooltip("Whether or not the placed object should have its rigidbody disabled on place, good for parenting placed objects under dynamic objects")]
	public bool disableRigidbodyOnPlace;

	[Token(Token = "0x4000668")]
	[FieldOffset(Offset = "0x4D")]
	[Tooltip("Whether or not the grabbable should be disabled on place")]
	public bool disableGrabOnPlace;

	[Token(Token = "0x4000669")]
	[FieldOffset(Offset = "0x4E")]
	[Tooltip("Whether or not this place point should be disabled on placement. It will maintain its connection and can no longer accept new items. Causes less overhead if true")]
	public bool disablePlacePointOnPlace;

	[Token(Token = "0x400066A")]
	[FieldOffset(Offset = "0x4F")]
	[Tooltip("If true and will force release on place")]
	[Space]
	[DisableIf("disableRigidbodyOnPlace")]
	public bool makePlacedKinematic;

	[Token(Token = "0x400066B")]
	[FieldOffset(Offset = "0x50")]
	[Tooltip("The rigidbody to attach the placed grabbable to - leave empty means no joint")]
	[DisableIf("disableRigidbodyOnPlace")]
	public Rigidbody placedJointLink;

	[Token(Token = "0x400066C")]
	[FieldOffset(Offset = "0x58")]
	[DisableIf("disableRigidbodyOnPlace")]
	public float jointBreakForce;

	[Token(Token = "0x400066D")]
	[FieldOffset(Offset = "0x5C")]
	[AutoSmallHeader("Place Requirements", 0, 0)]
	public bool showPlaceRequirements;

	[Token(Token = "0x400066E")]
	[FieldOffset(Offset = "0x5D")]
	[Tooltip("Whether or not to only allow placement of an object while it's being held (or released)")]
	public bool heldPlaceOnly;

	[Token(Token = "0x400066F")]
	[FieldOffset(Offset = "0x60")]
	[Tooltip("Whether the placeNames should compare names or tags")]
	public PlacePointNameType nameCompareType;

	[Token(Token = "0x4000670")]
	[FieldOffset(Offset = "0x68")]
	[Tooltip("Will allow placement for any grabbable with a name containing this array of strings, leave blank for any grabbable allowed")]
	public string[] placeNames;

	[Token(Token = "0x4000671")]
	[FieldOffset(Offset = "0x70")]
	[Tooltip("Will prevent placement for any name containing this array of strings")]
	public string[] blacklistNames;

	[Token(Token = "0x4000672")]
	[FieldOffset(Offset = "0x78")]
	[Tooltip("(Unless empty) Will only allow placement any object contained here")]
	public List<Grabbable> onlyAllows;

	[Token(Token = "0x4000673")]
	[FieldOffset(Offset = "0x80")]
	[Tooltip("Will NOT allow placement any object contained here")]
	public List<Grabbable> dontAllows;

	[Token(Token = "0x4000674")]
	[FieldOffset(Offset = "0x88")]
	[Tooltip("The layer that this place point will check for placeable objects, if none will default to Grabbable")]
	public LayerMask placeLayers;

	[Token(Token = "0x4000675")]
	[FieldOffset(Offset = "0x8C")]
	[Space]
	[AutoToggleHeader("Show Events", 0, 0)]
	public bool showEvents;

	[Token(Token = "0x4000676")]
	[FieldOffset(Offset = "0x90")]
	[ShowIf("showEvents")]
	public UnityPlacePointEvent OnPlace;

	[Token(Token = "0x4000677")]
	[FieldOffset(Offset = "0x98")]
	[ShowIf("showEvents")]
	public UnityPlacePointEvent OnRemove;

	[Token(Token = "0x4000678")]
	[FieldOffset(Offset = "0xA0")]
	[ShowIf("showEvents")]
	public UnityPlacePointEvent OnHighlight;

	[Token(Token = "0x4000679")]
	[FieldOffset(Offset = "0xA8")]
	[ShowIf("showEvents")]
	public UnityPlacePointEvent OnStopHighlight;

	[Token(Token = "0x400067A")]
	[FieldOffset(Offset = "0xB0")]
	public PlacePointEvent OnPlaceEvent;

	[Token(Token = "0x400067B")]
	[FieldOffset(Offset = "0xB8")]
	public PlacePointEvent OnRemoveEvent;

	[Token(Token = "0x400067C")]
	[FieldOffset(Offset = "0xC0")]
	public PlacePointEvent OnHighlightEvent;

	[Token(Token = "0x400067D")]
	[FieldOffset(Offset = "0xC8")]
	public PlacePointEvent OnStopHighlightEvent;

	[Token(Token = "0x4000681")]
	[FieldOffset(Offset = "0xE8")]
	protected FixedJoint joint;

	[Token(Token = "0x4000682")]
	[FieldOffset(Offset = "0xF0")]
	protected float removalDistance;

	[Token(Token = "0x4000683")]
	[FieldOffset(Offset = "0xF4")]
	protected float lastPlacedTime;

	[Token(Token = "0x4000684")]
	[FieldOffset(Offset = "0xF8")]
	protected Vector3 placePosition;

	[Token(Token = "0x4000685")]
	[FieldOffset(Offset = "0x108")]
	protected Transform originParent;

	[Token(Token = "0x4000686")]
	[FieldOffset(Offset = "0x110")]
	protected bool placingFrame;

	[Token(Token = "0x4000687")]
	[FieldOffset(Offset = "0x114")]
	protected CollisionDetectionMode placedObjDetectionMode;

	[Token(Token = "0x4000688")]
	[FieldOffset(Offset = "0x118")]
	private float tickRate;

	[Token(Token = "0x4000689")]
	[FieldOffset(Offset = "0x120")]
	private Collider[] collidersNonAlloc;

	[Token(Token = "0x400068A")]
	[FieldOffset(Offset = "0x128")]
	private Coroutine checkRoutine;

	[Token(Token = "0x400068B")]
	[FieldOffset(Offset = "0x130")]
	private int lastOverlapCount;

	[Token(Token = "0x400068C")]
	[FieldOffset(Offset = "0x138")]
	private Grabbable tempGrabbable;

	[Token(Token = "0x17000086")]
	public Grabbable highlightingObj
	{
		[Token(Token = "0x6000578")]
		[Address(RVA = "0x1DCD878", Offset = "0x1DCC878", VA = "0x1DCD878")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x6000579")]
		[Address(RVA = "0x1DCD880", Offset = "0x1DCC880", VA = "0x1DCD880")]
		[CompilerGenerated]
		protected set
		{
		}
	}

	[Token(Token = "0x17000087")]
	public Grabbable placedObject
	{
		[Token(Token = "0x600057A")]
		[Address(RVA = "0x1DCD888", Offset = "0x1DCC888", VA = "0x1DCD888")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x600057B")]
		[Address(RVA = "0x1DCD890", Offset = "0x1DCC890", VA = "0x1DCD890")]
		[CompilerGenerated]
		protected set
		{
		}
	}

	[Token(Token = "0x17000088")]
	public Grabbable lastPlacedObject
	{
		[Token(Token = "0x600057C")]
		[Address(RVA = "0x1DCD898", Offset = "0x1DCC898", VA = "0x1DCD898")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x600057D")]
		[Address(RVA = "0x1DCD8A0", Offset = "0x1DCC8A0", VA = "0x1DCD8A0")]
		[CompilerGenerated]
		protected set
		{
		}
	}

	[Token(Token = "0x600057E")]
	[Address(RVA = "0x1DBBCCC", Offset = "0x1DBACCC", VA = "0x1DBBCCC", Slot = "4")]
	protected virtual void Start()
	{
	}

	[Token(Token = "0x600057F")]
	[Address(RVA = "0x1DCD8A8", Offset = "0x1DCC8A8", VA = "0x1DCD8A8", Slot = "5")]
	protected virtual void OnEnable()
	{
	}

	[Token(Token = "0x6000580")]
	[Address(RVA = "0x1DCD964", Offset = "0x1DCC964", VA = "0x1DCD964", Slot = "6")]
	protected virtual void OnDisable()
	{
	}

	[Token(Token = "0x6000581")]
	[Address(RVA = "0x1DCDA08", Offset = "0x1DCCA08", VA = "0x1DCDA08", Slot = "7")]
	[IteratorStateMachine(typeof(_003CCheckPlaceObjectLoop_003Ed__60))]
	protected virtual IEnumerator CheckPlaceObjectLoop()
	{
		return null;
	}

	[Token(Token = "0x6000582")]
	[Address(RVA = "0x1DCDA7C", Offset = "0x1DCCA7C", VA = "0x1DCDA7C")]
	private void CheckPlaceObject(float radius, float scale)
	{
	}

	[Token(Token = "0x6000583")]
	[Address(RVA = "0x1DBBEB0", Offset = "0x1DBAEB0", VA = "0x1DBBEB0", Slot = "8")]
	public virtual bool CanPlace(Grabbable placeObj)
	{
		return default;
	}

	[Token(Token = "0x6000584")]
	[Address(RVA = "0x1DCE0CC", Offset = "0x1DCD0CC", VA = "0x1DCE0CC", Slot = "9")]
	public virtual void TryPlace(Grabbable placeObj)
	{
	}

	[Token(Token = "0x6000585")]
	[Address(RVA = "0x1DBC6EC", Offset = "0x1DBB6EC", VA = "0x1DBC6EC", Slot = "10")]
	public virtual void Place(Grabbable placeObj)
	{
	}

	[Token(Token = "0x6000586")]
	[Address(RVA = "0x1DBD3CC", Offset = "0x1DBC3CC", VA = "0x1DBD3CC", Slot = "11")]
	public virtual void Remove(Grabbable placeObj)
	{
	}

	[Token(Token = "0x6000587")]
	[Address(RVA = "0x1DCD984", Offset = "0x1DCC984", VA = "0x1DCD984")]
	public void Remove()
	{
	}

	[Token(Token = "0x6000588")]
	[Address(RVA = "0x1DBDC18", Offset = "0x1DBCC18", VA = "0x1DBDC18", Slot = "12")]
	internal virtual void Highlight(Grabbable from)
	{
	}

	[Token(Token = "0x6000589")]
	[Address(RVA = "0x1DCE114", Offset = "0x1DCD114", VA = "0x1DCE114", Slot = "13")]
	internal virtual void StopHighlight(Grabbable from)
	{
	}

	[Token(Token = "0x600058A")]
	[Address(RVA = "0x1DCDF18", Offset = "0x1DCCF18", VA = "0x1DCDF18")]
	protected bool IsStillOverlapping(Grabbable from, float scale = 1f)
	{
		return default;
	}

	[Token(Token = "0x600058B")]
	[Address(RVA = "0x1DCE63C", Offset = "0x1DCD63C", VA = "0x1DCE63C", Slot = "14")]
	public virtual void SetStartPlaced()
	{
	}

	[Token(Token = "0x600058C")]
	[Address(RVA = "0x1DCE788", Offset = "0x1DCD788", VA = "0x1DCE788")]
	public Grabbable GetPlacedObject()
	{
		return null;
	}

	[Token(Token = "0x600058D")]
	[Address(RVA = "0x1DCE790", Offset = "0x1DCD790", VA = "0x1DCE790", Slot = "15")]
	protected virtual void OnRelativeGrabbed(Hand pHand, Grabbable pGrabbable)
	{
	}

	[Token(Token = "0x600058E")]
	[Address(RVA = "0x1DCE794", Offset = "0x1DCD794", VA = "0x1DCE794", Slot = "16")]
	protected virtual void OnJointBreak(float breakForce)
	{
	}

	[Token(Token = "0x600058F")]
	[Address(RVA = "0x1DCE818", Offset = "0x1DCD818", VA = "0x1DCE818")]
	private void OnDrawGizmos()
	{
	}

	[Token(Token = "0x6000590")]
	[Address(RVA = "0x1DBDB44", Offset = "0x1DBCB44", VA = "0x1DBDB44")]
	public PlacePoint()
	{
	}
}
