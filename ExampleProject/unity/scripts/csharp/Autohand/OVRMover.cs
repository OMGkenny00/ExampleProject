using Autohand.Demo;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000BC")]
public class OVRMover : MonoBehaviour
{
	[Token(Token = "0x400045D")]
	[FieldOffset(Offset = "0x20")]
	[Header("TEMP DEMO SCRIPT - Advanced script coming soon")]
	[Header("Controllers")]
	public OVRHandControllerLink moverController;

	[Token(Token = "0x400045E")]
	[FieldOffset(Offset = "0x28")]
	public OVRHandControllerLink turningController;

	[Token(Token = "0x400045F")]
	[FieldOffset(Offset = "0x30")]
	public OVRInput.Axis2D moverAxis;

	[Token(Token = "0x4000460")]
	[FieldOffset(Offset = "0x38")]
	[Header("Body")]
	public GameObject cam;

	[Token(Token = "0x4000461")]
	[FieldOffset(Offset = "0x40")]
	private CharacterController controller;

	[Token(Token = "0x4000462")]
	[FieldOffset(Offset = "0x48")]
	private CapsuleCollider collisionCapsule;

	[Token(Token = "0x4000463")]
	[FieldOffset(Offset = "0x50")]
	[Header("Settings")]
	public bool snapTurning;

	[Token(Token = "0x4000464")]
	[FieldOffset(Offset = "0x54")]
	public float turnAngle;

	[Token(Token = "0x4000465")]
	[FieldOffset(Offset = "0x58")]
	public float speed;

	[Token(Token = "0x4000466")]
	[FieldOffset(Offset = "0x5C")]
	public float gravity;

	[Token(Token = "0x4000467")]
	[FieldOffset(Offset = "0x60")]
	private float currentGravity;

	[Token(Token = "0x4000468")]
	[FieldOffset(Offset = "0x64")]
	private bool axisReset;

	[Token(Token = "0x4000469")]
	[FieldOffset(Offset = "0x68")]
	private Vector3 moveAxis;

	[Token(Token = "0x400046A")]
	[FieldOffset(Offset = "0x74")]
	private Vector2 turningAxis;

	[Token(Token = "0x600041B")]
	[Address(RVA = "0x1DB5838", Offset = "0x1DB4838", VA = "0x1DB5838")]
	public void Update()
	{
	}

	[Token(Token = "0x600041C")]
	[Address(RVA = "0x1DB5C48", Offset = "0x1DB4C48", VA = "0x1DB5C48")]
	private void Awake()
	{
	}

	[Token(Token = "0x600041D")]
	[Address(RVA = "0x1DB5894", Offset = "0x1DB4894", VA = "0x1DB5894")]
	public void Move(float x, float y, float z)
	{
	}

	[Token(Token = "0x600041E")]
	[Address(RVA = "0x1DB59D4", Offset = "0x1DB49D4", VA = "0x1DB59D4")]
	private void Turning()
	{
	}

	[Token(Token = "0x600041F")]
	[Address(RVA = "0x1DB5CEC", Offset = "0x1DB4CEC", VA = "0x1DB5CEC")]
	public OVRMover()
	{
	}
}
