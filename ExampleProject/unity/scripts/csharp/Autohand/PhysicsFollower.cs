using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x2000149")]
[DefaultExecutionOrder(-1)]
[RequireComponent(typeof(Rigidbody))]
public class PhysicsFollower : MonoBehaviour
{
	[Token(Token = "0x4000920")]
	[FieldOffset(Offset = "0x20")]
	[Header("Follow Settings")]
	[Space]
	[Tooltip("Follow target, the hand will always try to match this transforms rotation and position with rigidbody movements")]
	public Transform follow;

	[Token(Token = "0x4000921")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("Stops hand physics follow - to freeze from all forces change rigidbody to kinematic or change rigidbody constraints")]
	public bool freezePos;

	[Token(Token = "0x4000922")]
	[FieldOffset(Offset = "0x29")]
	[Tooltip("Stops hand physics follow - to freeze from all forces change rigidbody to kinematic or change rigidbody constraints")]
	public bool freezeRot;

	[Token(Token = "0x4000923")]
	[FieldOffset(Offset = "0x2C")]
	[Tooltip("This will offset the position without offsetting the rotation pivot")]
	public Vector3 followPositionOffset;

	[Token(Token = "0x4000924")]
	[FieldOffset(Offset = "0x38")]
	public Vector3 rotationOffset;

	[Token(Token = "0x4000925")]
	[FieldOffset(Offset = "0x44")]
	[Min(0f)]
	[Tooltip("Follow target speed (This will cause jittering if turned too high)")]
	public float followPositionStrength;

	[Token(Token = "0x4000926")]
	[FieldOffset(Offset = "0x48")]
	[Tooltip("Follow target rotation speed (This will cause jittering if turned too high)")]
	[Min(0f)]
	public float followRotationStrength;

	[Token(Token = "0x4000927")]
	[FieldOffset(Offset = "0x4C")]
	[Tooltip("The maximum allowed velocity of the hand")]
	[Min(0f)]
	public float maxVelocity;

	[Token(Token = "0x4000928")]
	[FieldOffset(Offset = "0x50")]
	internal Rigidbody body;

	[Token(Token = "0x4000929")]
	[FieldOffset(Offset = "0x58")]
	private Transform moveTo;

	[Token(Token = "0x6000843")]
	[Address(RVA = "0x1E029E4", Offset = "0x1E019E4", VA = "0x1E029E4")]
	public void Start()
	{
	}

	[Token(Token = "0x6000844")]
	[Address(RVA = "0x1E029F0", Offset = "0x1E019F0", VA = "0x1E029F0", Slot = "4")]
	public virtual void Set()
	{
	}

	[Token(Token = "0x6000845")]
	[Address(RVA = "0x1E02BC4", Offset = "0x1E01BC4", VA = "0x1E02BC4")]
	public void Update()
	{
	}

	[Token(Token = "0x6000846")]
	[Address(RVA = "0x1E02BD0", Offset = "0x1E01BD0", VA = "0x1E02BD0", Slot = "5")]
	protected virtual void OnUpdate()
	{
	}

	[Token(Token = "0x6000847")]
	[Address(RVA = "0x1E02D88", Offset = "0x1E01D88", VA = "0x1E02D88")]
	public void FixedUpdate()
	{
	}

	[Token(Token = "0x6000848")]
	[Address(RVA = "0x1E02D94", Offset = "0x1E01D94", VA = "0x1E02D94", Slot = "6")]
	protected virtual void OnFixedUpdate()
	{
	}

	[Token(Token = "0x6000849")]
	[Address(RVA = "0x1E02F7C", Offset = "0x1E01F7C", VA = "0x1E02F7C", Slot = "7")]
	internal virtual void MoveTo()
	{
	}

	[Token(Token = "0x600084A")]
	[Address(RVA = "0x1E031CC", Offset = "0x1E021CC", VA = "0x1E031CC", Slot = "8")]
	internal virtual void TorqueTo()
	{
	}

	[Token(Token = "0x600084B")]
	[Address(RVA = "0x1E03614", Offset = "0x1E02614", VA = "0x1E03614")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x600084C")]
	[Address(RVA = "0x1E03688", Offset = "0x1E02688", VA = "0x1E03688")]
	public PhysicsFollower()
	{
	}
}
