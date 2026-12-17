using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000CE")]
[RequireComponent(typeof(Rigidbody))]
public class AutoGunTarget : MonoBehaviour
{
	[Token(Token = "0x40004D9")]
	[FieldOffset(Offset = "0x20")]
	public GameObject hitDecal;

	[Token(Token = "0x40004DA")]
	[FieldOffset(Offset = "0x28")]
	public ParticleSystem hitParticle;

	[Token(Token = "0x40004DB")]
	[FieldOffset(Offset = "0x30")]
	public float hitDecalLifetime;

	[Token(Token = "0x40004DC")]
	[FieldOffset(Offset = "0x38")]
	public UnityGunHitEvent OnShotEvent;

	[Token(Token = "0x40004DD")]
	[FieldOffset(Offset = "0x40")]
	private Dictionary<GameObject, float> decalLifetimeTracker;

	[Token(Token = "0x40004DE")]
	[FieldOffset(Offset = "0x48")]
	private List<GameObject> decalPool;

	[Token(Token = "0x40004DF")]
	[FieldOffset(Offset = "0x50")]
	private List<ParticleSystem> inactiveParticlePool;

	[Token(Token = "0x40004E0")]
	[FieldOffset(Offset = "0x58")]
	private List<ParticleSystem> activeParticlePool;

	[Token(Token = "0x6000469")]
	[Address(RVA = "0x1DBA378", Offset = "0x1DB9378", VA = "0x1DBA378", Slot = "4")]
	public virtual void OnShot(AutoGun gun, RaycastHit hit)
	{
	}

	[Token(Token = "0x600046A")]
	[Address(RVA = "0x1DBA714", Offset = "0x1DB9714", VA = "0x1DBA714")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x600046B")]
	[Address(RVA = "0x1DBA440", Offset = "0x1DB9440", VA = "0x1DBA440")]
	private void CreateHitParticle(RaycastHit hit)
	{
	}

	[Token(Token = "0x600046C")]
	[Address(RVA = "0x1DBA5D4", Offset = "0x1DB95D4", VA = "0x1DBA5D4")]
	private void CreateHitDecal(RaycastHit hit)
	{
	}

	[Token(Token = "0x600046D")]
	[Address(RVA = "0x1DBA72C", Offset = "0x1DB972C", VA = "0x1DBA72C")]
	private void CheckDecalLifetime()
	{
	}

	[Token(Token = "0x600046E")]
	[Address(RVA = "0x1DBA9A4", Offset = "0x1DB99A4", VA = "0x1DBA9A4")]
	private void CheckParticlPlaying()
	{
	}

	[Token(Token = "0x600046F")]
	[Address(RVA = "0x1DBAB68", Offset = "0x1DB9B68", VA = "0x1DBAB68")]
	public AutoGunTarget()
	{
	}
}
