using System.Collections.Generic;
using Autohand;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000002")]
public class BreastGrab : MonoBehaviour
{
	[Token(Token = "0x4000001")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private DynamicBone dbBone;

	[Token(Token = "0x4000002")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private float grabStiffness;

	[Token(Token = "0x4000003")]
	[FieldOffset(Offset = "0x2C")]
	[SerializeField]
	private float releaseStiffness;

	[Token(Token = "0x4000004")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private float gravityMagnitude;

	[Token(Token = "0x4000005")]
	[FieldOffset(Offset = "0x38")]
	private CharacterManager charaMgr;

	[Token(Token = "0x4000006")]
	[FieldOffset(Offset = "0x40")]
	private List<DynamicBoneColliderBase> dbColliders;

	[Token(Token = "0x4000007")]
	[FieldOffset(Offset = "0x48")]
	private Quaternion animateBreastQ;

	[Token(Token = "0x4000008")]
	[FieldOffset(Offset = "0x58")]
	private Hand grabbingHand;

	[Token(Token = "0x4000009")]
	[FieldOffset(Offset = "0x60")]
	private AudioSource audioSource;

	[Token(Token = "0x400000A")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private AudioClip grabStart;

	[Token(Token = "0x400000B")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private AudioClip grabEnd;

	[Token(Token = "0x400000C")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private AudioClip grabMove;

	[Token(Token = "0x400000D")]
	[FieldOffset(Offset = "0x80")]
	private float[] frameDistList;

	[Token(Token = "0x400000E")]
	[FieldOffset(Offset = "0x88")]
	private Vector3 prevFrameHandPos;

	[Token(Token = "0x400000F")]
	[FieldOffset(Offset = "0x94")]
	private float checkDistTime;

	[Token(Token = "0x4000010")]
	[FieldOffset(Offset = "0x98")]
	private int distListIndex;

	[Token(Token = "0x4000011")]
	[FieldOffset(Offset = "0xA0")]
	private ReactionManager reaction;

	[Token(Token = "0x6000001")]
	[Address(RVA = "0x1D7F15C", Offset = "0x1D7E15C", VA = "0x1D7F15C")]
	private void Start()
	{
	}

	[Token(Token = "0x6000002")]
	[Address(RVA = "0x1D7F54C", Offset = "0x1D7E54C", VA = "0x1D7F54C")]
	private void SetAnimateQ()
	{
	}

	[Token(Token = "0x6000003")]
	[Address(RVA = "0x1D7F584", Offset = "0x1D7E584", VA = "0x1D7F584")]
	private void UpdateGravity()
	{
	}

	[Token(Token = "0x6000004")]
	[Address(RVA = "0x1D7FD08", Offset = "0x1D7ED08", VA = "0x1D7FD08")]
	public void StartGrab(Hand hand, Grabbable _)
	{
	}

	[Token(Token = "0x6000005")]
	[Address(RVA = "0x1D7FD68", Offset = "0x1D7ED68", VA = "0x1D7FD68")]
	public void EndGrab(Hand _h, Grabbable _g)
	{
	}

	[Token(Token = "0x6000006")]
	[Address(RVA = "0x1D7FE14", Offset = "0x1D7EE14", VA = "0x1D7FE14")]
	public BreastGrab()
	{
	}
}
