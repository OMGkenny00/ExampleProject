using Il2CppDummyDll;

namespace LitJson;

[Token(Token = "0x20001A3")]
internal delegate object ImporterFunc(object input);
[Token(Token = "0x20001A4")]
public delegate TValue ImporterFunc<TJson, TValue>(TJson input);
