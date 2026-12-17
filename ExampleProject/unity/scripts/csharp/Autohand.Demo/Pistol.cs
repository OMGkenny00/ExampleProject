using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x200017B")]
public class Pistol : MonoBehaviour
{
	[Token(Token = "0x4000A6D")]
	[FieldOffset(Offset = "0x20")]
	public Rigidbody body;

	[Token(Token = "0x4000A6E")]
	[FieldOffset(Offset = "0x28")]
	public Transform barrelTip;

	[Token(Token = "0x4000A6F")]
	[FieldOffset(Offset = "0x30")]
	public float hitPower;

	[Token(Token = "0x4000A70")]
	[FieldOffset(Offset = "0x34")]
	public float recoilPower;

	[Token(Token = "0x4000A71")]
	[FieldOffset(Offset = "0x38")]
	public float range;

	[Token(Token = "0x4000A72")]
	[FieldOffset(Offset = "0x3C")]
	public LayerMask layer;

	[Token(Token = "0x4000A73")]
	[FieldOffset(Offset = "0x40")]
	public AudioClip shootSound;

	[Token(Token = "0x4000A74")]
	[FieldOffset(Offset = "0x48")]
	public float shootVolume;

	[Token(Token = "0x6000925")]
	[Address(RVA = "0x1E0F1E4", Offset = "0x1E0E1E4", VA = "0x1E0F1E4")]
	private void Start()
	{
	}

	[Token(Token = "0x6000926")]
	[Address(RVA = "0x1E0F2CC", Offset = "0x1E0E2CC", VA = "0x1E0F2CC")]
	public void Shoot()
	{
	}

	[Token(Token = "0x6000927")]
	[Address(RVA = "0x1E0F784", Offset = "0x1E0E784", VA = "0x1E0F784")]
	public Pistol()
	{
	}
}
