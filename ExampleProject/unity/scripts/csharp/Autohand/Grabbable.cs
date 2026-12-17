using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Serialization;

namespace Autohand;

[Token(Token = "0x20000E2")]
[DefaultExecutionOrder(-100)]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/grabbable")]
public class Grabbable : GrabbableBase
{
	[Token(Token = "0x20000E4")]
	[CompilerGenerated]
	private sealed class _003CHeldFixedUpdateRoutine_003Ed__85 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40005FB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40005FC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40005FD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public Grabbable _003C_003E4__this;

		[Token(Token = "0x1700007D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000520")]
			[Address(RVA = "0x1DC8068", Offset = "0x1DC7068", VA = "0x1DC8068", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700007E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000522")]
			[Address(RVA = "0x1DC80A8", Offset = "0x1DC70A8", VA = "0x1DC80A8", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600051D")]
		[Address(RVA = "0x1DC6B60", Offset = "0x1DC5B60", VA = "0x1DC6B60")]
		[DebuggerHidden]
		public _003CHeldFixedUpdateRoutine_003Ed__85(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600051E")]
		[Address(RVA = "0x1DC7DD0", Offset = "0x1DC6DD0", VA = "0x1DC7DD0", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600051F")]
		[Address(RVA = "0x1DC7DD4", Offset = "0x1DC6DD4", VA = "0x1DC7DD4", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000521")]
		[Address(RVA = "0x1DC8070", Offset = "0x1DC7070", VA = "0x1DC8070", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x40005C8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x150")]
	[Tooltip("This will copy the given grabbables settings to this grabbable when applied")]
	[OnValueChanged("EditorCopyGrabbable")]
	public Grabbable CopySettings;

	[Token(Token = "0x40005C9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x158")]
	[Tooltip("Which hand this can be held by")]
	[Header("Grab Settings")]
	public HandGrabType grabType;

	[Token(Token = "0x40005CA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x15C")]
	[Tooltip("Which hand this can be held by")]
	public HandType handType;

	[Token(Token = "0x40005CB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x160")]
	[Tooltip("Whether or not this can be grabbed with more than one hand")]
	public bool singleHandOnly;

	[Token(Token = "0x40005CC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x161")]
	[Tooltip("if false single handed items cannot be passes back and forth on grab")]
	[ShowIf("singleHandOnly")]
	public bool allowHeldSwapping;

	[Token(Token = "0x40005CD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x162")]
	[Tooltip("Will the item automatically return the hand on grab - good for saved poses, bad for heavy things")]
	public bool instantGrab;

	[Token(Token = "0x40005CE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x163")]
	[Tooltip("If true (and using HandToGrabbable) the hand will only return to the follow while moving. Good for picking up objects without disrupting the things around them - you can change the speed of the hand return on the hand through the gentleGrabSpeed value")]
	[DisableIf("instantGrab")]
	public bool useGentleGrab;

	[Token(Token = "0x40005CF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x164")]
	[Tooltip("Replaces the physics material with the resources NoFriction material while held")]
	public bool heldNoFriction;

	[Token(Token = "0x40005D0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x165")]
	[Tooltip("Creates an offset an grab so the hand will not return to the hand on grab - Good for statically jointed grabbable objects")]
	public bool maintainGrabOffset;

	[Token(Token = "0x40005D1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x166")]
	[Tooltip("Experimental - ignores weight of held object while held")]
	public bool ignoreWeight;

	[Token(Token = "0x40005D2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x167")]
	[Tooltip("This will NOT parent the object under the hands on grab. This will parent the object to the parents of the hand, which allow you to move the hand parent object smoothly while holding an item, but will also allow you to move items that are very heavy - recommended for all objects that aren't very heavy or jointed to other rigidbodies")]
	public bool parentOnGrab;

	[Token(Token = "0x40005D3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x168")]
	[Tooltip("How much to multiply throw by for this grabbable when releasing - 0-1 for no or reduced throw strength")]
	[Header("Release Settings")]
	[FormerlySerializedAs("throwMultiplyer")]
	public float throwPower;

	[Token(Token = "0x40005D4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x16C")]
	[Tooltip("The required force to break the fixedJoint\n Turn this to \"infinity\" to disable (Might cause jitter)\nIdeal value depends on hand mass and velocity settings")]
	public float jointBreakForce;

	[Token(Token = "0x40005D5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x170")]
	[AutoSmallHeader("Advanced Settings", 0, 0)]
	public bool showAdvancedSettings;

	[Token(Token = "0x40005D6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x171")]
	[Tooltip("Adds and links a GrabbableChild to each child with a collider on start - So the hand can grab them")]
	public bool makeChildrenGrabbable;

	[Token(Token = "0x40005D7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x174")]
	[Min(0f)]
	[Tooltip("I.E. Grab Prioirty - BIGGER IS BETTER - divides highlight distance by this when calculating which object to grab. Hands always grab closest object to palm")]
	public float grabPriorityWeight;

	[Token(Token = "0x40005D8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x178")]
	[Tooltip("The number of seconds that the hand collision should ignore the released object\n (Good for increased placement precision and resolves clipping errors)")]
	[Min(0f)]
	public float ignoreReleaseTime;

	[Token(Token = "0x40005D9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x17C")]
	[Min(0f)]
	[Tooltip("Lowing this value will help allow for more stable joint interactions and make objects seems heavier if lowered enough")]
	public float maxHeldVelocity;

	[Token(Token = "0x40005DA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x180")]
	[Space]
	[Tooltip("Offsets the grabbable by this much when being held")]
	public Vector3 heldPositionOffset;

	[Token(Token = "0x40005DB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18C")]
	[Tooltip("Offsets the grabbable by this many degrees when being held")]
	public Vector3 heldRotationOffset;

	[Token(Token = "0x40005DC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x198")]
	[Min(0f)]
	[Tooltip("The joint that connects the hand and the grabbable. Defaults to the joint in AutoHand/Resources/DefaultJoint.prefab if empty")]
	[Space]
	public ConfigurableJoint customGrabJoint;

	[Token(Token = "0x40005DD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
	[Space]
	[Tooltip("For the special use case of having grabbable objects with physics jointed peices move properly while being held")]
	public List<Rigidbody> jointedBodies;

	[Token(Token = "0x40005DE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
	[Tooltip("For the special use case of having things connected to the grabbable that the hand should ignore while being held (good for doors and drawers) -> for always active use the [GrabbableIgnoreHands] Component")]
	public List<Collider> heldIgnoreColliders;

	[Token(Token = "0x40005DF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
	[Space]
	[Tooltip("Whether or not the break call made only when holding with multiple hands - if this is false the break event can be called by forcing an object into a static collider")]
	[HideInInspector]
	public bool pullApartBreakOnly;

	[Token(Token = "0x40005E0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1B1")]
	[AutoToggleHeader("Show Events", 0, 0)]
	public bool showEvents;

	[Token(Token = "0x40005E1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
	[Space]
	[ShowIf("showEvents")]
	public UnityHandGrabEvent onGrab;

	[Token(Token = "0x40005E2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
	[ShowIf("showEvents")]
	public UnityHandGrabEvent onRelease;

	[Token(Token = "0x40005E3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
	[ShowIf("showEvents")]
	[Space]
	[Space]
	public UnityHandGrabEvent onSqueeze;

	[Token(Token = "0x40005E4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
	[ShowIf("showEvents")]
	public UnityHandGrabEvent onUnsqueeze;

	[Token(Token = "0x40005E5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
	[Space]
	[Space]
	[ShowIf("showEvents")]
	public UnityHandGrabEvent onHighlight;

	[Token(Token = "0x40005E6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
	[ShowIf("showEvents")]
	public UnityHandGrabEvent onUnhighlight;

	[Token(Token = "0x40005E7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
	[ShowIf("showEvents")]
	[Space]
	[Space]
	public UnityHandGrabEvent OnJointBreak;

	[Token(Token = "0x40005E8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
	[HideInInspector]
	[Tooltip("Lock hand in place on grab (This is a legacy setting, set hand kinematic on grab/release instead)")]
	public bool lockHandOnGrab;

	[Token(Token = "0x40005E9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1F8")]
	public HandGrabEvent OnBeforeGrabEvent;

	[Token(Token = "0x40005EA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x200")]
	public HandGrabEvent OnGrabEvent;

	[Token(Token = "0x40005EB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x208")]
	public HandGrabEvent OnReleaseEvent;

	[Token(Token = "0x40005EC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x210")]
	public HandGrabEvent OnJointBreakEvent;

	[Token(Token = "0x40005ED")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x218")]
	public HandGrabEvent OnSqueezeEvent;

	[Token(Token = "0x40005EE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x220")]
	public HandGrabEvent OnUnsqueezeEvent;

	[Token(Token = "0x40005EF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x228")]
	public HandGrabEvent OnHighlightEvent;

	[Token(Token = "0x40005F0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x230")]
	public HandGrabEvent OnUnhighlightEvent;

	[Token(Token = "0x40005F1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x238")]
	public PlacePointEvent OnPlacePointHighlightEvent;

	[Token(Token = "0x40005F2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x240")]
	public PlacePointEvent OnPlacePointUnhighlightEvent;

	[Token(Token = "0x40005F3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x248")]
	public PlacePointEvent OnPlacePointAddEvent;

	[Token(Token = "0x40005F4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x250")]
	public PlacePointEvent OnPlacePointRemoveEvent;

	[Token(Token = "0x40005F7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x268")]
	internal Dictionary<Hand, Vector3> moveTos;

	[Token(Token = "0x40005F8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x270")]
	private Coroutine heldFixedUpdateRoutine;

	[Token(Token = "0x1700007B")]
	public bool wasForceReleased
	{
		[Token(Token = "0x60004E2")]
		[Address(RVA = "0x1DC2B9C", Offset = "0x1DC1B9C", VA = "0x1DC2B9C")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x60004E3")]
		[Address(RVA = "0x1DC2BA4", Offset = "0x1DC1BA4", VA = "0x1DC2BA4")]
		[CompilerGenerated]
		internal set
		{
		}
	}

	[Token(Token = "0x1700007C")]
	public Hand lastHeldBy
	{
		[Token(Token = "0x60004E4")]
		[Address(RVA = "0x1DC2BB0", Offset = "0x1DC1BB0", VA = "0x1DC2BB0")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x60004E5")]
		[Address(RVA = "0x1DC2BB8", Offset = "0x1DC1BB8", VA = "0x1DC2BB8")]
		[CompilerGenerated]
		protected set
		{
		}
	}

	[Token(Token = "0x60004E6")]
	[Address(RVA = "0x1DC2BC8", Offset = "0x1DC1BC8", VA = "0x1DC2BC8")]
	public void Start()
	{
	}

	[Token(Token = "0x60004E7")]
	[Address(RVA = "0x1DC2BCC", Offset = "0x1DC1BCC", VA = "0x1DC2BCC", Slot = "7")]
	public new virtual void Awake()
	{
	}

	[Token(Token = "0x60004E8")]
	[Address(RVA = "0x1DC3114", Offset = "0x1DC2114", VA = "0x1DC3114")]
	private new void OnDisable()
	{
	}

	[Token(Token = "0x60004E9")]
	[Address(RVA = "0x1DC317C", Offset = "0x1DC217C", VA = "0x1DC317C", Slot = "8")]
	protected virtual void OnDestroy()
	{
	}

	[Token(Token = "0x60004EA")]
	[Address(RVA = "0x1DC347C", Offset = "0x1DC247C", VA = "0x1DC347C", Slot = "5")]
	public override void HeldFixedUpdate()
	{
	}

	[Token(Token = "0x60004EB")]
	[Address(RVA = "0x1DC34F8", Offset = "0x1DC24F8", VA = "0x1DC34F8")]
	public void IgnoreColliders(Collider collider, bool ignore = true)
	{
	}

	[Token(Token = "0x60004EC")]
	[Address(RVA = "0x1DC3674", Offset = "0x1DC2674", VA = "0x1DC3674")]
	public void IgnoreColliders(Collider[] colliders, bool ignore = true)
	{
	}

	[Token(Token = "0x60004ED")]
	[Address(RVA = "0x1DC3850", Offset = "0x1DC2850", VA = "0x1DC3850")]
	public void IgnoreColliders(List<Collider> colliders, bool ignore = true)
	{
	}

	[Token(Token = "0x60004EE")]
	[Address(RVA = "0x1DC3AA4", Offset = "0x1DC2AA4", VA = "0x1DC3AA4")]
	private void TryCreateHighlight(Material customMat, Hand hand)
	{
	}

	[Token(Token = "0x60004EF")]
	[Address(RVA = "0x1DC416C", Offset = "0x1DC316C", VA = "0x1DC416C")]
	private void ToggleHighlight(Hand hand, Material customMat, bool enableHighlight)
	{
	}

	[Token(Token = "0x60004F0")]
	[Address(RVA = "0x1DC4310", Offset = "0x1DC3310", VA = "0x1DC4310", Slot = "9")]
	internal virtual void Highlight(Hand hand, [Optional] Material customMat)
	{
	}

	[Token(Token = "0x60004F1")]
	[Address(RVA = "0x1DC43D8", Offset = "0x1DC33D8", VA = "0x1DC43D8", Slot = "10")]
	internal virtual void Unhighlight(Hand hand, [Optional] Material customMat)
	{
	}

	[Token(Token = "0x60004F2")]
	[Address(RVA = "0x1DC448C", Offset = "0x1DC348C", VA = "0x1DC448C", Slot = "11")]
	internal virtual void OnSqueeze(Hand hand)
	{
	}

	[Token(Token = "0x60004F3")]
	[Address(RVA = "0x1DC4510", Offset = "0x1DC3510", VA = "0x1DC4510", Slot = "12")]
	internal virtual void OnUnsqueeze(Hand hand)
	{
	}

	[Token(Token = "0x60004F4")]
	[Address(RVA = "0x1DC4594", Offset = "0x1DC3594", VA = "0x1DC4594", Slot = "13")]
	internal virtual void OnBeforeGrab(Hand hand)
	{
	}

	[Token(Token = "0x60004F5")]
	[Address(RVA = "0x1DC47BC", Offset = "0x1DC37BC", VA = "0x1DC47BC")]
	private void StartIgnoreRoutine(Hand hand, bool untilNone)
	{
	}

	[Token(Token = "0x60004F6")]
	[Address(RVA = "0x1DC4BD8", Offset = "0x1DC3BD8", VA = "0x1DC4BD8")]
	private void StopIgnoreRoutine(Hand hand)
	{
	}

	[Token(Token = "0x60004F7")]
	[Address(RVA = "0x1DC4C40", Offset = "0x1DC3C40", VA = "0x1DC4C40", Slot = "14")]
	public virtual bool CanGrab(HandBase hand)
	{
		return default;
	}

	[Token(Token = "0x60004F8")]
	[Address(RVA = "0x1DC4CB8", Offset = "0x1DC3CB8", VA = "0x1DC4CB8", Slot = "15")]
	internal virtual void OnGrab(Hand hand)
	{
	}

	[Token(Token = "0x60004F9")]
	[Address(RVA = "0x1DC51C0", Offset = "0x1DC41C0", VA = "0x1DC51C0", Slot = "16")]
	internal virtual void OnRelease(Hand hand)
	{
	}

	[Token(Token = "0x60004FA")]
	[Address(RVA = "0x1DC553C", Offset = "0x1DC453C", VA = "0x1DC553C", Slot = "17")]
	internal virtual void BreakHandConnection(Hand hand)
	{
	}

	[Token(Token = "0x60004FB")]
	[Address(RVA = "0x1DC5DC8", Offset = "0x1DC4DC8", VA = "0x1DC5DC8", Slot = "18")]
	public virtual void HandsRelease()
	{
	}

	[Token(Token = "0x60004FC")]
	[Address(RVA = "0x1DC5E5C", Offset = "0x1DC4E5C", VA = "0x1DC5E5C", Slot = "19")]
	public virtual void HandRelease(Hand hand)
	{
	}

	[Token(Token = "0x60004FD")]
	[Address(RVA = "0x1DC5EDC", Offset = "0x1DC4EDC", VA = "0x1DC5EDC", Slot = "20")]
	public virtual void ForceHandsRelease()
	{
	}

	[Token(Token = "0x60004FE")]
	[Address(RVA = "0x1DC5FD4", Offset = "0x1DC4FD4", VA = "0x1DC5FD4", Slot = "21")]
	public virtual void ForceHandRelease(Hand hand)
	{
	}

	[Token(Token = "0x60004FF")]
	[Address(RVA = "0x1DC626C", Offset = "0x1DC526C", VA = "0x1DC626C", Slot = "22")]
	public virtual void OnHandJointBreak(Hand hand)
	{
	}

	[Token(Token = "0x6000500")]
	[Address(RVA = "0x1DC6554", Offset = "0x1DC5554", VA = "0x1DC6554")]
	public List<Hand> GetHeldBy()
	{
		return null;
	}

	[Token(Token = "0x6000501")]
	[Address(RVA = "0x1DC655C", Offset = "0x1DC555C", VA = "0x1DC655C")]
	public List<Hand> GetHeldBy(bool includeChildGrabbables, bool includeParentrabbables)
	{
		return null;
	}

	[Token(Token = "0x6000502")]
	[Address(RVA = "0x1DC68AC", Offset = "0x1DC58AC", VA = "0x1DC68AC")]
	public List<Hand> GetJointedHeldBy()
	{
		return null;
	}

	[Token(Token = "0x6000503")]
	[Address(RVA = "0x1DC58A4", Offset = "0x1DC48A4", VA = "0x1DC58A4")]
	public int HeldCount(bool includedJointedCount = true, bool includeChildGrabbables = true, bool includeParentrabbables = true)
	{
		return default;
	}

	[Token(Token = "0x6000504")]
	[Address(RVA = "0x1DC6AF4", Offset = "0x1DC5AF4", VA = "0x1DC6AF4", Slot = "23")]
	[IteratorStateMachine(typeof(_003CHeldFixedUpdateRoutine_003Ed__85))]
	protected virtual IEnumerator HeldFixedUpdateRoutine()
	{
		return null;
	}

	[Token(Token = "0x6000505")]
	[Address(RVA = "0x1DC6B88", Offset = "0x1DC5B88", VA = "0x1DC6B88")]
	public bool IsHeld()
	{
		return default;
	}

	[Token(Token = "0x6000506")]
	[Address(RVA = "0x1DC6BD8", Offset = "0x1DC5BD8", VA = "0x1DC6BD8")]
	public bool BeingGrabbed()
	{
		return default;
	}

	[Token(Token = "0x6000507")]
	[Address(RVA = "0x1DC6BE0", Offset = "0x1DC5BE0", VA = "0x1DC6BE0")]
	public void PlayHapticVibration()
	{
	}

	[Token(Token = "0x6000508")]
	[Address(RVA = "0x1DC6D2C", Offset = "0x1DC5D2C", VA = "0x1DC6D2C")]
	public void PlayHapticVibration(float duration = 0.025f)
	{
	}

	[Token(Token = "0x6000509")]
	[Address(RVA = "0x1DC6E88", Offset = "0x1DC5E88", VA = "0x1DC6E88")]
	public void PlayHapticVibration(float duration, float amp = 0.5f)
	{
	}

	[Token(Token = "0x600050A")]
	[Address(RVA = "0x1DC53FC", Offset = "0x1DC43FC", VA = "0x1DC53FC")]
	internal void SetThrowVelocity(Vector3 throwVel, Vector3 throwAngularVel)
	{
	}

	[Token(Token = "0x600050B")]
	[Address(RVA = "0x1DC6FEC", Offset = "0x1DC5FEC", VA = "0x1DC6FEC")]
	public Vector3 GetVelocity()
	{
		return default;
	}

	[Token(Token = "0x600050C")]
	[Address(RVA = "0x1DC70C8", Offset = "0x1DC60C8", VA = "0x1DC70C8")]
	public Vector3 GetAngularVelocity()
	{
		return default;
	}

	[Token(Token = "0x600050D")]
	[Address(RVA = "0x1DC7200", Offset = "0x1DC6200", VA = "0x1DC7200")]
	public void AddChildGrabbable(Grabbable grab)
	{
	}

	[Token(Token = "0x600050E")]
	[Address(RVA = "0x1DC72E4", Offset = "0x1DC62E4", VA = "0x1DC72E4")]
	public void RemoveChildGrabbable(Grabbable grab)
	{
	}

	[Token(Token = "0x600050F")]
	[Address(RVA = "0x1DBEF5C", Offset = "0x1DBDF5C", VA = "0x1DBEF5C")]
	public void AddJointedBody(Rigidbody body)
	{
	}

	[Token(Token = "0x6000510")]
	[Address(RVA = "0x1DBED08", Offset = "0x1DBDD08", VA = "0x1DBED08")]
	public void RemoveJointedBody(Rigidbody body)
	{
	}

	[Token(Token = "0x6000511")]
	[Address(RVA = "0x1DC7374", Offset = "0x1DC6374", VA = "0x1DC7374")]
	public void DoDestroy()
	{
	}

	[Token(Token = "0x6000512")]
	[Address(RVA = "0x1DC73E0", Offset = "0x1DC63E0", VA = "0x1DC73E0")]
	public int CollisionCount()
	{
		return default;
	}

	[Token(Token = "0x6000513")]
	[Address(RVA = "0x1DC7438", Offset = "0x1DC6438", VA = "0x1DC7438")]
	public int JointedCollisionCount()
	{
		return default;
	}

	[Token(Token = "0x6000514")]
	[Address(RVA = "0x1DC309C", Offset = "0x1DC209C", VA = "0x1DC309C")]
	private void MakeChildrenGrabbable()
	{
	}

	[Token(Token = "0x6000515")]
	[Address(RVA = "0x1DC3404", Offset = "0x1DC2404", VA = "0x1DC3404")]
	private void MakeChildrenUngrabbable()
	{
	}

	[Token(Token = "0x6000516")]
	[Address(RVA = "0x1DC5A2C", Offset = "0x1DC4A2C", VA = "0x1DC5A2C")]
	internal void ResetGrabbableAfterRlease()
	{
	}

	[Token(Token = "0x6000517")]
	[Address(RVA = "0x1DC7804", Offset = "0x1DC6804", VA = "0x1DC7804")]
	public bool IsHolding(Rigidbody body)
	{
		return default;
	}

	[Token(Token = "0x6000518")]
	[Address(RVA = "0x1DC79B8", Offset = "0x1DC69B8", VA = "0x1DC79B8")]
	public bool IsHolding(Hand hand)
	{
		return default;
	}

	[Token(Token = "0x6000519")]
	[Address(RVA = "0x1DC7B50", Offset = "0x1DC6B50", VA = "0x1DC7B50")]
	public Grabbable()
	{
	}
}
