using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace Autohand;

[Token(Token = "0x200014A")]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/extras/stabbing")]
public class Stabbable : MonoBehaviour
{
	[Token(Token = "0x400092A")]
	[FieldOffset(Offset = "0x20")]
	public Rigidbody body;

	[Token(Token = "0x400092B")]
	[FieldOffset(Offset = "0x28")]
	public Grabbable grabbable;

	[Token(Token = "0x400092C")]
	[FieldOffset(Offset = "0x30")]
	[Tooltip("The index that must match the stabbers index to allow stabbing")]
	public int stabIndex;

	[Token(Token = "0x400092D")]
	[FieldOffset(Offset = "0x34")]
	public int maxStabbers;

	[Token(Token = "0x400092E")]
	[FieldOffset(Offset = "0x38")]
	public float positionDamper;

	[Token(Token = "0x400092F")]
	[FieldOffset(Offset = "0x3C")]
	public float rotationDamper;

	[Token(Token = "0x4000930")]
	[FieldOffset(Offset = "0x40")]
	public bool parentOnStab;

	[Token(Token = "0x4000931")]
	[FieldOffset(Offset = "0x48")]
	[Header("Events")]
	public UnityEvent StartStab;

	[Token(Token = "0x4000932")]
	[FieldOffset(Offset = "0x50")]
	public UnityEvent EndStab;

	[Token(Token = "0x4000933")]
	[FieldOffset(Offset = "0x58")]
	public StabEvent StartStabEvent;

	[Token(Token = "0x4000934")]
	[FieldOffset(Offset = "0x60")]
	public StabEvent EndStabEvent;

	[Token(Token = "0x4000935")]
	[FieldOffset(Offset = "0x68")]
	private int currentStabs;

	[Token(Token = "0x4000936")]
	[FieldOffset(Offset = "0x70")]
	private List<Stabber> stabbing;

	[Token(Token = "0x4000937")]
	[FieldOffset(Offset = "0x78")]
	private Transform stabParent;

	[Token(Token = "0x600084D")]
	[Address(RVA = "0x1E036A0", Offset = "0x1E026A0", VA = "0x1E036A0")]
	public void Start()
	{
	}

	[Token(Token = "0x600084E")]
	[Address(RVA = "0x1E03930", Offset = "0x1E02930", VA = "0x1E03930", Slot = "4")]
	public virtual void OnStab(Stabber stabber)
	{
	}

	[Token(Token = "0x600084F")]
	[Address(RVA = "0x1E03A30", Offset = "0x1E02A30", VA = "0x1E03A30", Slot = "5")]
	public virtual void OnEndStab(Stabber stabber)
	{
	}

	[Token(Token = "0x6000850")]
	[Address(RVA = "0x1E03AC0", Offset = "0x1E02AC0", VA = "0x1E03AC0", Slot = "6")]
	public virtual bool CanStab(Stabber stabber)
	{
		return default;
	}

	[Token(Token = "0x6000851")]
	[Address(RVA = "0x1E03AFC", Offset = "0x1E02AFC", VA = "0x1E03AFC")]
	public int StabbedCount()
	{
		return default;
	}

	[Token(Token = "0x6000852")]
	[Address(RVA = "0x1E03B44", Offset = "0x1E02B44", VA = "0x1E03B44")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x6000853")]
	[Address(RVA = "0x1E03C24", Offset = "0x1E02C24", VA = "0x1E03C24")]
	public Stabbable()
	{
	}
}
