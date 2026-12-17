using Autohand;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000086")]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/extras/magnetic-forces")]
[RequireComponent(typeof(Rigidbody))]
public class MagneticBody : MonoBehaviour
{
	[Token(Token = "0x4000302")]
	[FieldOffset(Offset = "0x20")]
	public int magneticIndex;

	[Token(Token = "0x4000303")]
	[FieldOffset(Offset = "0x24")]
	public float strengthMultiplyer;

	[Token(Token = "0x4000304")]
	[FieldOffset(Offset = "0x28")]
	public UnityMagneticEvent magneticEnter;

	[Token(Token = "0x4000305")]
	[FieldOffset(Offset = "0x30")]
	public UnityMagneticEvent magneticExit;

	[Token(Token = "0x4000306")]
	[FieldOffset(Offset = "0x38")]
	[HideInInspector]
	public Rigidbody body;

	[Token(Token = "0x600031F")]
	[Address(RVA = "0x1DA399C", Offset = "0x1DA299C", VA = "0x1DA399C")]
	private void Start()
	{
	}

	[Token(Token = "0x6000320")]
	[Address(RVA = "0x1DA39F4", Offset = "0x1DA29F4", VA = "0x1DA39F4")]
	public MagneticBody()
	{
	}
}
