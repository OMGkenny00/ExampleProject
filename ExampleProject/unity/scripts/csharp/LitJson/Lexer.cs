using System.IO;
using System.Text;
using Il2CppDummyDll;

namespace LitJson;

[Token(Token = "0x20001B1")]
internal class Lexer
{
	[Token(Token = "0x20001B2")]
	private delegate bool StateHandler(FsmContext ctx);

	[Token(Token = "0x4000B5F")]
	[FieldOffset(Offset = "0x0")]
	private static int[] fsm_return_table;

	[Token(Token = "0x4000B60")]
	[FieldOffset(Offset = "0x8")]
	private static StateHandler[] fsm_handler_table;

	[Token(Token = "0x4000B61")]
	[FieldOffset(Offset = "0x10")]
	private bool allow_comments;

	[Token(Token = "0x4000B62")]
	[FieldOffset(Offset = "0x11")]
	private bool allow_single_quoted_strings;

	[Token(Token = "0x4000B63")]
	[FieldOffset(Offset = "0x12")]
	private bool end_of_input;

	[Token(Token = "0x4000B64")]
	[FieldOffset(Offset = "0x18")]
	private FsmContext fsm_context;

	[Token(Token = "0x4000B65")]
	[FieldOffset(Offset = "0x20")]
	private int input_buffer;

	[Token(Token = "0x4000B66")]
	[FieldOffset(Offset = "0x24")]
	private int input_char;

	[Token(Token = "0x4000B67")]
	[FieldOffset(Offset = "0x28")]
	private TextReader reader;

	[Token(Token = "0x4000B68")]
	[FieldOffset(Offset = "0x30")]
	private int state;

	[Token(Token = "0x4000B69")]
	[FieldOffset(Offset = "0x38")]
	private StringBuilder string_buffer;

	[Token(Token = "0x4000B6A")]
	[FieldOffset(Offset = "0x40")]
	private string string_value;

	[Token(Token = "0x4000B6B")]
	[FieldOffset(Offset = "0x48")]
	private int token;

	[Token(Token = "0x4000B6C")]
	[FieldOffset(Offset = "0x4C")]
	private int unichar;

	[Token(Token = "0x17000129")]
	public bool AllowComments
	{
		[Token(Token = "0x6000B15")]
		[Address(RVA = "0x1E28DF0", Offset = "0x1E27DF0", VA = "0x1E28DF0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000B16")]
		[Address(RVA = "0x1E28DF8", Offset = "0x1E27DF8", VA = "0x1E28DF8")]
		set
		{
		}
	}

	[Token(Token = "0x1700012A")]
	public bool AllowSingleQuotedStrings
	{
		[Token(Token = "0x6000B17")]
		[Address(RVA = "0x1E28E04", Offset = "0x1E27E04", VA = "0x1E28E04")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000B18")]
		[Address(RVA = "0x1E28E0C", Offset = "0x1E27E0C", VA = "0x1E28E0C")]
		set
		{
		}
	}

	[Token(Token = "0x1700012B")]
	public bool EndOfInput
	{
		[Token(Token = "0x6000B19")]
		[Address(RVA = "0x1E28E18", Offset = "0x1E27E18", VA = "0x1E28E18")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700012C")]
	public int Token
	{
		[Token(Token = "0x6000B1A")]
		[Address(RVA = "0x1E28E20", Offset = "0x1E27E20", VA = "0x1E28E20")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700012D")]
	public string StringValue
	{
		[Token(Token = "0x6000B1B")]
		[Address(RVA = "0x1E28E28", Offset = "0x1E27E28", VA = "0x1E28E28")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000B1C")]
	[Address(RVA = "0x1E28E30", Offset = "0x1E27E30", VA = "0x1E28E30")]
	static Lexer()
	{
	}

	[Token(Token = "0x6000B1D")]
	[Address(RVA = "0x1E29788", Offset = "0x1E28788", VA = "0x1E29788")]
	public Lexer(TextReader reader)
	{
	}

	[Token(Token = "0x6000B1E")]
	[Address(RVA = "0x1E29880", Offset = "0x1E28880", VA = "0x1E29880")]
	private static int HexValue(int digit)
	{
		return default;
	}

	[Token(Token = "0x6000B1F")]
	[Address(RVA = "0x1E28E34", Offset = "0x1E27E34", VA = "0x1E28E34")]
	private static void PopulateFsmTables()
	{
	}

	[Token(Token = "0x6000B20")]
	[Address(RVA = "0x1E29A0C", Offset = "0x1E28A0C", VA = "0x1E29A0C")]
	private static char ProcessEscChar(int esc_char)
	{
		return default;
	}

	[Token(Token = "0x6000B21")]
	[Address(RVA = "0x1E29AFC", Offset = "0x1E28AFC", VA = "0x1E29AFC")]
	private static bool State1(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B22")]
	[Address(RVA = "0x1E29D04", Offset = "0x1E28D04", VA = "0x1E29D04")]
	private static bool State2(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B23")]
	[Address(RVA = "0x1E29DAC", Offset = "0x1E28DAC", VA = "0x1E29DAC")]
	private static bool State3(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B24")]
	[Address(RVA = "0x1E29EE8", Offset = "0x1E28EE8", VA = "0x1E29EE8")]
	private static bool State4(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B25")]
	[Address(RVA = "0x1E29FE0", Offset = "0x1E28FE0", VA = "0x1E29FE0")]
	private static bool State5(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B26")]
	[Address(RVA = "0x1E2A05C", Offset = "0x1E2905C", VA = "0x1E2A05C")]
	private static bool State6(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B27")]
	[Address(RVA = "0x1E2A158", Offset = "0x1E29158", VA = "0x1E2A158")]
	private static bool State7(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B28")]
	[Address(RVA = "0x1E2A1EC", Offset = "0x1E291EC", VA = "0x1E2A1EC")]
	private static bool State8(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B29")]
	[Address(RVA = "0x1E2A2A8", Offset = "0x1E292A8", VA = "0x1E2A2A8")]
	private static bool State9(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B2A")]
	[Address(RVA = "0x1E2A310", Offset = "0x1E29310", VA = "0x1E2A310")]
	private static bool State10(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B2B")]
	[Address(RVA = "0x1E2A378", Offset = "0x1E29378", VA = "0x1E2A378")]
	private static bool State11(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B2C")]
	[Address(RVA = "0x1E2A3E4", Offset = "0x1E293E4", VA = "0x1E2A3E4")]
	private static bool State12(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B2D")]
	[Address(RVA = "0x1E2A44C", Offset = "0x1E2944C", VA = "0x1E2A44C")]
	private static bool State13(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B2E")]
	[Address(RVA = "0x1E2A4B4", Offset = "0x1E294B4", VA = "0x1E2A4B4")]
	private static bool State14(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B2F")]
	[Address(RVA = "0x1E2A51C", Offset = "0x1E2951C", VA = "0x1E2A51C")]
	private static bool State15(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B30")]
	[Address(RVA = "0x1E2A588", Offset = "0x1E29588", VA = "0x1E2A588")]
	private static bool State16(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B31")]
	[Address(RVA = "0x1E2A5F0", Offset = "0x1E295F0", VA = "0x1E2A5F0")]
	private static bool State17(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B32")]
	[Address(RVA = "0x1E2A658", Offset = "0x1E29658", VA = "0x1E2A658")]
	private static bool State18(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B33")]
	[Address(RVA = "0x1E2A6C4", Offset = "0x1E296C4", VA = "0x1E2A6C4")]
	private static bool State19(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B34")]
	[Address(RVA = "0x1E2A76C", Offset = "0x1E2976C", VA = "0x1E2A76C")]
	private static bool State20(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B35")]
	[Address(RVA = "0x1E2A7D8", Offset = "0x1E297D8", VA = "0x1E2A7D8")]
	private static bool State21(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B36")]
	[Address(RVA = "0x1E2A910", Offset = "0x1E29910", VA = "0x1E2A910")]
	private static bool State22(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B37")]
	[Address(RVA = "0x1E2AA84", Offset = "0x1E29A84", VA = "0x1E2AA84")]
	private static bool State23(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B38")]
	[Address(RVA = "0x1E2AB2C", Offset = "0x1E29B2C", VA = "0x1E2AB2C")]
	private static bool State24(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B39")]
	[Address(RVA = "0x1E2ABA0", Offset = "0x1E29BA0", VA = "0x1E2ABA0")]
	private static bool State25(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B3A")]
	[Address(RVA = "0x1E2AC1C", Offset = "0x1E29C1C", VA = "0x1E2AC1C")]
	private static bool State26(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B3B")]
	[Address(RVA = "0x1E2AC84", Offset = "0x1E29C84", VA = "0x1E2AC84")]
	private static bool State27(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B3C")]
	[Address(RVA = "0x1E2ACEC", Offset = "0x1E29CEC", VA = "0x1E2ACEC")]
	private static bool State28(FsmContext ctx)
	{
		return default;
	}

	[Token(Token = "0x6000B3D")]
	[Address(RVA = "0x1E29CD4", Offset = "0x1E28CD4", VA = "0x1E29CD4")]
	private bool GetChar()
	{
		return default;
	}

	[Token(Token = "0x6000B3E")]
	[Address(RVA = "0x1E2AD64", Offset = "0x1E29D64", VA = "0x1E2AD64")]
	private int NextChar()
	{
		return default;
	}

	[Token(Token = "0x6000B3F")]
	[Address(RVA = "0x1E2AD9C", Offset = "0x1E29D9C", VA = "0x1E2AD9C")]
	public bool NextToken()
	{
		return default;
	}

	[Token(Token = "0x6000B40")]
	[Address(RVA = "0x1E29EDC", Offset = "0x1E28EDC", VA = "0x1E29EDC")]
	private void UngetChar()
	{
	}
}
