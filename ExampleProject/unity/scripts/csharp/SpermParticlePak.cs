using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20000AB")]
public class SpermParticlePak : MonoBehaviour
{
	[Token(Token = "0x4000416")]
	[FieldOffset(Offset = "0x20")]
	private ParticleSystem ps;

	[Token(Token = "0x4000417")]
	[FieldOffset(Offset = "0x28")]
	private List<ParticleSystem.Particle> enter;

	[Token(Token = "0x60003DD")]
	[Address(RVA = "0x1DB1AC4", Offset = "0x1DB0AC4", VA = "0x1DB1AC4")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60003DE")]
	[Address(RVA = "0x1DB1B1C", Offset = "0x1DB0B1C", VA = "0x1DB1B1C")]
	private void OnParticleTrigger()
	{
	}

	[Token(Token = "0x60003DF")]
	[Address(RVA = "0x1DB1CD4", Offset = "0x1DB0CD4", VA = "0x1DB1CD4")]
	private void Update()
	{
	}

	[Token(Token = "0x60003E0")]
	[Address(RVA = "0x1DB1D14", Offset = "0x1DB0D14", VA = "0x1DB1D14")]
	public SpermParticlePak()
	{
	}
}
