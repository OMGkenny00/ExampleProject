using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RASCAL;

[Token(Token = "0x20000B3")]
[RequireComponent(typeof(RASCALSkinnedMeshCollider))]
public class RetargetSkeleton : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	[Token(Token = "0x20000B4")]
	[CompilerGenerated]
	private struct _003CRetarget_003Ed__5 : IAsyncStateMachine
	{
		[Token(Token = "0x4000439")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400043A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x400043B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public RetargetSkeleton _003C_003E4__this;

		[Token(Token = "0x400043C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x60003FB")]
		[Address(RVA = "0x1DB33CC", Offset = "0x1DB23CC", VA = "0x1DB33CC", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x60003FC")]
		[Address(RVA = "0x1DB3AE8", Offset = "0x1DB2AE8", VA = "0x1DB3AE8", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[Token(Token = "0x4000436")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	public Transform targetRoot;

	[Token(Token = "0x4000437")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	public bool destroyIfNoMatch;

	[Token(Token = "0x4000438")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private RASCALSkinnedMeshCollider rascal;

	[Token(Token = "0x60003F6")]
	[Address(RVA = "0x1DB2F30", Offset = "0x1DB1F30", VA = "0x1DB2F30")]
	private void Awake()
	{
	}

	[Token(Token = "0x60003F7")]
	[Address(RVA = "0x1DB2F9C", Offset = "0x1DB1F9C", VA = "0x1DB2F9C")]
	private void Start()
	{
	}

	[Token(Token = "0x60003F8")]
	[Address(RVA = "0x1DB2FA0", Offset = "0x1DB1FA0", VA = "0x1DB2FA0")]
	[AsyncStateMachine(typeof(_003CRetarget_003Ed__5))]
	private void Retarget()
	{
	}

	[Token(Token = "0x60003F9")]
	[Address(RVA = "0x1DB3054", Offset = "0x1DB2054", VA = "0x1DB3054")]
	private Transform RecursiveFindChild(Transform parent, string childName)
	{
		return null;
	}

	[Token(Token = "0x60003FA")]
	[Address(RVA = "0x1DB33BC", Offset = "0x1DB23BC", VA = "0x1DB33BC")]
	public RetargetSkeleton()
	{
	}
}
