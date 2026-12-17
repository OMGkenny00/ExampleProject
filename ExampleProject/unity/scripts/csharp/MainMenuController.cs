using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200004D")]
public class MainMenuController : MonoBehaviour
{
	[Token(Token = "0x40001C5")]
	[FieldOffset(Offset = "0x20")]
	private AudioSource audioSource;

	[Token(Token = "0x40001C6")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private AudioClip moveSceneClip;

	[Token(Token = "0x40001C7")]
	[FieldOffset(Offset = "0x30")]
	private PlayerManager player;

	[Token(Token = "0x40001C8")]
	[FieldOffset(Offset = "0x38")]
	private SaveManager saveManager;

	[Token(Token = "0x40001C9")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Header("部屋設定")]
	private TMP_Dropdown roomDropdown;

	[Token(Token = "0x40001CA")]
	[FieldOffset(Offset = "0x48")]
	private RoomChanger roomChanger;

	[Token(Token = "0x40001CB")]
	[FieldOffset(Offset = "0x0")]
	private static bool selectedRoomInitialized;

	[Token(Token = "0x40001CC")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[Header("DepthAPI設定")]
	private GameObject depthApiRow;

	[Token(Token = "0x40001CD")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private CustomToggleButton depthApiToggle;

	[Token(Token = "0x40001CE")]
	[FieldOffset(Offset = "0x60")]
	private Quest3APIManager quest3API;

	[Token(Token = "0x40001CF")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	[Header("テストキャラ生成")]
	private CustomToggleButton testModelToggle;

	[Token(Token = "0x40001D0")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private GameObject testModelPrefab;

	[Token(Token = "0x40001D1")]
	[FieldOffset(Offset = "0x78")]
	private GameObject generatedCharacter;

	[Token(Token = "0x40001D2")]
	[FieldOffset(Offset = "0x80")]
	[Header("手オフセット設定")]
	[SerializeField]
	private Button handSettingButton;

	[Token(Token = "0x40001D3")]
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	[Header("設定確認関連")]
	private TextMeshProUGUI deviceText;

	[Token(Token = "0x40001D4")]
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	private TextMeshProUGUI pluginPloviderName;

	[Token(Token = "0x60001AF")]
	[Address(RVA = "0x1D944CC", Offset = "0x1D934CC", VA = "0x1D944CC")]
	private void Update()
	{
	}

	[Token(Token = "0x60001B0")]
	[Address(RVA = "0x1D945E0", Offset = "0x1D935E0", VA = "0x1D945E0")]
	private void Awake()
	{
	}

	[Token(Token = "0x60001B1")]
	[Address(RVA = "0x1D94D00", Offset = "0x1D93D00", VA = "0x1D94D00")]
	private void Start()
	{
	}

	[Token(Token = "0x60001B2")]
	[Address(RVA = "0x1D946A8", Offset = "0x1D936A8", VA = "0x1D946A8")]
	private void SetDepthApiRow()
	{
	}

	[Token(Token = "0x60001B3")]
	[Address(RVA = "0x1D94740", Offset = "0x1D93740", VA = "0x1D94740")]
	private void InitRoomDrop()
	{
	}

	[Token(Token = "0x60001B4")]
	[Address(RVA = "0x1D94E2C", Offset = "0x1D93E2C", VA = "0x1D94E2C")]
	private void SetDropdownVal(TMP_Dropdown drop, string val)
	{
	}

	[Token(Token = "0x60001B5")]
	[Address(RVA = "0x1D94F10", Offset = "0x1D93F10", VA = "0x1D94F10")]
	public void GenTestModel()
	{
	}

	[Token(Token = "0x60001B6")]
	[Address(RVA = "0x1D95298", Offset = "0x1D94298", VA = "0x1D95298")]
	public void SwitchDepthAPI(CustomToggleButton button)
	{
	}

	[Token(Token = "0x60001B7")]
	[Address(RVA = "0x1D952B8", Offset = "0x1D942B8", VA = "0x1D952B8")]
	public void SelectRoom(int val)
	{
	}

	[Token(Token = "0x60001B8")]
	[Address(RVA = "0x1D95484", Offset = "0x1D94484", VA = "0x1D95484")]
	public void MoveScene(string name)
	{
	}

	[Token(Token = "0x60001B9")]
	[Address(RVA = "0x1D95534", Offset = "0x1D94534", VA = "0x1D95534")]
	public MainMenuController()
	{
	}
}
