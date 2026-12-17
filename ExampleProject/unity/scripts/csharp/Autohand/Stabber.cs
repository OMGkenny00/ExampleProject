using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace Autohand;

[Token(Token = "0x200014C")]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/extras/stabbing")]
public class Stabber : MonoBehaviour
{
	[Token(Token = "0x200014D")]
	[CompilerGenerated]
	private sealed class _003CStartWait_003Ed__31 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000956")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000957")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000958")]
		[FieldOffset(Offset = "0x20")]
		public Stabber _003C_003E4__this;

		[Token(Token = "0x4000959")]
		[FieldOffset(Offset = "0x28")]
		private int _003Ci_003E5__2;

		[Token(Token = "0x170000D1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600086A")]
			[Address(RVA = "0x1E05994", Offset = "0x1E04994", VA = "0x1E05994", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170000D2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600086C")]
			[Address(RVA = "0x1E059D4", Offset = "0x1E049D4", VA = "0x1E059D4", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000867")]
		[Address(RVA = "0x1E040E4", Offset = "0x1E030E4", VA = "0x1E040E4")]
		[DebuggerHidden]
		public _003CStartWait_003Ed__31(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000868")]
		[Address(RVA = "0x1E05894", Offset = "0x1E04894", VA = "0x1E05894", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000869")]
		[Address(RVA = "0x1E05898", Offset = "0x1E04898", VA = "0x1E05898", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600086B")]
		[Address(RVA = "0x1E0599C", Offset = "0x1E0499C", VA = "0x1E0599C", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4000938")]
	[FieldOffset(Offset = "0x20")]
	[Tooltip("Can be left empty/null")]
	public Grabbable grabbable;

	[Token(Token = "0x4000939")]
	[FieldOffset(Offset = "0x28")]
	[Header("Stab Settings")]
	public CapsuleCollider stabCapsule;

	[Token(Token = "0x400093A")]
	[FieldOffset(Offset = "0x30")]
	[Tooltip("If left empty, will default to grabbable layers")]
	public LayerMask stabbableLayers;

	[Token(Token = "0x400093B")]
	[FieldOffset(Offset = "0x34")]
	[Tooltip("The index that must match the stabbables index to allow stabbing")]
	public int stabIndex;

	[Token(Token = "0x400093C")]
	[FieldOffset(Offset = "0x38")]
	public int maxStabs;

	[Token(Token = "0x400093D")]
	[FieldOffset(Offset = "0x3C")]
	[Header("Joint Settings")]
	public Vector3 axis;

	[Token(Token = "0x400093E")]
	[FieldOffset(Offset = "0x48")]
	public float limit;

	[Token(Token = "0x400093F")]
	[FieldOffset(Offset = "0x4C")]
	public ConfigurableJointMotion xMotion;

	[Token(Token = "0x4000940")]
	[FieldOffset(Offset = "0x50")]
	public ConfigurableJointMotion yMotion;

	[Token(Token = "0x4000941")]
	[FieldOffset(Offset = "0x54")]
	public ConfigurableJointMotion zMotion;

	[Token(Token = "0x4000942")]
	[FieldOffset(Offset = "0x58")]
	public ConfigurableJointMotion angularXMotion;

	[Token(Token = "0x4000943")]
	[FieldOffset(Offset = "0x5C")]
	public ConfigurableJointMotion angularYMotion;

	[Token(Token = "0x4000944")]
	[FieldOffset(Offset = "0x60")]
	public ConfigurableJointMotion angularZMotion;

	[Token(Token = "0x4000945")]
	[FieldOffset(Offset = "0x64")]
	[Space]
	public float positionDampeningMultiplyer;

	[Token(Token = "0x4000946")]
	[FieldOffset(Offset = "0x68")]
	public float rotationDampeningMultiplyer;

	[Token(Token = "0x4000947")]
	[FieldOffset(Offset = "0x70")]
	[Header("Events")]
	public UnityEvent StartStab;

	[Token(Token = "0x4000948")]
	[FieldOffset(Offset = "0x78")]
	public UnityEvent EndStab;

	[Token(Token = "0x4000949")]
	[FieldOffset(Offset = "0x80")]
	public StabEvent StartStabEvent;

	[Token(Token = "0x400094A")]
	[FieldOffset(Offset = "0x88")]
	public StabEvent EndStabEvent;

	[Token(Token = "0x400094B")]
	[FieldOffset(Offset = "0x90")]
	private List<Stabbable> stabbed;

	[Token(Token = "0x400094C")]
	[FieldOffset(Offset = "0x98")]
	private List<ConfigurableJoint> stabbedJoints;

	[Token(Token = "0x400094D")]
	[FieldOffset(Offset = "0xA0")]
	private Dictionary<Stabbable, int> stabbedFrames;

	[Token(Token = "0x400094E")]
	[FieldOffset(Offset = "0xA8")]
	private Collider[] resultsNonAlloc;

	[Token(Token = "0x400094F")]
	private const int STABFRAMES = 3;

	[Token(Token = "0x4000950")]
	[FieldOffset(Offset = "0xB0")]
	private Vector3 startPos;

	[Token(Token = "0x4000951")]
	[FieldOffset(Offset = "0xBC")]
	private Quaternion startRot;

	[Token(Token = "0x4000952")]
	[FieldOffset(Offset = "0xCC")]
	private Vector3 lastPos;

	[Token(Token = "0x4000953")]
	[FieldOffset(Offset = "0xD8")]
	private Quaternion lastRot;

	[Token(Token = "0x4000954")]
	[FieldOffset(Offset = "0xE8")]
	private int frames;

	[Token(Token = "0x4000955")]
	[FieldOffset(Offset = "0xF0")]
	private Dictionary<Transform, Transform> originalParents;

	[Token(Token = "0x600085B")]
	[Address(RVA = "0x1E03D2C", Offset = "0x1E02D2C", VA = "0x1E03D2C")]
	private void Start()
	{
	}

	[Token(Token = "0x600085C")]
	[Address(RVA = "0x1E04078", Offset = "0x1E03078", VA = "0x1E04078")]
	[IteratorStateMachine(typeof(_003CStartWait_003Ed__31))]
	private IEnumerator StartWait()
	{
		return null;
	}

	[Token(Token = "0x600085D")]
	[Address(RVA = "0x1E0410C", Offset = "0x1E0310C", VA = "0x1E0410C")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x600085E")]
	[Address(RVA = "0x1E04234", Offset = "0x1E03234", VA = "0x1E04234", Slot = "4")]
	protected virtual void CheckStabArea()
	{
	}

	[Token(Token = "0x600085F")]
	[Address(RVA = "0x1E04B78", Offset = "0x1E03B78", VA = "0x1E04B78", Slot = "5")]
	protected virtual void OnStabbableEnter(Stabbable stab)
	{
	}

	[Token(Token = "0x6000860")]
	[Address(RVA = "0x1E05188", Offset = "0x1E04188", VA = "0x1E05188", Slot = "6")]
	protected virtual void OnStabbableExit(Stabbable stab)
	{
	}

	[Token(Token = "0x6000861")]
	[Address(RVA = "0x1E05350", Offset = "0x1E04350", VA = "0x1E05350")]
	public List<Stabbable> GetStabbed()
	{
		return null;
	}

	[Token(Token = "0x6000862")]
	[Address(RVA = "0x1E05358", Offset = "0x1E04358", VA = "0x1E05358")]
	public int GetStabbedCount()
	{
		return default;
	}

	[Token(Token = "0x6000863")]
	[Address(RVA = "0x1E053A0", Offset = "0x1E043A0", VA = "0x1E053A0")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x6000864")]
	[Address(RVA = "0x1E057CC", Offset = "0x1E047CC", VA = "0x1E057CC")]
	public Stabber()
	{
	}
}
