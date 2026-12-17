using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200002F")]
public class SceneVolumeMeshWireframe : MonoBehaviour
{
	[Token(Token = "0x2000030")]
	[CompilerGenerated]
	private sealed class _003CStart_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400012D")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400012E")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x400012F")]
		[FieldOffset(Offset = "0x20")]
		public SceneVolumeMeshWireframe _003C_003E4__this;

		[Token(Token = "0x1700001E")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60000F0")]
			[Address(RVA = "0x1D8A844", Offset = "0x1D89844", VA = "0x1D8A844", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700001F")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60000F2")]
			[Address(RVA = "0x1D8A884", Offset = "0x1D89884", VA = "0x1D8A884", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60000ED")]
		[Address(RVA = "0x1D8A3A0", Offset = "0x1D893A0", VA = "0x1D8A3A0")]
		[DebuggerHidden]
		public _003CStart_003Ed__3(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60000EE")]
		[Address(RVA = "0x1D8A42C", Offset = "0x1D8942C", VA = "0x1D8A42C", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60000EF")]
		[Address(RVA = "0x1D8A430", Offset = "0x1D89430", VA = "0x1D8A430", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60000F1")]
		[Address(RVA = "0x1D8A84C", Offset = "0x1D8984C", VA = "0x1D8A84C", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x400012A")]
	[FieldOffset(Offset = "0x20")]
	[Tooltip("The mesh filter containing the mesh to be rendered.")]
	[SerializeField]
	private MeshFilter meshFilter;

	[Token(Token = "0x400012B")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("The OVRSceneVolumeMeshFilter mesh filter.")]
	[SerializeField]
	private OVRSceneVolumeMeshFilter volumeMeshFilter;

	[Token(Token = "0x400012C")]
	[FieldOffset(Offset = "0x30")]
	private Mesh _mesh;

	[Token(Token = "0x60000EA")]
	[Address(RVA = "0x1D8A334", Offset = "0x1D89334", VA = "0x1D8A334")]
	[IteratorStateMachine(typeof(_003CStart_003Ed__3))]
	private IEnumerator Start()
	{
		return null;
	}

	[Token(Token = "0x60000EB")]
	[Address(RVA = "0x1D8A3C8", Offset = "0x1D893C8", VA = "0x1D8A3C8")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60000EC")]
	[Address(RVA = "0x1D8A424", Offset = "0x1D89424", VA = "0x1D8A424")]
	public SceneVolumeMeshWireframe()
	{
	}
}
