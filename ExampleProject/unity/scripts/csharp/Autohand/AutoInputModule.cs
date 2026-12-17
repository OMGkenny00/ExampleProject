using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine.EventSystems;

namespace Autohand;

[Token(Token = "0x2000141")]
public class AutoInputModule : BaseInputModule
{
	[Token(Token = "0x40008F3")]
	[FieldOffset(Offset = "0x58")]
	private List<HandCanvasPointer> pointers;

	[Token(Token = "0x40008F4")]
	[FieldOffset(Offset = "0x60")]
	private PointerEventData[] eventDatas;

	[Token(Token = "0x40008F5")]
	[FieldOffset(Offset = "0x68")]
	private AutoInputModule _instance;

	[Token(Token = "0x40008F6")]
	[FieldOffset(Offset = "0x70")]
	private bool _isDestroyed;

	[Token(Token = "0x170000C6")]
	public AutoInputModule Instance
	{
		[Token(Token = "0x60007FF")]
		[Address(RVA = "0x1DFDC54", Offset = "0x1DFCC54", VA = "0x1DFDC54")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000800")]
	[Address(RVA = "0x1DFE00C", Offset = "0x1DFD00C", VA = "0x1DFE00C", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6000801")]
	[Address(RVA = "0x1DFE014", Offset = "0x1DFD014", VA = "0x1DFE014", Slot = "8")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6000802")]
	[Address(RVA = "0x1DFE020", Offset = "0x1DFD020", VA = "0x1DFE020")]
	public int AddPointer(HandCanvasPointer pointer)
	{
		return default;
	}

	[Token(Token = "0x6000803")]
	[Address(RVA = "0x1DFE2D8", Offset = "0x1DFD2D8", VA = "0x1DFE2D8")]
	public void RemovePointer(HandCanvasPointer pointer)
	{
	}

	[Token(Token = "0x6000804")]
	[Address(RVA = "0x1DFE65C", Offset = "0x1DFD65C", VA = "0x1DFE65C", Slot = "17")]
	public override void Process()
	{
	}

	[Token(Token = "0x6000805")]
	[Address(RVA = "0x1DFEABC", Offset = "0x1DFDABC", VA = "0x1DFEABC")]
	public void ProcessPress(int index)
	{
	}

	[Token(Token = "0x6000806")]
	[Address(RVA = "0x1DFED44", Offset = "0x1DFDD44", VA = "0x1DFED44")]
	public void ProcessRelease(int index)
	{
	}

	[Token(Token = "0x6000807")]
	[Address(RVA = "0x1DFF0F0", Offset = "0x1DFE0F0", VA = "0x1DFF0F0")]
	public PointerEventData GetData(int index)
	{
		return null;
	}

	[Token(Token = "0x6000808")]
	[Address(RVA = "0x1DFF120", Offset = "0x1DFE120", VA = "0x1DFF120")]
	public AutoInputModule()
	{
	}
}
