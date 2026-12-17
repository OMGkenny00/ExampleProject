using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x200013C")]
[DefaultExecutionOrder(100)]
public class InterpolatedTransformUpdater : MonoBehaviour
{
	[Token(Token = "0x40008D8")]
	[FieldOffset(Offset = "0x20")]
	private InterpolatedTransform _interpolatedTransform;

	[Token(Token = "0x170000C3")]
	private InterpolatedTransform interpolatedTransform
	{
		[Token(Token = "0x60007EB")]
		[Address(RVA = "0x1DFCA78", Offset = "0x1DFBA78", VA = "0x1DFCA78")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60007EC")]
	[Address(RVA = "0x1DFCB20", Offset = "0x1DFBB20", VA = "0x1DFCB20")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x60007ED")]
	[Address(RVA = "0x1DFCB3C", Offset = "0x1DFBB3C", VA = "0x1DFCB3C")]
	public InterpolatedTransformUpdater()
	{
	}
}
