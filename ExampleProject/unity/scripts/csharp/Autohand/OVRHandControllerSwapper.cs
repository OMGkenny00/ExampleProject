using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000BB")]
[DefaultExecutionOrder(10000)]
public class OVRHandControllerSwapper : MonoBehaviour
{
	[Token(Token = "0x4000451")]
	[FieldOffset(Offset = "0x20")]
	[Header("Hands")]
	public Hand rightHand;

	[Token(Token = "0x4000452")]
	[FieldOffset(Offset = "0x28")]
	public Hand leftHand;

	[Token(Token = "0x4000453")]
	[FieldOffset(Offset = "0x30")]
	[Header("Hand Tracking Follows")]
	public Transform rightHandTrackingFollow;

	[Token(Token = "0x4000454")]
	[FieldOffset(Offset = "0x38")]
	public Transform leftHandTrackingFollow;

	[Token(Token = "0x4000455")]
	[FieldOffset(Offset = "0x40")]
	[Header("Controller Tracking Follows")]
	public Transform rightControllerTrackingFollow;

	[Token(Token = "0x4000456")]
	[FieldOffset(Offset = "0x48")]
	public Transform leftControllerTrackingFollow;

	[Token(Token = "0x4000457")]
	[FieldOffset(Offset = "0x50")]
	[Header("Hand Tracking Enable")]
	public MonoBehaviour[] enableScriptHandTracking;

	[Token(Token = "0x4000458")]
	[FieldOffset(Offset = "0x58")]
	public GameObject[] enableObjectHandTracking;

	[Token(Token = "0x4000459")]
	[FieldOffset(Offset = "0x60")]
	[Header("Controller Tracking Enable")]
	public MonoBehaviour[] enableScriptControllerTracking;

	[Token(Token = "0x400045A")]
	[FieldOffset(Offset = "0x68")]
	public GameObject[] enableObjectControllerTracking;

	[Token(Token = "0x400045B")]
	[FieldOffset(Offset = "0x70")]
	private bool handTrackingActive;

	[Token(Token = "0x400045C")]
	[FieldOffset(Offset = "0x71")]
	private bool lastHandTrackingActive;

	[Token(Token = "0x6000417")]
	[Address(RVA = "0x1DB53F0", Offset = "0x1DB43F0", VA = "0x1DB53F0")]
	private void Start()
	{
	}

	[Token(Token = "0x6000418")]
	[Address(RVA = "0x1DB5798", Offset = "0x1DB4798", VA = "0x1DB5798")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x6000419")]
	[Address(RVA = "0x1DB53F8", Offset = "0x1DB43F8", VA = "0x1DB53F8")]
	private void OnSwap(bool handTrackingActive)
	{
	}

	[Token(Token = "0x600041A")]
	[Address(RVA = "0x1DB5830", Offset = "0x1DB4830", VA = "0x1DB5830")]
	public OVRHandControllerSwapper()
	{
	}
}
