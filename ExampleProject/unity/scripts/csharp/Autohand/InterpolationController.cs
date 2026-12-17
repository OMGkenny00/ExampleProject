using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x200013D")]
[DefaultExecutionOrder(-100)]
public class InterpolationController : MonoBehaviour
{
	[Token(Token = "0x40008D9")]
	[FieldOffset(Offset = "0x20")]
	private float[] m_lastFixedUpdateTimes;

	[Token(Token = "0x40008DA")]
	[FieldOffset(Offset = "0x28")]
	private int m_newTimeIndex;

	[Token(Token = "0x40008DB")]
	[FieldOffset(Offset = "0x0")]
	private static float m_interpolationFactor;

	[Token(Token = "0x40008DC")]
	[FieldOffset(Offset = "0x8")]
	public static InterpolationController _Instance;

	[Token(Token = "0x170000C4")]
	public static float InterpolationFactor
	{
		[Token(Token = "0x60007EE")]
		[Address(RVA = "0x1DFCB44", Offset = "0x1DFBB44", VA = "0x1DFCB44")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000C5")]
	public static InterpolationController Instance
	{
		[Token(Token = "0x60007EF")]
		[Address(RVA = "0x1DFCB8C", Offset = "0x1DFBB8C", VA = "0x1DFCB8C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60007F0")]
	[Address(RVA = "0x1DFCD14", Offset = "0x1DFBD14", VA = "0x1DFCD14")]
	public void Start()
	{
	}

	[Token(Token = "0x60007F1")]
	[Address(RVA = "0x1DFCD74", Offset = "0x1DFBD74", VA = "0x1DFCD74")]
	public void FixedUpdate()
	{
	}

	[Token(Token = "0x60007F2")]
	[Address(RVA = "0x1DFCDDC", Offset = "0x1DFBDDC", VA = "0x1DFCDDC")]
	public void Update()
	{
	}

	[Token(Token = "0x60007F3")]
	[Address(RVA = "0x1DFCDCC", Offset = "0x1DFBDCC", VA = "0x1DFCDCC")]
	private int OldTimeIndex()
	{
		return default;
	}

	[Token(Token = "0x60007F4")]
	[Address(RVA = "0x1DFCE98", Offset = "0x1DFBE98", VA = "0x1DFCE98")]
	public InterpolationController()
	{
	}
}
