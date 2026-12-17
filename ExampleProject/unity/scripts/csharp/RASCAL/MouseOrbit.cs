using Il2CppDummyDll;
using UnityEngine;

namespace RASCAL;

[Token(Token = "0x20000AF")]
public class MouseOrbit : MonoBehaviour
{
	[Token(Token = "0x400041F")]
	[FieldOffset(Offset = "0x20")]
	public Transform target;

	[Token(Token = "0x4000420")]
	[FieldOffset(Offset = "0x28")]
	public float distance;

	[Token(Token = "0x4000421")]
	[FieldOffset(Offset = "0x2C")]
	public float xSpeed;

	[Token(Token = "0x4000422")]
	[FieldOffset(Offset = "0x30")]
	public float ySpeed;

	[Token(Token = "0x4000423")]
	[FieldOffset(Offset = "0x34")]
	public float smoothSpeed;

	[Token(Token = "0x4000424")]
	[FieldOffset(Offset = "0x38")]
	public float yMinLimit;

	[Token(Token = "0x4000425")]
	[FieldOffset(Offset = "0x3C")]
	public float yMaxLimit;

	[Token(Token = "0x4000426")]
	[FieldOffset(Offset = "0x40")]
	public float distanceMin;

	[Token(Token = "0x4000427")]
	[FieldOffset(Offset = "0x44")]
	public float distanceMax;

	[Token(Token = "0x4000428")]
	[FieldOffset(Offset = "0x48")]
	public float heightOffset;

	[Token(Token = "0x4000429")]
	[FieldOffset(Offset = "0x4C")]
	private float x;

	[Token(Token = "0x400042A")]
	[FieldOffset(Offset = "0x50")]
	private float y;

	[Token(Token = "0x400042B")]
	[FieldOffset(Offset = "0x54")]
	private float prevRealTime;

	[Token(Token = "0x400042C")]
	[FieldOffset(Offset = "0x58")]
	private float thisRealTime;

	[Token(Token = "0x17000074")]
	public float deltaTime
	{
		[Token(Token = "0x60003E8")]
		[Address(RVA = "0x1DB21A4", Offset = "0x1DB11A4", VA = "0x1DB21A4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60003E6")]
	[Address(RVA = "0x1DB1F14", Offset = "0x1DB0F14", VA = "0x1DB1F14")]
	private void Start()
	{
	}

	[Token(Token = "0x60003E7")]
	[Address(RVA = "0x1DB1FE0", Offset = "0x1DB0FE0", VA = "0x1DB1FE0")]
	private void Update()
	{
	}

	[Token(Token = "0x60003E9")]
	[Address(RVA = "0x1DB21F4", Offset = "0x1DB11F4", VA = "0x1DB21F4")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x60003EA")]
	[Address(RVA = "0x1DB25C8", Offset = "0x1DB15C8", VA = "0x1DB25C8")]
	public static float ClampAngle(float angle, float min, float max)
	{
		return default;
	}

	[Token(Token = "0x60003EB")]
	[Address(RVA = "0x1DB2604", Offset = "0x1DB1604", VA = "0x1DB2604")]
	public MouseOrbit()
	{
	}
}
