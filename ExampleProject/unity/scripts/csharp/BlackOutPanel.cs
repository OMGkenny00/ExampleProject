using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000014")]
public class BlackOutPanel : MonoBehaviour
{
	[Token(Token = "0x2000015")]
	[CompilerGenerated]
	private sealed class _003CFadeToBlack_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40000AC")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40000AD")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40000AE")]
		[FieldOffset(Offset = "0x20")]
		public BlackOutPanel _003C_003E4__this;

		[Token(Token = "0x40000AF")]
		[FieldOffset(Offset = "0x28")]
		public bool toBalck;

		[Token(Token = "0x40000B0")]
		[FieldOffset(Offset = "0x2C")]
		private float _003CstartA_003E5__2;

		[Token(Token = "0x40000B1")]
		[FieldOffset(Offset = "0x30")]
		private float _003CendA_003E5__3;

		[Token(Token = "0x40000B2")]
		[FieldOffset(Offset = "0x34")]
		private Color _003Ccolor_003E5__4;

		[Token(Token = "0x40000B3")]
		[FieldOffset(Offset = "0x44")]
		private int _003Ci_003E5__5;

		[Token(Token = "0x1700000D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000085")]
			[Address(RVA = "0x1D85CE4", Offset = "0x1D84CE4", VA = "0x1D85CE4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700000E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000087")]
			[Address(RVA = "0x1D85D24", Offset = "0x1D84D24", VA = "0x1D85D24", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000082")]
		[Address(RVA = "0x1D859F4", Offset = "0x1D849F4", VA = "0x1D859F4")]
		[DebuggerHidden]
		public _003CFadeToBlack_003Ed__6(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000083")]
		[Address(RVA = "0x1D85B8C", Offset = "0x1D84B8C", VA = "0x1D85B8C", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000084")]
		[Address(RVA = "0x1D85B90", Offset = "0x1D84B90", VA = "0x1D85B90", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000086")]
		[Address(RVA = "0x1D85CEC", Offset = "0x1D84CEC", VA = "0x1D85CEC", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x2000016")]
	[CompilerGenerated]
	private sealed class _003CFadeToWhite_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40000B4")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40000B5")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40000B6")]
		[FieldOffset(Offset = "0x20")]
		public BlackOutPanel _003C_003E4__this;

		[Token(Token = "0x40000B7")]
		[FieldOffset(Offset = "0x28")]
		public bool toWhite;

		[Token(Token = "0x40000B8")]
		[FieldOffset(Offset = "0x2C")]
		private float _003CstartA_003E5__2;

		[Token(Token = "0x40000B9")]
		[FieldOffset(Offset = "0x30")]
		private float _003CendA_003E5__3;

		[Token(Token = "0x40000BA")]
		[FieldOffset(Offset = "0x34")]
		private Color _003Ccolor_003E5__4;

		[Token(Token = "0x40000BB")]
		[FieldOffset(Offset = "0x44")]
		private int _003Ci_003E5__5;

		[Token(Token = "0x1700000F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600008B")]
			[Address(RVA = "0x1D85E8C", Offset = "0x1D84E8C", VA = "0x1D85E8C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000010")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600008D")]
			[Address(RVA = "0x1D85ECC", Offset = "0x1D84ECC", VA = "0x1D85ECC", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000088")]
		[Address(RVA = "0x1D85A9C", Offset = "0x1D84A9C", VA = "0x1D85A9C")]
		[DebuggerHidden]
		public _003CFadeToWhite_003Ed__7(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000089")]
		[Address(RVA = "0x1D85D2C", Offset = "0x1D84D2C", VA = "0x1D85D2C", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600008A")]
		[Address(RVA = "0x1D85D30", Offset = "0x1D84D30", VA = "0x1D85D30", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600008C")]
		[Address(RVA = "0x1D85E94", Offset = "0x1D84E94", VA = "0x1D85E94", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x2000017")]
	[CompilerGenerated]
	private sealed class _003CFadeToWhiteMenu_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40000BC")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40000BD")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40000BE")]
		[FieldOffset(Offset = "0x20")]
		public BlackOutPanel _003C_003E4__this;

		[Token(Token = "0x40000BF")]
		[FieldOffset(Offset = "0x28")]
		public bool toWhite;

		[Token(Token = "0x40000C0")]
		[FieldOffset(Offset = "0x2C")]
		private float _003CstartA_003E5__2;

		[Token(Token = "0x40000C1")]
		[FieldOffset(Offset = "0x30")]
		private float _003CendA_003E5__3;

		[Token(Token = "0x40000C2")]
		[FieldOffset(Offset = "0x34")]
		private Color _003Ccolor_003E5__4;

		[Token(Token = "0x40000C3")]
		[FieldOffset(Offset = "0x44")]
		private int _003Ci_003E5__5;

		[Token(Token = "0x17000011")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000091")]
			[Address(RVA = "0x1D8607C", Offset = "0x1D8507C", VA = "0x1D8607C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000012")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000093")]
			[Address(RVA = "0x1D860BC", Offset = "0x1D850BC", VA = "0x1D860BC", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600008E")]
		[Address(RVA = "0x1D85B44", Offset = "0x1D84B44", VA = "0x1D85B44")]
		[DebuggerHidden]
		public _003CFadeToWhiteMenu_003Ed__8(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600008F")]
		[Address(RVA = "0x1D85ED4", Offset = "0x1D84ED4", VA = "0x1D85ED4", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000090")]
		[Address(RVA = "0x1D85ED8", Offset = "0x1D84ED8", VA = "0x1D85ED8", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000092")]
		[Address(RVA = "0x1D86084", Offset = "0x1D85084", VA = "0x1D86084", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[NonSerialized]
	[Token(Token = "0x40000A8")]
	[FieldOffset(Offset = "0x20")]
	public Image realPanel;

	[Token(Token = "0x40000A9")]
	[FieldOffset(Offset = "0x28")]
	private readonly int fadeFrames;

	[Token(Token = "0x40000AA")]
	[FieldOffset(Offset = "0x30")]
	private PlayerManager player;

	[Token(Token = "0x40000AB")]
	[FieldOffset(Offset = "0x38")]
	private Vector3 targetPosFromHead;

	[Token(Token = "0x600007C")]
	[Address(RVA = "0x1D85768", Offset = "0x1D84768", VA = "0x1D85768")]
	private void Start()
	{
	}

	[Token(Token = "0x600007D")]
	[Address(RVA = "0x1D857D4", Offset = "0x1D847D4", VA = "0x1D857D4")]
	public void LateUpdate()
	{
	}

	[Token(Token = "0x600007E")]
	[Address(RVA = "0x1D85974", Offset = "0x1D84974", VA = "0x1D85974")]
	[IteratorStateMachine(typeof(_003CFadeToBlack_003Ed__6))]
	public IEnumerator FadeToBlack(bool toBalck)
	{
		return null;
	}

	[Token(Token = "0x600007F")]
	[Address(RVA = "0x1D85A1C", Offset = "0x1D84A1C", VA = "0x1D85A1C")]
	[IteratorStateMachine(typeof(_003CFadeToWhite_003Ed__7))]
	public IEnumerator FadeToWhite(bool toWhite)
	{
		return null;
	}

	[Token(Token = "0x6000080")]
	[Address(RVA = "0x1D85AC4", Offset = "0x1D84AC4", VA = "0x1D85AC4")]
	[IteratorStateMachine(typeof(_003CFadeToWhiteMenu_003Ed__8))]
	public IEnumerator FadeToWhiteMenu(bool toWhite)
	{
		return null;
	}

	[Token(Token = "0x6000081")]
	[Address(RVA = "0x1D85B6C", Offset = "0x1D84B6C", VA = "0x1D85B6C")]
	public BlackOutPanel()
	{
	}
}
