using System.Collections.Generic;
using System.IO;
using Il2CppDummyDll;

namespace LitJson;

[Token(Token = "0x20001AC")]
public class JsonReader
{
	[Token(Token = "0x4000B36")]
	[FieldOffset(Offset = "0x0")]
	private static IDictionary<int, IDictionary<int, int[]>> parse_table;

	[Token(Token = "0x4000B37")]
	[FieldOffset(Offset = "0x10")]
	private Stack<int> automaton_stack;

	[Token(Token = "0x4000B38")]
	[FieldOffset(Offset = "0x18")]
	private int current_input;

	[Token(Token = "0x4000B39")]
	[FieldOffset(Offset = "0x1C")]
	private int current_symbol;

	[Token(Token = "0x4000B3A")]
	[FieldOffset(Offset = "0x20")]
	private bool end_of_json;

	[Token(Token = "0x4000B3B")]
	[FieldOffset(Offset = "0x21")]
	private bool end_of_input;

	[Token(Token = "0x4000B3C")]
	[FieldOffset(Offset = "0x28")]
	private Lexer lexer;

	[Token(Token = "0x4000B3D")]
	[FieldOffset(Offset = "0x30")]
	private bool parser_in_string;

	[Token(Token = "0x4000B3E")]
	[FieldOffset(Offset = "0x31")]
	private bool parser_return;

	[Token(Token = "0x4000B3F")]
	[FieldOffset(Offset = "0x32")]
	private bool read_started;

	[Token(Token = "0x4000B40")]
	[FieldOffset(Offset = "0x38")]
	private TextReader reader;

	[Token(Token = "0x4000B41")]
	[FieldOffset(Offset = "0x40")]
	private bool reader_is_owned;

	[Token(Token = "0x4000B42")]
	[FieldOffset(Offset = "0x41")]
	private bool skip_non_members;

	[Token(Token = "0x4000B43")]
	[FieldOffset(Offset = "0x48")]
	private object token_value;

	[Token(Token = "0x4000B44")]
	[FieldOffset(Offset = "0x50")]
	private JsonToken token;

	[Token(Token = "0x1700011E")]
	public bool AllowComments
	{
		[Token(Token = "0x6000ADB")]
		[Address(RVA = "0x1E274EC", Offset = "0x1E264EC", VA = "0x1E274EC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000ADC")]
		[Address(RVA = "0x1E27508", Offset = "0x1E26508", VA = "0x1E27508")]
		set
		{
		}
	}

	[Token(Token = "0x1700011F")]
	public bool AllowSingleQuotedStrings
	{
		[Token(Token = "0x6000ADD")]
		[Address(RVA = "0x1E27528", Offset = "0x1E26528", VA = "0x1E27528")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000ADE")]
		[Address(RVA = "0x1E27544", Offset = "0x1E26544", VA = "0x1E27544")]
		set
		{
		}
	}

	[Token(Token = "0x17000120")]
	public bool SkipNonMembers
	{
		[Token(Token = "0x6000ADF")]
		[Address(RVA = "0x1E27564", Offset = "0x1E26564", VA = "0x1E27564")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000AE0")]
		[Address(RVA = "0x1E2756C", Offset = "0x1E2656C", VA = "0x1E2756C")]
		set
		{
		}
	}

	[Token(Token = "0x17000121")]
	public bool EndOfInput
	{
		[Token(Token = "0x6000AE1")]
		[Address(RVA = "0x1E27578", Offset = "0x1E26578", VA = "0x1E27578")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000122")]
	public bool EndOfJson
	{
		[Token(Token = "0x6000AE2")]
		[Address(RVA = "0x1E27580", Offset = "0x1E26580", VA = "0x1E27580")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000123")]
	public JsonToken Token
	{
		[Token(Token = "0x6000AE3")]
		[Address(RVA = "0x1E27588", Offset = "0x1E26588", VA = "0x1E27588")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000124")]
	public object Value
	{
		[Token(Token = "0x6000AE4")]
		[Address(RVA = "0x1E27590", Offset = "0x1E26590", VA = "0x1E27590")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000AE5")]
	[Address(RVA = "0x1E27598", Offset = "0x1E26598", VA = "0x1E27598")]
	static JsonReader()
	{
	}

	[Token(Token = "0x6000AE6")]
	[Address(RVA = "0x1E25E54", Offset = "0x1E24E54", VA = "0x1E25E54")]
	public JsonReader(string json_text)
	{
	}

	[Token(Token = "0x6000AE7")]
	[Address(RVA = "0x1E25C74", Offset = "0x1E24C74", VA = "0x1E25C74")]
	public JsonReader(TextReader reader)
	{
	}

	[Token(Token = "0x6000AE8")]
	[Address(RVA = "0x1E27C74", Offset = "0x1E26C74", VA = "0x1E27C74")]
	private JsonReader(TextReader reader, bool owned)
	{
	}

	[Token(Token = "0x6000AE9")]
	[Address(RVA = "0x1E2759C", Offset = "0x1E2659C", VA = "0x1E2759C")]
	private static void PopulateParseTable()
	{
	}

	[Token(Token = "0x6000AEA")]
	[Address(RVA = "0x1E27F28", Offset = "0x1E26F28", VA = "0x1E27F28")]
	private static void TableAddCol(ParserToken row, int col, params int[] symbols)
	{
	}

	[Token(Token = "0x6000AEB")]
	[Address(RVA = "0x1E27E0C", Offset = "0x1E26E0C", VA = "0x1E27E0C")]
	private static void TableAddRow(ParserToken rule)
	{
	}

	[Token(Token = "0x6000AEC")]
	[Address(RVA = "0x1E28088", Offset = "0x1E27088", VA = "0x1E28088")]
	private void ProcessNumber(string number)
	{
	}

	[Token(Token = "0x6000AED")]
	[Address(RVA = "0x1E28274", Offset = "0x1E27274", VA = "0x1E28274")]
	private void ProcessSymbol()
	{
	}

	[Token(Token = "0x6000AEE")]
	[Address(RVA = "0x1E28434", Offset = "0x1E27434", VA = "0x1E28434")]
	private bool ReadToken()
	{
		return default;
	}

	[Token(Token = "0x6000AEF")]
	[Address(RVA = "0x1E2848C", Offset = "0x1E2748C", VA = "0x1E2848C")]
	public void Close()
	{
	}

	[Token(Token = "0x6000AF0")]
	[Address(RVA = "0x1E224AC", Offset = "0x1E214AC", VA = "0x1E224AC")]
	public bool Read()
	{
		return default;
	}
}
