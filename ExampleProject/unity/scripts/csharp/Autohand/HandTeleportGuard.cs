using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

namespace Autohand;

[Token(Token = "0x2000112")]
[DefaultExecutionOrder(1000)]
public class HandTeleportGuard : MonoBehaviour
{
	[Token(Token = "0x4000790")]
	[FieldOffset(Offset = "0x20")]
	[Header("Helps prevent hand from passing through static collision boundries")]
	public Hand hand;

	[Token(Token = "0x4000791")]
	[FieldOffset(Offset = "0x28")]
	[Header("Guard Settings")]
	[Tooltip("The mask of things the guarding will ignore, if left on default or empty, will default to ignoring recommended Auto Hand layers")]
	public LayerMask ignoreMask;

	[Token(Token = "0x4000792")]
	[FieldOffset(Offset = "0x2C")]
	[Tooltip("The amount of distance change required in one frame or fixed udpate to activate the teleport guard")]
	public float buffer;

	[Token(Token = "0x4000793")]
	[FieldOffset(Offset = "0x30")]
	[Tooltip("Whether this should always run or only run when activated by the teleporter")]
	public bool alwaysRun;

	[Token(Token = "0x4000794")]
	[FieldOffset(Offset = "0x31")]
	[FormerlySerializedAs("strict")]
	[Tooltip("If true hands wont teleport return when past the max distance if something is in the way")]
	public bool ignoreMaxHandDistance;

	[Token(Token = "0x4000795")]
	[FieldOffset(Offset = "0x34")]
	private Vector3 deltaHandPos;

	[Token(Token = "0x4000796")]
	[FieldOffset(Offset = "0x40")]
	private Vector3 deltaHandFixedPos;

	[Token(Token = "0x60006B5")]
	[Address(RVA = "0x1DE4D80", Offset = "0x1DE3D80", VA = "0x1DE4D80")]
	private void Awake()
	{
	}

	[Token(Token = "0x60006B6")]
	[Address(RVA = "0x1DE503C", Offset = "0x1DE403C", VA = "0x1DE503C")]
	private void Update()
	{
	}

	[Token(Token = "0x60006B7")]
	[Address(RVA = "0x1DE5584", Offset = "0x1DE4584", VA = "0x1DE5584")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x60006B8")]
	[Address(RVA = "0x1DE51F8", Offset = "0x1DE41F8", VA = "0x1DE51F8")]
	public void TeleportProtection(Vector3 fromPos, Vector3 toPos)
	{
	}

	[Token(Token = "0x60006B9")]
	[Address(RVA = "0x1DE5740", Offset = "0x1DE4740", VA = "0x1DE5740")]
	public HandTeleportGuard()
	{
	}
}
