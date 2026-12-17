using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000FC")]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/hand/finger-component")]
public class Finger : MonoBehaviour
{
	[Token(Token = "0x40006AE")]
	[FieldOffset(Offset = "0x20")]
	[Tooltip("This transfrom will represent the tip/stopper of the finger")]
	[Header("Tips")]
	public Transform tip;

	[Token(Token = "0x40006AF")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("This determines the radius of the spherecast check when bending fingers")]
	public float tipRadius;

	[Token(Token = "0x40006B0")]
	[FieldOffset(Offset = "0x2C")]
	[Range(0f, 1f)]
	[Tooltip("This will offset the fingers bend (0 is no bend, 1 is full bend)")]
	public float bendOffset;

	[Token(Token = "0x40006B1")]
	[FieldOffset(Offset = "0x30")]
	public float fingerSmoothSpeed;

	[Token(Token = "0x40006B2")]
	[FieldOffset(Offset = "0x34")]
	[HideInInspector]
	public float secondaryOffset;

	[Token(Token = "0x40006B3")]
	[FieldOffset(Offset = "0x38")]
	private float currBendOffset;

	[Token(Token = "0x40006B4")]
	[FieldOffset(Offset = "0x3C")]
	private float bend;

	[Token(Token = "0x40006B5")]
	[FieldOffset(Offset = "0x40")]
	[HideInInspector]
	[SerializeField]
	private Quaternion[] minGripRotPose;

	[Token(Token = "0x40006B6")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[HideInInspector]
	private Vector3[] minGripPosPose;

	[Token(Token = "0x40006B7")]
	[FieldOffset(Offset = "0x50")]
	[HideInInspector]
	[SerializeField]
	private Quaternion[] maxGripRotPose;

	[Token(Token = "0x40006B8")]
	[FieldOffset(Offset = "0x58")]
	[HideInInspector]
	[SerializeField]
	private Vector3[] maxGripPosPose;

	[Token(Token = "0x40006B9")]
	[FieldOffset(Offset = "0x60")]
	[HideInInspector]
	[SerializeField]
	private Transform[] fingerJoints;

	[Token(Token = "0x40006BA")]
	[FieldOffset(Offset = "0x68")]
	private float lastHitBend;

	[Token(Token = "0x40006BB")]
	[FieldOffset(Offset = "0x70")]
	private Collider[] results;

	[Token(Token = "0x1700008E")]
	public Transform[] FingerJoints
	{
		[Token(Token = "0x60005A8")]
		[Address(RVA = "0x1DD19DC", Offset = "0x1DD09DC", VA = "0x1DD19DC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60005A9")]
	[Address(RVA = "0x1DD19E4", Offset = "0x1DD09E4", VA = "0x1DD19E4")]
	private void Update()
	{
	}

	[Token(Token = "0x60005AA")]
	[Address(RVA = "0x1DD1A58", Offset = "0x1DD0A58", VA = "0x1DD1A58")]
	public bool BendFingerUntilHit(int steps, int layermask)
	{
		return default;
	}

	[Token(Token = "0x60005AB")]
	[Address(RVA = "0x1DD20D8", Offset = "0x1DD10D8", VA = "0x1DD20D8")]
	public bool UpdateFingerBend(float bend, int layermask)
	{
		return default;
	}

	[Token(Token = "0x60005AC")]
	[Address(RVA = "0x1DD238C", Offset = "0x1DD138C", VA = "0x1DD238C")]
	public void UpdateFinger()
	{
	}

	[Token(Token = "0x60005AD")]
	[Address(RVA = "0x1DD2514", Offset = "0x1DD1514", VA = "0x1DD2514")]
	public void UpdateFinger(float bend)
	{
	}

	[Token(Token = "0x60005AE")]
	[Address(RVA = "0x1DD26A0", Offset = "0x1DD16A0", VA = "0x1DD26A0")]
	public void SetFingerBend(float bend)
	{
	}

	[Token(Token = "0x60005AF")]
	[Address(RVA = "0x1DD282C", Offset = "0x1DD182C", VA = "0x1DD282C")]
	public void SetCurrentFingerBend(float bend)
	{
	}

	[Token(Token = "0x60005B0")]
	[Address(RVA = "0x1DD19E8", Offset = "0x1DD09E8", VA = "0x1DD19E8")]
	private void SlowBend()
	{
	}

	[Token(Token = "0x60005B1")]
	[Address(RVA = "0x1DD1FF0", Offset = "0x1DD0FF0", VA = "0x1DD1FF0")]
	[ContextMenu("ResetBend")]
	public void ResetBend()
	{
	}

	[Token(Token = "0x60005B2")]
	[Address(RVA = "0x1DD29B8", Offset = "0x1DD19B8", VA = "0x1DD29B8")]
	[ContextMenu("Grip")]
	public void Grip()
	{
	}

	[Token(Token = "0x60005B3")]
	[Address(RVA = "0x1DD2AA0", Offset = "0x1DD1AA0", VA = "0x1DD2AA0")]
	public float GetLastHitBend()
	{
		return default;
	}

	[Token(Token = "0x60005B4")]
	[Address(RVA = "0x1DD2AA8", Offset = "0x1DD1AA8", VA = "0x1DD2AA8")]
	[ContextMenu("Set Open Finger Pose")]
	public void SetMinPose()
	{
	}

	[Token(Token = "0x60005B5")]
	[Address(RVA = "0x1DD2DE8", Offset = "0x1DD1DE8", VA = "0x1DD2DE8")]
	[ContextMenu("Set Closed Finger Pose")]
	public void SetMaxPose()
	{
	}

	[Token(Token = "0x60005B6")]
	[Address(RVA = "0x1DD3128", Offset = "0x1DD2128", VA = "0x1DD3128")]
	public void CopyPose(Finger finger)
	{
	}

	[Token(Token = "0x60005B7")]
	[Address(RVA = "0x1DD32DC", Offset = "0x1DD22DC", VA = "0x1DD32DC")]
	public bool IsMinPoseSaved()
	{
		return default;
	}

	[Token(Token = "0x60005B8")]
	[Address(RVA = "0x1DD3300", Offset = "0x1DD2300", VA = "0x1DD3300")]
	public bool IsMaxPoseSaved()
	{
		return default;
	}

	[Token(Token = "0x60005B9")]
	[Address(RVA = "0x1DD3324", Offset = "0x1DD2324", VA = "0x1DD3324")]
	public float GetCurrentBend()
	{
		return default;
	}

	[Token(Token = "0x60005BA")]
	[Address(RVA = "0x1DD3330", Offset = "0x1DD2330", VA = "0x1DD3330")]
	private void OnDrawGizmos()
	{
	}

	[Token(Token = "0x60005BB")]
	[Address(RVA = "0x1DD33E4", Offset = "0x1DD23E4", VA = "0x1DD33E4")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x60005BC")]
	[Address(RVA = "0x1DD3560", Offset = "0x1DD2560", VA = "0x1DD3560")]
	public Finger()
	{
	}
}
