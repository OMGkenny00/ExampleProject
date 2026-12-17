using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using NaughtyAttributes;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x200010A")]
[DefaultExecutionOrder(2)]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/grabbable/distance-grabbing")]
public class HandDistanceGrabber : MonoBehaviour
{
	[Token(Token = "0x200010B")]
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass62_0
	{
		[Token(Token = "0x4000757")]
		[FieldOffset(Offset = "0x10")]
		public HandDistanceGrabber _003C_003E4__this;

		[Token(Token = "0x4000758")]
		[FieldOffset(Offset = "0x18")]
		public DistanceGrabbable grab;

		[Token(Token = "0x4000759")]
		[FieldOffset(Offset = "0x20")]
		public float estimatedRadius;

		[Token(Token = "0x6000683")]
		[Address(RVA = "0x1DE09D8", Offset = "0x1DDF9D8", VA = "0x1DE09D8")]
		public _003C_003Ec__DisplayClass62_0()
		{
		}

		[Token(Token = "0x6000684")]
		[Address(RVA = "0x1DE09E0", Offset = "0x1DDF9E0", VA = "0x1DE09E0")]
		internal void _003CStartCatchAssist_003Eb__0(Hand hand, Grabbable grabbable)
		{
		}

		[Token(Token = "0x6000685")]
		[Address(RVA = "0x1DE0A7C", Offset = "0x1DDFA7C", VA = "0x1DE0A7C")]
		internal void _003CStartCatchAssist_003Eb__1(Hand hand, Grabbable grabbable)
		{
		}

		[Token(Token = "0x6000687")]
		[Address(RVA = "0x1DE10A4", Offset = "0x1DE00A4", VA = "0x1DE10A4")]
		internal void _003CStartCatchAssist_003Eb__5(Hand hand, Grabbable grabbable)
		{
		}

		[Token(Token = "0x6000688")]
		[Address(RVA = "0x1DE1140", Offset = "0x1DE0140", VA = "0x1DE1140")]
		internal void _003CStartCatchAssist_003Eb__6(Hand hand, Grabbable grabbable)
		{
		}
	}

	[Token(Token = "0x200010C")]
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass62_1
	{
		[Token(Token = "0x400075A")]
		[FieldOffset(Offset = "0x10")]
		public bool cancelInstantGrab;

		[Token(Token = "0x6000689")]
		[Address(RVA = "0x1DE11DC", Offset = "0x1DE01DC", VA = "0x1DE11DC")]
		public _003C_003Ec__DisplayClass62_1()
		{
		}

		[Token(Token = "0x600068A")]
		[Address(RVA = "0x1DE11E4", Offset = "0x1DE01E4", VA = "0x1DE11E4")]
		internal void _003CStartCatchAssist_003Eb__2(Hand hand, Grabbable grabbable)
		{
		}

		[Token(Token = "0x600068B")]
		[Address(RVA = "0x1DE11F0", Offset = "0x1DE01F0", VA = "0x1DE11F0")]
		internal void _003CStartCatchAssist_003Eb__4(Hand hand, Grabbable grabbable)
		{
		}
	}

	[Token(Token = "0x200010D")]
	[CompilerGenerated]
	private sealed class _003CStartCatchAssist_003Ed__62 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400075B")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400075C")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x400075D")]
		[FieldOffset(Offset = "0x20")]
		public HandDistanceGrabber _003C_003E4__this;

		[Token(Token = "0x400075E")]
		[FieldOffset(Offset = "0x28")]
		public DistanceGrabbable grab;

		[Token(Token = "0x400075F")]
		[FieldOffset(Offset = "0x30")]
		public float estimatedRadius;

		[Token(Token = "0x4000760")]
		[FieldOffset(Offset = "0x38")]
		private _003C_003Ec__DisplayClass62_0 _003C_003E8__1;

		[Token(Token = "0x4000761")]
		[FieldOffset(Offset = "0x40")]
		private _003C_003Ec__DisplayClass62_1 _003C_003E8__2;

		[Token(Token = "0x4000762")]
		[FieldOffset(Offset = "0x48")]
		private float _003Ctime_003E5__2;

		[Token(Token = "0x1700009E")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600068F")]
			[Address(RVA = "0x1DE1870", Offset = "0x1DE0870", VA = "0x1DE1870", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700009F")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000691")]
			[Address(RVA = "0x1DE18B0", Offset = "0x1DE08B0", VA = "0x1DE18B0", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600068C")]
		[Address(RVA = "0x1DE06C0", Offset = "0x1DDF6C0", VA = "0x1DE06C0")]
		[DebuggerHidden]
		public _003CStartCatchAssist_003Ed__62(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600068D")]
		[Address(RVA = "0x1DE11FC", Offset = "0x1DE01FC", VA = "0x1DE11FC", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600068E")]
		[Address(RVA = "0x1DE1200", Offset = "0x1DE0200", VA = "0x1DE1200", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000690")]
		[Address(RVA = "0x1DE1878", Offset = "0x1DE0878", VA = "0x1DE1878", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4000730")]
	[FieldOffset(Offset = "0x20")]
	[Tooltip("The primaryHand used to trigger pulling or flicking")]
	[Header("Hands")]
	public Hand primaryHand;

	[Token(Token = "0x4000731")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("This is important for catch assistance")]
	public Hand secondaryHand;

	[Token(Token = "0x4000732")]
	[FieldOffset(Offset = "0x30")]
	[Header("Pointing Options")]
	public Transform forwardPointer;

	[Token(Token = "0x4000733")]
	[FieldOffset(Offset = "0x38")]
	public LineRenderer line;

	[Token(Token = "0x4000734")]
	[FieldOffset(Offset = "0x40")]
	[Space]
	public float maxRange;

	[Token(Token = "0x4000735")]
	[FieldOffset(Offset = "0x44")]
	[Tooltip("Defaults to grabbable on start if none")]
	public LayerMask layers;

	[Token(Token = "0x4000736")]
	[FieldOffset(Offset = "0x48")]
	[Space]
	public Material defaultTargetedMaterial;

	[Token(Token = "0x4000737")]
	[FieldOffset(Offset = "0x50")]
	[Tooltip("The highlight material to use when pulling")]
	public Material defaultSelectedMaterial;

	[Token(Token = "0x4000738")]
	[FieldOffset(Offset = "0x58")]
	[Header("Pull Options")]
	public bool useInstantPull;

	[Token(Token = "0x4000739")]
	[FieldOffset(Offset = "0x59")]
	[Tooltip("If false will default to distance pull, set pullGrabDistance to 0 for instant pull on select")]
	public bool useFlickPull;

	[Token(Token = "0x400073A")]
	[FieldOffset(Offset = "0x5C")]
	[Tooltip("The magnitude of your hands angular velocity for \"flick\" to start")]
	[ShowIf("useFlickPull")]
	public float flickThreshold;

	[Token(Token = "0x400073B")]
	[FieldOffset(Offset = "0x60")]
	[Tooltip("The amount you need to move your hand from the select position to trigger the grab")]
	[HideIf("useFlickPull")]
	public float pullGrabDistance;

	[Token(Token = "0x400073C")]
	[FieldOffset(Offset = "0x64")]
	[Tooltip("If this is true the object will be grabbed when entering the radius")]
	[Space]
	public bool instantGrabAssist;

	[Token(Token = "0x400073D")]
	[FieldOffset(Offset = "0x68")]
	[Tooltip("The radius around of thrown object")]
	public float catchAssistRadius;

	[Token(Token = "0x400073E")]
	[FieldOffset(Offset = "0x6C")]
	[AutoToggleHeader("Show Events", 0, 0)]
	public bool showEvents;

	[Token(Token = "0x400073F")]
	[FieldOffset(Offset = "0x70")]
	[ShowIf("showEvents")]
	public UnityHandGrabEvent OnPull;

	[Token(Token = "0x4000740")]
	[FieldOffset(Offset = "0x78")]
	[ShowIf("showEvents")]
	public UnityHandEvent StartPoint;

	[Token(Token = "0x4000741")]
	[FieldOffset(Offset = "0x80")]
	[ShowIf("showEvents")]
	public UnityHandEvent StopPoint;

	[Token(Token = "0x4000742")]
	[FieldOffset(Offset = "0x88")]
	[ShowIf("showEvents")]
	[Tooltip("Targeting is started when object is highlighted")]
	public UnityHandGrabEvent StartTarget;

	[Token(Token = "0x4000743")]
	[FieldOffset(Offset = "0x90")]
	[ShowIf("showEvents")]
	public UnityHandGrabEvent StopTarget;

	[Token(Token = "0x4000744")]
	[FieldOffset(Offset = "0x98")]
	[ShowIf("showEvents")]
	[Tooltip("Selecting is started when grab is selected on highlight object")]
	public UnityHandGrabEvent StartSelect;

	[Token(Token = "0x4000745")]
	[FieldOffset(Offset = "0xA0")]
	[ShowIf("showEvents")]
	public UnityHandGrabEvent StopSelect;

	[Token(Token = "0x4000746")]
	[FieldOffset(Offset = "0xA8")]
	private List<CatchAssistData> catchAssisted;

	[Token(Token = "0x4000747")]
	[FieldOffset(Offset = "0xB0")]
	private DistanceGrabbable targetingDistanceGrabbable;

	[Token(Token = "0x4000748")]
	[FieldOffset(Offset = "0xB8")]
	private DistanceGrabbable selectingDistanceGrabbable;

	[Token(Token = "0x4000749")]
	[FieldOffset(Offset = "0xC0")]
	private float catchAssistSeconds;

	[Token(Token = "0x400074A")]
	[FieldOffset(Offset = "0xC4")]
	private bool pointing;

	[Token(Token = "0x400074B")]
	[FieldOffset(Offset = "0xC5")]
	private bool pulling;

	[Token(Token = "0x400074C")]
	[FieldOffset(Offset = "0xC8")]
	private Vector3 startPullPosition;

	[Token(Token = "0x400074D")]
	[FieldOffset(Offset = "0xD4")]
	private RaycastHit hit;

	[Token(Token = "0x400074E")]
	[FieldOffset(Offset = "0x100")]
	private Quaternion lastRotation;

	[Token(Token = "0x400074F")]
	[FieldOffset(Offset = "0x110")]
	private RaycastHit selectionHit;

	[Token(Token = "0x4000750")]
	[FieldOffset(Offset = "0x13C")]
	private float selectedEstimatedRadius;

	[Token(Token = "0x4000751")]
	[FieldOffset(Offset = "0x140")]
	private float startLookAssist;

	[Token(Token = "0x4000752")]
	[FieldOffset(Offset = "0x144")]
	private bool lastInstantPull;

	[Token(Token = "0x4000753")]
	[FieldOffset(Offset = "0x148")]
	private GameObject _hitPoint;

	[Token(Token = "0x4000754")]
	[FieldOffset(Offset = "0x150")]
	private Coroutine catchAssistRoutine;

	[Token(Token = "0x4000755")]
	[FieldOffset(Offset = "0x158")]
	private DistanceGrabbable catchAsistGrabbable;

	[Token(Token = "0x4000756")]
	[FieldOffset(Offset = "0x160")]
	private CatchAssistData catchAssistData;

	[Token(Token = "0x1700009D")]
	private GameObject hitPoint
	{
		[Token(Token = "0x6000666")]
		[Address(RVA = "0x1DDE2D8", Offset = "0x1DDD2D8", VA = "0x1DDE2D8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000667")]
	[Address(RVA = "0x1DDE3D0", Offset = "0x1DDD3D0", VA = "0x1DDE3D0")]
	private void Start()
	{
	}

	[Token(Token = "0x6000668")]
	[Address(RVA = "0x1DDE510", Offset = "0x1DDD510", VA = "0x1DDE510")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000669")]
	[Address(RVA = "0x1DDE654", Offset = "0x1DDD654", VA = "0x1DDE654")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600066A")]
	[Address(RVA = "0x1DDE8F4", Offset = "0x1DDD8F4", VA = "0x1DDE8F4")]
	private void Update()
	{
	}

	[Token(Token = "0x600066B")]
	[Address(RVA = "0x1DDEDD0", Offset = "0x1DDDDD0", VA = "0x1DDEDD0")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x600066C")]
	[Address(RVA = "0x1DDE504", Offset = "0x1DDD504", VA = "0x1DDE504")]
	public void SetInstantPull()
	{
	}

	[Token(Token = "0x600066D")]
	[Address(RVA = "0x1DDEE38", Offset = "0x1DDDE38", VA = "0x1DDEE38")]
	public void SetPull(float distance)
	{
	}

	[Token(Token = "0x600066E")]
	[Address(RVA = "0x1DDEE44", Offset = "0x1DDDE44", VA = "0x1DDEE44")]
	public void SetFlickPull(float threshold)
	{
	}

	[Token(Token = "0x600066F")]
	[Address(RVA = "0x1DDE928", Offset = "0x1DDD928", VA = "0x1DDE928")]
	private void CheckDistanceGrabbable()
	{
	}

	[Token(Token = "0x6000670")]
	[Address(RVA = "0x1DDF1F0", Offset = "0x1DDE1F0", VA = "0x1DDF1F0", Slot = "4")]
	public virtual void StartPointing()
	{
	}

	[Token(Token = "0x6000671")]
	[Address(RVA = "0x1DDF254", Offset = "0x1DDE254", VA = "0x1DDF254", Slot = "5")]
	public virtual void StopPointing()
	{
	}

	[Token(Token = "0x6000672")]
	[Address(RVA = "0x1DDF344", Offset = "0x1DDE344", VA = "0x1DDF344", Slot = "6")]
	public virtual void StartTargeting(DistanceGrabbable target)
	{
	}

	[Token(Token = "0x6000673")]
	[Address(RVA = "0x1DDF534", Offset = "0x1DDE534", VA = "0x1DDF534", Slot = "7")]
	public virtual void StopTargeting()
	{
	}

	[Token(Token = "0x6000674")]
	[Address(RVA = "0x1DDF688", Offset = "0x1DDE688", VA = "0x1DDF688", Slot = "8")]
	public virtual void SelectTarget()
	{
	}

	[Token(Token = "0x6000675")]
	[Address(RVA = "0x1DDFA8C", Offset = "0x1DDEA8C", VA = "0x1DDFA8C", Slot = "9")]
	public virtual void CancelSelect()
	{
	}

	[Token(Token = "0x6000676")]
	[Address(RVA = "0x1DDFBB8", Offset = "0x1DDEBB8", VA = "0x1DDFBB8", Slot = "10")]
	public virtual void ActivatePull()
	{
	}

	[Token(Token = "0x6000677")]
	[Address(RVA = "0x1DDF100", Offset = "0x1DDE100", VA = "0x1DDF100")]
	private void TryDistancePull()
	{
	}

	[Token(Token = "0x6000678")]
	[Address(RVA = "0x1DDEE54", Offset = "0x1DDDE54", VA = "0x1DDEE54")]
	private void TryFlickPull()
	{
	}

	[Token(Token = "0x6000679")]
	[Address(RVA = "0x1DDF9FC", Offset = "0x1DDE9FC", VA = "0x1DDF9FC")]
	private Material GetSelectedMaterial(DistanceGrabbable grabbable)
	{
		return null;
	}

	[Token(Token = "0x600067A")]
	[Address(RVA = "0x1DDF4A0", Offset = "0x1DDE4A0", VA = "0x1DDF4A0")]
	private Material GetTargetedMaterial(DistanceGrabbable grabbable)
	{
		return null;
	}

	[Token(Token = "0x600067B")]
	[Address(RVA = "0x1DE011C", Offset = "0x1DDF11C", VA = "0x1DE011C")]
	private void TryCatchAssist(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x600067C")]
	[Address(RVA = "0x1DE0084", Offset = "0x1DDF084", VA = "0x1DE0084")]
	[IteratorStateMachine(typeof(_003CStartCatchAssist_003Ed__62))]
	private IEnumerator StartCatchAssist(DistanceGrabbable grab, float estimatedRadius)
	{
		return null;
	}

	[Token(Token = "0x600067D")]
	[Address(RVA = "0x1DE06E8", Offset = "0x1DDF6E8", VA = "0x1DE06E8")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x600067E")]
	[Address(RVA = "0x1DE0834", Offset = "0x1DDF834", VA = "0x1DE0834")]
	public HandDistanceGrabber()
	{
	}
}
