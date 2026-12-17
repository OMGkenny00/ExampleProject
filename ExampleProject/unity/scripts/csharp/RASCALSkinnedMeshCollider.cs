using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000097")]
[AddComponentMenu("Physics/RASCAL Skinned Mesh Collider", 0)]
[ExecuteInEditMode]
public class RASCALSkinnedMeshCollider : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000098")]
	public class PhysicsMaterialAssociation
	{
		[Token(Token = "0x40003A6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public Material material;

		[Token(Token = "0x40003A7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public PhysicMaterial physicsMaterial;

		[Token(Token = "0x6000391")]
		[Address(RVA = "0x1DAB140", Offset = "0x1DAA140", VA = "0x1DAB140")]
		public PhysicsMaterialAssociation()
		{
		}
	}

	[Token(Token = "0x2000099")]
	public delegate void RASCALTimedEvent(double time);

	[Serializable]
	[Token(Token = "0x200009A")]
	public class Skinfo
	{
		[Token(Token = "0x200009C")]
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass10_0
		{
			[Token(Token = "0x40003B4")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			public Skinfo _003C_003E4__this;

			[Token(Token = "0x40003B5")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			public List<int> skinTriList;

			[Token(Token = "0x40003B6")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			public int subMeshIdx;

			[Token(Token = "0x60003A2")]
			[Address(RVA = "0x1DABF64", Offset = "0x1DAAF64", VA = "0x1DABF64")]
			public _003C_003Ec__DisplayClass10_0()
			{
			}

			[Token(Token = "0x60003A3")]
			[Address(RVA = "0x1DABF6C", Offset = "0x1DAAF6C", VA = "0x1DABF6C")]
			internal void _003CInit_003Eb__1()
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[Token(Token = "0x200009D")]
		[CompilerGenerated]
		private struct _003CInit_003Ed__10 : IAsyncStateMachine
		{
			[Token(Token = "0x40003B7")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
			public int _003C_003E1__state;

			[Token(Token = "0x40003B8")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Token(Token = "0x40003B9")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			public Skinfo _003C_003E4__this;

			[Token(Token = "0x40003BA")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
			private _003C_003Ec__DisplayClass10_0 _003C_003E8__1;

			[Token(Token = "0x40003BB")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
			public bool async;

			[Token(Token = "0x40003BC")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x34")]
			private int _003CsubMeshCount_003E5__2;

			[Token(Token = "0x40003BD")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
			private TaskAwaiter _003C_003Eu__1;

			[Token(Token = "0x60003A4")]
			[Address(RVA = "0x1DAC754", Offset = "0x1DAB754", VA = "0x1DAC754", Slot = "4")]
			private void MoveNext()
			{
			}

			[Token(Token = "0x60003A5")]
			[Address(RVA = "0x1DACE90", Offset = "0x1DABE90", VA = "0x1DACE90", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}
		}

		[Token(Token = "0x200009E")]
		[CompilerGenerated]
		private sealed class _003CProcessWeights_003Ed__9 : IEnumerable<bool>, IEnumerable, IEnumerator<bool>, IEnumerator, IDisposable
		{
			[Token(Token = "0x40003BE")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			private int _003C_003E1__state;

			[Token(Token = "0x40003BF")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
			private bool _003C_003E2__current;

			[Token(Token = "0x40003C0")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			private int _003C_003El__initialThreadId;

			[Token(Token = "0x40003C1")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			public Skinfo _003C_003E4__this;

			[Token(Token = "0x40003C2")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
			private bool _003ChasExclusionMap_003E5__2;

			[Token(Token = "0x40003C3")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
			private BoneInfo _003CtBone_003E5__3;

			[Token(Token = "0x40003C4")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
			private int _003Cv_003E5__4;

			[Token(Token = "0x40003C5")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
			private List<BoneInfo> _003CtBones_003E5__5;

			[Token(Token = "0x40003C6")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
			private BoneWeight[] _003Cweights_003E5__6;

			[Token(Token = "0x1700006D")]
			private bool System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EBoolean_003E_002ECurrent
			{
				[Token(Token = "0x60003A9")]
				[Address(RVA = "0x1DAD7C0", Offset = "0x1DAC7C0", VA = "0x1DAD7C0", Slot = "6")]
				[DebuggerHidden]
				get
				{
					return default;
				}
			}

			[Token(Token = "0x1700006E")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60003AB")]
				[Address(RVA = "0x1DAD800", Offset = "0x1DAC800", VA = "0x1DAD800", Slot = "9")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x60003A6")]
			[Address(RVA = "0x1DAB308", Offset = "0x1DAA308", VA = "0x1DAB308")]
			[DebuggerHidden]
			public _003CProcessWeights_003Ed__9(int _003C_003E1__state)
			{
			}

			[Token(Token = "0x60003A7")]
			[Address(RVA = "0x1DACEF8", Offset = "0x1DABEF8", VA = "0x1DACEF8", Slot = "7")]
			[DebuggerHidden]
			private void System_002EIDisposable_002EDispose()
			{
			}

			[Token(Token = "0x60003A8")]
			[Address(RVA = "0x1DACEFC", Offset = "0x1DABEFC", VA = "0x1DACEFC", Slot = "8")]
			private bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60003AA")]
			[Address(RVA = "0x1DAD7C8", Offset = "0x1DAC7C8", VA = "0x1DAD7C8", Slot = "10")]
			[DebuggerHidden]
			private void System_002ECollections_002EIEnumerator_002EReset()
			{
			}

			[Token(Token = "0x60003AC")]
			[Address(RVA = "0x1DAD85C", Offset = "0x1DAC85C", VA = "0x1DAD85C", Slot = "4")]
			[DebuggerHidden]
			private IEnumerator<bool> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EBoolean_003E_002EGetEnumerator()
			{
				return null;
			}

			[Token(Token = "0x60003AD")]
			[Address(RVA = "0x1DAD900", Offset = "0x1DAC900", VA = "0x1DAD900", Slot = "5")]
			[DebuggerHidden]
			private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
			{
				return null;
			}
		}

		[Token(Token = "0x40003A8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public BoneInfo[] bones;

		[Token(Token = "0x40003A9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public Mesh bakedMesh;

		[Token(Token = "0x40003AA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public SkinnedMeshRenderer skinnedMesh;

		[Token(Token = "0x40003AB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public RASCALSkinnedMeshCollider host;

		[Token(Token = "0x40003AC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public RASCALProperties materialProperties;

		[Token(Token = "0x40003AD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public Matrix4x4 meshRootMatrix;

		[Token(Token = "0x40003AE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
		public bool noBones;

		[NonSerialized]
		[Token(Token = "0x40003AF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
		internal List<Vector3> bakedVerts;

		[NonSerialized]
		[Token(Token = "0x40003B0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
		internal Task updateTask;

		[Token(Token = "0x6000396")]
		[Address(RVA = "0x1DAB28C", Offset = "0x1DAA28C", VA = "0x1DAB28C")]
		[IteratorStateMachine(typeof(_003CProcessWeights_003Ed__9))]
		internal IEnumerable<bool> ProcessWeights()
		{
			return null;
		}

		[Token(Token = "0x6000397")]
		[Address(RVA = "0x1DAB33C", Offset = "0x1DAA33C", VA = "0x1DAB33C")]
		[AsyncStateMachine(typeof(_003CInit_003Ed__10))]
		internal Task Init(bool async)
		{
			return null;
		}

		[Token(Token = "0x6000398")]
		[Address(RVA = "0x1DAB42C", Offset = "0x1DAA42C", VA = "0x1DAB42C")]
		public void UpdateRootMatrix()
		{
		}

		[Token(Token = "0x6000399")]
		[Address(RVA = "0x1DA9DCC", Offset = "0x1DA8DCC", VA = "0x1DA9DCC")]
		public void Update(bool force = false)
		{
		}

		[Token(Token = "0x600039A")]
		[Address(RVA = "0x1DAB6B4", Offset = "0x1DAA6B4", VA = "0x1DAB6B4")]
		public void TransformBones()
		{
		}

		[Token(Token = "0x600039B")]
		[Address(RVA = "0x1DAB138", Offset = "0x1DAA138", VA = "0x1DAB138")]
		public Skinfo()
		{
		}
	}

	[Token(Token = "0x200009F")]
	private struct Weight
	{
		[Token(Token = "0x40003C7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int boneIndex;

		[Token(Token = "0x40003C8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x4")]
		public float weight;
	}

	[Serializable]
	[Token(Token = "0x20000A0")]
	public class BoneInfo
	{
		[Token(Token = "0x40003C9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public Transform transform;

		[Token(Token = "0x40003CA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public Matrix4x4 cachedMatrix;

		[Token(Token = "0x40003CB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		public SkinnedMeshRenderer srcSkin;

		[Token(Token = "0x40003CC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		public HashSet<int> affectedVerts;

		[Token(Token = "0x40003CD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
		public List<BoneMeshColl> boneMeshes;

		[Token(Token = "0x40003CE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
		public RASCALSkinnedMeshCollider host;

		[Token(Token = "0x40003CF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
		public RASCALProperties materialProperties;

		[NonSerialized]
		[Token(Token = "0x40003D0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
		public Skinfo parentSkinfo;

		[Token(Token = "0x60003AE")]
		[Address(RVA = "0x1DABD44", Offset = "0x1DAAD44", VA = "0x1DABD44")]
		public BoneInfo Init()
		{
			return null;
		}

		[Token(Token = "0x60003AF")]
		[Address(RVA = "0x1DAB52C", Offset = "0x1DAA52C", VA = "0x1DAB52C")]
		public void Update(List<Vector3> verts, bool force = false)
		{
		}

		[Token(Token = "0x60003B0")]
		[Address(RVA = "0x1DABC68", Offset = "0x1DAAC68", VA = "0x1DABC68")]
		public BoneInfo()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000A1")]
	public class BoneMeshColl
	{
		[StructLayout((LayoutKind)3)]
		[Token(Token = "0x20000A3")]
		[CompilerGenerated]
		private struct _003CBakeMeshThreaded_003Ed__24 : IAsyncStateMachine
		{
			[Token(Token = "0x40003E0")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
			public int _003C_003E1__state;

			[Token(Token = "0x40003E1")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
			public AsyncVoidMethodBuilder _003C_003Et__builder;

			[Token(Token = "0x40003E2")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
			public BoneMeshColl _003C_003E4__this;

			[Token(Token = "0x40003E3")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
			private TaskAwaiter _003C_003Eu__1;

			[Token(Token = "0x60003BF")]
			[Address(RVA = "0x1DAE4F0", Offset = "0x1DAD4F0", VA = "0x1DAE4F0", Slot = "4")]
			private void MoveNext()
			{
			}

			[Token(Token = "0x60003C0")]
			[Address(RVA = "0x1DAE798", Offset = "0x1DAD798", VA = "0x1DAE798", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}
		}

		[Token(Token = "0x40003D1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public MeshCollider meshCol;

		[Token(Token = "0x40003D2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public RASCALSkinnedMeshCollider host;

		[Token(Token = "0x40003D3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public int skinnedMeshMaterialIndex;

		[NonSerialized]
		[Token(Token = "0x40003D4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public Mesh collMesh;

		[NonSerialized]
		[Token(Token = "0x40003D5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public int[] tris;

		[NonSerialized]
		[Token(Token = "0x40003D6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public int[] distinctVerts;

		[NonSerialized]
		[Token(Token = "0x40003D7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		public BoneInfo parentBone;

		[NonSerialized]
		[Token(Token = "0x40003D8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		internal Vector3[] oldVerts;

		[NonSerialized]
		[Token(Token = "0x40003D9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		internal Vector3[] transformedVerts;

		[NonSerialized]
		[Token(Token = "0x40003DA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		internal bool isPastThreshold;

		[NonSerialized]
		[Token(Token = "0x40003DB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
		internal int collMeshInstID;

		[NonSerialized]
		[Token(Token = "0x40003DC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		internal bool convex;

		[Token(Token = "0x40003DD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
		private string savedColMeshName;

		[NonSerialized]
		[Token(Token = "0x40003DE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
		internal Task bakeTask;

		[Token(Token = "0x1700006F")]
		public int vertexCount
		{
			[Token(Token = "0x60003B1")]
			[Address(RVA = "0x1DAAE40", Offset = "0x1DA9E40", VA = "0x1DAAE40")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x60003B2")]
		[Address(RVA = "0x1DADB28", Offset = "0x1DACB28", VA = "0x1DADB28")]
		internal BoneMeshColl Init()
		{
			return null;
		}

		[Token(Token = "0x60003B3")]
		[Address(RVA = "0x1DADD30", Offset = "0x1DACD30", VA = "0x1DADD30")]
		private void HandlePhysMatInheritence()
		{
		}

		[Token(Token = "0x60003B4")]
		[Address(RVA = "0x1DAC590", Offset = "0x1DAB590", VA = "0x1DAC590")]
		public void SetTris(IEnumerable<int> inTriList)
		{
		}

		[Token(Token = "0x60003B5")]
		[Address(RVA = "0x1DAE0EC", Offset = "0x1DAD0EC", VA = "0x1DAE0EC")]
		internal void CopyMeshUVs(List<Vector2> srcUVs, int uvIdx)
		{
		}

		[Token(Token = "0x60003B6")]
		[Address(RVA = "0x1DAE27C", Offset = "0x1DAD27C", VA = "0x1DAE27C")]
		internal void CopyMeshNormals(Vector3[] srcNorms)
		{
		}

		[Token(Token = "0x60003B7")]
		[Address(RVA = "0x1DABAFC", Offset = "0x1DAAAFC", VA = "0x1DABAFC")]
		public bool PastThreshold(Vector3[] newVerts)
		{
			return default;
		}

		[Token(Token = "0x60003B8")]
		[Address(RVA = "0x1DAB878", Offset = "0x1DAA878", VA = "0x1DAB878")]
		internal void TransformVertices(List<Vector3> actualVerts)
		{
		}

		[Token(Token = "0x60003B9")]
		[Address(RVA = "0x1DAD904", Offset = "0x1DAC904", VA = "0x1DAD904")]
		public void Update(List<Vector3> bakedVerts, bool force = false)
		{
		}

		[Token(Token = "0x60003BA")]
		[Address(RVA = "0x1DAE364", Offset = "0x1DAD364", VA = "0x1DAE364")]
		[AsyncStateMachine(typeof(_003CBakeMeshThreaded_003Ed__24))]
		internal void BakeMeshThreaded()
		{
		}

		[Token(Token = "0x60003BB")]
		[Address(RVA = "0x1DAC578", Offset = "0x1DAB578", VA = "0x1DAC578")]
		public BoneMeshColl()
		{
		}
	}

	[Token(Token = "0x20000A4")]
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass56_0
	{
		[Token(Token = "0x40003E4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public Skinfo skinfo;

		[Token(Token = "0x60003C1")]
		[Address(RVA = "0x1DAE7A4", Offset = "0x1DAD7A4", VA = "0x1DAE7A4")]
		public _003C_003Ec__DisplayClass56_0()
		{
		}

		[Token(Token = "0x60003C2")]
		[Address(RVA = "0x1DAE7AC", Offset = "0x1DAD7AC", VA = "0x1DAE7AC")]
		internal void _003CAsynchronousUpdate_003Eb__0()
		{
		}
	}

	[Token(Token = "0x20000A5")]
	[CompilerGenerated]
	private sealed class _003CApplyProcessingRoutine_003Ed__37 : IEnumerable<bool>, IEnumerable, IEnumerator<bool>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40003E5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40003E6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
		private bool _003C_003E2__current;

		[Token(Token = "0x40003E7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private int _003C_003El__initialThreadId;

		[Token(Token = "0x40003E8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public RASCALSkinnedMeshCollider _003C_003E4__this;

		[Token(Token = "0x40003E9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		private bool async;

		[Token(Token = "0x40003EA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x29")]
		public bool _003C_003E3__async;

		[Token(Token = "0x40003EB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		private Skinfo[] _003C_003E7__wrap1;

		[Token(Token = "0x40003EC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		private int _003C_003E7__wrap2;

		[Token(Token = "0x40003ED")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		private Vector3[] _003CsNorms_003E5__4;

		[Token(Token = "0x40003EE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		private List<Vector2> _003CsUVs1_003E5__5;

		[Token(Token = "0x40003EF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		private List<Vector2> _003CsUVs2_003E5__6;

		[Token(Token = "0x40003F0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		private List<Vector2> _003CsUVs3_003E5__7;

		[Token(Token = "0x40003F1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		private List<Vector2> _003CsUVs4_003E5__8;

		[Token(Token = "0x40003F2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
		private BoneInfo[] _003C_003E7__wrap8;

		[Token(Token = "0x40003F3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
		private int _003C_003E7__wrap9;

		[Token(Token = "0x17000070")]
		private bool System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EBoolean_003E_002ECurrent
		{
			[Token(Token = "0x60003C6")]
			[Address(RVA = "0x1DAEC70", Offset = "0x1DADC70", VA = "0x1DAEC70", Slot = "6")]
			[DebuggerHidden]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x17000071")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60003C8")]
			[Address(RVA = "0x1DAECB0", Offset = "0x1DADCB0", VA = "0x1DAECB0", Slot = "9")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60003C3")]
		[Address(RVA = "0x1DA9BF0", Offset = "0x1DA8BF0", VA = "0x1DA9BF0")]
		[DebuggerHidden]
		public _003CApplyProcessingRoutine_003Ed__37(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60003C4")]
		[Address(RVA = "0x1DAE7C4", Offset = "0x1DAD7C4", VA = "0x1DAE7C4", Slot = "7")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60003C5")]
		[Address(RVA = "0x1DAE7C8", Offset = "0x1DAD7C8", VA = "0x1DAE7C8", Slot = "8")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60003C7")]
		[Address(RVA = "0x1DAEC78", Offset = "0x1DADC78", VA = "0x1DAEC78", Slot = "10")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}

		[Token(Token = "0x60003C9")]
		[Address(RVA = "0x1DAED0C", Offset = "0x1DADD0C", VA = "0x1DAED0C", Slot = "4")]
		[DebuggerHidden]
		private IEnumerator<bool> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EBoolean_003E_002EGetEnumerator()
		{
			return null;
		}

		[Token(Token = "0x60003CA")]
		[Address(RVA = "0x1DAEDB8", Offset = "0x1DADDB8", VA = "0x1DAEDB8", Slot = "5")]
		[DebuggerHidden]
		private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
		{
			return null;
		}
	}

	[Token(Token = "0x20000A6")]
	[CompilerGenerated]
	private sealed class _003CAsynchronousUpdate_003Ed__56 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40003F4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40003F5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40003F6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public RASCALSkinnedMeshCollider _003C_003E4__this;

		[Token(Token = "0x40003F7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		private _003C_003Ec__DisplayClass56_0 _003C_003E8__1;

		[Token(Token = "0x40003F8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public bool continuous;

		[Token(Token = "0x40003F9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		private Skinfo[] _003C_003E7__wrap1;

		[Token(Token = "0x40003FA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		private int _003C_003E7__wrap2;

		[Token(Token = "0x40003FB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		private BoneInfo[] _003C_003E7__wrap3;

		[Token(Token = "0x40003FC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		private int _003C_003E7__wrap4;

		[Token(Token = "0x40003FD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		private List<BoneMeshColl>.Enumerator _003C_003E7__wrap5;

		[Token(Token = "0x40003FE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
		private BoneMeshColl _003CboneMesh_003E5__7;

		[Token(Token = "0x17000072")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60003CF")]
			[Address(RVA = "0x1DAFA4C", Offset = "0x1DAEA4C", VA = "0x1DAFA4C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000073")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60003D1")]
			[Address(RVA = "0x1DAFA8C", Offset = "0x1DAEA8C", VA = "0x1DAFA8C", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60003CB")]
		[Address(RVA = "0x1DAA440", Offset = "0x1DA9440", VA = "0x1DAA440")]
		[DebuggerHidden]
		public _003CAsynchronousUpdate_003Ed__56(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60003CC")]
		[Address(RVA = "0x1DAEDBC", Offset = "0x1DADDBC", VA = "0x1DAEDBC", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60003CD")]
		[Address(RVA = "0x1DAEDE8", Offset = "0x1DADDE8", VA = "0x1DAEDE8", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60003CE")]
		[Address(RVA = "0x1DAF9FC", Offset = "0x1DAE9FC", VA = "0x1DAF9FC")]
		private void _003C_003Em__Finally1()
		{
		}

		[Token(Token = "0x60003D0")]
		[Address(RVA = "0x1DAFA54", Offset = "0x1DAEA54", VA = "0x1DAFA54", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	[Token(Token = "0x20000A7")]
	[CompilerGenerated]
	private struct _003CProcessInternal_003Ed__36 : IAsyncStateMachine
	{
		[Token(Token = "0x40003FF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000400")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000401")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public RASCALSkinnedMeshCollider _003C_003E4__this;

		[Token(Token = "0x4000402")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public bool cleanOld;

		[Token(Token = "0x4000403")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x29")]
		public bool async;

		[Token(Token = "0x4000404")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		private Stopwatch _003Ctimer_003E5__2;

		[Token(Token = "0x4000405")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		private Skinfo[] _003C_003E7__wrap2;

		[Token(Token = "0x4000406")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		private int _003C_003E7__wrap3;

		[Token(Token = "0x4000407")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		private IEnumerator<bool> _003C_003E7__wrap4;

		[Token(Token = "0x4000408")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x60003D2")]
		[Address(RVA = "0x1DAFA94", Offset = "0x1DAEA94", VA = "0x1DAFA94", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x60003D3")]
		[Address(RVA = "0x1DB0A64", Offset = "0x1DAFA64", VA = "0x1DB0A64", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	[Token(Token = "0x20000A8")]
	[CompilerGenerated]
	private struct _003CProcessMeshAsync_003Ed__34 : IAsyncStateMachine
	{
		[Token(Token = "0x4000409")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400040A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x400040B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public RASCALSkinnedMeshCollider _003C_003E4__this;

		[Token(Token = "0x400040C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public bool cleanOld;

		[Token(Token = "0x400040D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x60003D4")]
		[Address(RVA = "0x1DB0ACC", Offset = "0x1DAFACC", VA = "0x1DB0ACC", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x60003D5")]
		[Address(RVA = "0x1DB0CA8", Offset = "0x1DAFCA8", VA = "0x1DB0CA8", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	[Token(Token = "0x20000A9")]
	[CompilerGenerated]
	private struct _003CStart_003Ed__32 : IAsyncStateMachine
	{
		[Token(Token = "0x400040E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400040F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000410")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public RASCALSkinnedMeshCollider _003C_003E4__this;

		[Token(Token = "0x4000411")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x60003D6")]
		[Address(RVA = "0x1DB0D10", Offset = "0x1DAFD10", VA = "0x1DB0D10", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x60003D7")]
		[Address(RVA = "0x1DB0F90", Offset = "0x1DAFF90", VA = "0x1DB0F90", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[Token(Token = "0x4000385")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[Header("Generation")]
	[Tooltip("This will process and generate all necessary data to create the bone-meshes used in collision and also generate some initial collision shapes when the game starts.")]
	public bool generateOnStart;

	[Token(Token = "0x4000386")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x21")]
	[Tooltip("This will enable continuous asynchronous updating of collision shapes when the game starts. You may find that the initial collision shapes work well enough for you and you dont even need to update them which would save on performance for sure, but if the mesh deforms due to its bones being moved the shapes wont match and could cause some pretty big inaccuracies. Alternatively, if you know your mesh will only need to be updated at certain points, you can call either immediate or asynchronous reconstruction of the collision shapes manually via the provided functions in the script.")]
	public bool enableUpdatingOnStart;

	[Token(Token = "0x4000387")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x22")]
	[Tooltip("This generates collision on startup immediately, rather than using the asynchronous method which could take second or two to fully generate. This obviously comes at the cost of longer initial game load times. If you don't need the collision immediately within a few seconds of the game loading, it is recommended not to enable this.")]
	public bool immediateStartupCollision;

	[Token(Token = "0x4000388")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x23")]
	[Tooltip("Uses a new feature in Unity to bake collision mesh data manually on a separate thread. The baking step is the most costly step of updating meshes, so enabling this leaves the main thread free to do more of the stuff that requires it. However this comes at a moderate tradeoff in that each individual collider will take longer to update due to the overhead threading. On a modern computer this is still probably faster overall just because multiple different colliders can be processed at a time on separate threads.")]
	public bool useThreadedColMeshBaking;

	[Token(Token = "0x4000389")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
	[Tooltip("When enabled, only unique triangles will be used between all the bone-meshes. This prevents mesh overlapping but because of how triangles are chosen without any care for which bone the triangle is more significant to, this can lead to messy bone-meshes that may impact results of certain collisions. It's bit faster and uses less memory, this option should probably be on unless you notice some otherwise bad collision meshes being generated as a result of it.")]
	public bool onlyUniqueTriangles;

	[Token(Token = "0x400038A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x25")]
	[Tooltip("Enable the convex setting of the mesh colliders. This option obviously leads to inaccuracies in the overall mesh and you may need to lower the max polygons per mesh to avoid errors, but convex meshes should allow for non-kinematic rigid bodies to be used if that's something that you need.")]
	public bool convexMeshColliders;

	[Token(Token = "0x400038B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x26")]
	[Tooltip("Splits each collision mesh up by material. For example if your skinned mesh has 2 materials it will create 1 collider for all triangles with the first material, and another for the second material. This is useful and required mostly for applying different physics materials to the colliders based on material or excluding mesh parts based on material. To do that, use the material association list and the exclusion list.")]
	public bool splitCollisionMeshesByMaterial;

	[Token(Token = "0x400038C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x27")]
	[Tooltip("You almost certainly don't need this. But it's included just in case. It basically makes it so meshes with no bones and only blendshapes get transformed differently. But it should be fine by default, this should be a last resort troubleshooting step.")]
	public bool zeroBoneMeshAlternateTransform;

	[Token(Token = "0x400038D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	[Tooltip("Clears ALL mesh colliders under the component when calling the clear function, not just colliders currently associated with this component. Be careful with this.")]
	public bool clearAllMeshColliders;

	[Token(Token = "0x400038E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	[Tooltip("Material to apply to the mesh colliders. If you need more granular control for materials on what bones youll need to add a RASCALProperties component to the bone transform or skinned-mesh transform. The priority goes from highest to lowest: Material-Association-List -> Bone-Transform -> SkinnedMesh-Transform -> PhysicsMaterial-Variable")]
	public PhysicMaterial physicsMaterial;

	[Token(Token = "0x400038F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	[Tooltip("The maximum number of triangles/polygons to allow in each collision shape. The mesh will be split up into multiple mesh colliders if it contains more than this amount. Splitting large meshes up can help with asynchronous collision generate frame rate stability as large meshes may cause hitching when updating mesh colliders. Splitting the mesh up however can very slightly make it take longer to update all collision shapes, this is probably negligible though.")]
	public int maxColliderTriangles;

	[Token(Token = "0x4000390")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
	[Tooltip("When generating colliders, the bone weight for the vertex must be above this for the vertex to be added to the collider.")]
	public float boneWeightThreshold;

	[Token(Token = "0x4000391")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	[Tooltip("Use this list to associate materials in the skinned mesh(es) with physics materials that will be added to the mesh colliders. If your mesh has multiple materials make sure to check the option to split the collision meshes by material.")]
	public List<PhysicsMaterialAssociation> materialAssociationList;

	[Token(Token = "0x4000392")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	[Tooltip("Amount of time in milliseconds the asynchronous generation should be allowed to run per frame while idling. It is idling when the mesh isnt changing enough to warrant rebuilding the collision shapes. (this setting doesn't affect immediate updating)")]
	[Header("Updating")]
	public double idleCpuBudget;

	[Token(Token = "0x4000393")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	[Tooltip("Amount of time in milliseconds the asynchronous generation should be allowed to run per frame while active. It is active when any of the collision shapes are actively being rebuilt. This allows more time to rebuild collision shapes which means they will update faster at the cost of performance. (this setting doesn't affect immediate updating)")]
	public double activeCpuBudget;

	[Token(Token = "0x4000394")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	[Tooltip("An amount by which the bone mesh needs to change in order for its collision to be rebuilt. The purpose of this is to allow for slight changes in the mesh before comepletely rebuilding, which slightly improves performance at the cost of accuracy. The value for this should likely be quite small but you should play around with it to see what works best for you.")]
	public float meshUpdateThreshold;

	[Token(Token = "0x4000395")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
	private float updateThreshold;

	[Token(Token = "0x4000396")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	public List<SkinnedMeshRenderer> excludedSkins;

	[Token(Token = "0x4000397")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
	public List<Transform> excludedBones;

	[Token(Token = "0x4000398")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
	public List<Material> excludedMaterials;

	[Token(Token = "0x4000399")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
	[HideInInspector]
	public Skinfo[] skinfos;

	[Token(Token = "0x400039C")]
	private const int awaitDelay = 10;

	[Token(Token = "0x400039D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
	private double timerAcc;

	[Token(Token = "0x400039E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x90")]
	private double totalTimeAcc;

	[Token(Token = "0x400039F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x98")]
	private Stopwatch timer;

	[Token(Token = "0x40003A0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
	[CompilerGenerated]
	private RASCALTimedEvent m_OnAsyncUpdateYield;

	[Token(Token = "0x40003A1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
	[CompilerGenerated]
	private RASCALTimedEvent m_OnAsyncPassComplete;

	[NonSerialized]
	[Token(Token = "0x40003A2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
	public bool asyncUpdating;

	[Token(Token = "0x40003A3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
	private Coroutine updatingCoroutine;

	[Token(Token = "0x40003A4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static bool saveColMeshToFile;

	[Token(Token = "0x40003A5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	private static string colMeshSaveLoc;

	[Token(Token = "0x1700006A")]
	public bool noMeshData
	{
		[Token(Token = "0x6000374")]
		[Address(RVA = "0x1DA9858", Offset = "0x1DA8858", VA = "0x1DA9858")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700006B")]
	public bool processed
	{
		[Token(Token = "0x6000375")]
		[Address(RVA = "0x1DA9878", Offset = "0x1DA8878", VA = "0x1DA9878")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x6000376")]
		[Address(RVA = "0x1DA9880", Offset = "0x1DA8880", VA = "0x1DA9880")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x1700006C")]
	public bool processing
	{
		[Token(Token = "0x6000377")]
		[Address(RVA = "0x1DA988C", Offset = "0x1DA888C", VA = "0x1DA988C")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x6000378")]
		[Address(RVA = "0x1DA9894", Offset = "0x1DA8894", VA = "0x1DA9894")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x14000001")]
	public event RASCALTimedEvent OnAsyncUpdateYield
	{
		[Token(Token = "0x600037F")]
		[Address(RVA = "0x1DA9E74", Offset = "0x1DA8E74", VA = "0x1DA9E74")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6000380")]
		[Address(RVA = "0x1DA9F10", Offset = "0x1DA8F10", VA = "0x1DA9F10")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000002")]
	public event RASCALTimedEvent OnAsyncPassComplete
	{
		[Token(Token = "0x6000381")]
		[Address(RVA = "0x1DA9FAC", Offset = "0x1DA8FAC", VA = "0x1DA9FAC")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6000382")]
		[Address(RVA = "0x1DAA048", Offset = "0x1DA9048", VA = "0x1DAA048")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x6000379")]
	[Address(RVA = "0x1DA98A0", Offset = "0x1DA88A0", VA = "0x1DA98A0")]
	[AsyncStateMachine(typeof(_003CStart_003Ed__32))]
	private void Start()
	{
	}

	[Token(Token = "0x600037A")]
	[Address(RVA = "0x1DA9954", Offset = "0x1DA8954", VA = "0x1DA9954")]
	public void ProcessMesh(bool cleanOld = true)
	{
	}

	[Token(Token = "0x600037B")]
	[Address(RVA = "0x1DA9A6C", Offset = "0x1DA8A6C", VA = "0x1DA9A6C")]
	[AsyncStateMachine(typeof(_003CProcessMeshAsync_003Ed__34))]
	public Task ProcessMeshAsync(bool cleanOld = true)
	{
		return null;
	}

	[Token(Token = "0x600037C")]
	[Address(RVA = "0x1DA9960", Offset = "0x1DA8960", VA = "0x1DA9960")]
	[AsyncStateMachine(typeof(_003CProcessInternal_003Ed__36))]
	private Task ProcessInternal(bool cleanOld, bool async)
	{
		return null;
	}

	[Token(Token = "0x600037D")]
	[Address(RVA = "0x1DA9B60", Offset = "0x1DA8B60", VA = "0x1DA9B60")]
	[IteratorStateMachine(typeof(_003CApplyProcessingRoutine_003Ed__37))]
	private IEnumerable<bool> ApplyProcessingRoutine(bool async)
	{
		return null;
	}

	[Token(Token = "0x600037E")]
	[Address(RVA = "0x1DA9C24", Offset = "0x1DA8C24", VA = "0x1DA9C24")]
	public void ImmediateUpdateColliders(bool force = false)
	{
	}

	[Token(Token = "0x6000383")]
	[Address(RVA = "0x1DAA0E4", Offset = "0x1DA90E4", VA = "0x1DAA0E4")]
	private void AddTime()
	{
	}

	[Token(Token = "0x6000384")]
	[Address(RVA = "0x1DAA1B8", Offset = "0x1DA91B8", VA = "0x1DAA1B8")]
	private bool CheckFrameYield(double budget)
	{
		return default;
	}

	[Token(Token = "0x6000385")]
	[Address(RVA = "0x1DAA1F0", Offset = "0x1DA91F0", VA = "0x1DAA1F0")]
	private void ResetTimer(bool doEvent = true)
	{
	}

	[Token(Token = "0x6000386")]
	[Address(RVA = "0x1DAA240", Offset = "0x1DA9240", VA = "0x1DAA240")]
	public Coroutine StartAsyncUpdating(bool continuous)
	{
		return null;
	}

	[Token(Token = "0x6000387")]
	[Address(RVA = "0x1DAA398", Offset = "0x1DA9398", VA = "0x1DAA398")]
	public void StopAsyncUpdating()
	{
	}

	[Token(Token = "0x6000388")]
	[Address(RVA = "0x1DAA3C0", Offset = "0x1DA93C0", VA = "0x1DAA3C0")]
	[IteratorStateMachine(typeof(_003CAsynchronousUpdate_003Ed__56))]
	private IEnumerator AsynchronousUpdate(bool continuous)
	{
		return null;
	}

	[Token(Token = "0x6000389")]
	[Address(RVA = "0x1DAA468", Offset = "0x1DA9468", VA = "0x1DAA468")]
	[ContextMenu("Generate (READ DOC)")]
	private void MenuGenerate()
	{
	}

	[Token(Token = "0x600038A")]
	[Address(RVA = "0x1DAA48C", Offset = "0x1DA948C", VA = "0x1DAA48C")]
	private void SetBoneParents()
	{
	}

	[Token(Token = "0x600038B")]
	[Address(RVA = "0x1DAA6D4", Offset = "0x1DA96D4", VA = "0x1DAA6D4")]
	public void CleanUpAllMeshColliders()
	{
	}

	[Token(Token = "0x600038C")]
	[Address(RVA = "0x1DAA79C", Offset = "0x1DA979C", VA = "0x1DAA79C")]
	public void CleanUpMeshes()
	{
	}

	[Token(Token = "0x600038D")]
	[Address(RVA = "0x1DAAA78", Offset = "0x1DA9A78", VA = "0x1DAAA78")]
	public void FixInstantiated(RASCALSkinnedMeshCollider source)
	{
	}

	[Token(Token = "0x600038E")]
	[Address(RVA = "0x1DAAE5C", Offset = "0x1DA9E5C", VA = "0x1DAAE5C")]
	public RASCALSkinnedMeshCollider()
	{
	}
}
