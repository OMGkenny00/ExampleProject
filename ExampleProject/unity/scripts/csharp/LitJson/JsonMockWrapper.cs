using System;
using System.Collections;
using System.Collections.Specialized;
using Il2CppDummyDll;

namespace LitJson;

[Token(Token = "0x20001AA")]
public class JsonMockWrapper : IJsonWrapper, IList, ICollection, IEnumerable, IOrderedDictionary, IDictionary
{
	[Token(Token = "0x1700010B")]
	public bool IsArray
	{
		[Token(Token = "0x6000AA5")]
		[Address(RVA = "0x1E27324", Offset = "0x1E26324", VA = "0x1E27324", Slot = "4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700010C")]
	public bool IsBoolean
	{
		[Token(Token = "0x6000AA6")]
		[Address(RVA = "0x1E2732C", Offset = "0x1E2632C", VA = "0x1E2732C", Slot = "5")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700010D")]
	public bool IsDouble
	{
		[Token(Token = "0x6000AA7")]
		[Address(RVA = "0x1E27334", Offset = "0x1E26334", VA = "0x1E27334", Slot = "6")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700010E")]
	public bool IsInt
	{
		[Token(Token = "0x6000AA8")]
		[Address(RVA = "0x1E2733C", Offset = "0x1E2633C", VA = "0x1E2733C", Slot = "7")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700010F")]
	public bool IsLong
	{
		[Token(Token = "0x6000AA9")]
		[Address(RVA = "0x1E27344", Offset = "0x1E26344", VA = "0x1E27344", Slot = "8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000110")]
	public bool IsObject
	{
		[Token(Token = "0x6000AAA")]
		[Address(RVA = "0x1E2734C", Offset = "0x1E2634C", VA = "0x1E2734C", Slot = "9")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000111")]
	public bool IsString
	{
		[Token(Token = "0x6000AAB")]
		[Address(RVA = "0x1E27354", Offset = "0x1E26354", VA = "0x1E27354", Slot = "10")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000112")]
	private bool System_002ECollections_002EIList_002EIsFixedSize
	{
		[Token(Token = "0x6000ABA")]
		[Address(RVA = "0x1E27420", Offset = "0x1E26420", VA = "0x1E27420", Slot = "31")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000113")]
	private bool System_002ECollections_002EIList_002EIsReadOnly
	{
		[Token(Token = "0x6000ABB")]
		[Address(RVA = "0x1E27428", Offset = "0x1E26428", VA = "0x1E27428", Slot = "30")]
		get
		{
			return default;
		}
	}

	// C# has no syntax for parameterized property 'System.Collections.IList.Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x17000114")]
	[Token(Token = "0x6000ABC")]
	[Address(RVA = "0x1E27430", Offset = "0x1E26430", VA = "0x1E27430", Slot = "25")]
	private object System_002ECollections_002EIList_002Eget_Item(int index)
	{
		return null;
	}

	[Token(Token = "0x6000ABD")]
	[Address(RVA = "0x1E27438", Offset = "0x1E26438", VA = "0x1E27438", Slot = "26")]
	private void System_002ECollections_002EIList_002Eset_Item(int index, object value)
	{
	}

	[Token(Token = "0x17000115")]
	private int System_002ECollections_002EICollection_002ECount
	{
		[Token(Token = "0x6000AC5")]
		[Address(RVA = "0x1E27464", Offset = "0x1E26464", VA = "0x1E27464", Slot = "37")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000116")]
	private bool System_002ECollections_002EICollection_002EIsSynchronized
	{
		[Token(Token = "0x6000AC6")]
		[Address(RVA = "0x1E2746C", Offset = "0x1E2646C", VA = "0x1E2746C", Slot = "39")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000117")]
	private object System_002ECollections_002EICollection_002ESyncRoot
	{
		[Token(Token = "0x6000AC7")]
		[Address(RVA = "0x1E27474", Offset = "0x1E26474", VA = "0x1E27474", Slot = "38")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000118")]
	private bool System_002ECollections_002EIDictionary_002EIsFixedSize
	{
		[Token(Token = "0x6000ACA")]
		[Address(RVA = "0x1E27488", Offset = "0x1E26488", VA = "0x1E27488", Slot = "54")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000119")]
	private bool System_002ECollections_002EIDictionary_002EIsReadOnly
	{
		[Token(Token = "0x6000ACB")]
		[Address(RVA = "0x1E27490", Offset = "0x1E26490", VA = "0x1E27490", Slot = "53")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700011A")]
	private ICollection System_002ECollections_002EIDictionary_002EKeys
	{
		[Token(Token = "0x6000ACC")]
		[Address(RVA = "0x1E27498", Offset = "0x1E26498", VA = "0x1E27498", Slot = "48")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700011B")]
	private ICollection System_002ECollections_002EIDictionary_002EValues
	{
		[Token(Token = "0x6000ACD")]
		[Address(RVA = "0x1E274A0", Offset = "0x1E264A0", VA = "0x1E274A0", Slot = "49")]
		get
		{
			return null;
		}
	}

	// C# has no syntax for parameterized property 'System.Collections.IDictionary.Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x1700011C")]
	[Token(Token = "0x6000ACE")]
	[Address(RVA = "0x1E274A8", Offset = "0x1E264A8", VA = "0x1E274A8", Slot = "46")]
	private object System_002ECollections_002EIDictionary_002Eget_Item(object key)
	{
		return null;
	}

	[Token(Token = "0x6000ACF")]
	[Address(RVA = "0x1E274B0", Offset = "0x1E264B0", VA = "0x1E274B0", Slot = "47")]
	private void System_002ECollections_002EIDictionary_002Eset_Item(object key, object value)
	{
	}

	// C# has no syntax for parameterized property 'System.Collections.Specialized.IOrderedDictionary.Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x1700011D")]
	[Token(Token = "0x6000AD5")]
	[Address(RVA = "0x1E274D0", Offset = "0x1E264D0", VA = "0x1E274D0", Slot = "41")]
	private object System_002ECollections_002ESpecialized_002EIOrderedDictionary_002Eget_Item(int idx)
	{
		return null;
	}

	[Token(Token = "0x6000AD6")]
	[Address(RVA = "0x1E274D8", Offset = "0x1E264D8", VA = "0x1E274D8", Slot = "42")]
	private void System_002ECollections_002ESpecialized_002EIOrderedDictionary_002Eset_Item(int idx, object value)
	{
	}

	[Token(Token = "0x6000AAC")]
	[Address(RVA = "0x1E2735C", Offset = "0x1E2635C", VA = "0x1E2735C", Slot = "11")]
	public bool GetBoolean()
	{
		return default;
	}

	[Token(Token = "0x6000AAD")]
	[Address(RVA = "0x1E27364", Offset = "0x1E26364", VA = "0x1E27364", Slot = "12")]
	public double GetDouble()
	{
		return default;
	}

	[Token(Token = "0x6000AAE")]
	[Address(RVA = "0x1E2736C", Offset = "0x1E2636C", VA = "0x1E2736C", Slot = "13")]
	public int GetInt()
	{
		return default;
	}

	[Token(Token = "0x6000AAF")]
	[Address(RVA = "0x1E27374", Offset = "0x1E26374", VA = "0x1E27374", Slot = "14")]
	public JsonType GetJsonType()
	{
		return default;
	}

	[Token(Token = "0x6000AB0")]
	[Address(RVA = "0x1E2737C", Offset = "0x1E2637C", VA = "0x1E2737C", Slot = "15")]
	public long GetLong()
	{
		return default;
	}

	[Token(Token = "0x6000AB1")]
	[Address(RVA = "0x1E27384", Offset = "0x1E26384", VA = "0x1E27384", Slot = "16")]
	public string GetString()
	{
		return null;
	}

	[Token(Token = "0x6000AB2")]
	[Address(RVA = "0x1E273C4", Offset = "0x1E263C4", VA = "0x1E273C4", Slot = "17")]
	public void SetBoolean(bool val)
	{
	}

	[Token(Token = "0x6000AB3")]
	[Address(RVA = "0x1E273C8", Offset = "0x1E263C8", VA = "0x1E273C8", Slot = "18")]
	public void SetDouble(double val)
	{
	}

	[Token(Token = "0x6000AB4")]
	[Address(RVA = "0x1E273CC", Offset = "0x1E263CC", VA = "0x1E273CC", Slot = "19")]
	public void SetInt(int val)
	{
	}

	[Token(Token = "0x6000AB5")]
	[Address(RVA = "0x1E273D0", Offset = "0x1E263D0", VA = "0x1E273D0", Slot = "20")]
	public void SetJsonType(JsonType type)
	{
	}

	[Token(Token = "0x6000AB6")]
	[Address(RVA = "0x1E273D4", Offset = "0x1E263D4", VA = "0x1E273D4", Slot = "21")]
	public void SetLong(long val)
	{
	}

	[Token(Token = "0x6000AB7")]
	[Address(RVA = "0x1E273D8", Offset = "0x1E263D8", VA = "0x1E273D8", Slot = "22")]
	public void SetString(string val)
	{
	}

	[Token(Token = "0x6000AB8")]
	[Address(RVA = "0x1E273DC", Offset = "0x1E263DC", VA = "0x1E273DC", Slot = "23")]
	public string ToJson()
	{
		return null;
	}

	[Token(Token = "0x6000AB9")]
	[Address(RVA = "0x1E2741C", Offset = "0x1E2641C", VA = "0x1E2741C", Slot = "24")]
	public void ToJson(JsonWriter writer)
	{
	}

	[Token(Token = "0x6000ABE")]
	[Address(RVA = "0x1E2743C", Offset = "0x1E2643C", VA = "0x1E2743C", Slot = "27")]
	private int System_002ECollections_002EIList_002EAdd(object value)
	{
		return default;
	}

	[Token(Token = "0x6000ABF")]
	[Address(RVA = "0x1E27444", Offset = "0x1E26444", VA = "0x1E27444", Slot = "29")]
	private void System_002ECollections_002EIList_002EClear()
	{
	}

	[Token(Token = "0x6000AC0")]
	[Address(RVA = "0x1E27448", Offset = "0x1E26448", VA = "0x1E27448", Slot = "28")]
	private bool System_002ECollections_002EIList_002EContains(object value)
	{
		return default;
	}

	[Token(Token = "0x6000AC1")]
	[Address(RVA = "0x1E27450", Offset = "0x1E26450", VA = "0x1E27450", Slot = "32")]
	private int System_002ECollections_002EIList_002EIndexOf(object value)
	{
		return default;
	}

	[Token(Token = "0x6000AC2")]
	[Address(RVA = "0x1E27458", Offset = "0x1E26458", VA = "0x1E27458", Slot = "33")]
	private void System_002ECollections_002EIList_002EInsert(int i, object v)
	{
	}

	[Token(Token = "0x6000AC3")]
	[Address(RVA = "0x1E2745C", Offset = "0x1E2645C", VA = "0x1E2745C", Slot = "34")]
	private void System_002ECollections_002EIList_002ERemove(object value)
	{
	}

	[Token(Token = "0x6000AC4")]
	[Address(RVA = "0x1E27460", Offset = "0x1E26460", VA = "0x1E27460", Slot = "35")]
	private void System_002ECollections_002EIList_002ERemoveAt(int index)
	{
	}

	[Token(Token = "0x6000AC8")]
	[Address(RVA = "0x1E2747C", Offset = "0x1E2647C", VA = "0x1E2747C", Slot = "36")]
	private void System_002ECollections_002EICollection_002ECopyTo(Array array, int index)
	{
	}

	[Token(Token = "0x6000AC9")]
	[Address(RVA = "0x1E27480", Offset = "0x1E26480", VA = "0x1E27480", Slot = "40")]
	private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x6000AD0")]
	[Address(RVA = "0x1E274B4", Offset = "0x1E264B4", VA = "0x1E274B4", Slot = "51")]
	private void System_002ECollections_002EIDictionary_002EAdd(object k, object v)
	{
	}

	[Token(Token = "0x6000AD1")]
	[Address(RVA = "0x1E274B8", Offset = "0x1E264B8", VA = "0x1E274B8", Slot = "52")]
	private void System_002ECollections_002EIDictionary_002EClear()
	{
	}

	[Token(Token = "0x6000AD2")]
	[Address(RVA = "0x1E274BC", Offset = "0x1E264BC", VA = "0x1E274BC", Slot = "50")]
	private bool System_002ECollections_002EIDictionary_002EContains(object key)
	{
		return default;
	}

	[Token(Token = "0x6000AD3")]
	[Address(RVA = "0x1E274C4", Offset = "0x1E264C4", VA = "0x1E274C4", Slot = "56")]
	private void System_002ECollections_002EIDictionary_002ERemove(object key)
	{
	}

	[Token(Token = "0x6000AD4")]
	[Address(RVA = "0x1E274C8", Offset = "0x1E264C8", VA = "0x1E274C8", Slot = "55")]
	private IDictionaryEnumerator System_002ECollections_002EIDictionary_002EGetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x6000AD7")]
	[Address(RVA = "0x1E274DC", Offset = "0x1E264DC", VA = "0x1E274DC", Slot = "43")]
	private IDictionaryEnumerator System_002ECollections_002ESpecialized_002EIOrderedDictionary_002EGetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x6000AD8")]
	[Address(RVA = "0x1E274E4", Offset = "0x1E264E4", VA = "0x1E274E4", Slot = "44")]
	private void System_002ECollections_002ESpecialized_002EIOrderedDictionary_002EInsert(int i, object k, object v)
	{
	}

	[Token(Token = "0x6000AD9")]
	[Address(RVA = "0x1E274E8", Offset = "0x1E264E8", VA = "0x1E274E8", Slot = "45")]
	private void System_002ECollections_002ESpecialized_002EIOrderedDictionary_002ERemoveAt(int i)
	{
	}

	[Token(Token = "0x6000ADA")]
	[Address(RVA = "0x1E26128", Offset = "0x1E25128", VA = "0x1E26128")]
	public JsonMockWrapper()
	{
	}
}
