using Autohand.Demo;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000BD")]
public class XRMover : MonoBehaviour
{
	[Token(Token = "0x400046B")]
	[FieldOffset(Offset = "0x20")]
	[Header("TEMP DEMO SCRIPT - Advanced script coming soon")]
	[Header("Controllers")]
	public XRHandControllerLink moverController;

	[Token(Token = "0x400046C")]
	[FieldOffset(Offset = "0x28")]
	public XRHandControllerLink turningController;

	[Token(Token = "0x400046D")]
	[FieldOffset(Offset = "0x30")]
	public Common2DAxis moverAxis;

	[Token(Token = "0x400046E")]
	[FieldOffset(Offset = "0x38")]
	[Header("Body")]
	public GameObject cam;

	[Token(Token = "0x400046F")]
	[FieldOffset(Offset = "0x40")]
	private CharacterController controller;

	[Token(Token = "0x4000470")]
	[FieldOffset(Offset = "0x48")]
	private CapsuleCollider collisionCapsule;

	[Token(Token = "0x4000471")]
	[FieldOffset(Offset = "0x50")]
	[Header("Settings")]
	public bool snapTurning;

	[Token(Token = "0x4000472")]
	[FieldOffset(Offset = "0x54")]
	public float turnAngle;

	[Token(Token = "0x4000473")]
	[FieldOffset(Offset = "0x58")]
	public float speed;

	[Token(Token = "0x4000474")]
	[FieldOffset(Offset = "0x5C")]
	public float gravity;

	[Token(Token = "0x4000475")]
	[FieldOffset(Offset = "0x60")]
	private float currentGravity;

	[Token(Token = "0x4000476")]
	[FieldOffset(Offset = "0x64")]
	private bool axisReset;

	[Token(Token = "0x4000477")]
	[FieldOffset(Offset = "0x68")]
	private Vector3 moveAxis;

	[Token(Token = "0x4000478")]
	[FieldOffset(Offset = "0x74")]
	private Vector2 turningAxis;

	[Token(Token = "0x6000420")]
	[Address(RVA = "0x1DB5D14", Offset = "0x1DB4D14", VA = "0x1DB5D14")]
	public void LateUpdate()
	{
	}

	[Token(Token = "0x6000421")]
	[Address(RVA = "0x1DB6124", Offset = "0x1DB5124", VA = "0x1DB6124")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000422")]
	[Address(RVA = "0x1DB5D70", Offset = "0x1DB4D70", VA = "0x1DB5D70")]
	public void Move(float x, float y, float z)
	{
	}

	[Token(Token = "0x6000423")]
	[Address(RVA = "0x1DB5EB0", Offset = "0x1DB4EB0", VA = "0x1DB5EB0")]
	private void Turning()
	{
	}

	[Token(Token = "0x6000424")]
	[Address(RVA = "0x1DB61C8", Offset = "0x1DB51C8", VA = "0x1DB61C8")]
	public XRMover()
	{
	}
}
