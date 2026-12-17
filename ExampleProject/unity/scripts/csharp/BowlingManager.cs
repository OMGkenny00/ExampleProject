using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200006D")]
public class BowlingManager : MonoBehaviour
{
	[Token(Token = "0x40002BC")]
	[FieldOffset(Offset = "0x20")]
	[Header("Bowling Ball Settings")]
	public GameObject bowlingBall;

	[Token(Token = "0x40002BD")]
	[FieldOffset(Offset = "0x28")]
	[Header("Bowling Pin Settings")]
	public Vector3 pinCenter;

	[Token(Token = "0x40002BE")]
	[FieldOffset(Offset = "0x34")]
	public float pinSpaceX;

	[Token(Token = "0x40002BF")]
	[FieldOffset(Offset = "0x38")]
	public float pinSpaceZ;

	[Token(Token = "0x40002C0")]
	[FieldOffset(Offset = "0x40")]
	public List<GameObject> pins;

	[Token(Token = "0x40002C1")]
	[FieldOffset(Offset = "0x48")]
	public Vector3 ballPosition;

	[Token(Token = "0x6000298")]
	[Address(RVA = "0x1D9FBB4", Offset = "0x1D9EBB4", VA = "0x1D9FBB4")]
	private void Start()
	{
	}

	[Token(Token = "0x6000299")]
	[Address(RVA = "0x1D9FDEC", Offset = "0x1D9EDEC", VA = "0x1D9FDEC")]
	public void ResetBall()
	{
	}

	[Token(Token = "0x600029A")]
	[Address(RVA = "0x1D9FBF0", Offset = "0x1D9EBF0", VA = "0x1D9FBF0")]
	public void ResetPins()
	{
	}

	[Token(Token = "0x600029B")]
	[Address(RVA = "0x1D9FE90", Offset = "0x1D9EE90", VA = "0x1D9FE90")]
	public BowlingManager()
	{
	}
}
