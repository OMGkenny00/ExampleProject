using System.Diagnostics;
using Il2CppDummyDll;

namespace RASCAL;

[Token(Token = "0x20000B9")]
public static class RascalExtensions
{
	[Token(Token = "0x6000412")]
	[Address(RVA = "0x1DB51E0", Offset = "0x1DB41E0", VA = "0x1DB51E0")]
	public static void Lap(this Stopwatch sw, string msg = "")
	{
	}

	[Token(Token = "0x6000413")]
	[Address(RVA = "0x1DAA110", Offset = "0x1DA9110", VA = "0x1DAA110")]
	public static double LapTime(this Stopwatch sw)
	{
		return default;
	}

	[Token(Token = "0x6000414")]
	[Address(RVA = "0x1DB53A0", Offset = "0x1DB43A0", VA = "0x1DB53A0")]
	public static void Restart(this Stopwatch sw)
	{
	}
}
