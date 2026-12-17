using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace Autohand;

[Token(Token = "0x200014E")]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/extras/stickies")]
public class Stickable : MonoBehaviour
{
	[Token(Token = "0x400095A")]
	[FieldOffset(Offset = "0x20")]
	[Header("Sticky Settings")]
	public Rigidbody body;

	[Token(Token = "0x400095B")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("How strong the joint is between the stickable and this")]
	public float stickStrength;

	[Token(Token = "0x400095C")]
	[FieldOffset(Offset = "0x2C")]
	[Tooltip("Multiplyer for required stick speed to activate")]
	public float stickSpeedMultiplyer;

	[Token(Token = "0x400095D")]
	[FieldOffset(Offset = "0x30")]
	[Tooltip("This index must match the sticky object to stick")]
	public int stickIndex;

	[Token(Token = "0x400095E")]
	[FieldOffset(Offset = "0x38")]
	[Header("Event")]
	public UnityEvent OnStick;

	[Token(Token = "0x400095F")]
	[FieldOffset(Offset = "0x40")]
	public UnityEvent EndStick;

	[Token(Token = "0x4000960")]
	[FieldOffset(Offset = "0x48")]
	private Sticky stickSource;

	[Token(Token = "0x600086D")]
	[Address(RVA = "0x1E059DC", Offset = "0x1E049DC", VA = "0x1E059DC")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x600086E")]
	[Address(RVA = "0x1E05ABC", Offset = "0x1E04ABC", VA = "0x1E05ABC")]
	public void Stick(Sticky source)
	{
	}

	[Token(Token = "0x600086F")]
	[Address(RVA = "0x1E05AEC", Offset = "0x1E04AEC", VA = "0x1E05AEC")]
	public void Unstick(Sticky source)
	{
	}

	[Token(Token = "0x6000870")]
	[Address(RVA = "0x1E05B20", Offset = "0x1E04B20", VA = "0x1E05B20")]
	public void ForceReleaseStick()
	{
	}

	[Token(Token = "0x6000871")]
	[Address(RVA = "0x1E05BF0", Offset = "0x1E04BF0", VA = "0x1E05BF0")]
	public Stickable()
	{
	}
}
