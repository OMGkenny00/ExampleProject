using System.Collections;
using System.Collections.Specialized;
using Il2CppDummyDll;

namespace LitJson;

[Token(Token = "0x200019A")]
public interface IJsonWrapper : IList, ICollection, IEnumerable, IOrderedDictionary, IDictionary
{
	[Token(Token = "0x170000DC")]
	bool IsArray
	{
		[Token(Token = "0x60009B0")]
		get;
	}

	[Token(Token = "0x170000DD")]
	bool IsBoolean
	{
		[Token(Token = "0x60009B1")]
		get;
	}

	[Token(Token = "0x170000DE")]
	bool IsDouble
	{
		[Token(Token = "0x60009B2")]
		get;
	}

	[Token(Token = "0x170000DF")]
	bool IsInt
	{
		[Token(Token = "0x60009B3")]
		get;
	}

	[Token(Token = "0x170000E0")]
	bool IsLong
	{
		[Token(Token = "0x60009B4")]
		get;
	}

	[Token(Token = "0x170000E1")]
	bool IsObject
	{
		[Token(Token = "0x60009B5")]
		get;
	}

	[Token(Token = "0x170000E2")]
	bool IsString
	{
		[Token(Token = "0x60009B6")]
		get;
	}

	[Token(Token = "0x60009B7")]
	bool GetBoolean();

	[Token(Token = "0x60009B8")]
	double GetDouble();

	[Token(Token = "0x60009B9")]
	int GetInt();

	[Token(Token = "0x60009BA")]
	JsonType GetJsonType();

	[Token(Token = "0x60009BB")]
	long GetLong();

	[Token(Token = "0x60009BC")]
	string GetString();

	[Token(Token = "0x60009BD")]
	void SetBoolean(bool val);

	[Token(Token = "0x60009BE")]
	void SetDouble(double val);

	[Token(Token = "0x60009BF")]
	void SetInt(int val);

	[Token(Token = "0x60009C0")]
	void SetJsonType(JsonType type);

	[Token(Token = "0x60009C1")]
	void SetLong(long val);

	[Token(Token = "0x60009C2")]
	void SetString(string val);

	[Token(Token = "0x60009C3")]
	string ToJson();

	[Token(Token = "0x60009C4")]
	void ToJson(JsonWriter writer);
}
