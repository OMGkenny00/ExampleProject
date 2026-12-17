using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x2000139")]
[DefaultExecutionOrder(-50)]
[RequireComponent(typeof(InterpolatedTransformUpdater))]
public class InterpolatedTransform : MonoBehaviour
{
	[Token(Token = "0x200013A")]
	private struct TransformData
	{
		[Token(Token = "0x40008D1")]
		[FieldOffset(Offset = "0x0")]
		public Vector3 position;

		[Token(Token = "0x40008D2")]
		[FieldOffset(Offset = "0xC")]
		public Quaternion rotation;

		[Token(Token = "0x40008D3")]
		[FieldOffset(Offset = "0x1C")]
		public Vector3 scale;

		[Token(Token = "0x60007E4")]
		[Address(RVA = "0x1DFC378", Offset = "0x1DFB378", VA = "0x1DFC378")]
		public TransformData(Vector3 position, Quaternion rotation, Vector3 scale)
		{
		}
	}

	[Token(Token = "0x200013B")]
	[CompilerGenerated]
	private sealed class _003CDisable_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40008D4")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40008D5")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40008D6")]
		[FieldOffset(Offset = "0x20")]
		public InterpolatedTransform _003C_003E4__this;

		[Token(Token = "0x40008D7")]
		[FieldOffset(Offset = "0x28")]
		public float time;

		[Token(Token = "0x170000C1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60007E8")]
			[Address(RVA = "0x1DFCA30", Offset = "0x1DFBA30", VA = "0x1DFCA30", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170000C2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60007EA")]
			[Address(RVA = "0x1DFCA70", Offset = "0x1DFBA70", VA = "0x1DFCA70", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60007E5")]
		[Address(RVA = "0x1DFC92C", Offset = "0x1DFB92C", VA = "0x1DFC92C")]
		[DebuggerHidden]
		public _003CDisable_003Ed__10(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60007E6")]
		[Address(RVA = "0x1DFC964", Offset = "0x1DFB964", VA = "0x1DFC964", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60007E7")]
		[Address(RVA = "0x1DFC968", Offset = "0x1DFB968", VA = "0x1DFC968", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60007E9")]
		[Address(RVA = "0x1DFCA38", Offset = "0x1DFBA38", VA = "0x1DFCA38", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x40008CD")]
	[FieldOffset(Offset = "0x20")]
	private TransformData[] m_lastTransforms;

	[Token(Token = "0x40008CE")]
	[FieldOffset(Offset = "0x28")]
	private int m_newTransformIndex;

	[Token(Token = "0x40008CF")]
	[FieldOffset(Offset = "0x2C")]
	private bool run;

	[Token(Token = "0x40008D0")]
	[FieldOffset(Offset = "0x30")]
	private Coroutine disableForTime;

	[Token(Token = "0x60007DB")]
	[Address(RVA = "0x1DFC238", Offset = "0x1DFB238", VA = "0x1DFC238")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60007DC")]
	[Address(RVA = "0x1DFC23C", Offset = "0x1DFB23C", VA = "0x1DFC23C")]
	public void ForgetPreviousTransforms()
	{
	}

	[Token(Token = "0x60007DD")]
	[Address(RVA = "0x1DFC39C", Offset = "0x1DFB39C", VA = "0x1DFC39C")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x60007DE")]
	[Address(RVA = "0x1DFC4A0", Offset = "0x1DFB4A0", VA = "0x1DFC4A0")]
	public void LateFixedUpdate()
	{
	}

	[Token(Token = "0x60007DF")]
	[Address(RVA = "0x1DFC5A0", Offset = "0x1DFB5A0", VA = "0x1DFC5A0")]
	private void Update()
	{
	}

	[Token(Token = "0x60007E0")]
	[Address(RVA = "0x1DFC80C", Offset = "0x1DFB80C", VA = "0x1DFC80C")]
	public void DisableForSeconds(float time)
	{
	}

	[Token(Token = "0x60007E1")]
	[Address(RVA = "0x1DFC8B0", Offset = "0x1DFB8B0", VA = "0x1DFC8B0")]
	[IteratorStateMachine(typeof(_003CDisable_003Ed__10))]
	private IEnumerator Disable(float time)
	{
		return null;
	}

	[Token(Token = "0x60007E2")]
	[Address(RVA = "0x1DFC590", Offset = "0x1DFB590", VA = "0x1DFC590")]
	private int OldTransformIndex()
	{
		return default;
	}

	[Token(Token = "0x60007E3")]
	[Address(RVA = "0x1DFC954", Offset = "0x1DFB954", VA = "0x1DFC954")]
	public InterpolatedTransform()
	{
	}
}
