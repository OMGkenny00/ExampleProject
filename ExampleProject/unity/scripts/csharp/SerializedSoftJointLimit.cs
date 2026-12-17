using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x200007B")]
public class SerializedSoftJointLimit
{
	[Token(Token = "0x40002DF")]
	[FieldOffset(Offset = "0x10")]
	private SoftJointLimit struc;

	[Token(Token = "0x40002E0")]
	[FieldOffset(Offset = "0x1C")]
	[SerializeField]
	private float _limit;

	[Token(Token = "0x40002E1")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private float _bounciness;

	[Token(Token = "0x40002E2")]
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	private float _contactDistance;

	[Token(Token = "0x17000060")]
	public float limit
	{
		[Token(Token = "0x60002D1")]
		[Address(RVA = "0x1DA12E8", Offset = "0x1DA02E8", VA = "0x1DA12E8")]
		get
		{
			return default;
		}
		[Token(Token = "0x60002D2")]
		[Address(RVA = "0x1DA1264", Offset = "0x1DA0264", VA = "0x1DA1264")]
		set
		{
		}
	}

	[Token(Token = "0x17000061")]
	public float bounciness
	{
		[Token(Token = "0x60002D3")]
		[Address(RVA = "0x1DA12F4", Offset = "0x1DA02F4", VA = "0x1DA12F4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60002D4")]
		[Address(RVA = "0x1DA1290", Offset = "0x1DA0290", VA = "0x1DA1290")]
		set
		{
		}
	}

	[Token(Token = "0x17000062")]
	public float contactDistance
	{
		[Token(Token = "0x60002D5")]
		[Address(RVA = "0x1DA1300", Offset = "0x1DA0300", VA = "0x1DA1300")]
		get
		{
			return default;
		}
		[Token(Token = "0x60002D6")]
		[Address(RVA = "0x1DA12BC", Offset = "0x1DA02BC", VA = "0x1DA12BC")]
		set
		{
		}
	}

	[Token(Token = "0x60002CD")]
	[Address(RVA = "0x1DA10E8", Offset = "0x1DA00E8", VA = "0x1DA10E8")]
	public static implicit operator SoftJointLimit(SerializedSoftJointLimit c)
	{
		return default;
	}

	[Token(Token = "0x60002CE")]
	[Address(RVA = "0x1DA1148", Offset = "0x1DA0148", VA = "0x1DA1148")]
	public static explicit operator SerializedSoftJointLimit(SoftJointLimit c)
	{
		return null;
	}

	[Token(Token = "0x60002CF")]
	[Address(RVA = "0x1DA125C", Offset = "0x1DA025C", VA = "0x1DA125C")]
	public SerializedSoftJointLimit()
	{
	}

	[Token(Token = "0x60002D0")]
	[Address(RVA = "0x1DA11C0", Offset = "0x1DA01C0", VA = "0x1DA11C0")]
	private SerializedSoftJointLimit(SoftJointLimit _data)
	{
	}
}
