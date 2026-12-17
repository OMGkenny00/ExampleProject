using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Networking;

[Token(Token = "0x2000026")]
public class PostDeviceInfomation : MonoBehaviour
{
	[Token(Token = "0x2000027")]
	[CompilerGenerated]
	private sealed class _003CPostInfomation_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400010F")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000110")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000111")]
		[FieldOffset(Offset = "0x20")]
		public PostDeviceInfomation _003C_003E4__this;

		[Token(Token = "0x4000112")]
		[FieldOffset(Offset = "0x28")]
		private UnityWebRequest _003Creq_003E5__2;

		[Token(Token = "0x17000019")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60000D3")]
			[Address(RVA = "0x1D88C3C", Offset = "0x1D87C3C", VA = "0x1D88C3C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700001A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60000D5")]
			[Address(RVA = "0x1D88C7C", Offset = "0x1D87C7C", VA = "0x1D88C7C", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60000D0")]
		[Address(RVA = "0x1D88798", Offset = "0x1D87798", VA = "0x1D88798")]
		[DebuggerHidden]
		public _003CPostInfomation_003Ed__6(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60000D1")]
		[Address(RVA = "0x1D888F8", Offset = "0x1D878F8", VA = "0x1D888F8", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60000D2")]
		[Address(RVA = "0x1D888FC", Offset = "0x1D878FC", VA = "0x1D888FC", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60000D4")]
		[Address(RVA = "0x1D88C44", Offset = "0x1D87C44", VA = "0x1D88C44", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x400010B")]
	[FieldOffset(Offset = "0x20")]
	private SaveManager saveMgr;

	[Token(Token = "0x400010C")]
	[FieldOffset(Offset = "0x28")]
	private PlayerManager player;

	[Token(Token = "0x400010D")]
	[FieldOffset(Offset = "0x0")]
	private static bool initialized;

	[Token(Token = "0x400010E")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private bool debugPostInEditor;

	[Token(Token = "0x60000CA")]
	[Address(RVA = "0x1D884E8", Offset = "0x1D874E8", VA = "0x1D884E8")]
	private void Start()
	{
	}

	[Token(Token = "0x60000CB")]
	[Address(RVA = "0x1D8861C", Offset = "0x1D8761C", VA = "0x1D8861C")]
	private string GetRandomString(int length)
	{
		return null;
	}

	[Token(Token = "0x60000CC")]
	[Address(RVA = "0x1D8872C", Offset = "0x1D8772C", VA = "0x1D8872C")]
	[IteratorStateMachine(typeof(_003CPostInfomation_003Ed__6))]
	private IEnumerator PostInfomation()
	{
		return null;
	}

	[Token(Token = "0x60000CD")]
	[Address(RVA = "0x1D887C0", Offset = "0x1D877C0", VA = "0x1D887C0")]
	private string GetDevice()
	{
		return null;
	}

	[Token(Token = "0x60000CE")]
	[Address(RVA = "0x1D88880", Offset = "0x1D87880", VA = "0x1D88880")]
	private string GetBuild()
	{
		return null;
	}

	[Token(Token = "0x60000CF")]
	[Address(RVA = "0x1D888F0", Offset = "0x1D878F0", VA = "0x1D888F0")]
	public PostDeviceInfomation()
	{
	}
}
