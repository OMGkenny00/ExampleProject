using Autohand;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000043")]
public class PlayerManager : MonoBehaviour
{
	[Token(Token = "0x400017B")]
	[FieldOffset(Offset = "0x0")]
	private static PlayerManager instance;

	[Token(Token = "0x400017C")]
	[FieldOffset(Offset = "0x20")]
	public Transform rightHandAnchor;

	[Token(Token = "0x400017D")]
	[FieldOffset(Offset = "0x28")]
	public Transform leftHandAnchor;

	[Token(Token = "0x400017E")]
	[FieldOffset(Offset = "0x30")]
	private Transform handTrackAnchorL;

	[Token(Token = "0x400017F")]
	[FieldOffset(Offset = "0x38")]
	private Transform handTrackAnchorR;

	[Token(Token = "0x4000180")]
	[FieldOffset(Offset = "0x40")]
	private Transform questControllerAnchorL;

	[Token(Token = "0x4000181")]
	[FieldOffset(Offset = "0x48")]
	private Transform questControllerAnchorR;

	[Token(Token = "0x4000182")]
	[FieldOffset(Offset = "0x50")]
	public Transform rightVirtualHand;

	[Token(Token = "0x4000183")]
	[FieldOffset(Offset = "0x58")]
	public Transform leftVirtualHand;

	[Token(Token = "0x4000184")]
	[FieldOffset(Offset = "0x60")]
	public Transform rightHandColliderRoot;

	[Token(Token = "0x4000185")]
	[FieldOffset(Offset = "0x68")]
	public Transform leftHandColliderRoot;

	[Token(Token = "0x4000186")]
	[FieldOffset(Offset = "0x70")]
	public Transform rightEye;

	[Token(Token = "0x4000187")]
	[FieldOffset(Offset = "0x78")]
	public Transform leftEye;

	[Token(Token = "0x4000188")]
	[FieldOffset(Offset = "0x80")]
	public AutoHandPlayer autoHandPlayer;

	[Token(Token = "0x4000189")]
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	private GameObject[] controllerObjects;

	[Token(Token = "0x400018A")]
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	private GameObject[] handtrackingObjects;

	[Token(Token = "0x400018B")]
	[FieldOffset(Offset = "0x98")]
	internal OpenXRInputManager OXRInput;

	[Token(Token = "0x400018C")]
	[FieldOffset(Offset = "0xA0")]
	internal bool isOVRPlayer;

	[Token(Token = "0x400018D")]
	[FieldOffset(Offset = "0xA1")]
	private bool usingVive;

	[Token(Token = "0x400018E")]
	[FieldOffset(Offset = "0xA4")]
	internal PluginProvider provider;

	[Token(Token = "0x400018F")]
	[FieldOffset(Offset = "0xA8")]
	public bool isQuest3;

	[Token(Token = "0x4000190")]
	[FieldOffset(Offset = "0xA9")]
	public bool fixHeadPos;

	[Token(Token = "0x4000191")]
	[FieldOffset(Offset = "0xAA")]
	internal bool movableByContriller;

	[Token(Token = "0x1700003D")]
	public static PlayerManager Instance
	{
		[Token(Token = "0x6000192")]
		[Address(RVA = "0x1D7F87C", Offset = "0x1D7E87C", VA = "0x1D7F87C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000193")]
	[Address(RVA = "0x1D92D70", Offset = "0x1D91D70", VA = "0x1D92D70")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000194")]
	[Address(RVA = "0x1D92FC8", Offset = "0x1D91FC8", VA = "0x1D92FC8")]
	private void Update()
	{
	}

	[Token(Token = "0x6000195")]
	[Address(RVA = "0x1D7FA58", Offset = "0x1D7EA58", VA = "0x1D7FA58")]
	public Vector3 GetRHandActualPosition()
	{
		return default;
	}

	[Token(Token = "0x6000196")]
	[Address(RVA = "0x1D9356C", Offset = "0x1D9256C", VA = "0x1D9356C")]
	public Vector3 GetRHandDiffVec()
	{
		return default;
	}

	[Token(Token = "0x6000197")]
	[Address(RVA = "0x1D7FBC4", Offset = "0x1D7EBC4", VA = "0x1D7FBC4")]
	public Vector3 GetLHandActualPosition()
	{
		return default;
	}

	[Token(Token = "0x6000198")]
	[Address(RVA = "0x1D935BC", Offset = "0x1D925BC", VA = "0x1D935BC")]
	public Vector3 GetLHandDiffVec()
	{
		return default;
	}

	[Token(Token = "0x6000199")]
	[Address(RVA = "0x1D85908", Offset = "0x1D84908", VA = "0x1D85908")]
	public Vector3 GetPlayerEyeCenter()
	{
		return default;
	}

	[Token(Token = "0x600019A")]
	[Address(RVA = "0x1D810C8", Offset = "0x1D800C8", VA = "0x1D810C8")]
	public Vector3 GetPlayerMouthAnchor()
	{
		return default;
	}

	[Token(Token = "0x600019B")]
	[Address(RVA = "0x1D9360C", Offset = "0x1D9260C", VA = "0x1D9360C")]
	public bool IsHandTracking()
	{
		return default;
	}

	[Token(Token = "0x600019C")]
	[Address(RVA = "0x1D93630", Offset = "0x1D92630", VA = "0x1D93630")]
	public PlayerManager()
	{
	}
}
