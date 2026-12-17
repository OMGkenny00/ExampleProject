using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000CD")]
[RequireComponent(typeof(AutoGun))]
public class AutoGunEffects : MonoBehaviour
{
	[Token(Token = "0x40004C6")]
	[FieldOffset(Offset = "0x20")]
	[AutoSmallHeader("Visual Effects", 0, 0)]
	public bool ignoreMe3;

	[Token(Token = "0x40004C7")]
	[FieldOffset(Offset = "0x21")]
	[Tooltip("Whether or not racking the slide with a bullet already in the chamber ejects that bullet or not")]
	public bool ejectUnfiredBullet;

	[Token(Token = "0x40004C8")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("This is the unfired bullet prefab that will be instantiated and ejected if the 'ejectUnfiredBullet' value is true and the slide is racked while full")]
	public GameObject bullet;

	[Token(Token = "0x40004C9")]
	[FieldOffset(Offset = "0x30")]
	[Tooltip("This is the fired bullet shell prefab that will be instantiated and ejected if the when the gun is shot")]
	public GameObject bulletShell;

	[Token(Token = "0x40004CA")]
	[FieldOffset(Offset = "0x38")]
	[Tooltip("Particle effect that plays from the gun aim transform on shoot")]
	public ParticleSystem shootParticle;

	[Token(Token = "0x40004CB")]
	[FieldOffset(Offset = "0x40")]
	[Tooltip("The lifetime of the ejected bullets before they are added to the pool")]
	public float ejectedBulletLifetime;

	[Token(Token = "0x40004CC")]
	[FieldOffset(Offset = "0x48")]
	[Tooltip("The position and rotation where the bullets are instantiated")]
	public Transform shellEjectionSpawnPoint;

	[Token(Token = "0x40004CD")]
	[FieldOffset(Offset = "0x50")]
	[Tooltip("The forward direction of this point represents the direction the shells should be ejected")]
	public Transform shellEjectionDirection;

	[Token(Token = "0x40004CE")]
	[FieldOffset(Offset = "0x58")]
	[Tooltip("The amount of force to add to the ejected bullet")]
	public float shellEjectionForce;

	[Token(Token = "0x40004CF")]
	[FieldOffset(Offset = "0x5C")]
	[AutoSmallHeader("Sound Effects", 0, 0)]
	public bool ignoreMe4;

	[Token(Token = "0x40004D0")]
	[FieldOffset(Offset = "0x60")]
	[Tooltip("This sound will play when a bullet is fired")]
	public AudioSource shootSound;

	[Token(Token = "0x40004D1")]
	[FieldOffset(Offset = "0x68")]
	[Tooltip("This sound will play when a the trigger is pressed and there is nothing to shoot")]
	public AudioSource emptyShootSound;

	[Token(Token = "0x40004D2")]
	[FieldOffset(Offset = "0x70")]
	private Dictionary<GameObject, float> bulletLifetimeTracker;

	[Token(Token = "0x40004D3")]
	[FieldOffset(Offset = "0x78")]
	private Dictionary<GameObject, float> shellLifetimeTracker;

	[Token(Token = "0x40004D4")]
	[FieldOffset(Offset = "0x80")]
	private List<GameObject> bulletPool;

	[Token(Token = "0x40004D5")]
	[FieldOffset(Offset = "0x88")]
	private List<GameObject> bulletShellPool;

	[Token(Token = "0x40004D6")]
	[FieldOffset(Offset = "0x90")]
	private List<ParticleSystem> activeParticlePool;

	[Token(Token = "0x40004D7")]
	[FieldOffset(Offset = "0x98")]
	private List<ParticleSystem> inactiveParticlePool;

	[Token(Token = "0x40004D8")]
	[FieldOffset(Offset = "0xA0")]
	private AutoGun gun;

	[Token(Token = "0x600045D")]
	[Address(RVA = "0x1DB8DF0", Offset = "0x1DB7DF0", VA = "0x1DB8DF0")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600045E")]
	[Address(RVA = "0x1DB8FA0", Offset = "0x1DB7FA0", VA = "0x1DB8FA0")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600045F")]
	[Address(RVA = "0x1DB9114", Offset = "0x1DB8114", VA = "0x1DB9114")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x6000460")]
	[Address(RVA = "0x1DB971C", Offset = "0x1DB871C", VA = "0x1DB971C")]
	private void CreateShootParticle()
	{
	}

	[Token(Token = "0x6000461")]
	[Address(RVA = "0x1DB98B4", Offset = "0x1DB88B4", VA = "0x1DB98B4")]
	private void OnShoot(AutoGun gun)
	{
	}

	[Token(Token = "0x6000462")]
	[Address(RVA = "0x1DB98F4", Offset = "0x1DB88F4", VA = "0x1DB98F4")]
	private void OnEmptyShoot(AutoGun gun)
	{
	}

	[Token(Token = "0x6000463")]
	[Address(RVA = "0x1DB9928", Offset = "0x1DB8928", VA = "0x1DB9928")]
	private void OnSlideLoaded(AutoGun gun, SlideLoadType loadType)
	{
	}

	[Token(Token = "0x6000464")]
	[Address(RVA = "0x1DB9E7C", Offset = "0x1DB8E7C", VA = "0x1DB9E7C")]
	public void EjectBullet()
	{
	}

	[Token(Token = "0x6000465")]
	[Address(RVA = "0x1DB9B34", Offset = "0x1DB8B34", VA = "0x1DB9B34")]
	public void EjectShell()
	{
	}

	[Token(Token = "0x6000466")]
	[Address(RVA = "0x1DB912C", Offset = "0x1DB812C", VA = "0x1DB912C")]
	private void CheckBulletLifetime()
	{
	}

	[Token(Token = "0x6000467")]
	[Address(RVA = "0x1DB9558", Offset = "0x1DB8558", VA = "0x1DB9558")]
	private void CheckParticlPlaying()
	{
	}

	[Token(Token = "0x6000468")]
	[Address(RVA = "0x1DBA1C4", Offset = "0x1DB91C4", VA = "0x1DBA1C4")]
	public AutoGunEffects()
	{
	}
}
