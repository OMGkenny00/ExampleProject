using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000023")]
public class SerialInfo
{
	[Token(Token = "0x40000F9")]
	[FieldOffset(Offset = "0x10")]
	public Vector2 vector2;

	[Token(Token = "0x40000FA")]
	[FieldOffset(Offset = "0x18")]
	public Vector3 vector3;

	[Token(Token = "0x40000FB")]
	[FieldOffset(Offset = "0x24")]
	public Vector4 vector4;

	[Token(Token = "0x40000FC")]
	[FieldOffset(Offset = "0x34")]
	public Bounds bounds;

	[Token(Token = "0x40000FD")]
	[FieldOffset(Offset = "0x4C")]
	public Color color;

	[Token(Token = "0x40000FE")]
	[FieldOffset(Offset = "0x5C")]
	public Color32 color32;

	[Token(Token = "0x40000FF")]
	[FieldOffset(Offset = "0x60")]
	public Rect rect;

	[Token(Token = "0x4000100")]
	[FieldOffset(Offset = "0x70")]
	public Ray ray;

	[Token(Token = "0x4000101")]
	[FieldOffset(Offset = "0x88")]
	public Quaternion quaternion;

	[Token(Token = "0x4000102")]
	[FieldOffset(Offset = "0x98")]
	public List<float> listFloat;

	[Token(Token = "0x4000103")]
	[FieldOffset(Offset = "0xA0")]
	public Dictionary<string, float> dictStr;

	[Token(Token = "0x60000C4")]
	[Address(RVA = "0x1D879F8", Offset = "0x1D869F8", VA = "0x1D879F8")]
	public SerialInfo()
	{
	}
}
