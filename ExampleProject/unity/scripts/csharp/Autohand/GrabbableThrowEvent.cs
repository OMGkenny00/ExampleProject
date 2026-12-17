using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace Autohand;

[Token(Token = "0x20000F2")]
[RequireComponent(typeof(Rigidbody), typeof(Grabbable))]
public class GrabbableThrowEvent : MonoBehaviour
{
	[Token(Token = "0x20000F3")]
	[CompilerGenerated]
	private sealed class _003CResetThrown_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000656")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000657")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000658")]
		[FieldOffset(Offset = "0x20")]
		public GrabbableThrowEvent _003C_003E4__this;

		[Token(Token = "0x17000084")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600056F")]
			[Address(RVA = "0x1DCD798", Offset = "0x1DCC798", VA = "0x1DCD798", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000085")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000571")]
			[Address(RVA = "0x1DCD7D8", Offset = "0x1DCC7D8", VA = "0x1DCD7D8", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600056C")]
		[Address(RVA = "0x1DCD4D4", Offset = "0x1DCC4D4", VA = "0x1DCD4D4")]
		[DebuggerHidden]
		public _003CResetThrown_003Ed__12(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600056D")]
		[Address(RVA = "0x1DCD6D0", Offset = "0x1DCC6D0", VA = "0x1DCD6D0", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600056E")]
		[Address(RVA = "0x1DCD6D4", Offset = "0x1DCC6D4", VA = "0x1DCD6D4", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000570")]
		[Address(RVA = "0x1DCD7A0", Offset = "0x1DCC7A0", VA = "0x1DCD7A0", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x400064E")]
	[FieldOffset(Offset = "0x20")]
	[Tooltip("The velocity magnitude required on collision to cause the break event")]
	public float breakVelocity;

	[Token(Token = "0x400064F")]
	[FieldOffset(Offset = "0x24")]
	[Tooltip("The layers that will cause this grabbale to break")]
	public LayerMask collisionLayers;

	[Token(Token = "0x4000650")]
	[FieldOffset(Offset = "0x28")]
	public UnityEvent OnBreak;

	[Token(Token = "0x4000651")]
	[FieldOffset(Offset = "0x30")]
	private Rigidbody rb;

	[Token(Token = "0x4000652")]
	[FieldOffset(Offset = "0x38")]
	private Grabbable grab;

	[Token(Token = "0x4000653")]
	[FieldOffset(Offset = "0x40")]
	private bool thrown;

	[Token(Token = "0x4000654")]
	[FieldOffset(Offset = "0x48")]
	private Coroutine resetThrowing;

	[Token(Token = "0x4000655")]
	[FieldOffset(Offset = "0x50")]
	private float throwTime;

	[Token(Token = "0x6000564")]
	[Address(RVA = "0x1DCD140", Offset = "0x1DCC140", VA = "0x1DCD140")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000565")]
	[Address(RVA = "0x1DCD1D0", Offset = "0x1DCC1D0", VA = "0x1DCD1D0")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000566")]
	[Address(RVA = "0x1DCD2A8", Offset = "0x1DCC2A8", VA = "0x1DCD2A8")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000567")]
	[Address(RVA = "0x1DCD380", Offset = "0x1DCC380", VA = "0x1DCD380")]
	private void OnReleased(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x6000568")]
	[Address(RVA = "0x1DCD468", Offset = "0x1DCC468", VA = "0x1DCD468")]
	[IteratorStateMachine(typeof(_003CResetThrown_003Ed__12))]
	private IEnumerator ResetThrown()
	{
		return null;
	}

	[Token(Token = "0x6000569")]
	[Address(RVA = "0x1DCD4FC", Offset = "0x1DCC4FC", VA = "0x1DCD4FC")]
	private void OnCollisionEnter(Collision collision)
	{
	}

	[Token(Token = "0x600056A")]
	[Address(RVA = "0x1DCD67C", Offset = "0x1DCC67C", VA = "0x1DCD67C")]
	private void Break()
	{
	}

	[Token(Token = "0x600056B")]
	[Address(RVA = "0x1DCD698", Offset = "0x1DCC698", VA = "0x1DCD698")]
	public GrabbableThrowEvent()
	{
	}
}
