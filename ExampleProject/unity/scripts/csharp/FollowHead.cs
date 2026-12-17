using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200003D")]
public class FollowHead : MonoBehaviour
{
	[Token(Token = "0x4000164")]
	[FieldOffset(Offset = "0x20")]
	private PlayerManager player;

	[Token(Token = "0x4000165")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Vector3 targetPosFromHead;

	[Token(Token = "0x4000166")]
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	private float lerpStartDistance;

	[Token(Token = "0x4000167")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private bool useLerp;

	[Token(Token = "0x4000168")]
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	private float lerpFactor;

	[Token(Token = "0x6000155")]
	[Address(RVA = "0x1D90D10", Offset = "0x1D8FD10", VA = "0x1D90D10")]
	private void Start()
	{
	}

	[Token(Token = "0x6000156")]
	[Address(RVA = "0x1D90D30", Offset = "0x1D8FD30", VA = "0x1D90D30")]
	public void SwitchFollow()
	{
	}

	[Token(Token = "0x6000157")]
	[Address(RVA = "0x1D90DA0", Offset = "0x1D8FDA0", VA = "0x1D90DA0")]
	public void LateUpdate()
	{
	}

	[Token(Token = "0x6000158")]
	[Address(RVA = "0x1D91170", Offset = "0x1D90170", VA = "0x1D91170")]
	public FollowHead()
	{
	}
}
