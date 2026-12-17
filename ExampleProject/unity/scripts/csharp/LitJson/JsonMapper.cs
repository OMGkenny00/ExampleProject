using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Il2CppDummyDll;

namespace LitJson;

[Token(Token = "0x20001A6")]
public class JsonMapper
{
	[Token(Token = "0x4000AFD")]
	[FieldOffset(Offset = "0x0")]
	private static int max_nesting_depth;

	[Token(Token = "0x4000AFE")]
	[FieldOffset(Offset = "0x8")]
	private static IFormatProvider datetime_format;

	[Token(Token = "0x4000AFF")]
	[FieldOffset(Offset = "0x10")]
	private static IDictionary<Type, ExporterFunc> base_exporters_table;

	[Token(Token = "0x4000B00")]
	[FieldOffset(Offset = "0x18")]
	private static IDictionary<Type, ExporterFunc> custom_exporters_table;

	[Token(Token = "0x4000B01")]
	[FieldOffset(Offset = "0x20")]
	private static IDictionary<Type, IDictionary<Type, ImporterFunc>> base_importers_table;

	[Token(Token = "0x4000B02")]
	[FieldOffset(Offset = "0x28")]
	private static IDictionary<Type, IDictionary<Type, ImporterFunc>> custom_importers_table;

	[Token(Token = "0x4000B03")]
	[FieldOffset(Offset = "0x30")]
	private static IDictionary<Type, ArrayMetadata> array_metadata;

	[Token(Token = "0x4000B04")]
	[FieldOffset(Offset = "0x38")]
	private static readonly object array_metadata_lock;

	[Token(Token = "0x4000B05")]
	[FieldOffset(Offset = "0x40")]
	private static IDictionary<Type, IDictionary<Type, MethodInfo>> conv_ops;

	[Token(Token = "0x4000B06")]
	[FieldOffset(Offset = "0x48")]
	private static readonly object conv_ops_lock;

	[Token(Token = "0x4000B07")]
	[FieldOffset(Offset = "0x50")]
	private static IDictionary<Type, ObjectMetadata> object_metadata;

	[Token(Token = "0x4000B08")]
	[FieldOffset(Offset = "0x58")]
	private static readonly object object_metadata_lock;

	[Token(Token = "0x4000B09")]
	[FieldOffset(Offset = "0x60")]
	private static IDictionary<Type, IList<PropertyMetadata>> type_properties;

	[Token(Token = "0x4000B0A")]
	[FieldOffset(Offset = "0x68")]
	private static readonly object type_properties_lock;

	[Token(Token = "0x4000B0B")]
	[FieldOffset(Offset = "0x70")]
	private static JsonWriter static_writer;

	[Token(Token = "0x4000B0C")]
	[FieldOffset(Offset = "0x78")]
	private static readonly object static_writer_lock;

	[Token(Token = "0x6000A62")]
	[Address(RVA = "0x1E1D62C", Offset = "0x1E1C62C", VA = "0x1E1D62C")]
	static JsonMapper()
	{
	}

	[Token(Token = "0x6000A63")]
	[Address(RVA = "0x1E1FA1C", Offset = "0x1E1EA1C", VA = "0x1E1FA1C")]
	private static void AddArrayMetadata(Type type)
	{
	}

	[Token(Token = "0x6000A64")]
	[Address(RVA = "0x1E1FEA0", Offset = "0x1E1EEA0", VA = "0x1E1FEA0")]
	private static void AddObjectMetadata(Type type)
	{
	}

	[Token(Token = "0x6000A65")]
	[Address(RVA = "0x1E2061C", Offset = "0x1E1F61C", VA = "0x1E2061C")]
	private static void AddTypeProperties(Type type)
	{
	}

	[Token(Token = "0x6000A66")]
	[Address(RVA = "0x1E20B84", Offset = "0x1E1FB84", VA = "0x1E20B84")]
	private static MethodInfo GetConvOp(Type t1, Type t2)
	{
		return null;
	}

	[Token(Token = "0x6000A67")]
	[Address(RVA = "0x1E213F4", Offset = "0x1E203F4", VA = "0x1E213F4")]
	private static object ReadValue(Type inst_type, JsonReader reader)
	{
		return null;
	}

	[Token(Token = "0x6000A68")]
	[Address(RVA = "0x1E22A04", Offset = "0x1E21A04", VA = "0x1E22A04")]
	private static IJsonWrapper ReadValue(WrapperFactory factory, JsonReader reader)
	{
		return null;
	}

	[Token(Token = "0x6000A69")]
	[Address(RVA = "0x1E22904", Offset = "0x1E21904", VA = "0x1E22904")]
	private static void ReadSkip(JsonReader reader)
	{
	}

	[Token(Token = "0x6000A6A")]
	[Address(RVA = "0x1E1DAE4", Offset = "0x1E1CAE4", VA = "0x1E1DAE4")]
	private static void RegisterBaseExporters()
	{
	}

	[Token(Token = "0x6000A6B")]
	[Address(RVA = "0x1E23104", Offset = "0x1E22104", VA = "0x1E23104")]
	private static void ExportVector2(object obj, JsonWriter writer)
	{
	}

	[Token(Token = "0x6000A6C")]
	[Address(RVA = "0x1E231E8", Offset = "0x1E221E8", VA = "0x1E231E8")]
	private static void ExportVector3(object obj, JsonWriter writer)
	{
	}

	[Token(Token = "0x6000A6D")]
	[Address(RVA = "0x1E2330C", Offset = "0x1E2230C", VA = "0x1E2330C")]
	private static void ExportVector4(object obj, JsonWriter writer)
	{
	}

	[Token(Token = "0x6000A6E")]
	[Address(RVA = "0x1E2345C", Offset = "0x1E2245C", VA = "0x1E2345C")]
	private static void ExportBounds(object obj, JsonWriter writer)
	{
	}

	[Token(Token = "0x6000A6F")]
	[Address(RVA = "0x1E235D4", Offset = "0x1E225D4", VA = "0x1E235D4")]
	private static void ExportColor(object obj, JsonWriter writer)
	{
	}

	[Token(Token = "0x6000A70")]
	[Address(RVA = "0x1E23724", Offset = "0x1E22724", VA = "0x1E23724")]
	private static void ExportColor32(object obj, JsonWriter writer)
	{
	}

	[Token(Token = "0x6000A71")]
	[Address(RVA = "0x1E2387C", Offset = "0x1E2287C", VA = "0x1E2387C")]
	private static void ExportRay(object obj, JsonWriter writer)
	{
	}

	[Token(Token = "0x6000A72")]
	[Address(RVA = "0x1E239EC", Offset = "0x1E229EC", VA = "0x1E239EC")]
	private static void ExportRect(object obj, JsonWriter writer)
	{
	}

	[Token(Token = "0x6000A73")]
	[Address(RVA = "0x1E23B44", Offset = "0x1E22B44", VA = "0x1E23B44")]
	private static void ExportQuaternion(object obj, JsonWriter writer)
	{
	}

	[Token(Token = "0x6000A74")]
	[Address(RVA = "0x1E1EDD0", Offset = "0x1E1DDD0", VA = "0x1E1EDD0")]
	private static void RegisterBaseImporters()
	{
	}

	[Token(Token = "0x6000A75")]
	[Address(RVA = "0x1E23C94", Offset = "0x1E22C94", VA = "0x1E23C94")]
	private static void RegisterImporter(IDictionary<Type, IDictionary<Type, ImporterFunc>> table, Type json_type, Type value_type, ImporterFunc importer)
	{
	}

	[Token(Token = "0x6000A76")]
	[Address(RVA = "0x1E23ED4", Offset = "0x1E22ED4", VA = "0x1E23ED4")]
	private static void WriteValue(object obj, JsonWriter writer, bool writer_is_private, int depth)
	{
	}

	[Token(Token = "0x6000A77")]
	[Address(RVA = "0x1E256E4", Offset = "0x1E246E4", VA = "0x1E256E4")]
	public static string ToJson(object obj)
	{
		return null;
	}

	[Token(Token = "0x6000A78")]
	[Address(RVA = "0x1E25944", Offset = "0x1E24944", VA = "0x1E25944")]
	public static void ToJson(object obj, JsonWriter writer)
	{
	}

	[Token(Token = "0x6000A79")]
	[Address(RVA = "0x1E259B0", Offset = "0x1E249B0", VA = "0x1E259B0")]
	public static JsonData ToObject(JsonReader reader)
	{
		return null;
	}

	[Token(Token = "0x6000A7A")]
	[Address(RVA = "0x1E25AFC", Offset = "0x1E24AFC", VA = "0x1E25AFC")]
	public static JsonData ToObject(TextReader reader)
	{
		return null;
	}

	[Token(Token = "0x6000A7B")]
	[Address(RVA = "0x1E25C7C", Offset = "0x1E24C7C", VA = "0x1E25C7C")]
	public static JsonData ToObject(string json)
	{
		return null;
	}

	[Token(Token = "0x6000A7C")]
	public static T ToObject<T>(JsonReader reader)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6000A7D")]
	public static T ToObject<T>(TextReader reader)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6000A7E")]
	public static T ToObject<T>(string json)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6000A7F")]
	[Address(RVA = "0x1E230A0", Offset = "0x1E220A0", VA = "0x1E230A0")]
	public static IJsonWrapper ToWrapper(WrapperFactory factory, JsonReader reader)
	{
		return null;
	}

	[Token(Token = "0x6000A80")]
	[Address(RVA = "0x1E25DC8", Offset = "0x1E24DC8", VA = "0x1E25DC8")]
	public static IJsonWrapper ToWrapper(WrapperFactory factory, string json)
	{
		return null;
	}

	[Token(Token = "0x6000A81")]
	public static void RegisterExporter<T>(ExporterFunc<T> exporter)
	{
	}

	[Token(Token = "0x6000A82")]
	public static void RegisterImporter<TJson, TValue>(ImporterFunc<TJson, TValue> importer)
	{
	}

	[Token(Token = "0x6000A83")]
	[Address(RVA = "0x1E25EC4", Offset = "0x1E24EC4", VA = "0x1E25EC4")]
	public static void UnregisterExporters()
	{
	}

	[Token(Token = "0x6000A84")]
	[Address(RVA = "0x1E25F90", Offset = "0x1E24F90", VA = "0x1E25F90")]
	public static void UnregisterImporters()
	{
	}

	[Token(Token = "0x6000A85")]
	[Address(RVA = "0x1E2605C", Offset = "0x1E2505C", VA = "0x1E2605C")]
	public JsonMapper()
	{
	}
}
