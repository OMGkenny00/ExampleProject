using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000035")]
public class BackToMenuCanvas : MonoBehaviour
{
	[Token(Token = "0x4000140")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject realBody;

	[Token(Token = "0x4000141")]
	[FieldOffset(Offset = "0x28")]
	private AudioSource audioSource;

	[Token(Token = "0x4000142")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private AudioClip moveScene;

	[Token(Token = "0x4000143")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private AudioClip panelOn;

	[Token(Token = "0x4000144")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private AudioClip panelOff;

	[Token(Token = "0x6000103")]
	[Address(RVA = "0x1D8ADDC", Offset = "0x1D89DDC", VA = "0x1D8ADDC")]
	private void Start()
	{
	}

	[Token(Token = "0x6000104")]
	[Address(RVA = "0x1D8AE4C", Offset = "0x1D89E4C", VA = "0x1D8AE4C")]
	private void Update()
	{
	}

	[Token(Token = "0x6000105")]
	[Address(RVA = "0x1D8AF28", Offset = "0x1D89F28", VA = "0x1D8AF28")]
	public void BackToMenu()
	{
	}

	[Token(Token = "0x6000106")]
	[Address(RVA = "0x1D8AEB0", Offset = "0x1D89EB0", VA = "0x1D8AEB0")]
	public void SwitchCanvas()
	{
	}

	[Token(Token = "0x6000107")]
	[Address(RVA = "0x1D8AFB4", Offset = "0x1D89FB4", VA = "0x1D8AFB4")]
	public BackToMenuCanvas()
	{
	}
}
