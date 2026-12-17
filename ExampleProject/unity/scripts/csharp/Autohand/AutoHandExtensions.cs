using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000C2")]
public static class AutoHandExtensions
{
	[Token(Token = "0x4000490")]
	[FieldOffset(Offset = "0x0")]
	private static Transform _transformRuler;

	[Token(Token = "0x4000491")]
	[FieldOffset(Offset = "0x8")]
	private static Transform _transformRulerChild;

	[Token(Token = "0x4000492")]
	[FieldOffset(Offset = "0x10")]
	private static Transform _transformParent;

	[Token(Token = "0x17000076")]
	public static Transform transformRuler
	{
		[Token(Token = "0x600042D")]
		[Address(RVA = "0x1DB6428", Offset = "0x1DB5428", VA = "0x1DB6428")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000077")]
	public static Transform transformRulerChild
	{
		[Token(Token = "0x600042E")]
		[Address(RVA = "0x1DB6994", Offset = "0x1DB5994", VA = "0x1DB6994")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000078")]
	public static Transform transformParent
	{
		[Token(Token = "0x6000431")]
		[Address(RVA = "0x1DB67C0", Offset = "0x1DB57C0", VA = "0x1DB67C0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600042F")]
	[Address(RVA = "0x1DB68FC", Offset = "0x1DB58FC", VA = "0x1DB68FC")]
	private static bool IsPositionNan(Vector3 pos)
	{
		return default;
	}

	[Token(Token = "0x6000430")]
	[Address(RVA = "0x1DB6940", Offset = "0x1DB5940", VA = "0x1DB6940")]
	private static bool IsRotationNan(Quaternion rot)
	{
		return default;
	}

	[Token(Token = "0x6000432")]
	[Address(RVA = "0x1DB6D40", Offset = "0x1DB5D40", VA = "0x1DB6D40")]
	public static void RotateAround(this Transform target, Transform center, Quaternion deltaRotation)
	{
	}

	[Token(Token = "0x6000433")]
	[Address(RVA = "0x1DB6F58", Offset = "0x1DB5F58", VA = "0x1DB6F58")]
	public static float Round(this float value, int digits)
	{
		return default;
	}

	[Token(Token = "0x6000434")]
	[Address(RVA = "0x1DB6FFC", Offset = "0x1DB5FFC", VA = "0x1DB6FFC")]
	public static bool HasGrabbable(this Hand hand, GameObject obj, out Grabbable grabbable)
	{
		return default;
	}

	[Token(Token = "0x6000435")]
	[Address(RVA = "0x1DB7008", Offset = "0x1DB6008", VA = "0x1DB7008")]
	public static bool HasGrabbable(this GameObject obj, out Grabbable grabbable)
	{
		return default;
	}

	[Token(Token = "0x6000436")]
	public static T GetCopyOf<T>(this Component comp, T other) where T : Component
	{
		return null;
	}

	[Token(Token = "0x6000437")]
	public static bool CanGetComponent<T>(this Component componentClass, out T component)
	{
		return default;
	}

	[Token(Token = "0x6000438")]
	public static bool CanGetComponent<T>(this GameObject componentClass, out T component)
	{
		return default;
	}

	[Token(Token = "0x6000439")]
	[Address(RVA = "0x1DB7104", Offset = "0x1DB6104", VA = "0x1DB7104")]
	public static LayerMask GetPhysicsLayerMask(int currentLayer)
	{
		return default;
	}
}
