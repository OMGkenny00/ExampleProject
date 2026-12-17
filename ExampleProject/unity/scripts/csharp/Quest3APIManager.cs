using Il2CppDummyDll;
using Meta.XR.Depth;

[Token(Token = "0x2000018")]
public class Quest3APIManager : SingletonMonoBehaviour<Quest3APIManager>
{
	[Token(Token = "0x40000C4")]
	[FieldOffset(Offset = "0x0")]
	private static OVRSceneManager sceneMeshApi;

	[Token(Token = "0x40000C5")]
	[FieldOffset(Offset = "0x8")]
	internal static bool sceneApiIsOn;

	[Token(Token = "0x40000C6")]
	[FieldOffset(Offset = "0x10")]
	private static EnvironmentDepthOcclusionController depthApi;

	[Token(Token = "0x40000C7")]
	[FieldOffset(Offset = "0x18")]
	internal static bool depthApiIsOn;

	[Token(Token = "0x40000C8")]
	[FieldOffset(Offset = "0x20")]
	private RoomChanger roomChanger;

	[Token(Token = "0x6000094")]
	[Address(RVA = "0x1D860C4", Offset = "0x1D850C4", VA = "0x1D860C4")]
	private void Start()
	{
	}

	[Token(Token = "0x6000095")]
	[Address(RVA = "0x1D86490", Offset = "0x1D85490", VA = "0x1D86490")]
	private void FindAPIs()
	{
	}

	[Token(Token = "0x6000096")]
	[Address(RVA = "0x1D86680", Offset = "0x1D85680", VA = "0x1D86680")]
	internal void SetDepthAPI(bool on)
	{
	}

	[Token(Token = "0x6000097")]
	[Address(RVA = "0x1D86708", Offset = "0x1D85708", VA = "0x1D86708")]
	public Quest3APIManager()
	{
	}
}
