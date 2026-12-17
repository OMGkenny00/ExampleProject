using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

namespace RASCAL;

[Token(Token = "0x20000BA")]
public class TaskYield : CustomYieldInstruction
{
	[Token(Token = "0x4000450")]
	[FieldOffset(Offset = "0x10")]
	private Task task;

	[Token(Token = "0x17000075")]
	public override bool keepWaiting
	{
		[Token(Token = "0x6000416")]
		[Address(RVA = "0x1DB53C8", Offset = "0x1DB43C8", VA = "0x1DB53C8", Slot = "7")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000415")]
	[Address(RVA = "0x1DAF9CC", Offset = "0x1DAE9CC", VA = "0x1DAF9CC")]
	public TaskYield(Task taskToYield)
	{
	}
}
