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

[Token(Token = "0x20000FD")]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/hand")]
[DefaultExecutionOrder(10)]
public class Hand : HandBase
{
	[StructLayout((LayoutKind)3)]
	[Token(Token = "0x20000FF")]
	[CompilerGenerated]
	private struct _003C_003Ec__DisplayClass144_0
	{
		[Token(Token = "0x40006F1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public Hand _003C_003E4__this;

		[Token(Token = "0x40006F2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public Grabbable startHoldingObj;
	}

	[Token(Token = "0x2000100")]
	[CompilerGenerated]
	private sealed class _003CGrabObject_003Ed__144 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40006F3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40006F4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40006F5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public Hand _003C_003E4__this;

		[Token(Token = "0x40006F6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public Grabbable grab;

		[Token(Token = "0x40006F7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public RaycastHit hit;

		[Token(Token = "0x40006F8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
		public GrabType grabType;

		[Token(Token = "0x40006F9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		private _003C_003Ec__DisplayClass144_0 _003C_003E8__1;

		[Token(Token = "0x40006FA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
		private Vector3 _003CstartGrabbablePosition_003E5__2;

		[Token(Token = "0x40006FB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
		private Quaternion _003CstartGrabbableRotation_003E5__3;

		[Token(Token = "0x40006FC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
		private bool _003CinstantGrab_003E5__4;

		[Token(Token = "0x40006FD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x90")]
		private HandPoseData _003CstartGrabPose_003E5__5;

		[Token(Token = "0x40006FE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
		private HandPoseData _003CpostGrabPose_003E5__6;

		[Token(Token = "0x40006FF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x100")]
		private float _003CadjustedGrabTime_003E5__7;

		[Token(Token = "0x4000700")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x108")]
		private Transform _003CgrabTarget_003E5__8;

		[Token(Token = "0x4000701")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x110")]
		private float _003Ci_003E5__9;

		[Token(Token = "0x4000702")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x114")]
		private bool _003CuseGravity_003E5__10;

		[Token(Token = "0x17000091")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000635")]
			[Address(RVA = "0x1DDD008", Offset = "0x1DDC008", VA = "0x1DDD008", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000092")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000637")]
			[Address(RVA = "0x1DDD048", Offset = "0x1DDC048", VA = "0x1DDD048", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000632")]
		[Address(RVA = "0x1DDA090", Offset = "0x1DD9090", VA = "0x1DDA090")]
		[DebuggerHidden]
		public _003CGrabObject_003Ed__144(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000633")]
		[Address(RVA = "0x1DDAF98", Offset = "0x1DD9F98", VA = "0x1DDAF98", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000634")]
		[Address(RVA = "0x1DDAF9C", Offset = "0x1DD9F9C", VA = "0x1DDAF9C", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000636")]
		[Address(RVA = "0x1DDD010", Offset = "0x1DDC010", VA = "0x1DDD010", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x2000101")]
	[CompilerGenerated]
	private sealed class _003CHighlightUpdate_003Ed__142 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000703")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000704")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000705")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public Hand _003C_003E4__this;

		[Token(Token = "0x4000706")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public float timestep;

		[Token(Token = "0x17000093")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600063B")]
			[Address(RVA = "0x1DDD160", Offset = "0x1DDC160", VA = "0x1DDD160", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000094")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600063D")]
			[Address(RVA = "0x1DDD1A0", Offset = "0x1DDC1A0", VA = "0x1DDD1A0", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000638")]
		[Address(RVA = "0x1DDA068", Offset = "0x1DD9068", VA = "0x1DDA068")]
		[DebuggerHidden]
		public _003CHighlightUpdate_003Ed__142(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000639")]
		[Address(RVA = "0x1DDD050", Offset = "0x1DDC050", VA = "0x1DDD050", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600063A")]
		[Address(RVA = "0x1DDD054", Offset = "0x1DDC054", VA = "0x1DDD054", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600063C")]
		[Address(RVA = "0x1DDD168", Offset = "0x1DDC168", VA = "0x1DDD168", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x2000102")]
	[CompilerGenerated]
	private sealed class _003CLerpHandPose_003Ed__146 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000707")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000708")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000709")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public Hand _003C_003E4__this;

		[Token(Token = "0x400070A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public HandPoseData fromPose;

		[Token(Token = "0x400070B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		public HandPoseData toPose;

		[Token(Token = "0x400070C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x98")]
		public float totalTime;

		[Token(Token = "0x400070D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x9C")]
		private float _003CtimePassed_003E5__2;

		[Token(Token = "0x17000095")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000641")]
			[Address(RVA = "0x1DDD3E4", Offset = "0x1DDC3E4", VA = "0x1DDD3E4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000096")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000643")]
			[Address(RVA = "0x1DDD424", Offset = "0x1DDC424", VA = "0x1DDD424", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600063E")]
		[Address(RVA = "0x1DDA1DC", Offset = "0x1DD91DC", VA = "0x1DDA1DC")]
		[DebuggerHidden]
		public _003CLerpHandPose_003Ed__146(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600063F")]
		[Address(RVA = "0x1DDD1A8", Offset = "0x1DDC1A8", VA = "0x1DDD1A8", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000640")]
		[Address(RVA = "0x1DDD1AC", Offset = "0x1DDC1AC", VA = "0x1DDD1AC", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000642")]
		[Address(RVA = "0x1DDD3EC", Offset = "0x1DDC3EC", VA = "0x1DDD3EC", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x40006BC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x25C")]
	[AutoToggleHeader("Enable Highlight", 0, 0, tooltip = "Raycasting for grabbables to highlight is expensive, you can disable it here if you aren't using it")]
	public bool usingHighlight;

	[Token(Token = "0x40006BD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x260")]
	[EnableIf("usingHighlight")]
	[Tooltip("The layers to highlight and use look assist on --- Nothing will default on start")]
	public LayerMask highlightLayers;

	[Token(Token = "0x40006BE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x268")]
	[EnableIf("usingHighlight")]
	[Tooltip("Leave empty for none - used as a default option for all grabbables with empty highlight material")]
	public Material defaultHighlight;

	[Token(Token = "0x40006BF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x270")]
	[AutoToggleHeader("Show Advanced", 0, 0)]
	public bool showAdvanced;

	[Token(Token = "0x40006C0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x274")]
	[ShowIf("showAdvanced")]
	[Tooltip("Any layers in this mask will be removed from the spherecast checking if a grab is possible: IMPORTANT!!! This does not only apply to grabbables, any layers included in  this mask will be completely ignored meaning the hand can grab and highlight objects through with these layers")]
	public LayerMask ignoreGrabCheckLayers;

	[Token(Token = "0x40006C1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x278")]
	[Tooltip("Whether the hand should go to the object and come back on grab, or the object to float to the hand on grab. Will default to HandToGrabbable for objects that have \"parentOnGrab\" disabled")]
	public GrabType grabType;

	[Token(Token = "0x40006C2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x27C")]
	[Tooltip("Makes grab smoother; also based on range and reach distance - a very near grab is minGrabTime and a max distance grab is maxGrabTime")]
	[Min(0f)]
	[ShowIf("showAdvanced")]
	public float minGrabTime;

	[Token(Token = "0x40006C3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x280")]
	[ShowIf("showAdvanced")]
	[Tooltip("Makes grab smoother; also based on range and reach distance - a very near grab is minGrabTime and a max distance grab is maxGrabTime")]
	[Min(0f)]
	public float maxGrabTime;

	[Token(Token = "0x40006C4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x288")]
	[ShowIf("showAdvanced")]
	[Tooltip("The animation curve based on the grab time 0-1")]
	[Min(0f)]
	public AnimationCurve grabCurve;

	[Token(Token = "0x40006C5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x290")]
	[ShowIf("showAdvanced")]
	[Tooltip("Speed at which the gentle grab returns the grabbable")]
	[Min(0f)]
	[FormerlySerializedAs("smoothReturnSpeed")]
	public float gentleGrabSpeed;

	[Token(Token = "0x40006C6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x294")]
	[Tooltip("This is used in conjunction with custom poses. For a custom pose to work it must has the same PoseIndex as the hand. Used for when your game has multiple hands")]
	[ShowIf("showAdvanced")]
	public int poseIndex;

	[Token(Token = "0x40006C7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x298")]
	[AutoLine(0, 0)]
	public bool ignoreMe1;

	[Token(Token = "0x40006C8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	public static string[] grabbableLayers;

	[Token(Token = "0x40006C9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	public static string grabbableLayerNameDefault;

	[Token(Token = "0x40006CA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	public static string grabbingLayerName;

	[Token(Token = "0x40006CB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	public static string rightHandLayerName;

	[Token(Token = "0x40006CC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	public static string leftHandLayerName;

	[Token(Token = "0x40006CD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2A0")]
	[CompilerGenerated]
	private HandGrabEvent m_OnTriggerGrab;

	[Token(Token = "0x40006CE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2A8")]
	[CompilerGenerated]
	private HandGrabEvent m_OnBeforeGrabbed;

	[Token(Token = "0x40006CF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2B0")]
	[CompilerGenerated]
	private HandGrabEvent m_OnGrabbed;

	[Token(Token = "0x40006D0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2B8")]
	[CompilerGenerated]
	private HandGrabEvent m_OnTriggerRelease;

	[Token(Token = "0x40006D1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2C0")]
	[CompilerGenerated]
	private HandGrabEvent m_OnBeforeReleased;

	[Token(Token = "0x40006D2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2C8")]
	[CompilerGenerated]
	private HandGrabEvent m_OnReleased;

	[Token(Token = "0x40006D3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2D0")]
	[CompilerGenerated]
	private HandGrabEvent m_OnSqueezed;

	[Token(Token = "0x40006D4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2D8")]
	[CompilerGenerated]
	private HandGrabEvent m_OnUnsqueezed;

	[Token(Token = "0x40006D5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2E0")]
	[CompilerGenerated]
	private HandGrabEvent m_OnHighlight;

	[Token(Token = "0x40006D6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2E8")]
	[CompilerGenerated]
	private HandGrabEvent m_OnStopHighlight;

	[Token(Token = "0x40006D7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2F0")]
	[CompilerGenerated]
	private HandGrabEvent m_OnForcedRelease;

	[Token(Token = "0x40006D8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2F8")]
	[CompilerGenerated]
	private HandGrabEvent m_OnGrabJointBreak;

	[Token(Token = "0x40006D9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x300")]
	[CompilerGenerated]
	private HandGrabEvent m_OnHeldConnectionBreak;

	[Token(Token = "0x40006DA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x308")]
	[CompilerGenerated]
	private HandGameObjectEvent m_OnHandCollisionStart;

	[Token(Token = "0x40006DB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x310")]
	[CompilerGenerated]
	private HandGameObjectEvent m_OnHandCollisionStop;

	[Token(Token = "0x40006DC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x318")]
	[CompilerGenerated]
	private HandGameObjectEvent m_OnHandTriggerStart;

	[Token(Token = "0x40006DD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x320")]
	[CompilerGenerated]
	private HandGameObjectEvent m_OnHandTriggerStop;

	[Token(Token = "0x40006DF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x330")]
	private List<HandTriggerAreaEvents> triggerEventAreas;

	[Token(Token = "0x40006E0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x338")]
	private Coroutine tryGrab;

	[Token(Token = "0x40006E1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x340")]
	private Coroutine highlightRoutine;

	[Token(Token = "0x40006E2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x348")]
	private float startGrabDist;

	[Token(Token = "0x40006E3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x350")]
	private HandPoseData openHandPose;

	[Token(Token = "0x40006E4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x388")]
	private float grabTime;

	[Token(Token = "0x40006E5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38C")]
	private Vector3 grabReturnPositionDistance;

	[Token(Token = "0x40006E6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x398")]
	private Quaternion grabReturnRotationDistance;

	[Token(Token = "0x40006E7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3A8")]
	private LayerMask handCollisionMask;

	[Token(Token = "0x40006E8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3B0")]
	private Coroutine _grabRoutine;

	[Token(Token = "0x40006E9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3B8")]
	private Collider[] highlightCollidersNonAlloc;

	[Token(Token = "0x40006EA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3C0")]
	private List<Grabbable> foundGrabbables;

	[Token(Token = "0x40006EB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3C8")]
	public Hand copyFromHand;

	[Token(Token = "0x40006EC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3D0")]
	private Vector3 startHandLocalGrabPosition;

	[Token(Token = "0x1700008F")]
	public Grabbable lastHoldingObj
	{
		[Token(Token = "0x60005E6")]
		[Address(RVA = "0x1DD4B48", Offset = "0x1DD3B48", VA = "0x1DD4B48")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x60005E7")]
		[Address(RVA = "0x1DD4B50", Offset = "0x1DD3B50", VA = "0x1DD4B50")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x17000090")]
	private Coroutine grabRoutine
	{
		[Token(Token = "0x60005E8")]
		[Address(RVA = "0x1DD4B60", Offset = "0x1DD3B60", VA = "0x1DD4B60")]
		get
		{
			return null;
		}
		[Token(Token = "0x60005E9")]
		[Address(RVA = "0x1DD4B68", Offset = "0x1DD3B68", VA = "0x1DD4B68")]
		set
		{
		}
	}

	[Token(Token = "0x14000003")]
	public event HandGrabEvent OnTriggerGrab
	{
		[Token(Token = "0x60005C4")]
		[Address(RVA = "0x1DD3748", Offset = "0x1DD2748", VA = "0x1DD3748")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60005C5")]
		[Address(RVA = "0x1DD37E8", Offset = "0x1DD27E8", VA = "0x1DD37E8")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000004")]
	public event HandGrabEvent OnBeforeGrabbed
	{
		[Token(Token = "0x60005C6")]
		[Address(RVA = "0x1DD3888", Offset = "0x1DD2888", VA = "0x1DD3888")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60005C7")]
		[Address(RVA = "0x1DD3928", Offset = "0x1DD2928", VA = "0x1DD3928")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000005")]
	public event HandGrabEvent OnGrabbed
	{
		[Token(Token = "0x60005C8")]
		[Address(RVA = "0x1DD39C8", Offset = "0x1DD29C8", VA = "0x1DD39C8")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60005C9")]
		[Address(RVA = "0x1DD3A68", Offset = "0x1DD2A68", VA = "0x1DD3A68")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000006")]
	public event HandGrabEvent OnTriggerRelease
	{
		[Token(Token = "0x60005CA")]
		[Address(RVA = "0x1DD3B08", Offset = "0x1DD2B08", VA = "0x1DD3B08")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60005CB")]
		[Address(RVA = "0x1DD3BA8", Offset = "0x1DD2BA8", VA = "0x1DD3BA8")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000007")]
	public event HandGrabEvent OnBeforeReleased
	{
		[Token(Token = "0x60005CC")]
		[Address(RVA = "0x1DD3C48", Offset = "0x1DD2C48", VA = "0x1DD3C48")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60005CD")]
		[Address(RVA = "0x1DD3CE8", Offset = "0x1DD2CE8", VA = "0x1DD3CE8")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000008")]
	public event HandGrabEvent OnReleased
	{
		[Token(Token = "0x60005CE")]
		[Address(RVA = "0x1DCF988", Offset = "0x1DCE988", VA = "0x1DCF988")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60005CF")]
		[Address(RVA = "0x1DD15E4", Offset = "0x1DD05E4", VA = "0x1DD15E4")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000009")]
	public event HandGrabEvent OnSqueezed
	{
		[Token(Token = "0x60005D0")]
		[Address(RVA = "0x1DD3D88", Offset = "0x1DD2D88", VA = "0x1DD3D88")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60005D1")]
		[Address(RVA = "0x1DD3E28", Offset = "0x1DD2E28", VA = "0x1DD3E28")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x1400000A")]
	public event HandGrabEvent OnUnsqueezed
	{
		[Token(Token = "0x60005D2")]
		[Address(RVA = "0x1DD3EC8", Offset = "0x1DD2EC8", VA = "0x1DD3EC8")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60005D3")]
		[Address(RVA = "0x1DD3F68", Offset = "0x1DD2F68", VA = "0x1DD3F68")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x1400000B")]
	public event HandGrabEvent OnHighlight
	{
		[Token(Token = "0x60005D4")]
		[Address(RVA = "0x1DD4008", Offset = "0x1DD3008", VA = "0x1DD4008")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60005D5")]
		[Address(RVA = "0x1DD40A8", Offset = "0x1DD30A8", VA = "0x1DD40A8")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x1400000C")]
	public event HandGrabEvent OnStopHighlight
	{
		[Token(Token = "0x60005D6")]
		[Address(RVA = "0x1DD4148", Offset = "0x1DD3148", VA = "0x1DD4148")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60005D7")]
		[Address(RVA = "0x1DD41E8", Offset = "0x1DD31E8", VA = "0x1DD41E8")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x1400000D")]
	public event HandGrabEvent OnForcedRelease
	{
		[Token(Token = "0x60005D8")]
		[Address(RVA = "0x1DD4288", Offset = "0x1DD3288", VA = "0x1DD4288")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60005D9")]
		[Address(RVA = "0x1DD4328", Offset = "0x1DD3328", VA = "0x1DD4328")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x1400000E")]
	public event HandGrabEvent OnGrabJointBreak
	{
		[Token(Token = "0x60005DA")]
		[Address(RVA = "0x1DD43C8", Offset = "0x1DD33C8", VA = "0x1DD43C8")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60005DB")]
		[Address(RVA = "0x1DD4468", Offset = "0x1DD3468", VA = "0x1DD4468")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x1400000F")]
	public event HandGrabEvent OnHeldConnectionBreak
	{
		[Token(Token = "0x60005DC")]
		[Address(RVA = "0x1DD4508", Offset = "0x1DD3508", VA = "0x1DD4508")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60005DD")]
		[Address(RVA = "0x1DD45A8", Offset = "0x1DD35A8", VA = "0x1DD45A8")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000010")]
	public event HandGameObjectEvent OnHandCollisionStart
	{
		[Token(Token = "0x60005DE")]
		[Address(RVA = "0x1DD4648", Offset = "0x1DD3648", VA = "0x1DD4648")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60005DF")]
		[Address(RVA = "0x1DD46E8", Offset = "0x1DD36E8", VA = "0x1DD46E8")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000011")]
	public event HandGameObjectEvent OnHandCollisionStop
	{
		[Token(Token = "0x60005E0")]
		[Address(RVA = "0x1DD4788", Offset = "0x1DD3788", VA = "0x1DD4788")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60005E1")]
		[Address(RVA = "0x1DD4828", Offset = "0x1DD3828", VA = "0x1DD4828")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000012")]
	public event HandGameObjectEvent OnHandTriggerStart
	{
		[Token(Token = "0x60005E2")]
		[Address(RVA = "0x1DD48C8", Offset = "0x1DD38C8", VA = "0x1DD48C8")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60005E3")]
		[Address(RVA = "0x1DD4968", Offset = "0x1DD3968", VA = "0x1DD4968")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000013")]
	public event HandGameObjectEvent OnHandTriggerStop
	{
		[Token(Token = "0x60005E4")]
		[Address(RVA = "0x1DD4A08", Offset = "0x1DD3A08", VA = "0x1DD4A08")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60005E5")]
		[Address(RVA = "0x1DD4AA8", Offset = "0x1DD3AA8", VA = "0x1DD4AA8")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x60005EA")]
	[Address(RVA = "0x1DD4CC4", Offset = "0x1DD3CC4", VA = "0x1DD4CC4", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x60005EB")]
	[Address(RVA = "0x1DD4FE8", Offset = "0x1DD3FE8", VA = "0x1DD4FE8")]
	private void Start()
	{
	}

	[Token(Token = "0x60005EC")]
	[Address(RVA = "0x1DD4FEC", Offset = "0x1DD3FEC", VA = "0x1DD4FEC", Slot = "5")]
	protected override void OnEnable()
	{
	}

	[Token(Token = "0x60005ED")]
	[Address(RVA = "0x1DD536C", Offset = "0x1DD436C", VA = "0x1DD536C", Slot = "6")]
	protected override void OnDisable()
	{
	}

	[Token(Token = "0x60005EE")]
	[Address(RVA = "0x1DD57B0", Offset = "0x1DD47B0", VA = "0x1DD57B0", Slot = "9")]
	protected override void Update()
	{
	}

	[Token(Token = "0x60005EF")]
	[Address(RVA = "0x1DD5FA0", Offset = "0x1DD4FA0", VA = "0x1DD5FA0")]
	private float GetGrabTime()
	{
		return default;
	}

	[Token(Token = "0x60005F0")]
	[Address(RVA = "0x1DD5FE8", Offset = "0x1DD4FE8", VA = "0x1DD5FE8", Slot = "19")]
	public virtual void Grab()
	{
	}

	[Token(Token = "0x60005F1")]
	[Address(RVA = "0x1DD5FFC", Offset = "0x1DD4FFC", VA = "0x1DD5FFC", Slot = "20")]
	public virtual void Grab(GrabType grabType)
	{
	}

	[Token(Token = "0x60005F2")]
	[Address(RVA = "0x1DD65A4", Offset = "0x1DD55A4", VA = "0x1DD65A4", Slot = "21")]
	public virtual void Grab(RaycastHit hit, Grabbable grab, GrabType grabType = GrabType.InstantGrab)
	{
	}

	[Token(Token = "0x60005F3")]
	[Address(RVA = "0x1DD66EC", Offset = "0x1DD56EC", VA = "0x1DD66EC", Slot = "22")]
	public virtual void TryGrab(Grabbable grab)
	{
	}

	[Token(Token = "0x60005F4")]
	[Address(RVA = "0x1DD6700", Offset = "0x1DD5700", VA = "0x1DD6700", Slot = "23")]
	public virtual void ForceGrab(Grabbable grab, bool createCopy = false)
	{
	}

	[Token(Token = "0x60005F5")]
	[Address(RVA = "0x1DD6F50", Offset = "0x1DD5F50", VA = "0x1DD6F50", Slot = "24")]
	public virtual void Release()
	{
	}

	[Token(Token = "0x60005F6")]
	[Address(RVA = "0x1DD7210", Offset = "0x1DD6210", VA = "0x1DD7210", Slot = "25")]
	public virtual void ForceReleaseGrab()
	{
	}

	[Token(Token = "0x60005F7")]
	[Address(RVA = "0x1DD72BC", Offset = "0x1DD62BC", VA = "0x1DD72BC", Slot = "26")]
	public virtual void ReleaseGrabLock()
	{
	}

	[Token(Token = "0x60005F8")]
	[Address(RVA = "0x1DD72CC", Offset = "0x1DD62CC", VA = "0x1DD72CC", Slot = "27")]
	public virtual void Squeeze()
	{
	}

	[Token(Token = "0x60005F9")]
	[Address(RVA = "0x1DD7460", Offset = "0x1DD6460", VA = "0x1DD7460", Slot = "28")]
	public virtual float GetGripAxis()
	{
		return default;
	}

	[Token(Token = "0x60005FA")]
	[Address(RVA = "0x1DD7468", Offset = "0x1DD6468", VA = "0x1DD7468")]
	public float GetSqueezeAxis()
	{
		return default;
	}

	[Token(Token = "0x60005FB")]
	[Address(RVA = "0x1DD7470", Offset = "0x1DD6470", VA = "0x1DD7470", Slot = "29")]
	public virtual void Unsqueeze()
	{
	}

	[Token(Token = "0x60005FC")]
	[Address(RVA = "0x1DD7600", Offset = "0x1DD6600", VA = "0x1DD7600", Slot = "30")]
	public virtual void BreakGrabConnection(bool callEvent = true)
	{
	}

	[Token(Token = "0x60005FD")]
	[Address(RVA = "0x1DD79A4", Offset = "0x1DD69A4", VA = "0x1DD79A4", Slot = "31")]
	public virtual void CreateGrabConnection(Grabbable grab, bool executeGrabEvents = false)
	{
	}

	[Token(Token = "0x60005FE")]
	[Address(RVA = "0x1DD7AB8", Offset = "0x1DD6AB8", VA = "0x1DD7AB8", Slot = "32")]
	public virtual void CreateGrabConnection(Grabbable grab, Vector3 handPos, Quaternion handRot, Vector3 grabPos, Quaternion grabRot, bool executeGrabEvents = false, bool ignorePoses = false)
	{
	}

	[Token(Token = "0x60005FF")]
	[Address(RVA = "0x1DD8014", Offset = "0x1DD7014", VA = "0x1DD8014", Slot = "33")]
	public virtual void OnJointBreak(float breakForce)
	{
	}

	[Token(Token = "0x6000600")]
	[Address(RVA = "0x1DD81A4", Offset = "0x1DD71A4", VA = "0x1DD81A4", Slot = "34")]
	public virtual void UpdateHighlight()
	{
	}

	[Token(Token = "0x6000601")]
	[Address(RVA = "0x1DD6478", Offset = "0x1DD5478", VA = "0x1DD6478")]
	public RaycastHit GetHighlightHit()
	{
		return default;
	}

	[Token(Token = "0x6000602")]
	[Address(RVA = "0x1DD8854", Offset = "0x1DD7854", VA = "0x1DD8854")]
	public void AutoPose(RaycastHit hit, Grabbable grabbable)
	{
	}

	[Token(Token = "0x6000603")]
	[Address(RVA = "0x1DD8E64", Offset = "0x1DD7E64", VA = "0x1DD8E64")]
	public HandPoseData GetHandPose()
	{
		return default;
	}

	[Token(Token = "0x6000604")]
	[Address(RVA = "0x1DD8E84", Offset = "0x1DD7E84", VA = "0x1DD8E84")]
	public HandPoseData GetHeldPose()
	{
		return default;
	}

	[Token(Token = "0x6000605")]
	[Address(RVA = "0x1DD8F40", Offset = "0x1DD7F40", VA = "0x1DD8F40", Slot = "35")]
	public virtual void SetHeldPose(HandPoseData pose, Grabbable grabbable, bool createJoint = true)
	{
	}

	[Token(Token = "0x6000606")]
	[Address(RVA = "0x1DD91D0", Offset = "0x1DD81D0", VA = "0x1DD91D0")]
	public void SetHandPose(HandPoseData pose)
	{
	}

	[Token(Token = "0x6000607")]
	[Address(RVA = "0x1DD91E8", Offset = "0x1DD81E8", VA = "0x1DD91E8")]
	public void SetHandPose(GrabbablePose pose)
	{
	}

	[Token(Token = "0x6000608")]
	[Address(RVA = "0x1DD9260", Offset = "0x1DD8260", VA = "0x1DD9260")]
	public void UpdatePose(HandPoseData pose, float time)
	{
	}

	[Token(Token = "0x6000609")]
	[Address(RVA = "0x1DD9394", Offset = "0x1DD8394", VA = "0x1DD9394")]
	public bool GetGrabPose(Grabbable grabbable, out GrabbablePose grabPose)
	{
		return default;
	}

	[Token(Token = "0x600060A")]
	[Address(RVA = "0x1DD943C", Offset = "0x1DD843C", VA = "0x1DD943C")]
	public bool GetCurrentHeldGrabPose(Transform from, Grabbable grabbable, out GrabbablePose grabPose, out Transform relativeTo)
	{
		return default;
	}

	[Token(Token = "0x600060B")]
	[Address(RVA = "0x1DD9574", Offset = "0x1DD8574", VA = "0x1DD9574")]
	public Grabbable GetHeldGrabbable()
	{
		return null;
	}

	[Token(Token = "0x600060C")]
	[Address(RVA = "0x1DD957C", Offset = "0x1DD857C", VA = "0x1DD957C")]
	public Grabbable GetHeld()
	{
		return null;
	}

	[Token(Token = "0x600060D")]
	[Address(RVA = "0x1DD9584", Offset = "0x1DD8584", VA = "0x1DD9584")]
	public bool IsSqueezing()
	{
		return default;
	}

	[Token(Token = "0x600060E")]
	[Address(RVA = "0x1DD958C", Offset = "0x1DD858C", VA = "0x1DD958C")]
	public void ResetGrabOffset()
	{
	}

	[Token(Token = "0x600060F")]
	[Address(RVA = "0x1DD96C4", Offset = "0x1DD86C4", VA = "0x1DD96C4")]
	public void SetGrip(float grip, float squeeze)
	{
	}

	[Token(Token = "0x6000610")]
	[Address(RVA = "0x1DD96CC", Offset = "0x1DD86CC", VA = "0x1DD96CC")]
	[ContextMenu("Set Pose - Relax Hand")]
	public void RelaxHand()
	{
	}

	[Token(Token = "0x6000611")]
	[Address(RVA = "0x1DD9730", Offset = "0x1DD8730", VA = "0x1DD9730")]
	[ContextMenu("Set Pose - Open Hand")]
	public void OpenHand()
	{
	}

	[Token(Token = "0x6000612")]
	[Address(RVA = "0x1DD9790", Offset = "0x1DD8790", VA = "0x1DD9790")]
	[ContextMenu("Set Pose - Close Hand")]
	public void CloseHand()
	{
	}

	[Token(Token = "0x6000613")]
	[Address(RVA = "0x1DD97F0", Offset = "0x1DD87F0", VA = "0x1DD97F0")]
	[ContextMenu("Bend Fingers Until Hit")]
	public void ProceduralFingerBend()
	{
	}

	[Token(Token = "0x6000614")]
	[Address(RVA = "0x1DD98D8", Offset = "0x1DD88D8", VA = "0x1DD98D8")]
	public void ProceduralFingerBend(int layermask)
	{
	}

	[Token(Token = "0x6000615")]
	[Address(RVA = "0x1DD994C", Offset = "0x1DD894C", VA = "0x1DD994C")]
	public void ProceduralFingerBend(RaycastHit hit)
	{
	}

	[Token(Token = "0x6000616")]
	[Address(RVA = "0x1DD99F4", Offset = "0x1DD89F4", VA = "0x1DD99F4")]
	public void PlayHapticVibration()
	{
	}

	[Token(Token = "0x6000617")]
	[Address(RVA = "0x1DD9A98", Offset = "0x1DD8A98", VA = "0x1DD9A98")]
	public void PlayHapticVibration(float duration)
	{
	}

	[Token(Token = "0x6000618")]
	[Address(RVA = "0x1DD9A04", Offset = "0x1DD8A04", VA = "0x1DD9A04")]
	public void PlayHapticVibration(float duration, float amp = 0.5f)
	{
	}

	[Token(Token = "0x6000619")]
	[Address(RVA = "0x1DD9AA0", Offset = "0x1DD8AA0", VA = "0x1DD9AA0")]
	[Button("Copy Pose", EButtonEnableMode.Always)]
	[ContextMenu("COPY POSE")]
	public void CopyPose()
	{
	}

	[Token(Token = "0x600061A")]
	[Address(RVA = "0x1DD9C3C", Offset = "0x1DD8C3C", VA = "0x1DD9C3C")]
	[ContextMenu("SAVE OPEN")]
	[Button("Save Open Pose", EButtonEnableMode.Always)]
	public void SaveOpenPose()
	{
	}

	[Token(Token = "0x600061B")]
	[Address(RVA = "0x1DD9CF0", Offset = "0x1DD8CF0", VA = "0x1DD9CF0")]
	[ContextMenu("SAVE CLOSED")]
	[Button("Save Closed Pose", EButtonEnableMode.Always)]
	public void SaveClosedPose()
	{
	}

	[Token(Token = "0x600061C")]
	[Address(RVA = "0x1DD9DA4", Offset = "0x1DD8DA4", VA = "0x1DD9DA4", Slot = "36")]
	protected virtual void OnCollisionFirstEnter(GameObject collision)
	{
	}

	[Token(Token = "0x600061D")]
	[Address(RVA = "0x1DD9E20", Offset = "0x1DD8E20", VA = "0x1DD9E20", Slot = "37")]
	protected virtual void OnCollisionLastExit(GameObject collision)
	{
	}

	[Token(Token = "0x600061E")]
	[Address(RVA = "0x1DD9E9C", Offset = "0x1DD8E9C", VA = "0x1DD9E9C", Slot = "38")]
	protected virtual void OnTriggerFirstEnter(GameObject other)
	{
	}

	[Token(Token = "0x600061F")]
	[Address(RVA = "0x1DD9FA8", Offset = "0x1DD8FA8", VA = "0x1DD9FA8", Slot = "39")]
	protected virtual void OnTriggerLastExit(GameObject other)
	{
	}

	[Token(Token = "0x6000620")]
	[Address(RVA = "0x1DD52F0", Offset = "0x1DD42F0", VA = "0x1DD52F0")]
	[IteratorStateMachine(typeof(_003CHighlightUpdate_003Ed__142))]
	private IEnumerator HighlightUpdate(float timestep)
	{
		return null;
	}

	[Token(Token = "0x6000621")]
	[Address(RVA = "0x1DD64F0", Offset = "0x1DD54F0", VA = "0x1DD64F0")]
	[IteratorStateMachine(typeof(_003CGrabObject_003Ed__144))]
	protected IEnumerator GrabObject(RaycastHit hit, Grabbable grab, GrabType grabType)
	{
		return null;
	}

	[Token(Token = "0x6000622")]
	[Address(RVA = "0x1DDA0B8", Offset = "0x1DD90B8", VA = "0x1DDA0B8")]
	protected void CancelPose()
	{
	}

	[Token(Token = "0x6000623")]
	[Address(RVA = "0x1DDA104", Offset = "0x1DD9104", VA = "0x1DDA104", Slot = "40")]
	[IteratorStateMachine(typeof(_003CLerpHandPose_003Ed__146))]
	protected virtual IEnumerator LerpHandPose(HandPoseData fromPose, HandPoseData toPose, float totalTime)
	{
		return null;
	}

	[Token(Token = "0x6000624")]
	[Address(RVA = "0x1DDA204", Offset = "0x1DD9204", VA = "0x1DDA204", Slot = "41")]
	protected virtual void CheckEnterPoseArea(GameObject other)
	{
	}

	[Token(Token = "0x6000625")]
	[Address(RVA = "0x1DDA7E0", Offset = "0x1DD97E0", VA = "0x1DDA7E0", Slot = "42")]
	protected virtual void CheckExitPoseArea(GameObject other)
	{
	}

	[Token(Token = "0x6000626")]
	[Address(RVA = "0x1DDA50C", Offset = "0x1DD950C", VA = "0x1DDA50C")]
	internal void TryRemoveHandPoseArea(HandPoseArea poseArea)
	{
	}

	[Token(Token = "0x6000627")]
	[Address(RVA = "0x1DDA87C", Offset = "0x1DD987C", VA = "0x1DDA87C")]
	private void ClearPoseArea()
	{
	}

	[Token(Token = "0x6000628")]
	[Address(RVA = "0x1DDA930", Offset = "0x1DD9930", VA = "0x1DDA930", Slot = "43")]
	internal virtual void RemoveHandTriggerArea(HandTriggerAreaEvents handTrigger)
	{
	}

	[Token(Token = "0x6000629")]
	[Address(RVA = "0x1DDA9A0", Offset = "0x1DD99A0", VA = "0x1DDA9A0")]
	private void OnCollisionFirstEnterEvent(GameObject collision)
	{
	}

	[Token(Token = "0x600062A")]
	[Address(RVA = "0x1DDA9C8", Offset = "0x1DD99C8", VA = "0x1DDA9C8")]
	private void OnCollisionLastExitEvent(GameObject collision)
	{
	}

	[Token(Token = "0x600062B")]
	[Address(RVA = "0x1DDA9F0", Offset = "0x1DD99F0", VA = "0x1DDA9F0")]
	private void OnTriggerFirstEnterEvent(GameObject collision)
	{
	}

	[Token(Token = "0x600062C")]
	[Address(RVA = "0x1DDAA18", Offset = "0x1DD9A18", VA = "0x1DDAA18")]
	private void OnTriggeLastExitEvent(GameObject collision)
	{
	}

	[Token(Token = "0x600062D")]
	[Address(RVA = "0x1DDAA40", Offset = "0x1DD9A40", VA = "0x1DDAA40")]
	public Hand()
	{
	}
}
