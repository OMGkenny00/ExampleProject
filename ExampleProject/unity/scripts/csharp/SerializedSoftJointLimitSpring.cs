using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x200007C")]
public class SerializedSoftJointLimitSpring
{
	[Token(Token = "0x40002E3")]
	[FieldOffset(Offset = "0x10")]
	private SoftJointLimitSpring struc;

	[Token(Token = "0x40002E4")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private float _spring;

	[Token(Token = "0x40002E5")]
	[FieldOffset(Offset = "0x1C")]
	[SerializeField]
	private float _damper;

	[Token(Token = "0x17000063")]
	public float damper
	{
		[Token(Token = "0x60002DB")]
		[Address(RVA = "0x1DA1494", Offset = "0x1DA0494", VA = "0x1DA1494")]
		get
		{
			return default;
		}
		[Token(Token = "0x60002DC")]
		[Address(RVA = "0x1DA143C", Offset = "0x1DA043C", VA = "0x1DA143C")]
		set
		{
		}
	}

	[Token(Token = "0x17000064")]
	public float spring
	{
		[Token(Token = "0x60002DD")]
		[Address(RVA = "0x1DA14A0", Offset = "0x1DA04A0", VA = "0x1DA14A0")]
		get
		{
			return default;
		}
		[Token(Token = "0x60002DE")]
		[Address(RVA = "0x1DA1468", Offset = "0x1DA0468", VA = "0x1DA1468")]
		set
		{
		}
	}

	[Token(Token = "0x60002D7")]
	[Address(RVA = "0x1DA130C", Offset = "0x1DA030C", VA = "0x1DA130C")]
	public static implicit operator SoftJointLimitSpring(SerializedSoftJointLimitSpring c)
	{
		return default;
	}

	[Token(Token = "0x60002D8")]
	[Address(RVA = "0x1DA1354", Offset = "0x1DA0354", VA = "0x1DA1354")]
	public static explicit operator SerializedSoftJointLimitSpring(SoftJointLimitSpring c)
	{
		return null;
	}

	[Token(Token = "0x60002D9")]
	[Address(RVA = "0x1DA1434", Offset = "0x1DA0434", VA = "0x1DA1434")]
	public SerializedSoftJointLimitSpring()
	{
	}

	[Token(Token = "0x60002DA")]
	[Address(RVA = "0x1DA13BC", Offset = "0x1DA03BC", VA = "0x1DA13BC")]
	private SerializedSoftJointLimitSpring(SoftJointLimitSpring _data)
	{
	}
}
