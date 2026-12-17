using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using NaughtyAttributes;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000DD")]
public class DispenserPoint : MonoBehaviour
{
	[Token(Token = "0x20000DE")]
	[CompilerGenerated]
	private sealed class _003CDispenseResetDelay_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40005A3")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40005A4")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40005A5")]
		[FieldOffset(Offset = "0x20")]
		public Grabbable dispenseObject;

		[Token(Token = "0x40005A6")]
		[FieldOffset(Offset = "0x28")]
		public DispenserPoint _003C_003E4__this;

		[Token(Token = "0x17000079")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60004D4")]
			[Address(RVA = "0x1DC247C", Offset = "0x1DC147C", VA = "0x1DC247C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700007A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60004D6")]
			[Address(RVA = "0x1DC24BC", Offset = "0x1DC14BC", VA = "0x1DC24BC", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60004D1")]
		[Address(RVA = "0x1DC218C", Offset = "0x1DC118C", VA = "0x1DC218C")]
		[DebuggerHidden]
		public _003CDispenseResetDelay_003Ed__22(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60004D2")]
		[Address(RVA = "0x1DC21D8", Offset = "0x1DC11D8", VA = "0x1DC21D8", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60004D3")]
		[Address(RVA = "0x1DC21DC", Offset = "0x1DC11DC", VA = "0x1DC21DC", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60004D5")]
		[Address(RVA = "0x1DC2484", Offset = "0x1DC1484", VA = "0x1DC2484", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4000593")]
	[FieldOffset(Offset = "0x20")]
	[AutoHeader("Dispenser Point", 0, 0)]
	public bool ignoreMe;

	[Token(Token = "0x4000594")]
	[FieldOffset(Offset = "0x21")]
	[AutoSmallHeader("Dispenser Settings", 0, 0)]
	public bool showeSettings;

	[Token(Token = "0x4000595")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("The object to be copied and dispensed")]
	public Grabbable dispenseObject;

	[Token(Token = "0x4000596")]
	[FieldOffset(Offset = "0x30")]
	[Tooltip("The maximum copies allowed to exist from this dispenser before they are destroyed or reset")]
	public int maxCopies;

	[Token(Token = "0x4000597")]
	[FieldOffset(Offset = "0x34")]
	[Tooltip("The delay in seconds before the next dispense appears after the current dispense is taken")]
	public float resetDelay;

	[Token(Token = "0x4000598")]
	[FieldOffset(Offset = "0x38")]
	[Tooltip("Whether or not objects placed in the dispense point should be set to kinematic on placed or not")]
	public bool disableBody;

	[Token(Token = "0x4000599")]
	[FieldOffset(Offset = "0x39")]
	[Tooltip("Whether or not objects placed in the dispense point should be set to kinematic on placed or not")]
	[HideIf("disableBody")]
	public bool isKinematic;

	[Token(Token = "0x400059A")]
	[FieldOffset(Offset = "0x3A")]
	[Tooltip("If true the object will not just reset its position on reset it will be destroyed and a new copy will be placed. Less performant but important for things like ammo that should always respawn as new clips full")]
	public bool destroyOnReset;

	[Token(Token = "0x400059B")]
	[FieldOffset(Offset = "0x3C")]
	[Tooltip("The maximum distance a dispensed object can move from the point before the next object is dispensed")]
	public float maxDistance;

	[Token(Token = "0x400059C")]
	[FieldOffset(Offset = "0x40")]
	[Space]
	public UnityDispenserEvent OnGrabDispenseEvent;

	[Token(Token = "0x400059D")]
	[FieldOffset(Offset = "0x48")]
	public UnityDispenserEvent OnDispenseEvent;

	[Token(Token = "0x400059E")]
	[FieldOffset(Offset = "0x50")]
	private Grabbable currentDispense;

	[Token(Token = "0x400059F")]
	[FieldOffset(Offset = "0x58")]
	private Grabbable lastDispense;

	[Token(Token = "0x40005A0")]
	[FieldOffset(Offset = "0x60")]
	private GameObject[] dispensePool;

	[Token(Token = "0x40005A1")]
	[FieldOffset(Offset = "0x68")]
	private int poolCount;

	[Token(Token = "0x40005A2")]
	[FieldOffset(Offset = "0x70")]
	private Coroutine dispenseRoutine;

	[Token(Token = "0x60004C9")]
	[Address(RVA = "0x1DC1218", Offset = "0x1DC0218", VA = "0x1DC1218", Slot = "4")]
	protected virtual void Start()
	{
	}

	[Token(Token = "0x60004CA")]
	[Address(RVA = "0x1DC16A8", Offset = "0x1DC06A8", VA = "0x1DC16A8", Slot = "5")]
	protected virtual void OnDisable()
	{
	}

	[Token(Token = "0x60004CB")]
	[Address(RVA = "0x1DC16D4", Offset = "0x1DC06D4", VA = "0x1DC16D4", Slot = "6")]
	protected virtual void FixedUpdate()
	{
	}

	[Token(Token = "0x60004CC")]
	[Address(RVA = "0x1DC180C", Offset = "0x1DC080C", VA = "0x1DC180C", Slot = "7")]
	public virtual Grabbable Dispense()
	{
		return null;
	}

	[Token(Token = "0x60004CD")]
	[Address(RVA = "0x1DC1F18", Offset = "0x1DC0F18", VA = "0x1DC1F18", Slot = "8")]
	public virtual void OnGrab(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60004CE")]
	[Address(RVA = "0x1DC200C", Offset = "0x1DC100C", VA = "0x1DC200C", Slot = "9")]
	public virtual void OnPlaced(PlacePoint point, Grabbable grab)
	{
	}

	[Token(Token = "0x60004CF")]
	[Address(RVA = "0x1DC1E90", Offset = "0x1DC0E90", VA = "0x1DC1E90")]
	[IteratorStateMachine(typeof(_003CDispenseResetDelay_003Ed__22))]
	private IEnumerator DispenseResetDelay(Grabbable dispenseObject)
	{
		return null;
	}

	[Token(Token = "0x60004D0")]
	[Address(RVA = "0x1DC21B4", Offset = "0x1DC11B4", VA = "0x1DC21B4")]
	public DispenserPoint()
	{
	}
}
