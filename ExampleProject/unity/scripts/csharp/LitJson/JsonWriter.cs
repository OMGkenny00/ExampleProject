using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Il2CppDummyDll;

namespace LitJson;

[Token(Token = "0x20001AF")]
public class JsonWriter
{
	[Token(Token = "0x4000B50")]
	[FieldOffset(Offset = "0x0")]
	private static NumberFormatInfo number_format;

	[Token(Token = "0x4000B51")]
	[FieldOffset(Offset = "0x10")]
	private WriterContext context;

	[Token(Token = "0x4000B52")]
	[FieldOffset(Offset = "0x18")]
	private Stack<WriterContext> ctx_stack;

	[Token(Token = "0x4000B53")]
	[FieldOffset(Offset = "0x20")]
	private bool has_reached_end;

	[Token(Token = "0x4000B54")]
	[FieldOffset(Offset = "0x28")]
	private char[] hex_seq;

	[Token(Token = "0x4000B55")]
	[FieldOffset(Offset = "0x30")]
	private int indentation;

	[Token(Token = "0x4000B56")]
	[FieldOffset(Offset = "0x34")]
	private int indent_value;

	[Token(Token = "0x4000B57")]
	[FieldOffset(Offset = "0x38")]
	private StringBuilder inst_string_builder;

	[Token(Token = "0x4000B58")]
	[FieldOffset(Offset = "0x40")]
	private bool pretty_print;

	[Token(Token = "0x4000B59")]
	[FieldOffset(Offset = "0x41")]
	private bool validate;

	[Token(Token = "0x4000B5A")]
	[FieldOffset(Offset = "0x48")]
	private TextWriter writer;

	[Token(Token = "0x17000125")]
	public int IndentValue
	{
		[Token(Token = "0x6000AF2")]
		[Address(RVA = "0x1E284E8", Offset = "0x1E274E8", VA = "0x1E284E8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000AF3")]
		[Address(RVA = "0x1E284F0", Offset = "0x1E274F0", VA = "0x1E284F0")]
		set
		{
		}
	}

	[Token(Token = "0x17000126")]
	public bool PrettyPrint
	{
		[Token(Token = "0x6000AF4")]
		[Address(RVA = "0x1E28504", Offset = "0x1E27504", VA = "0x1E28504")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000AF5")]
		[Address(RVA = "0x1E2850C", Offset = "0x1E2750C", VA = "0x1E2850C")]
		set
		{
		}
	}

	[Token(Token = "0x17000127")]
	public TextWriter TextWriter
	{
		[Token(Token = "0x6000AF6")]
		[Address(RVA = "0x1E28518", Offset = "0x1E27518", VA = "0x1E28518")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000128")]
	public bool Validate
	{
		[Token(Token = "0x6000AF7")]
		[Address(RVA = "0x1E28520", Offset = "0x1E27520", VA = "0x1E28520")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000AF8")]
		[Address(RVA = "0x1E28528", Offset = "0x1E27528", VA = "0x1E28528")]
		set
		{
		}
	}

	[Token(Token = "0x6000AF9")]
	[Address(RVA = "0x1E28534", Offset = "0x1E27534", VA = "0x1E28534")]
	static JsonWriter()
	{
	}

	[Token(Token = "0x6000AFA")]
	[Address(RVA = "0x1E1DA24", Offset = "0x1E1CA24", VA = "0x1E1DA24")]
	public JsonWriter()
	{
	}

	[Token(Token = "0x6000AFB")]
	[Address(RVA = "0x1E286C4", Offset = "0x1E276C4", VA = "0x1E286C4")]
	public JsonWriter(StringBuilder sb)
	{
	}

	[Token(Token = "0x6000AFC")]
	[Address(RVA = "0x1E1C620", Offset = "0x1E1B620", VA = "0x1E1C620")]
	public JsonWriter(TextWriter writer)
	{
	}

	[Token(Token = "0x6000AFD")]
	[Address(RVA = "0x1E28730", Offset = "0x1E27730", VA = "0x1E28730")]
	private void DoValidation(Condition cond)
	{
	}

	[Token(Token = "0x6000AFE")]
	[Address(RVA = "0x1E28590", Offset = "0x1E27590", VA = "0x1E28590")]
	private void Init()
	{
	}

	[Token(Token = "0x6000AFF")]
	[Address(RVA = "0x1E288B4", Offset = "0x1E278B4", VA = "0x1E288B4")]
	private static void IntToHex(int n, char[] hex)
	{
	}

	[Token(Token = "0x6000B00")]
	[Address(RVA = "0x1E2892C", Offset = "0x1E2792C", VA = "0x1E2892C")]
	private void Indent()
	{
	}

	[Token(Token = "0x6000B01")]
	[Address(RVA = "0x1E28944", Offset = "0x1E27944", VA = "0x1E28944")]
	private void Put(string str)
	{
	}

	[Token(Token = "0x6000B02")]
	[Address(RVA = "0x1E289D0", Offset = "0x1E279D0", VA = "0x1E289D0")]
	private void PutNewline()
	{
	}

	[Token(Token = "0x6000B03")]
	[Address(RVA = "0x1E289D8", Offset = "0x1E279D8", VA = "0x1E289D8")]
	private void PutNewline(bool add_comma)
	{
	}

	[Token(Token = "0x6000B04")]
	[Address(RVA = "0x1E28A60", Offset = "0x1E27A60", VA = "0x1E28A60")]
	private void PutString(string str)
	{
	}

	[Token(Token = "0x6000B05")]
	[Address(RVA = "0x1E28D68", Offset = "0x1E27D68", VA = "0x1E28D68")]
	private void Unindent()
	{
	}

	[Token(Token = "0x6000B06")]
	[Address(RVA = "0x1E28D80", Offset = "0x1E27D80", VA = "0x1E28D80", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6000B07")]
	[Address(RVA = "0x1E25858", Offset = "0x1E24858", VA = "0x1E25858")]
	public void Reset()
	{
	}

	[Token(Token = "0x6000B08")]
	[Address(RVA = "0x1E1B8F8", Offset = "0x1E1A8F8", VA = "0x1E1B8F8")]
	public void Write(bool boolean)
	{
	}

	[Token(Token = "0x6000B09")]
	[Address(RVA = "0x1E26400", Offset = "0x1E25400", VA = "0x1E26400")]
	public void Write(decimal number)
	{
	}

	[Token(Token = "0x6000B0A")]
	[Address(RVA = "0x1E1B990", Offset = "0x1E1A990", VA = "0x1E1B990")]
	public void Write(double number)
	{
	}

	[Token(Token = "0x6000B0B")]
	[Address(RVA = "0x1E1BACC", Offset = "0x1E1AACC", VA = "0x1E1BACC")]
	public void Write(int number)
	{
	}

	[Token(Token = "0x6000B0C")]
	[Address(RVA = "0x1E1BBA0", Offset = "0x1E1ABA0", VA = "0x1E1BBA0")]
	public void Write(long number)
	{
	}

	[Token(Token = "0x6000B0D")]
	[Address(RVA = "0x1E1B86C", Offset = "0x1E1A86C", VA = "0x1E1B86C")]
	public void Write(string str)
	{
	}

	[Token(Token = "0x6000B0E")]
	[Address(RVA = "0x1E25610", Offset = "0x1E24610", VA = "0x1E25610")]
	public void Write(ulong number)
	{
	}

	[Token(Token = "0x6000B0F")]
	[Address(RVA = "0x1E1BD68", Offset = "0x1E1AD68", VA = "0x1E1BD68")]
	public void WriteArrayEnd()
	{
	}

	[Token(Token = "0x6000B10")]
	[Address(RVA = "0x1E1BC74", Offset = "0x1E1AC74", VA = "0x1E1BC74")]
	public void WriteArrayStart()
	{
	}

	[Token(Token = "0x6000B11")]
	[Address(RVA = "0x1E1C06C", Offset = "0x1E1B06C", VA = "0x1E1C06C")]
	public void WriteObjectEnd()
	{
	}

	[Token(Token = "0x6000B12")]
	[Address(RVA = "0x1E1BE68", Offset = "0x1E1AE68", VA = "0x1E1BE68")]
	public void WriteObjectStart()
	{
	}

	[Token(Token = "0x6000B13")]
	[Address(RVA = "0x1E1BF5C", Offset = "0x1E1AF5C", VA = "0x1E1BF5C")]
	public void WritePropertyName(string property_name)
	{
	}
}
