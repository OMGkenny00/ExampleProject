using Il2CppDummyDll;

namespace LitJson;

[Token(Token = "0x20001A1")]
internal delegate void ExporterFunc(object obj, JsonWriter writer);
[Token(Token = "0x20001A2")]
public delegate void ExporterFunc<T>(T obj, JsonWriter writer);
