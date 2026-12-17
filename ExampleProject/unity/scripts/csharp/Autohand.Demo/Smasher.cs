using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace Autohand.Demo;

[Token(Token = "0x2000196")]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/extras/smashing")]
[RequireComponent(typeof(Rigidbody))]
public class Smasher : MonoBehaviour
{
	[Token(Token = "0x4000ACF")]
	[FieldOffset(Offset = "0x20")]
	private Rigidbody rb;

	[Token(Token = "0x4000AD0")]
	[FieldOffset(Offset = "0x28")]
	[Header("Options")]
	public LayerMask smashableLayers;

	[Token(Token = "0x4000AD1")]
	[FieldOffset(Offset = "0x2C")]
	[Tooltip("How much to multiply the magnitude on smash")]
	public float forceMulti;

	[Token(Token = "0x4000AD2")]
	[FieldOffset(Offset = "0x30")]
	[Tooltip("Can be left empty - The center of mass point to calculate velocity magnitude - for example: the camera of the hammer is a better point vs the pivot center of the hammer object")]
	public Transform centerOfMassPoint;

	[Token(Token = "0x4000AD3")]
	[FieldOffset(Offset = "0x38")]
	[Header("Event")]
	public UnityEvent OnSmash;

	[Token(Token = "0x4000AD4")]
	[FieldOffset(Offset = "0x40")]
	public SmashEvent OnSmashEvent;

	[Token(Token = "0x4000AD5")]
	[FieldOffset(Offset = "0x48")]
	private Vector3[] velocityOverTime;

	[Token(Token = "0x4000AD6")]
	[FieldOffset(Offset = "0x50")]
	private Vector3 lastPos;

	[Token(Token = "0x600099F")]
	[Address(RVA = "0x1E15850", Offset = "0x1E14850", VA = "0x1E15850")]
	private void Start()
	{
	}

	[Token(Token = "0x60009A0")]
	[Address(RVA = "0x1E159EC", Offset = "0x1E149EC", VA = "0x1E159EC")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x60009A1")]
	[Address(RVA = "0x1E15B58", Offset = "0x1E14B58", VA = "0x1E15B58")]
	private void OnCollisionEnter(Collision collision)
	{
	}

	[Token(Token = "0x60009A2")]
	[Address(RVA = "0x1E15C10", Offset = "0x1E14C10", VA = "0x1E15C10")]
	private float GetMagnitude()
	{
		return default;
	}

	[Token(Token = "0x60009A3")]
	[Address(RVA = "0x1E15D2C", Offset = "0x1E14D2C", VA = "0x1E15D2C")]
	public Smasher()
	{
	}
}
