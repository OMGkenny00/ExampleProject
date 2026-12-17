using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace Autohand;

[Token(Token = "0x200014F")]
[RequireComponent(typeof(Rigidbody))]
public class Sticky : MonoBehaviour
{
	[Token(Token = "0x2000150")]
	[CompilerGenerated]
	private sealed class _003CJointBreak_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000968")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000969")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x400096A")]
		[FieldOffset(Offset = "0x20")]
		public Sticky _003C_003E4__this;

		[Token(Token = "0x170000D3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600087D")]
			[Address(RVA = "0x1E063E0", Offset = "0x1E053E0", VA = "0x1E063E0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170000D4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600087F")]
			[Address(RVA = "0x1E06420", Offset = "0x1E05420", VA = "0x1E06420", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600087A")]
		[Address(RVA = "0x1E060E0", Offset = "0x1E050E0", VA = "0x1E060E0")]
		[DebuggerHidden]
		public _003CJointBreak_003Ed__12(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600087B")]
		[Address(RVA = "0x1E061F8", Offset = "0x1E051F8", VA = "0x1E061F8", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600087C")]
		[Address(RVA = "0x1E061FC", Offset = "0x1E051FC", VA = "0x1E061FC", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600087E")]
		[Address(RVA = "0x1E063E8", Offset = "0x1E053E8", VA = "0x1E063E8", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4000961")]
	[FieldOffset(Offset = "0x20")]
	[Tooltip("How strong the joint is between the stickable and this")]
	[Header("Sticky Settings")]
	public float stickStrength;

	[Token(Token = "0x4000962")]
	[FieldOffset(Offset = "0x24")]
	[Tooltip("Multiplyer for required stick speed to activate")]
	public float requiredStickSpeed;

	[Token(Token = "0x4000963")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("This index must match the stickable object to stick")]
	public int stickIndex;

	[Token(Token = "0x4000964")]
	[FieldOffset(Offset = "0x30")]
	[Header("Event")]
	public UnityEvent OnStick;

	[Token(Token = "0x4000965")]
	[FieldOffset(Offset = "0x38")]
	private Rigidbody body;

	[Token(Token = "0x4000966")]
	[FieldOffset(Offset = "0x40")]
	private List<Stickable> stickers;

	[Token(Token = "0x4000967")]
	[FieldOffset(Offset = "0x48")]
	private List<Joint> joints;

	[Token(Token = "0x6000872")]
	[Address(RVA = "0x1E05C00", Offset = "0x1E04C00", VA = "0x1E05C00")]
	private void Start()
	{
	}

	[Token(Token = "0x6000873")]
	[Address(RVA = "0x1E05D40", Offset = "0x1E04D40", VA = "0x1E05D40")]
	private void OnCollisionEnter(Collision collision)
	{
	}

	[Token(Token = "0x6000874")]
	[Address(RVA = "0x1E05DC0", Offset = "0x1E04DC0", VA = "0x1E05DC0")]
	private void CreateStick(Stickable sticker)
	{
	}

	[Token(Token = "0x6000875")]
	[Address(RVA = "0x1E05B34", Offset = "0x1E04B34", VA = "0x1E05B34")]
	public void ForceRelease(Stickable stuck)
	{
	}

	[Token(Token = "0x6000876")]
	[Address(RVA = "0x1E06054", Offset = "0x1E05054", VA = "0x1E06054")]
	private void OnJointBreak(float breakForce)
	{
	}

	[Token(Token = "0x6000877")]
	[Address(RVA = "0x1E06074", Offset = "0x1E05074", VA = "0x1E06074")]
	[IteratorStateMachine(typeof(_003CJointBreak_003Ed__12))]
	private IEnumerator JointBreak()
	{
		return null;
	}

	[Token(Token = "0x6000878")]
	[Address(RVA = "0x1E06108", Offset = "0x1E05108", VA = "0x1E06108")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x6000879")]
	[Address(RVA = "0x1E061E8", Offset = "0x1E051E8", VA = "0x1E061E8")]
	public Sticky()
	{
	}
}
