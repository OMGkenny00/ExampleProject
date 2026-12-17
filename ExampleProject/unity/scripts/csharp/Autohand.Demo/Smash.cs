using Il2CppDummyDll;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Events;

namespace Autohand.Demo;

[Token(Token = "0x2000194")]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/extras/smashing")]
public class Smash : MonoBehaviour
{
	[Token(Token = "0x4000AC4")]
	[FieldOffset(Offset = "0x20")]
	[Header("Smash Options")]
	[Tooltip("Required velocity magnitude from Smasher to smash")]
	public float smashForce;

	[Token(Token = "0x4000AC5")]
	[FieldOffset(Offset = "0x24")]
	[Tooltip("Whether or not to destroy this object on smash")]
	public bool destroyOnSmash;

	[Token(Token = "0x4000AC6")]
	[FieldOffset(Offset = "0x25")]
	[Tooltip("Whether or not to release this object on smash")]
	[HideIf("destroyOnSmash")]
	public bool releaseOnSmash;

	[Token(Token = "0x4000AC7")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("Plays this effect on smash")]
	[Header("Particle Effect")]
	public ParticleSystem effect;

	[Token(Token = "0x4000AC8")]
	[FieldOffset(Offset = "0x30")]
	[Tooltip("Whether or not to instantiates a new a particle system on smash")]
	public bool createNewEffect;

	[Token(Token = "0x4000AC9")]
	[FieldOffset(Offset = "0x31")]
	[Tooltip("Whether or not to apply rigidbody velocity to particle velocity on smash")]
	public bool applyVelocityOnSmash;

	[Token(Token = "0x4000ACA")]
	[FieldOffset(Offset = "0x38")]
	[Header("Sound Options")]
	public AudioClip smashSound;

	[Token(Token = "0x4000ACB")]
	[FieldOffset(Offset = "0x40")]
	public float smashVolume;

	[Token(Token = "0x4000ACC")]
	[FieldOffset(Offset = "0x48")]
	[Header("Event")]
	public UnityEvent OnSmash;

	[Token(Token = "0x4000ACD")]
	[FieldOffset(Offset = "0x50")]
	public SmashEvent OnSmashEvent;

	[Token(Token = "0x4000ACE")]
	[FieldOffset(Offset = "0x58")]
	internal Grabbable grabbable;

	[Token(Token = "0x6000995")]
	[Address(RVA = "0x1E1513C", Offset = "0x1E1413C", VA = "0x1E1513C")]
	public void Start()
	{
	}

	[Token(Token = "0x6000996")]
	[Address(RVA = "0x1E153DC", Offset = "0x1E143DC", VA = "0x1E153DC")]
	public void DelayedSmash(float delay)
	{
	}

	[Token(Token = "0x6000997")]
	[Address(RVA = "0x1E0F77C", Offset = "0x1E0E77C", VA = "0x1E0F77C")]
	public void DoSmash()
	{
	}

	[Token(Token = "0x6000998")]
	[Address(RVA = "0x1E15438", Offset = "0x1E14438", VA = "0x1E15438")]
	public void DoSmash(Smasher smash)
	{
	}

	[Token(Token = "0x6000999")]
	[Address(RVA = "0x1E157D8", Offset = "0x1E147D8", VA = "0x1E157D8")]
	public Smash()
	{
	}
}
