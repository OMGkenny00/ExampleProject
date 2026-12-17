using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000012")]
public class OtimpoAutoEjaculation : MonoBehaviour
{
	[Token(Token = "0x4000080")]
	[FieldOffset(Offset = "0x20")]
	private OtimpoManager manager;

	[Token(Token = "0x4000081")]
	[FieldOffset(Offset = "0x28")]
	private bool isInsertRangeLong;

	[Token(Token = "0x4000082")]
	[FieldOffset(Offset = "0x2C")]
	private float pistonDeltaTime;

	[Token(Token = "0x4000083")]
	[FieldOffset(Offset = "0x30")]
	private float[] pistonDeltaTimes;

	[Token(Token = "0x4000084")]
	[FieldOffset(Offset = "0x38")]
	private int pistonTimesIndex;

	[Token(Token = "0x4000085")]
	[FieldOffset(Offset = "0x3C")]
	internal float avgPistonSpeed;

	[Token(Token = "0x4000086")]
	[FieldOffset(Offset = "0x40")]
	internal int pistonSpeedLevel;

	[Token(Token = "0x4000087")]
	[FieldOffset(Offset = "0x44")]
	private float changeAudioTimeDelta;

	[Token(Token = "0x4000088")]
	[FieldOffset(Offset = "0x48")]
	private float ejaculateLevel;

	[Token(Token = "0x4000089")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private Slider ejaculateLevelViewer;

	[Token(Token = "0x400008A")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private Animator anim;

	[Token(Token = "0x600006A")]
	[Address(RVA = "0x1D83FE8", Offset = "0x1D82FE8", VA = "0x1D83FE8")]
	private void Start()
	{
	}

	[Token(Token = "0x600006B")]
	[Address(RVA = "0x1D84040", Offset = "0x1D83040", VA = "0x1D84040")]
	private void Update()
	{
	}

	[Token(Token = "0x600006C")]
	[Address(RVA = "0x1D84198", Offset = "0x1D83198", VA = "0x1D84198")]
	private void CulcPistonSpeed()
	{
	}

	[Token(Token = "0x600006D")]
	[Address(RVA = "0x1D845C0", Offset = "0x1D835C0", VA = "0x1D845C0")]
	private void CulcPistonSpeedLevel()
	{
	}

	[Token(Token = "0x600006E")]
	[Address(RVA = "0x1D846D4", Offset = "0x1D836D4", VA = "0x1D846D4")]
	public OtimpoAutoEjaculation()
	{
	}
}
