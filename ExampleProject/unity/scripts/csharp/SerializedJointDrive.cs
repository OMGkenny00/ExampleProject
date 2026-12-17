using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x200007A")]
public class SerializedJointDrive
{
	[Token(Token = "0x40002DB")]
	[FieldOffset(Offset = "0x10")]
	private JointDrive struc;

	[Token(Token = "0x40002DC")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private float _spring;

	[Token(Token = "0x40002DD")]
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	private float _damper;

	[Token(Token = "0x40002DE")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private float _maxForce;

	[Token(Token = "0x1700005D")]
	public float damper
	{
		[Token(Token = "0x60002C7")]
		[Address(RVA = "0x1DA1098", Offset = "0x1DA0098", VA = "0x1DA1098")]
		get
		{
			return default;
		}
		[Token(Token = "0x60002C8")]
		[Address(RVA = "0x1DA1040", Offset = "0x1DA0040", VA = "0x1DA1040")]
		set
		{
		}
	}

	[Token(Token = "0x1700005E")]
	public float spring
	{
		[Token(Token = "0x60002C9")]
		[Address(RVA = "0x1DA10A4", Offset = "0x1DA00A4", VA = "0x1DA10A4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60002CA")]
		[Address(RVA = "0x1DA106C", Offset = "0x1DA006C", VA = "0x1DA106C")]
		set
		{
		}
	}

	[Token(Token = "0x1700005F")]
	public float maxForce
	{
		[Token(Token = "0x60002CB")]
		[Address(RVA = "0x1DA10B0", Offset = "0x1DA00B0", VA = "0x1DA10B0")]
		get
		{
			return default;
		}
		[Token(Token = "0x60002CC")]
		[Address(RVA = "0x1DA10BC", Offset = "0x1DA00BC", VA = "0x1DA10BC")]
		set
		{
		}
	}

	[Token(Token = "0x60002C3")]
	[Address(RVA = "0x1DA0EE0", Offset = "0x1D9FEE0", VA = "0x1DA0EE0")]
	public static implicit operator JointDrive(SerializedJointDrive c)
	{
		return default;
	}

	[Token(Token = "0x60002C4")]
	[Address(RVA = "0x1DA0F38", Offset = "0x1D9FF38", VA = "0x1DA0F38")]
	public static explicit operator SerializedJointDrive(JointDrive c)
	{
		return null;
	}

	[Token(Token = "0x60002C5")]
	[Address(RVA = "0x1DA1030", Offset = "0x1DA0030", VA = "0x1DA1030")]
	public SerializedJointDrive()
	{
	}

	[Token(Token = "0x60002C6")]
	[Address(RVA = "0x1DA0FA0", Offset = "0x1D9FFA0", VA = "0x1DA0FA0")]
	private SerializedJointDrive(JointDrive _data)
	{
	}
}
