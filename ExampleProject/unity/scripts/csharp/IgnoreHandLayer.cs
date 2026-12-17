using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000077")]
[DefaultExecutionOrder(-100000)]
public class IgnoreHandLayer : MonoBehaviour
{
	[Token(Token = "0x40002D1")]
	[FieldOffset(Offset = "0x20")]
	public bool includeChildren;

	[Token(Token = "0x40002D2")]
	[FieldOffset(Offset = "0x24")]
	private int startLayer;

	[Token(Token = "0x60002B4")]
	[Address(RVA = "0x1DA09B0", Offset = "0x1D9F9B0", VA = "0x1DA09B0")]
	private void Awake()
	{
	}

	[Token(Token = "0x60002B5")]
	[Address(RVA = "0x1DA0A24", Offset = "0x1D9FA24", VA = "0x1DA0A24")]
	private void LateStart()
	{
	}

	[Token(Token = "0x60002B6")]
	[Address(RVA = "0x1DA0A84", Offset = "0x1D9FA84", VA = "0x1DA0A84")]
	internal void SetLayerRecursive(Transform obj, int newLayer)
	{
	}

	[Token(Token = "0x60002B7")]
	[Address(RVA = "0x1DA0B20", Offset = "0x1D9FB20", VA = "0x1DA0B20")]
	public IgnoreHandLayer()
	{
	}
}
