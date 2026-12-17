using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000066")]
public class WholeSettingsManager : MonoBehaviour
{
	[Token(Token = "0x400029D")]
	[FieldOffset(Offset = "0x20")]
	private Quest3APIManager quest3Api;

	[Token(Token = "0x400029E")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private GameObject depthApiRow;

	[Token(Token = "0x400029F")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private CustomToggleButton depthApiButton;

	[Token(Token = "0x40002A0")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private GameObject renderHandRow;

	[Token(Token = "0x40002A1")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private CustomToggleButton renderHandButton;

	[Token(Token = "0x40002A2")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private GameObject handTrackingRow;

	[Token(Token = "0x40002A3")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private SkinnedMeshRenderer[] handMeshes;

	[Token(Token = "0x40002A4")]
	[FieldOffset(Offset = "0x58")]
	private int penisCount;

	[Token(Token = "0x40002A5")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private GameObject penisAnnotation;

	[Token(Token = "0x40002A6")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private GameObject penis;

	[Token(Token = "0x40002A7")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private GameObject controllerPanel;

	[Token(Token = "0x6000275")]
	[Address(RVA = "0x1D9DC48", Offset = "0x1D9CC48", VA = "0x1D9DC48")]
	private void Start()
	{
	}

	[Token(Token = "0x6000276")]
	[Address(RVA = "0x1D9DDF4", Offset = "0x1D9CDF4", VA = "0x1D9DDF4")]
	public void SwitchDanmen(CustomToggleButton danmenToggle)
	{
	}

	[Token(Token = "0x6000277")]
	[Address(RVA = "0x1D9DEC8", Offset = "0x1D9CEC8", VA = "0x1D9DEC8")]
	public void SwitchHandCollision(CustomToggleButton button)
	{
	}

	[Token(Token = "0x6000278")]
	[Address(RVA = "0x1D9DF38", Offset = "0x1D9CF38", VA = "0x1D9DF38")]
	public void SwitchDepthAPI(CustomToggleButton button)
	{
	}

	[Token(Token = "0x6000279")]
	[Address(RVA = "0x1D9DF88", Offset = "0x1D9CF88", VA = "0x1D9DF88")]
	public void SwitchRenderHand()
	{
	}

	[Token(Token = "0x600027A")]
	[Address(RVA = "0x1D9E064", Offset = "0x1D9D064", VA = "0x1D9E064")]
	public void ChangeLight(float val)
	{
	}

	[Token(Token = "0x600027B")]
	[Address(RVA = "0x1D9E06C", Offset = "0x1D9D06C", VA = "0x1D9E06C")]
	public void AddPenis()
	{
	}

	[Token(Token = "0x600027C")]
	[Address(RVA = "0x1D9E1A4", Offset = "0x1D9D1A4", VA = "0x1D9E1A4")]
	public void SwitchControllerPanel(CustomToggleButton button)
	{
	}

	[Token(Token = "0x600027D")]
	[Address(RVA = "0x1D9E1C8", Offset = "0x1D9D1C8", VA = "0x1D9E1C8")]
	public WholeSettingsManager()
	{
	}
}
