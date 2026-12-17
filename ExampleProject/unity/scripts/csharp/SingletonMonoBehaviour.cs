using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200004B")]
public abstract class SingletonMonoBehaviour<T> : MonoBehaviour where T : MonoBehaviour
{
	[Token(Token = "0x40001C2")]
	[FieldOffset(Offset = "0x0")]
	private static T instance;

	[Token(Token = "0x17000040")]
	public static T Instance
	{
		[Token(Token = "0x60001AB")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60001AC")]
	protected SingletonMonoBehaviour()
	{
	}
}
