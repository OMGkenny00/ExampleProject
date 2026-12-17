using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000171")]
public class AutoBow : MonoBehaviour
{
	[Token(Token = "0x2000172")]
	[CompilerGenerated]
	private sealed class _003CEnableCollisionDelay_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000A41")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000A42")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000A43")]
		[FieldOffset(Offset = "0x20")]
		public Grabbable grab;

		[Token(Token = "0x4000A44")]
		[FieldOffset(Offset = "0x28")]
		public AutoBow _003C_003E4__this;

		[Token(Token = "0x4000A45")]
		[FieldOffset(Offset = "0x30")]
		public PlacePoint placePoint;

		[Token(Token = "0x4000A46")]
		[FieldOffset(Offset = "0x38")]
		public float delay;

		[Token(Token = "0x4000A47")]
		[FieldOffset(Offset = "0x40")]
		public Hand hand;

		[Token(Token = "0x170000D6")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000902")]
			[Address(RVA = "0x1E0D0C4", Offset = "0x1E0C0C4", VA = "0x1E0D0C4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170000D7")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000904")]
			[Address(RVA = "0x1E0D104", Offset = "0x1E0C104", VA = "0x1E0D104", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60008FF")]
		[Address(RVA = "0x1E0CE54", Offset = "0x1E0BE54", VA = "0x1E0CE54")]
		[DebuggerHidden]
		public _003CEnableCollisionDelay_003Ed__22(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000900")]
		[Address(RVA = "0x1E0CF20", Offset = "0x1E0BF20", VA = "0x1E0CF20", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000901")]
		[Address(RVA = "0x1E0CF24", Offset = "0x1E0BF24", VA = "0x1E0CF24", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000903")]
		[Address(RVA = "0x1E0D0CC", Offset = "0x1E0C0CC", VA = "0x1E0D0CC", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4000A32")]
	[FieldOffset(Offset = "0x20")]
	public AutoAnimation bowAnimation;

	[Token(Token = "0x4000A33")]
	[FieldOffset(Offset = "0x28")]
	public Grabbable bowHandleGrabbable;

	[Token(Token = "0x4000A34")]
	[FieldOffset(Offset = "0x30")]
	public PlaceJoint arrowPoint;

	[Token(Token = "0x4000A35")]
	[FieldOffset(Offset = "0x38")]
	[Space]
	public float drawbackRange;

	[Token(Token = "0x4000A36")]
	[FieldOffset(Offset = "0x3C")]
	public float drawbackSpring;

	[Token(Token = "0x4000A37")]
	[FieldOffset(Offset = "0x40")]
	public float drawbackDamper;

	[Token(Token = "0x4000A38")]
	[FieldOffset(Offset = "0x44")]
	public float tolerance;

	[Token(Token = "0x4000A39")]
	[FieldOffset(Offset = "0x48")]
	[Space]
	public Vector3 arrowForceDirection;

	[Token(Token = "0x4000A3A")]
	[FieldOffset(Offset = "0x54")]
	public float arrowForce;

	[Token(Token = "0x4000A3B")]
	[FieldOffset(Offset = "0x58")]
	public float arrowImpactForceMultiplier;

	[Token(Token = "0x4000A3C")]
	[FieldOffset(Offset = "0x60")]
	public AnimationCurve arrowForceCurve;

	[Token(Token = "0x4000A3D")]
	[FieldOffset(Offset = "0x68")]
	protected Grabbable arrow;

	[Token(Token = "0x4000A3E")]
	[FieldOffset(Offset = "0x70")]
	protected SpringJoint arrowJoint;

	[Token(Token = "0x4000A3F")]
	[FieldOffset(Offset = "0x78")]
	private int placePointIndex;

	[Token(Token = "0x4000A40")]
	[FieldOffset(Offset = "0x7C")]
	private float arrowPointValue;

	[Token(Token = "0x60008F6")]
	[Address(RVA = "0x1E0C400", Offset = "0x1E0B400", VA = "0x1E0C400")]
	public void Start()
	{
	}

	[Token(Token = "0x60008F7")]
	[Address(RVA = "0x1E0C644", Offset = "0x1E0B644", VA = "0x1E0C644")]
	public void Update()
	{
	}

	[Token(Token = "0x60008F8")]
	[Address(RVA = "0x1E0C648", Offset = "0x1E0B648", VA = "0x1E0C648")]
	public void BowStringAnimation()
	{
	}

	[Token(Token = "0x60008F9")]
	[Address(RVA = "0x1E0C9F8", Offset = "0x1E0B9F8", VA = "0x1E0C9F8")]
	public void OnBowHandleGrab(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60008FA")]
	[Address(RVA = "0x1E0CA18", Offset = "0x1E0BA18", VA = "0x1E0CA18")]
	public void OnBowHandleRelease(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60008FB")]
	[Address(RVA = "0x1E0CA38", Offset = "0x1E0BA38", VA = "0x1E0CA38")]
	public void OnArrowPlace(PlacePoint point, Grabbable grab)
	{
	}

	[Token(Token = "0x60008FC")]
	[Address(RVA = "0x1E0CBA8", Offset = "0x1E0BBA8", VA = "0x1E0CBA8")]
	public void OnArrowRelease(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x60008FD")]
	[Address(RVA = "0x1E0CD8C", Offset = "0x1E0BD8C", VA = "0x1E0CD8C")]
	[IteratorStateMachine(typeof(_003CEnableCollisionDelay_003Ed__22))]
	private IEnumerator EnableCollisionDelay(float delay, Grabbable grab, Hand hand, PlacePoint placePoint)
	{
		return null;
	}

	[Token(Token = "0x60008FE")]
	[Address(RVA = "0x1E0CE7C", Offset = "0x1E0BE7C", VA = "0x1E0CE7C")]
	public AutoBow()
	{
	}
}
