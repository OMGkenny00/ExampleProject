using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000059")]
public class KissDetector : MonoBehaviour
{
	[Token(Token = "0x200005A")]
	[CompilerGenerated]
	private sealed class _003CEndKissIE_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400022C")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400022D")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x400022E")]
		[FieldOffset(Offset = "0x20")]
		public KissDetector _003C_003E4__this;

		[Token(Token = "0x400022F")]
		[FieldOffset(Offset = "0x28")]
		private float _003Cradian_003E5__2;

		[Token(Token = "0x17000049")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600020B")]
			[Address(RVA = "0x1D99680", Offset = "0x1D98680", VA = "0x1D99680", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700004A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600020D")]
			[Address(RVA = "0x1D996C0", Offset = "0x1D986C0", VA = "0x1D996C0", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000208")]
		[Address(RVA = "0x1D98E48", Offset = "0x1D97E48", VA = "0x1D98E48")]
		[DebuggerHidden]
		public _003CEndKissIE_003Ed__11(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000209")]
		[Address(RVA = "0x1D9959C", Offset = "0x1D9859C", VA = "0x1D9959C", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600020A")]
		[Address(RVA = "0x1D995A0", Offset = "0x1D985A0", VA = "0x1D995A0", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600020C")]
		[Address(RVA = "0x1D99688", Offset = "0x1D98688", VA = "0x1D99688", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4000223")]
	[FieldOffset(Offset = "0x20")]
	internal float weight;

	[Token(Token = "0x4000224")]
	[FieldOffset(Offset = "0x24")]
	internal bool kissing;

	[Token(Token = "0x4000225")]
	[FieldOffset(Offset = "0x28")]
	private float kissingSwichTime;

	[Token(Token = "0x4000226")]
	[FieldOffset(Offset = "0x2C")]
	internal Vector3 playerMouthPosition;

	[Token(Token = "0x4000227")]
	[FieldOffset(Offset = "0x38")]
	public Transform kissStartPosition;

	[Token(Token = "0x4000228")]
	[FieldOffset(Offset = "0x40")]
	private Transform charaNeck;

	[Token(Token = "0x4000229")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private float xAngleFactor;

	[Token(Token = "0x400022A")]
	[FieldOffset(Offset = "0x4C")]
	[SerializeField]
	private bool isXForward;

	[Token(Token = "0x400022B")]
	[FieldOffset(Offset = "0x50")]
	private ReactionManager reaction;

	[Token(Token = "0x6000201")]
	[Address(RVA = "0x1D98A54", Offset = "0x1D97A54", VA = "0x1D98A54")]
	private void Start()
	{
	}

	[Token(Token = "0x6000202")]
	[Address(RVA = "0x1D98B30", Offset = "0x1D97B30", VA = "0x1D98B30")]
	private void Update()
	{
	}

	[Token(Token = "0x6000203")]
	[Address(RVA = "0x1D98DDC", Offset = "0x1D97DDC", VA = "0x1D98DDC")]
	[IteratorStateMachine(typeof(_003CEndKissIE_003Ed__11))]
	internal IEnumerator EndKissIE()
	{
		return null;
	}

	[Token(Token = "0x6000204")]
	[Address(RVA = "0x1D98E70", Offset = "0x1D97E70", VA = "0x1D98E70")]
	internal Vector3 GetDiffVector()
	{
		return default;
	}

	[Token(Token = "0x6000205")]
	[Address(RVA = "0x1D98EB8", Offset = "0x1D97EB8", VA = "0x1D98EB8")]
	internal Vector3 GetExtraDiffVec()
	{
		return default;
	}

	[Token(Token = "0x6000206")]
	[Address(RVA = "0x1D98F00", Offset = "0x1D97F00", VA = "0x1D98F00")]
	internal Quaternion GetHeadQ()
	{
		return default;
	}

	[Token(Token = "0x6000207")]
	[Address(RVA = "0x1D99594", Offset = "0x1D98594", VA = "0x1D99594")]
	public KissDetector()
	{
	}
}
