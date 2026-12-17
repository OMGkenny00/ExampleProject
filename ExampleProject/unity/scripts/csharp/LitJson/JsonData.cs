using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace LitJson;

[Token(Token = "0x200019B")]
public class JsonData : IJsonWrapper, IList, ICollection, IEnumerable, IOrderedDictionary, IDictionary, IEquatable<JsonData>
{
	[Token(Token = "0x4000AE9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	private IList<JsonData> inst_array;

	[Token(Token = "0x4000AEA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private bool inst_boolean;

	[Token(Token = "0x4000AEB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private double inst_double;

	[Token(Token = "0x4000AEC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private int inst_int;

	[Token(Token = "0x4000AED")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private long inst_long;

	[Token(Token = "0x4000AEE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	private IDictionary<string, JsonData> inst_object;

	[Token(Token = "0x4000AEF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	private string inst_string;

	[Token(Token = "0x4000AF0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	private string json;

	[Token(Token = "0x4000AF1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	private JsonType type;

	[Token(Token = "0x4000AF2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	private IList<KeyValuePair<string, JsonData>> object_list;

	[Token(Token = "0x170000E3")]
	public int Count
	{
		[Token(Token = "0x60009C5")]
		[Address(RVA = "0x1E160C0", Offset = "0x1E150C0", VA = "0x1E160C0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000E4")]
	public bool IsArray
	{
		[Token(Token = "0x60009C6")]
		[Address(RVA = "0x1E16240", Offset = "0x1E15240", VA = "0x1E16240")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000E5")]
	public bool IsBoolean
	{
		[Token(Token = "0x60009C7")]
		[Address(RVA = "0x1E16250", Offset = "0x1E15250", VA = "0x1E16250")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000E6")]
	public bool IsDouble
	{
		[Token(Token = "0x60009C8")]
		[Address(RVA = "0x1E16260", Offset = "0x1E15260", VA = "0x1E16260")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000E7")]
	public bool IsInt
	{
		[Token(Token = "0x60009C9")]
		[Address(RVA = "0x1E16270", Offset = "0x1E15270", VA = "0x1E16270")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000E8")]
	public bool IsLong
	{
		[Token(Token = "0x60009CA")]
		[Address(RVA = "0x1E16280", Offset = "0x1E15280", VA = "0x1E16280")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000E9")]
	public bool IsObject
	{
		[Token(Token = "0x60009CB")]
		[Address(RVA = "0x1E16290", Offset = "0x1E15290", VA = "0x1E16290")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000EA")]
	public bool IsString
	{
		[Token(Token = "0x60009CC")]
		[Address(RVA = "0x1E162A0", Offset = "0x1E152A0", VA = "0x1E162A0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000EB")]
	public ICollection<string> Keys
	{
		[Token(Token = "0x60009CD")]
		[Address(RVA = "0x1E162B0", Offset = "0x1E152B0", VA = "0x1E162B0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000EC")]
	private int System_002ECollections_002EICollection_002ECount
	{
		[Token(Token = "0x60009CE")]
		[Address(RVA = "0x1E164D0", Offset = "0x1E154D0", VA = "0x1E164D0", Slot = "37")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000ED")]
	private bool System_002ECollections_002EICollection_002EIsSynchronized
	{
		[Token(Token = "0x60009CF")]
		[Address(RVA = "0x1E164D4", Offset = "0x1E154D4", VA = "0x1E164D4", Slot = "39")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000EE")]
	private object System_002ECollections_002EICollection_002ESyncRoot
	{
		[Token(Token = "0x60009D0")]
		[Address(RVA = "0x1E16580", Offset = "0x1E15580", VA = "0x1E16580", Slot = "38")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000EF")]
	private bool System_002ECollections_002EIDictionary_002EIsFixedSize
	{
		[Token(Token = "0x60009D1")]
		[Address(RVA = "0x1E1662C", Offset = "0x1E1562C", VA = "0x1E1662C", Slot = "54")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000F0")]
	private bool System_002ECollections_002EIDictionary_002EIsReadOnly
	{
		[Token(Token = "0x60009D2")]
		[Address(RVA = "0x1E166D8", Offset = "0x1E156D8", VA = "0x1E166D8", Slot = "53")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000F1")]
	private ICollection System_002ECollections_002EIDictionary_002EKeys
	{
		[Token(Token = "0x60009D3")]
		[Address(RVA = "0x1E16784", Offset = "0x1E15784", VA = "0x1E16784", Slot = "48")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000F2")]
	private ICollection System_002ECollections_002EIDictionary_002EValues
	{
		[Token(Token = "0x60009D4")]
		[Address(RVA = "0x1E16B5C", Offset = "0x1E15B5C", VA = "0x1E16B5C", Slot = "49")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000F3")]
	private bool LitJson_002EIJsonWrapper_002EIsArray
	{
		[Token(Token = "0x60009D5")]
		[Address(RVA = "0x1E16F34", Offset = "0x1E15F34", VA = "0x1E16F34", Slot = "4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000F4")]
	private bool LitJson_002EIJsonWrapper_002EIsBoolean
	{
		[Token(Token = "0x60009D6")]
		[Address(RVA = "0x1E16F44", Offset = "0x1E15F44", VA = "0x1E16F44", Slot = "5")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000F5")]
	private bool LitJson_002EIJsonWrapper_002EIsDouble
	{
		[Token(Token = "0x60009D7")]
		[Address(RVA = "0x1E16F54", Offset = "0x1E15F54", VA = "0x1E16F54", Slot = "6")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000F6")]
	private bool LitJson_002EIJsonWrapper_002EIsInt
	{
		[Token(Token = "0x60009D8")]
		[Address(RVA = "0x1E16F64", Offset = "0x1E15F64", VA = "0x1E16F64", Slot = "7")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000F7")]
	private bool LitJson_002EIJsonWrapper_002EIsLong
	{
		[Token(Token = "0x60009D9")]
		[Address(RVA = "0x1E16F74", Offset = "0x1E15F74", VA = "0x1E16F74", Slot = "8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000F8")]
	private bool LitJson_002EIJsonWrapper_002EIsObject
	{
		[Token(Token = "0x60009DA")]
		[Address(RVA = "0x1E16F84", Offset = "0x1E15F84", VA = "0x1E16F84", Slot = "9")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000F9")]
	private bool LitJson_002EIJsonWrapper_002EIsString
	{
		[Token(Token = "0x60009DB")]
		[Address(RVA = "0x1E16F94", Offset = "0x1E15F94", VA = "0x1E16F94", Slot = "10")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000FA")]
	private bool System_002ECollections_002EIList_002EIsFixedSize
	{
		[Token(Token = "0x60009DC")]
		[Address(RVA = "0x1E16FA4", Offset = "0x1E15FA4", VA = "0x1E16FA4", Slot = "31")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000FB")]
	private bool System_002ECollections_002EIList_002EIsReadOnly
	{
		[Token(Token = "0x60009DD")]
		[Address(RVA = "0x1E17174", Offset = "0x1E16174", VA = "0x1E17174", Slot = "30")]
		get
		{
			return default;
		}
	}

	// C# has no syntax for parameterized property 'System.Collections.IDictionary.Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x170000FC")]
	[Token(Token = "0x60009DE")]
	[Address(RVA = "0x1E17220", Offset = "0x1E16220", VA = "0x1E17220", Slot = "46")]
	private object System_002ECollections_002EIDictionary_002Eget_Item(object key)
	{
		return null;
	}

	[Token(Token = "0x60009DF")]
	[Address(RVA = "0x1E172D0", Offset = "0x1E162D0", VA = "0x1E172D0", Slot = "47")]
	private void System_002ECollections_002EIDictionary_002Eset_Item(object key, object value)
	{
	}

	// C# has no syntax for parameterized property 'System.Collections.Specialized.IOrderedDictionary.Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x170000FD")]
	[Token(Token = "0x60009E0")]
	[Address(RVA = "0x1E177CC", Offset = "0x1E167CC", VA = "0x1E177CC", Slot = "41")]
	private object System_002ECollections_002ESpecialized_002EIOrderedDictionary_002Eget_Item(int idx)
	{
		return null;
	}

	[Token(Token = "0x60009E1")]
	[Address(RVA = "0x1E17890", Offset = "0x1E16890", VA = "0x1E17890", Slot = "42")]
	private void System_002ECollections_002ESpecialized_002EIOrderedDictionary_002Eset_Item(int idx, object value)
	{
	}

	// C# has no syntax for parameterized property 'System.Collections.IList.Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x170000FE")]
	[Token(Token = "0x60009E2")]
	[Address(RVA = "0x1E17A9C", Offset = "0x1E16A9C", VA = "0x1E17A9C", Slot = "25")]
	private object System_002ECollections_002EIList_002Eget_Item(int index)
	{
		return null;
	}

	[Token(Token = "0x60009E3")]
	[Address(RVA = "0x1E17B4C", Offset = "0x1E16B4C", VA = "0x1E17B4C", Slot = "26")]
	private void System_002ECollections_002EIList_002Eset_Item(int index, object value)
	{
	}

	[Token(Token = "0x170000FF")]
	public JsonData this[string prop_name]
	{
		[Token(Token = "0x60009E4")]
		[Address(RVA = "0x1E17E2C", Offset = "0x1E16E2C", VA = "0x1E17E2C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60009E5")]
		[Address(RVA = "0x1E17434", Offset = "0x1E16434", VA = "0x1E17434")]
		set
		{
		}
	}

	[Token(Token = "0x17000100")]
	public JsonData this[int index]
	{
		[Token(Token = "0x60009E6")]
		[Address(RVA = "0x1E17EDC", Offset = "0x1E16EDC", VA = "0x1E17EDC")]
		get
		{
			return null;
		}
		[Token(Token = "0x60009E7")]
		[Address(RVA = "0x1E17B84", Offset = "0x1E16B84", VA = "0x1E17B84")]
		set
		{
		}
	}

	[Token(Token = "0x60009E8")]
	[Address(RVA = "0x1E1802C", Offset = "0x1E1702C", VA = "0x1E1802C")]
	public JsonData()
	{
	}

	[Token(Token = "0x60009E9")]
	[Address(RVA = "0x1E18034", Offset = "0x1E17034", VA = "0x1E18034")]
	public JsonData(bool boolean)
	{
	}

	[Token(Token = "0x60009EA")]
	[Address(RVA = "0x1E18064", Offset = "0x1E17064", VA = "0x1E18064")]
	public JsonData(double number)
	{
	}

	[Token(Token = "0x60009EB")]
	[Address(RVA = "0x1E18094", Offset = "0x1E17094", VA = "0x1E18094")]
	public JsonData(int number)
	{
	}

	[Token(Token = "0x60009EC")]
	[Address(RVA = "0x1E180C4", Offset = "0x1E170C4", VA = "0x1E180C4")]
	public JsonData(long number)
	{
	}

	[Token(Token = "0x60009ED")]
	[Address(RVA = "0x1E180F4", Offset = "0x1E170F4", VA = "0x1E180F4")]
	public JsonData(object obj)
	{
	}

	[Token(Token = "0x60009EE")]
	[Address(RVA = "0x1E18324", Offset = "0x1E17324", VA = "0x1E18324")]
	public JsonData(string str)
	{
	}

	[Token(Token = "0x60009EF")]
	[Address(RVA = "0x1E1835C", Offset = "0x1E1735C", VA = "0x1E1835C")]
	public JsonData(Vector2 vector2)
	{
	}

	[Token(Token = "0x60009F0")]
	[Address(RVA = "0x1E186CC", Offset = "0x1E176CC", VA = "0x1E186CC")]
	public JsonData(Vector3 vector3)
	{
	}

	[Token(Token = "0x60009F1")]
	[Address(RVA = "0x1E188F8", Offset = "0x1E178F8", VA = "0x1E188F8")]
	public JsonData(Vector4 vector4)
	{
	}

	[Token(Token = "0x60009F2")]
	[Address(RVA = "0x1E18BB8", Offset = "0x1E17BB8", VA = "0x1E18BB8")]
	public JsonData(Quaternion quaternion)
	{
	}

	[Token(Token = "0x60009F3")]
	[Address(RVA = "0x1E18E78", Offset = "0x1E17E78", VA = "0x1E18E78")]
	public JsonData(Rect rect)
	{
	}

	[Token(Token = "0x60009F4")]
	[Address(RVA = "0x1E19138", Offset = "0x1E18138", VA = "0x1E19138")]
	public static implicit operator JsonData(bool data)
	{
		return null;
	}

	[Token(Token = "0x60009F5")]
	[Address(RVA = "0x1E18660", Offset = "0x1E17660", VA = "0x1E18660")]
	public static implicit operator JsonData(double data)
	{
		return null;
	}

	[Token(Token = "0x60009F6")]
	[Address(RVA = "0x1E191A0", Offset = "0x1E181A0", VA = "0x1E191A0")]
	public static implicit operator JsonData(int data)
	{
		return null;
	}

	[Token(Token = "0x60009F7")]
	[Address(RVA = "0x1E19204", Offset = "0x1E18204", VA = "0x1E19204")]
	public static implicit operator JsonData(long data)
	{
		return null;
	}

	[Token(Token = "0x60009F8")]
	[Address(RVA = "0x1E19268", Offset = "0x1E18268", VA = "0x1E19268")]
	public static implicit operator JsonData(string data)
	{
		return null;
	}

	[Token(Token = "0x60009F9")]
	[Address(RVA = "0x1E192D8", Offset = "0x1E182D8", VA = "0x1E192D8")]
	public static implicit operator JsonData(Vector2 data)
	{
		return null;
	}

	[Token(Token = "0x60009FA")]
	[Address(RVA = "0x1E19340", Offset = "0x1E18340", VA = "0x1E19340")]
	public static implicit operator JsonData(Vector3 data)
	{
		return null;
	}

	[Token(Token = "0x60009FB")]
	[Address(RVA = "0x1E193B8", Offset = "0x1E183B8", VA = "0x1E193B8")]
	public static implicit operator JsonData(Vector4 data)
	{
		return null;
	}

	[Token(Token = "0x60009FC")]
	[Address(RVA = "0x1E19438", Offset = "0x1E18438", VA = "0x1E19438")]
	public static implicit operator JsonData(Quaternion data)
	{
		return null;
	}

	[Token(Token = "0x60009FD")]
	[Address(RVA = "0x1E194B8", Offset = "0x1E184B8", VA = "0x1E194B8")]
	public static implicit operator JsonData(Rect data)
	{
		return null;
	}

	[Token(Token = "0x60009FE")]
	[Address(RVA = "0x1E19538", Offset = "0x1E18538", VA = "0x1E19538")]
	public static explicit operator bool(JsonData data)
	{
		return default;
	}

	[Token(Token = "0x60009FF")]
	[Address(RVA = "0x1E195A4", Offset = "0x1E185A4", VA = "0x1E195A4")]
	public static explicit operator double(JsonData data)
	{
		return default;
	}

	[Token(Token = "0x6000A00")]
	[Address(RVA = "0x1E19610", Offset = "0x1E18610", VA = "0x1E19610")]
	public static explicit operator int(JsonData data)
	{
		return default;
	}

	[Token(Token = "0x6000A01")]
	[Address(RVA = "0x1E1967C", Offset = "0x1E1867C", VA = "0x1E1967C")]
	public static explicit operator long(JsonData data)
	{
		return default;
	}

	[Token(Token = "0x6000A02")]
	[Address(RVA = "0x1E196E8", Offset = "0x1E186E8", VA = "0x1E196E8")]
	public static explicit operator string(JsonData data)
	{
		return null;
	}

	[Token(Token = "0x6000A03")]
	[Address(RVA = "0x1E19754", Offset = "0x1E18754", VA = "0x1E19754", Slot = "36")]
	private void System_002ECollections_002EICollection_002ECopyTo(Array array, int index)
	{
	}

	[Token(Token = "0x6000A04")]
	[Address(RVA = "0x1E19814", Offset = "0x1E18814", VA = "0x1E19814", Slot = "51")]
	private void System_002ECollections_002EIDictionary_002EAdd(object key, object value)
	{
	}

	[Token(Token = "0x6000A05")]
	[Address(RVA = "0x1E199E0", Offset = "0x1E189E0", VA = "0x1E199E0", Slot = "52")]
	private void System_002ECollections_002EIDictionary_002EClear()
	{
	}

	[Token(Token = "0x6000A06")]
	[Address(RVA = "0x1E19B14", Offset = "0x1E18B14", VA = "0x1E19B14", Slot = "50")]
	private bool System_002ECollections_002EIDictionary_002EContains(object key)
	{
		return default;
	}

	[Token(Token = "0x6000A07")]
	[Address(RVA = "0x1E19BC8", Offset = "0x1E18BC8", VA = "0x1E19BC8", Slot = "55")]
	private IDictionaryEnumerator System_002ECollections_002EIDictionary_002EGetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x6000A08")]
	[Address(RVA = "0x1E19C60", Offset = "0x1E18C60", VA = "0x1E19C60", Slot = "56")]
	private void System_002ECollections_002EIDictionary_002ERemove(object key)
	{
	}

	[Token(Token = "0x6000A09")]
	[Address(RVA = "0x1E19EEC", Offset = "0x1E18EEC", VA = "0x1E19EEC", Slot = "40")]
	private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x6000A0A")]
	[Address(RVA = "0x1E19F94", Offset = "0x1E18F94", VA = "0x1E19F94", Slot = "11")]
	private bool LitJson_002EIJsonWrapper_002EGetBoolean()
	{
		return default;
	}

	[Token(Token = "0x6000A0B")]
	[Address(RVA = "0x1E19FF8", Offset = "0x1E18FF8", VA = "0x1E19FF8", Slot = "12")]
	private double LitJson_002EIJsonWrapper_002EGetDouble()
	{
		return default;
	}

	[Token(Token = "0x6000A0C")]
	[Address(RVA = "0x1E1A05C", Offset = "0x1E1905C", VA = "0x1E1A05C", Slot = "13")]
	private int LitJson_002EIJsonWrapper_002EGetInt()
	{
		return default;
	}

	[Token(Token = "0x6000A0D")]
	[Address(RVA = "0x1E1A0C0", Offset = "0x1E190C0", VA = "0x1E1A0C0", Slot = "15")]
	private long LitJson_002EIJsonWrapper_002EGetLong()
	{
		return default;
	}

	[Token(Token = "0x6000A0E")]
	[Address(RVA = "0x1E1A124", Offset = "0x1E19124", VA = "0x1E1A124", Slot = "16")]
	private string LitJson_002EIJsonWrapper_002EGetString()
	{
		return null;
	}

	[Token(Token = "0x6000A0F")]
	[Address(RVA = "0x1E1A188", Offset = "0x1E19188", VA = "0x1E1A188", Slot = "17")]
	private void LitJson_002EIJsonWrapper_002ESetBoolean(bool val)
	{
	}

	[Token(Token = "0x6000A10")]
	[Address(RVA = "0x1E1A1A4", Offset = "0x1E191A4", VA = "0x1E1A1A4", Slot = "18")]
	private void LitJson_002EIJsonWrapper_002ESetDouble(double val)
	{
	}

	[Token(Token = "0x6000A11")]
	[Address(RVA = "0x1E1A1BC", Offset = "0x1E191BC", VA = "0x1E1A1BC", Slot = "19")]
	private void LitJson_002EIJsonWrapper_002ESetInt(int val)
	{
	}

	[Token(Token = "0x6000A12")]
	[Address(RVA = "0x1E1A1D4", Offset = "0x1E191D4", VA = "0x1E1A1D4", Slot = "21")]
	private void LitJson_002EIJsonWrapper_002ESetLong(long val)
	{
	}

	[Token(Token = "0x6000A13")]
	[Address(RVA = "0x1E1A1EC", Offset = "0x1E191EC", VA = "0x1E1A1EC", Slot = "22")]
	private void LitJson_002EIJsonWrapper_002ESetString(string val)
	{
	}

	[Token(Token = "0x6000A14")]
	[Address(RVA = "0x1E1A218", Offset = "0x1E19218", VA = "0x1E1A218", Slot = "23")]
	private string LitJson_002EIJsonWrapper_002EToJson()
	{
		return null;
	}

	[Token(Token = "0x6000A15")]
	[Address(RVA = "0x1E1A2EC", Offset = "0x1E192EC", VA = "0x1E1A2EC", Slot = "24")]
	private void LitJson_002EIJsonWrapper_002EToJson(JsonWriter writer)
	{
	}

	[Token(Token = "0x6000A16")]
	[Address(RVA = "0x1E1A320", Offset = "0x1E19320", VA = "0x1E1A320", Slot = "27")]
	private int System_002ECollections_002EIList_002EAdd(object value)
	{
		return default;
	}

	[Token(Token = "0x6000A17")]
	[Address(RVA = "0x1E1A3F4", Offset = "0x1E193F4", VA = "0x1E1A3F4", Slot = "29")]
	private void System_002ECollections_002EIList_002EClear()
	{
	}

	[Token(Token = "0x6000A18")]
	[Address(RVA = "0x1E1A4B0", Offset = "0x1E194B0", VA = "0x1E1A4B0", Slot = "28")]
	private bool System_002ECollections_002EIList_002EContains(object value)
	{
		return default;
	}

	[Token(Token = "0x6000A19")]
	[Address(RVA = "0x1E1A564", Offset = "0x1E19564", VA = "0x1E1A564", Slot = "32")]
	private int System_002ECollections_002EIList_002EIndexOf(object value)
	{
		return default;
	}

	[Token(Token = "0x6000A1A")]
	[Address(RVA = "0x1E1A618", Offset = "0x1E19618", VA = "0x1E1A618", Slot = "33")]
	private void System_002ECollections_002EIList_002EInsert(int index, object value)
	{
	}

	[Token(Token = "0x6000A1B")]
	[Address(RVA = "0x1E1A6EC", Offset = "0x1E196EC", VA = "0x1E1A6EC", Slot = "34")]
	private void System_002ECollections_002EIList_002ERemove(object value)
	{
	}

	[Token(Token = "0x6000A1C")]
	[Address(RVA = "0x1E1A7B0", Offset = "0x1E197B0", VA = "0x1E1A7B0", Slot = "35")]
	private void System_002ECollections_002EIList_002ERemoveAt(int index)
	{
	}

	[Token(Token = "0x6000A1D")]
	[Address(RVA = "0x1E1A874", Offset = "0x1E19874", VA = "0x1E1A874", Slot = "43")]
	private IDictionaryEnumerator System_002ECollections_002ESpecialized_002EIOrderedDictionary_002EGetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x6000A1E")]
	[Address(RVA = "0x1E1A994", Offset = "0x1E19994", VA = "0x1E1A994", Slot = "44")]
	private void System_002ECollections_002ESpecialized_002EIOrderedDictionary_002EInsert(int idx, object key, object value)
	{
	}

	[Token(Token = "0x6000A1F")]
	[Address(RVA = "0x1E1AAE0", Offset = "0x1E19AE0", VA = "0x1E1AAE0", Slot = "45")]
	private void System_002ECollections_002ESpecialized_002EIOrderedDictionary_002ERemoveAt(int idx)
	{
	}

	[Token(Token = "0x6000A20")]
	[Address(RVA = "0x1E1616C", Offset = "0x1E1516C", VA = "0x1E1616C")]
	private ICollection EnsureCollection()
	{
		return null;
	}

	[Token(Token = "0x6000A21")]
	[Address(RVA = "0x1E1635C", Offset = "0x1E1535C", VA = "0x1E1635C")]
	private IDictionary EnsureDictionary()
	{
		return null;
	}

	[Token(Token = "0x6000A22")]
	[Address(RVA = "0x1E17050", Offset = "0x1E16050", VA = "0x1E17050")]
	private IList EnsureList()
	{
		return null;
	}

	[Token(Token = "0x6000A23")]
	[Address(RVA = "0x1E173A8", Offset = "0x1E163A8", VA = "0x1E173A8")]
	private JsonData ToJsonData(object obj)
	{
		return null;
	}

	[Token(Token = "0x6000A24")]
	[Address(RVA = "0x1E1AC8C", Offset = "0x1E19C8C", VA = "0x1E1AC8C")]
	private static void WriteJson(IJsonWrapper obj, JsonWriter writer)
	{
	}

	[Token(Token = "0x6000A25")]
	[Address(RVA = "0x1E1C16C", Offset = "0x1E1B16C", VA = "0x1E1C16C")]
	private object Get(object key, object defaultValue)
	{
		return null;
	}

	[Token(Token = "0x6000A26")]
	[Address(RVA = "0x1E1C300", Offset = "0x1E1B300", VA = "0x1E1C300")]
	private object Get(object key)
	{
		return null;
	}

	[Token(Token = "0x6000A27")]
	[Address(RVA = "0x1E1A324", Offset = "0x1E19324", VA = "0x1E1A324")]
	public int Add(object value)
	{
		return default;
	}

	[Token(Token = "0x6000A28")]
	[Address(RVA = "0x1E1C3B0", Offset = "0x1E1B3B0", VA = "0x1E1C3B0")]
	public void Clear()
	{
	}

	[Token(Token = "0x6000A29")]
	[Address(RVA = "0x1E1C4C0", Offset = "0x1E1B4C0", VA = "0x1E1C4C0", Slot = "57")]
	public bool Equals(JsonData x)
	{
		return default;
	}

	[Token(Token = "0x6000A2A")]
	[Address(RVA = "0x1E1C618", Offset = "0x1E1B618", VA = "0x1E1C618", Slot = "14")]
	public JsonType GetJsonType()
	{
		return default;
	}

	[Token(Token = "0x6000A2B")]
	[Address(RVA = "0x1E184EC", Offset = "0x1E174EC", VA = "0x1E184EC", Slot = "20")]
	public void SetJsonType(JsonType type)
	{
	}

	[Token(Token = "0x6000A2C")]
	[Address(RVA = "0x1E1A21C", Offset = "0x1E1921C", VA = "0x1E1A21C")]
	public string ToJson()
	{
		return null;
	}

	[Token(Token = "0x6000A2D")]
	[Address(RVA = "0x1E1A2F0", Offset = "0x1E192F0", VA = "0x1E1A2F0")]
	public void ToJson(JsonWriter writer)
	{
	}

	[Token(Token = "0x6000A2E")]
	[Address(RVA = "0x1E1C6A4", Offset = "0x1E1B6A4", VA = "0x1E1C6A4", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6000A2F")]
	[Address(RVA = "0x1E1C24C", Offset = "0x1E1B24C", VA = "0x1E1C24C")]
	public bool Contains(object key)
	{
		return default;
	}

	[Token(Token = "0x6000A30")]
	public T Get<T>(int index, [Optional] T defaultValue)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6000A31")]
	public T Get<T>(string key, [Optional] T defaultValue)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6000A32")]
	public T[] ConventToArray<T>()
	{
		return null;
	}

	[Token(Token = "0x6000A33")]
	[Address(RVA = "0x1E1C7F4", Offset = "0x1E1B7F4", VA = "0x1E1C7F4")]
	public void Remove(object key)
	{
	}
}
