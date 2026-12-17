using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Serializable]
[Token(Token = "0x2000148")]
[RequireComponent(typeof(Rigidbody))]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/extras/magnetic-forces")]
public class MagneticSource : MonoBehaviour
{
	[Token(Token = "0x4000915")]
	[FieldOffset(Offset = "0x20")]
	public MagnetEffect magneticEffect;

	[Token(Token = "0x4000916")]
	[FieldOffset(Offset = "0x24")]
	public float strength;

	[Token(Token = "0x4000917")]
	[FieldOffset(Offset = "0x28")]
	public float radius;

	[Token(Token = "0x4000918")]
	[FieldOffset(Offset = "0x2C")]
	public ForceMode forceMode;

	[Token(Token = "0x4000919")]
	[FieldOffset(Offset = "0x30")]
	public AnimationCurve forceDistanceCurce;

	[Token(Token = "0x400091A")]
	[FieldOffset(Offset = "0x38")]
	public int magneticIndex;

	[Token(Token = "0x400091B")]
	[FieldOffset(Offset = "0x40")]
	public UnityMagneticEvent magneticEnter;

	[Token(Token = "0x400091C")]
	[FieldOffset(Offset = "0x48")]
	public UnityMagneticEvent magneticExit;

	[Token(Token = "0x400091D")]
	[FieldOffset(Offset = "0x50")]
	private Rigidbody body;

	[Token(Token = "0x400091E")]
	[FieldOffset(Offset = "0x58")]
	private List<MagneticBody> magneticBodies;

	[Token(Token = "0x400091F")]
	[FieldOffset(Offset = "0x60")]
	private float radiusScale;

	[Token(Token = "0x600083D")]
	[Address(RVA = "0x1E02038", Offset = "0x1E01038", VA = "0x1E02038")]
	private void Start()
	{
	}

	[Token(Token = "0x600083E")]
	[Address(RVA = "0x1E02140", Offset = "0x1E01140", VA = "0x1E02140")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x600083F")]
	[Address(RVA = "0x1E02524", Offset = "0x1E01524", VA = "0x1E02524")]
	private void OnTriggerEnter(Collider other)
	{
	}

	[Token(Token = "0x6000840")]
	[Address(RVA = "0x1E026E0", Offset = "0x1E016E0", VA = "0x1E026E0")]
	private void OnTriggerExit(Collider other)
	{
	}

	[Token(Token = "0x6000841")]
	[Address(RVA = "0x1E0283C", Offset = "0x1E0183C", VA = "0x1E0283C")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x6000842")]
	[Address(RVA = "0x1E02928", Offset = "0x1E01928", VA = "0x1E02928")]
	public MagneticSource()
	{
	}
}
