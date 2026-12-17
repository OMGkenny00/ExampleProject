using System.Collections.Generic;
using System.Threading;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000088")]
[AddComponentMenu("Dynamic Bone/Dynamic Bone")]
public class DynamicBone : MonoBehaviour
{
	[Token(Token = "0x2000089")]
	public enum UpdateMode
	{
		[Token(Token = "0x4000339")]
		Normal,
		[Token(Token = "0x400033A")]
		AnimatePhysics,
		[Token(Token = "0x400033B")]
		UnscaledTime,
		[Token(Token = "0x400033C")]
		Default
	}

	[Token(Token = "0x200008A")]
	public enum FreezeAxis
	{
		[Token(Token = "0x400033E")]
		None,
		[Token(Token = "0x400033F")]
		X,
		[Token(Token = "0x4000340")]
		Y,
		[Token(Token = "0x4000341")]
		Z
	}

	[Token(Token = "0x200008B")]
	private class Particle
	{
		[Token(Token = "0x4000342")]
		[FieldOffset(Offset = "0x10")]
		public Transform m_Transform;

		[Token(Token = "0x4000343")]
		[FieldOffset(Offset = "0x18")]
		public int m_ParentIndex;

		[Token(Token = "0x4000344")]
		[FieldOffset(Offset = "0x1C")]
		public int m_ChildCount;

		[Token(Token = "0x4000345")]
		[FieldOffset(Offset = "0x20")]
		public float m_Damping;

		[Token(Token = "0x4000346")]
		[FieldOffset(Offset = "0x24")]
		public float m_Elasticity;

		[Token(Token = "0x4000347")]
		[FieldOffset(Offset = "0x28")]
		public float m_Stiffness;

		[Token(Token = "0x4000348")]
		[FieldOffset(Offset = "0x2C")]
		public float m_Inert;

		[Token(Token = "0x4000349")]
		[FieldOffset(Offset = "0x30")]
		public float m_Friction;

		[Token(Token = "0x400034A")]
		[FieldOffset(Offset = "0x34")]
		public float m_Radius;

		[Token(Token = "0x400034B")]
		[FieldOffset(Offset = "0x38")]
		public float m_BoneLength;

		[Token(Token = "0x400034C")]
		[FieldOffset(Offset = "0x3C")]
		public bool m_isCollide;

		[Token(Token = "0x400034D")]
		[FieldOffset(Offset = "0x3D")]
		public bool m_TransformNotNull;

		[Token(Token = "0x400034E")]
		[FieldOffset(Offset = "0x40")]
		public Vector3 m_Position;

		[Token(Token = "0x400034F")]
		[FieldOffset(Offset = "0x4C")]
		public Vector3 m_PrevPosition;

		[Token(Token = "0x4000350")]
		[FieldOffset(Offset = "0x58")]
		public Vector3 m_EndOffset;

		[Token(Token = "0x4000351")]
		[FieldOffset(Offset = "0x64")]
		public Vector3 m_InitLocalPosition;

		[Token(Token = "0x4000352")]
		[FieldOffset(Offset = "0x70")]
		public Quaternion m_InitLocalRotation;

		[Token(Token = "0x4000353")]
		[FieldOffset(Offset = "0x80")]
		public Vector3 m_TransformPosition;

		[Token(Token = "0x4000354")]
		[FieldOffset(Offset = "0x8C")]
		public Vector3 m_TransformLocalPosition;

		[Token(Token = "0x4000355")]
		[FieldOffset(Offset = "0x98")]
		public Matrix4x4 m_TransformLocalToWorldMatrix;

		[Token(Token = "0x6000350")]
		[Address(RVA = "0x1DA7EA0", Offset = "0x1DA6EA0", VA = "0x1DA7EA0")]
		public Particle()
		{
		}
	}

	[Token(Token = "0x200008C")]
	private class ParticleTree
	{
		[Token(Token = "0x4000356")]
		[FieldOffset(Offset = "0x10")]
		public Transform m_Root;

		[Token(Token = "0x4000357")]
		[FieldOffset(Offset = "0x18")]
		public Vector3 m_LocalGravity;

		[Token(Token = "0x4000358")]
		[FieldOffset(Offset = "0x24")]
		public Matrix4x4 m_RootWorldToLocalMatrix;

		[Token(Token = "0x4000359")]
		[FieldOffset(Offset = "0x64")]
		public float m_BoneTotalLength;

		[Token(Token = "0x400035A")]
		[FieldOffset(Offset = "0x68")]
		public List<Particle> m_Particles;

		[Token(Token = "0x400035B")]
		[FieldOffset(Offset = "0x70")]
		public Vector3 m_RestGravity;

		[Token(Token = "0x6000351")]
		[Address(RVA = "0x1DA7EA8", Offset = "0x1DA6EA8", VA = "0x1DA7EA8")]
		public ParticleTree()
		{
		}
	}

	[Token(Token = "0x4000309")]
	[FieldOffset(Offset = "0x20")]
	[Tooltip("The roots of the transform hierarchy to apply physics.")]
	public Transform m_Root;

	[Token(Token = "0x400030A")]
	[FieldOffset(Offset = "0x28")]
	public List<Transform> m_Roots;

	[Token(Token = "0x400030B")]
	[FieldOffset(Offset = "0x30")]
	[Tooltip("Internal physics simulation rate.")]
	public float m_UpdateRate;

	[Token(Token = "0x400030C")]
	[FieldOffset(Offset = "0x34")]
	public UpdateMode m_UpdateMode;

	[Token(Token = "0x400030D")]
	[FieldOffset(Offset = "0x38")]
	[Range(0f, 1f)]
	[Tooltip("How much the bones slowed down.")]
	public float m_Damping;

	[Token(Token = "0x400030E")]
	[FieldOffset(Offset = "0x40")]
	public AnimationCurve m_DampingDistrib;

	[Token(Token = "0x400030F")]
	[FieldOffset(Offset = "0x48")]
	[Range(0f, 1f)]
	[Tooltip("How much the force applied to return each bone to original orientation.")]
	public float m_Elasticity;

	[Token(Token = "0x4000310")]
	[FieldOffset(Offset = "0x50")]
	public AnimationCurve m_ElasticityDistrib;

	[Token(Token = "0x4000311")]
	[FieldOffset(Offset = "0x58")]
	[Range(0f, 1f)]
	[Tooltip("How much bone's original orientation are preserved.")]
	public float m_Stiffness;

	[Token(Token = "0x4000312")]
	[FieldOffset(Offset = "0x60")]
	public AnimationCurve m_StiffnessDistrib;

	[Token(Token = "0x4000313")]
	[FieldOffset(Offset = "0x68")]
	[Tooltip("How much character's position change is ignored in physics simulation.")]
	[Range(0f, 1f)]
	public float m_Inert;

	[Token(Token = "0x4000314")]
	[FieldOffset(Offset = "0x70")]
	public AnimationCurve m_InertDistrib;

	[Token(Token = "0x4000315")]
	[FieldOffset(Offset = "0x78")]
	[Tooltip("How much the bones slowed down when collide.")]
	public float m_Friction;

	[Token(Token = "0x4000316")]
	[FieldOffset(Offset = "0x80")]
	public AnimationCurve m_FrictionDistrib;

	[Token(Token = "0x4000317")]
	[FieldOffset(Offset = "0x88")]
	[Tooltip("Each bone can be a sphere to collide with colliders. Radius describe sphere's size.")]
	public float m_Radius;

	[Token(Token = "0x4000318")]
	[FieldOffset(Offset = "0x90")]
	public AnimationCurve m_RadiusDistrib;

	[Token(Token = "0x4000319")]
	[FieldOffset(Offset = "0x98")]
	[Tooltip("If End Length is not zero, an extra bone is generated at the end of transform hierarchy.")]
	public float m_EndLength;

	[Token(Token = "0x400031A")]
	[FieldOffset(Offset = "0x9C")]
	[Tooltip("If End Offset is not zero, an extra bone is generated at the end of transform hierarchy.")]
	public Vector3 m_EndOffset;

	[Token(Token = "0x400031B")]
	[FieldOffset(Offset = "0xA8")]
	[Tooltip("The force apply to bones. Partial force apply to character's initial pose is cancelled out.")]
	public Vector3 m_Gravity;

	[Token(Token = "0x400031C")]
	[FieldOffset(Offset = "0xB4")]
	[Tooltip("The force apply to bones.")]
	public Vector3 m_Force;

	[Token(Token = "0x400031D")]
	[FieldOffset(Offset = "0xC0")]
	[Tooltip("Control how physics blends with existing animation.")]
	[Range(0f, 1f)]
	public float m_BlendWeight;

	[Token(Token = "0x400031E")]
	[FieldOffset(Offset = "0xC8")]
	[Tooltip("Collider objects interact with the bones.")]
	public List<DynamicBoneColliderBase> m_Colliders;

	[Token(Token = "0x400031F")]
	[FieldOffset(Offset = "0xD0")]
	[Tooltip("Bones exclude from physics simulation.")]
	public List<Transform> m_Exclusions;

	[Token(Token = "0x4000320")]
	[FieldOffset(Offset = "0xD8")]
	[Tooltip("Constrain bones to move on specified plane.")]
	public FreezeAxis m_FreezeAxis;

	[Token(Token = "0x4000321")]
	[FieldOffset(Offset = "0xDC")]
	[Tooltip("Disable physics simulation automatically if character is far from camera or player.")]
	public bool m_DistantDisable;

	[Token(Token = "0x4000322")]
	[FieldOffset(Offset = "0xE0")]
	public Transform m_ReferenceObject;

	[Token(Token = "0x4000323")]
	[FieldOffset(Offset = "0xE8")]
	public float m_DistanceToObject;

	[Token(Token = "0x4000324")]
	[FieldOffset(Offset = "0xEC")]
	[HideInInspector]
	public bool m_Multithread;

	[Token(Token = "0x4000325")]
	[FieldOffset(Offset = "0xF0")]
	private Vector3 m_ObjectMove;

	[Token(Token = "0x4000326")]
	[FieldOffset(Offset = "0xFC")]
	private Vector3 m_ObjectPrevPosition;

	[Token(Token = "0x4000327")]
	[FieldOffset(Offset = "0x108")]
	private float m_ObjectScale;

	[Token(Token = "0x4000328")]
	[FieldOffset(Offset = "0x10C")]
	private float m_Time;

	[Token(Token = "0x4000329")]
	[FieldOffset(Offset = "0x110")]
	private float m_Weight;

	[Token(Token = "0x400032A")]
	[FieldOffset(Offset = "0x114")]
	private bool m_DistantDisabled;

	[Token(Token = "0x400032B")]
	[FieldOffset(Offset = "0x118")]
	private int m_PreUpdateCount;

	[Token(Token = "0x400032C")]
	[FieldOffset(Offset = "0x120")]
	private List<ParticleTree> m_ParticleTrees;

	[Token(Token = "0x400032D")]
	[FieldOffset(Offset = "0x128")]
	private float m_DeltaTime;

	[Token(Token = "0x400032E")]
	[FieldOffset(Offset = "0x130")]
	private List<DynamicBoneColliderBase> m_EffectiveColliders;

	[Token(Token = "0x400032F")]
	[FieldOffset(Offset = "0x138")]
	private bool m_WorkAdded;

	[Token(Token = "0x4000330")]
	[FieldOffset(Offset = "0x0")]
	private static List<DynamicBone> s_PendingWorks;

	[Token(Token = "0x4000331")]
	[FieldOffset(Offset = "0x8")]
	private static List<DynamicBone> s_EffectiveWorks;

	[Token(Token = "0x4000332")]
	[FieldOffset(Offset = "0x10")]
	private static AutoResetEvent s_AllWorksDoneEvent;

	[Token(Token = "0x4000333")]
	[FieldOffset(Offset = "0x18")]
	private static int s_RemainWorkCount;

	[Token(Token = "0x4000334")]
	[FieldOffset(Offset = "0x20")]
	private static Semaphore s_WorkQueueSemaphore;

	[Token(Token = "0x4000335")]
	[FieldOffset(Offset = "0x28")]
	private static int s_WorkQueueIndex;

	[Token(Token = "0x4000336")]
	[FieldOffset(Offset = "0x2C")]
	private static int s_UpdateCount;

	[Token(Token = "0x4000337")]
	[FieldOffset(Offset = "0x30")]
	private static int s_PrepareFrame;

	[Token(Token = "0x6000324")]
	[Address(RVA = "0x1DA3EC0", Offset = "0x1DA2EC0", VA = "0x1DA3EC0")]
	private void Start()
	{
	}

	[Token(Token = "0x6000325")]
	[Address(RVA = "0x1DA41C8", Offset = "0x1DA31C8", VA = "0x1DA41C8")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x6000326")]
	[Address(RVA = "0x1DA421C", Offset = "0x1DA321C", VA = "0x1DA421C")]
	private void Update()
	{
	}

	[Token(Token = "0x6000327")]
	[Address(RVA = "0x1DA439C", Offset = "0x1DA339C", VA = "0x1DA439C")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6000328")]
	[Address(RVA = "0x1DA49EC", Offset = "0x1DA39EC", VA = "0x1DA49EC")]
	private void Prepare()
	{
	}

	[Token(Token = "0x6000329")]
	[Address(RVA = "0x1DA49B8", Offset = "0x1DA39B8", VA = "0x1DA49B8")]
	private bool IsNeedUpdate()
	{
		return default;
	}

	[Token(Token = "0x600032A")]
	[Address(RVA = "0x1DA41DC", Offset = "0x1DA31DC", VA = "0x1DA41DC")]
	private void PreUpdate()
	{
	}

	[Token(Token = "0x600032B")]
	[Address(RVA = "0x1DA4838", Offset = "0x1DA3838", VA = "0x1DA4838")]
	private void CheckDistance()
	{
	}

	[Token(Token = "0x600032C")]
	[Address(RVA = "0x1DA51A8", Offset = "0x1DA41A8", VA = "0x1DA51A8")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600032D")]
	[Address(RVA = "0x1DA51AC", Offset = "0x1DA41AC", VA = "0x1DA51AC")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600032E")]
	[Address(RVA = "0x1DA51B0", Offset = "0x1DA41B0", VA = "0x1DA51B0")]
	private void OnValidate()
	{
	}

	[Token(Token = "0x600032F")]
	[Address(RVA = "0x1DA52E0", Offset = "0x1DA42E0", VA = "0x1DA52E0")]
	private bool IsRootChanged()
	{
		return default;
	}

	[Token(Token = "0x6000330")]
	[Address(RVA = "0x1DA5760", Offset = "0x1DA4760", VA = "0x1DA5760")]
	private void OnDidApplyAnimationProperties()
	{
	}

	[Token(Token = "0x6000331")]
	[Address(RVA = "0x1DA5764", Offset = "0x1DA4764", VA = "0x1DA5764")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x6000332")]
	[Address(RVA = "0x1DA5888", Offset = "0x1DA4888", VA = "0x1DA5888")]
	private void DrawGizmos(ParticleTree pt)
	{
	}

	[Token(Token = "0x6000333")]
	[Address(RVA = "0x1DA3E5C", Offset = "0x1DA2E5C", VA = "0x1DA3E5C")]
	public void SetWeight(float w)
	{
	}

	[Token(Token = "0x6000334")]
	[Address(RVA = "0x1DA5978", Offset = "0x1DA4978", VA = "0x1DA5978")]
	public float GetWeight()
	{
		return default;
	}

	[Token(Token = "0x6000335")]
	[Address(RVA = "0x1DA4E5C", Offset = "0x1DA3E5C", VA = "0x1DA4E5C")]
	private void UpdateParticles()
	{
	}

	[Token(Token = "0x6000336")]
	[Address(RVA = "0x1DA3EC4", Offset = "0x1DA2EC4", VA = "0x1DA3EC4")]
	public void SetupParticles()
	{
	}

	[Token(Token = "0x6000337")]
	[Address(RVA = "0x1DA5B54", Offset = "0x1DA4B54", VA = "0x1DA5B54")]
	private void AppendParticleTree(Transform root)
	{
	}

	[Token(Token = "0x6000338")]
	[Address(RVA = "0x1DA5CB8", Offset = "0x1DA4CB8", VA = "0x1DA5CB8")]
	private void AppendParticles(ParticleTree pt, Transform b, int parentIndex, float boneLength)
	{
	}

	[Token(Token = "0x6000339")]
	[Address(RVA = "0x1DA56C8", Offset = "0x1DA46C8", VA = "0x1DA56C8")]
	public void UpdateParameters()
	{
	}

	[Token(Token = "0x600033A")]
	[Address(RVA = "0x1DA62F4", Offset = "0x1DA52F4", VA = "0x1DA62F4")]
	private void UpdateParameters(ParticleTree pt)
	{
	}

	[Token(Token = "0x600033B")]
	[Address(RVA = "0x1DA5078", Offset = "0x1DA4078", VA = "0x1DA5078")]
	private void InitTransforms()
	{
	}

	[Token(Token = "0x600033C")]
	[Address(RVA = "0x1DA66EC", Offset = "0x1DA56EC", VA = "0x1DA66EC")]
	private void InitTransforms(ParticleTree pt)
	{
	}

	[Token(Token = "0x600033D")]
	[Address(RVA = "0x1DA5100", Offset = "0x1DA4100", VA = "0x1DA5100")]
	private void ResetParticlesPosition()
	{
	}

	[Token(Token = "0x600033E")]
	[Address(RVA = "0x1DA67B8", Offset = "0x1DA57B8", VA = "0x1DA67B8")]
	private void ResetParticlesPosition(ParticleTree pt)
	{
	}

	[Token(Token = "0x600033F")]
	[Address(RVA = "0x1DA5980", Offset = "0x1DA4980", VA = "0x1DA5980")]
	private void UpdateParticles1(float timeVar, int loopIndex)
	{
	}

	[Token(Token = "0x6000340")]
	[Address(RVA = "0x1DA68A8", Offset = "0x1DA58A8", VA = "0x1DA68A8")]
	private void UpdateParticles1(ParticleTree pt, float timeVar, int loopIndex)
	{
	}

	[Token(Token = "0x6000341")]
	[Address(RVA = "0x1DA5A2C", Offset = "0x1DA4A2C", VA = "0x1DA5A2C")]
	private void UpdateParticles2(float timeVar)
	{
	}

	[Token(Token = "0x6000342")]
	[Address(RVA = "0x1DA6B80", Offset = "0x1DA5B80", VA = "0x1DA6B80")]
	private void UpdateParticles2(ParticleTree pt, float timeVar)
	{
	}

	[Token(Token = "0x6000343")]
	[Address(RVA = "0x1DA5AC8", Offset = "0x1DA4AC8", VA = "0x1DA5AC8")]
	private void SkipUpdateParticles()
	{
	}

	[Token(Token = "0x6000344")]
	[Address(RVA = "0x1DA71FC", Offset = "0x1DA61FC", VA = "0x1DA71FC")]
	private void SkipUpdateParticles(ParticleTree pt)
	{
	}

	[Token(Token = "0x6000345")]
	[Address(RVA = "0x1DA75EC", Offset = "0x1DA65EC", VA = "0x1DA75EC")]
	private static Vector3 MirrorVector(Vector3 v, Vector3 axis)
	{
		return default;
	}

	[Token(Token = "0x6000346")]
	[Address(RVA = "0x1DA4F7C", Offset = "0x1DA3F7C", VA = "0x1DA4F7C")]
	private void ApplyParticlesToTransforms()
	{
	}

	[Token(Token = "0x6000347")]
	[Address(RVA = "0x1DA7620", Offset = "0x1DA6620", VA = "0x1DA7620")]
	private void ApplyParticlesToTransforms(ParticleTree pt, Vector3 ax, Vector3 ay, Vector3 az, bool nx, bool ny, bool nz)
	{
	}

	[Token(Token = "0x6000348")]
	[Address(RVA = "0x1DA42C8", Offset = "0x1DA32C8", VA = "0x1DA42C8")]
	private static void AddPendingWork(DynamicBone db)
	{
	}

	[Token(Token = "0x6000349")]
	[Address(RVA = "0x1DA7804", Offset = "0x1DA6804", VA = "0x1DA7804")]
	private static void AddWorkToQueue(DynamicBone db)
	{
	}

	[Token(Token = "0x600034A")]
	[Address(RVA = "0x1DA7868", Offset = "0x1DA6868", VA = "0x1DA7868")]
	private static DynamicBone GetWorkFromQueue()
	{
		return null;
	}

	[Token(Token = "0x600034B")]
	[Address(RVA = "0x1DA78FC", Offset = "0x1DA68FC", VA = "0x1DA78FC")]
	private static void ThreadProc()
	{
	}

	[Token(Token = "0x600034C")]
	[Address(RVA = "0x1DA79AC", Offset = "0x1DA69AC", VA = "0x1DA79AC")]
	private static void InitThreadPool()
	{
	}

	[Token(Token = "0x600034D")]
	[Address(RVA = "0x1DA4498", Offset = "0x1DA3498", VA = "0x1DA4498")]
	private static void ExecuteWorks()
	{
	}

	[Token(Token = "0x600034E")]
	[Address(RVA = "0x1DA7B3C", Offset = "0x1DA6B3C", VA = "0x1DA7B3C")]
	public DynamicBone()
	{
	}
}
