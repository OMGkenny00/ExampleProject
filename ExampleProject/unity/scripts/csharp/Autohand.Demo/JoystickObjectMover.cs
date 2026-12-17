using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000185")]
public class JoystickObjectMover : PhysicsGadgetJoystick
{
	[Token(Token = "0x4000A88")]
	[FieldOffset(Offset = "0x60")]
	public Transform move;

	[Token(Token = "0x4000A89")]
	[FieldOffset(Offset = "0x68")]
	public float speed;

	[Token(Token = "0x6000947")]
	[Address(RVA = "0x1E11370", Offset = "0x1E10370", VA = "0x1E11370")]
	private void Update()
	{
	}

	[Token(Token = "0x6000948")]
	[Address(RVA = "0x1E11414", Offset = "0x1E10414", VA = "0x1E11414")]
	public JoystickObjectMover()
	{
	}
}
