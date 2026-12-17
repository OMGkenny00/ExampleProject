using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.XR;

namespace Autohand.Demo;

[Token(Token = "0x200016E")]
public class XRHeadTracking : MonoBehaviour
{
	[Token(Token = "0x4000A21")]
	[FieldOffset(Offset = "0x20")]
	public TrackingOriginModeFlags mode;

	[Token(Token = "0x60008E8")]
	[Address(RVA = "0x1E0B814", Offset = "0x1E0A814", VA = "0x1E0B814")]
	private void Start()
	{
	}

	[Token(Token = "0x60008E9")]
	[Address(RVA = "0x1E0B930", Offset = "0x1E0A930", VA = "0x1E0B930")]
	public XRHeadTracking()
	{
	}
}
