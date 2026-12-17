using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200000C")]
public class BlowJobManager : InsertTargetBase
{
	[Token(Token = "0x400005C")]
	[FieldOffset(Offset = "0x40")]
	private bool isGoing;

	[Token(Token = "0x400005D")]
	[FieldOffset(Offset = "0x41")]
	[SerializeField]
	private bool debugEjaculate;

	[Token(Token = "0x17000006")]
	internal bool IsGoing
	{
		[Token(Token = "0x600003F")]
		[Address(RVA = "0x1D82FE8", Offset = "0x1D81FE8", VA = "0x1D82FE8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000040")]
	[Address(RVA = "0x1D82FF0", Offset = "0x1D81FF0", VA = "0x1D82FF0")]
	private void Start()
	{
	}

	[Token(Token = "0x6000041")]
	[Address(RVA = "0x1D830A4", Offset = "0x1D820A4", VA = "0x1D830A4")]
	private void Update()
	{
	}

	[Token(Token = "0x6000042")]
	[Address(RVA = "0x1D83120", Offset = "0x1D82120", VA = "0x1D83120", Slot = "7")]
	internal override float GetPistonLength()
	{
		return default;
	}

	[Token(Token = "0x6000043")]
	[Address(RVA = "0x1D83150", Offset = "0x1D82150", VA = "0x1D83150", Slot = "4")]
	internal override void StartInserted()
	{
	}

	[Token(Token = "0x6000044")]
	[Address(RVA = "0x1D8317C", Offset = "0x1D8217C", VA = "0x1D8317C", Slot = "5")]
	internal override void EndInserted()
	{
	}

	[Token(Token = "0x6000045")]
	[Address(RVA = "0x1D831A4", Offset = "0x1D821A4", VA = "0x1D831A4", Slot = "6")]
	internal override void Ejaculated()
	{
	}

	[Token(Token = "0x6000046")]
	[Address(RVA = "0x1D831C0", Offset = "0x1D821C0", VA = "0x1D831C0")]
	public BlowJobManager()
	{
	}
}
