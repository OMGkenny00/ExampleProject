using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace Autohand.Demo;

[Token(Token = "0x2000178")]
public class Grenade : MonoBehaviour
{
	[Token(Token = "0x4000A5C")]
	[FieldOffset(Offset = "0x20")]
	public Grabbable grenade;

	[Token(Token = "0x4000A5D")]
	[FieldOffset(Offset = "0x28")]
	public Grabbable pin;

	[Token(Token = "0x4000A5E")]
	[FieldOffset(Offset = "0x30")]
	public ConfigurableJoint pinJoint;

	[Token(Token = "0x4000A5F")]
	[FieldOffset(Offset = "0x38")]
	public float explosionDelay;

	[Token(Token = "0x4000A60")]
	[FieldOffset(Offset = "0x3C")]
	public bool startDelayOnRelease;

	[Token(Token = "0x4000A61")]
	[FieldOffset(Offset = "0x40")]
	public float explosionForce;

	[Token(Token = "0x4000A62")]
	[FieldOffset(Offset = "0x44")]
	public float explosionRadius;

	[Token(Token = "0x4000A63")]
	[FieldOffset(Offset = "0x48")]
	public float pinJointStrength;

	[Token(Token = "0x4000A64")]
	[FieldOffset(Offset = "0x50")]
	public GameObject explosionEffect;

	[Token(Token = "0x4000A65")]
	[FieldOffset(Offset = "0x58")]
	public UnityEvent pinBreakEvent;

	[Token(Token = "0x4000A66")]
	[FieldOffset(Offset = "0x60")]
	public UnityEvent explosionEvent;

	[Token(Token = "0x6000916")]
	[Address(RVA = "0x1E0DF6C", Offset = "0x1E0CF6C", VA = "0x1E0DF6C")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000917")]
	[Address(RVA = "0x1E0E36C", Offset = "0x1E0D36C", VA = "0x1E0E36C")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000918")]
	[Address(RVA = "0x1E0E5E8", Offset = "0x1E0D5E8", VA = "0x1E0E5E8")]
	private void OnGrenadeGrab(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x6000919")]
	[Address(RVA = "0x1E0E664", Offset = "0x1E0D664", VA = "0x1E0E664")]
	private void OnGrenadeRelease(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x600091A")]
	[Address(RVA = "0x1E0E75C", Offset = "0x1E0D75C", VA = "0x1E0E75C")]
	private void OnPinGrab(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x600091B")]
	[Address(RVA = "0x1E0E7E4", Offset = "0x1E0D7E4", VA = "0x1E0E7E4")]
	private void OnPinRelease(Hand hand, Grabbable grab)
	{
	}

	[Token(Token = "0x600091C")]
	[Address(RVA = "0x1E0E870", Offset = "0x1E0D870", VA = "0x1E0E870")]
	private void OnJointBreak(float breakForce)
	{
	}

	[Token(Token = "0x600091D")]
	[Address(RVA = "0x1E0E8C8", Offset = "0x1E0D8C8", VA = "0x1E0E8C8")]
	private void CheckJointBreak()
	{
	}

	[Token(Token = "0x600091E")]
	[Address(RVA = "0x1E0E9A8", Offset = "0x1E0D9A8", VA = "0x1E0E9A8")]
	private void Explode()
	{
	}

	[Token(Token = "0x600091F")]
	[Address(RVA = "0x1E0EE6C", Offset = "0x1E0DE6C", VA = "0x1E0EE6C")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x6000920")]
	[Address(RVA = "0x1E0EF20", Offset = "0x1E0DF20", VA = "0x1E0EF20")]
	public Grenade()
	{
	}
}
