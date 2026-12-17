using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200001B")]
public class RoomChanger : SingletonMonoBehaviour<RoomChanger>
{
	[Token(Token = "0x200001C")]
	public enum Rooms
	{
		[Token(Token = "0x40000D6")]
		Quest3_Passthrough,
		[Token(Token = "0x40000D7")]
		Quest2_Passthrough,
		[Token(Token = "0x40000D8")]
		GirlRoom,
		[Token(Token = "0x40000D9")]
		Prison,
		[Token(Token = "0x40000DA")]
		Street,
		[Token(Token = "0x40000DB")]
		Toilet,
		[Token(Token = "0x40000DC")]
		Camp,
		[Token(Token = "0x40000DD")]
		Train
	}

	[Token(Token = "0x200001D")]
	[CompilerGenerated]
	private sealed class _003CChangeRoomIE_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40000DE")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40000DF")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40000E0")]
		[FieldOffset(Offset = "0x20")]
		public RoomChanger _003C_003E4__this;

		[Token(Token = "0x40000E1")]
		[FieldOffset(Offset = "0x28")]
		public Rooms room;

		[Token(Token = "0x17000013")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60000A7")]
			[Address(RVA = "0x1D86E18", Offset = "0x1D85E18", VA = "0x1D86E18", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000014")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60000A9")]
			[Address(RVA = "0x1D86E58", Offset = "0x1D85E58", VA = "0x1D86E58", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60000A4")]
		[Address(RVA = "0x1D86BAC", Offset = "0x1D85BAC", VA = "0x1D86BAC")]
		[DebuggerHidden]
		public _003CChangeRoomIE_003Ed__15(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60000A5")]
		[Address(RVA = "0x1D86C1C", Offset = "0x1D85C1C", VA = "0x1D86C1C", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60000A6")]
		[Address(RVA = "0x1D86C20", Offset = "0x1D85C20", VA = "0x1D86C20", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60000A8")]
		[Address(RVA = "0x1D86E20", Offset = "0x1D85E20", VA = "0x1D86E20", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x200001E")]
	[CompilerGenerated]
	private sealed class _003CInitRoomIE_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40000E2")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40000E3")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40000E4")]
		[FieldOffset(Offset = "0x20")]
		public RoomChanger _003C_003E4__this;

		[Token(Token = "0x17000015")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60000AD")]
			[Address(RVA = "0x1D86FBC", Offset = "0x1D85FBC", VA = "0x1D86FBC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000016")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60000AF")]
			[Address(RVA = "0x1D86FFC", Offset = "0x1D85FFC", VA = "0x1D86FFC", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60000AA")]
		[Address(RVA = "0x1D869E0", Offset = "0x1D859E0", VA = "0x1D869E0")]
		[DebuggerHidden]
		public _003CInitRoomIE_003Ed__11(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60000AB")]
		[Address(RVA = "0x1D86E60", Offset = "0x1D85E60", VA = "0x1D86E60", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60000AC")]
		[Address(RVA = "0x1D86E64", Offset = "0x1D85E64", VA = "0x1D86E64", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60000AE")]
		[Address(RVA = "0x1D86FC4", Offset = "0x1D85FC4", VA = "0x1D86FC4", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x40000CD")]
	[FieldOffset(Offset = "0x0")]
	public static Rooms selectedRoom;

	[Token(Token = "0x40000CE")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private BlackOutPanel blindPanel;

	[Token(Token = "0x40000CF")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private OVRPassthroughLayer passthrough;

	[Token(Token = "0x40000D0")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	internal Transform sceneMeshParent;

	[Token(Token = "0x40000D1")]
	[FieldOffset(Offset = "0x38")]
	[Space]
	[SerializeField]
	private RoomDictionary[] roomDict;

	[Token(Token = "0x40000D2")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private bool UseDebugRoom;

	[Token(Token = "0x40000D3")]
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	private Rooms debugRoom;

	[Token(Token = "0x40000D4")]
	[FieldOffset(Offset = "0x4")]
	private static bool debugRoomInitialized;

	[Token(Token = "0x600009C")]
	[Address(RVA = "0x1D8687C", Offset = "0x1D8587C", VA = "0x1D8687C")]
	private void Start()
	{
	}

	[Token(Token = "0x600009D")]
	[Address(RVA = "0x1D86954", Offset = "0x1D85954", VA = "0x1D86954")]
	internal void InitRoom()
	{
	}

	[Token(Token = "0x600009E")]
	[Address(RVA = "0x1D86974", Offset = "0x1D85974", VA = "0x1D86974")]
	[IteratorStateMachine(typeof(_003CInitRoomIE_003Ed__11))]
	private IEnumerator InitRoomIE()
	{
		return null;
	}

	[Token(Token = "0x600009F")]
	[Address(RVA = "0x1D86A08", Offset = "0x1D85A08", VA = "0x1D86A08")]
	internal void InitQuest3Room()
	{
	}

	[Token(Token = "0x60000A0")]
	[Address(RVA = "0x1D86904", Offset = "0x1D85904", VA = "0x1D86904")]
	internal bool IsPassthrough()
	{
		return default;
	}

	[Token(Token = "0x60000A1")]
	[Address(RVA = "0x1D86AC0", Offset = "0x1D85AC0", VA = "0x1D86AC0")]
	internal void ChangeRoom(Rooms room)
	{
	}

	[Token(Token = "0x60000A2")]
	[Address(RVA = "0x1D86B30", Offset = "0x1D85B30", VA = "0x1D86B30")]
	[IteratorStateMachine(typeof(_003CChangeRoomIE_003Ed__15))]
	private IEnumerator ChangeRoomIE(Rooms room)
	{
		return null;
	}

	[Token(Token = "0x60000A3")]
	[Address(RVA = "0x1D86BD4", Offset = "0x1D85BD4", VA = "0x1D86BD4")]
	public RoomChanger()
	{
	}
}
