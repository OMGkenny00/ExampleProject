using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x2000183")]
public class ButtonDemoRespawn : MonoBehaviour
{
	[Token(Token = "0x4000A7D")]
	[FieldOffset(Offset = "0x20")]
	public Transform root;

	[Token(Token = "0x4000A7E")]
	[FieldOffset(Offset = "0x28")]
	private List<Transform> respawns;

	[Token(Token = "0x4000A7F")]
	[FieldOffset(Offset = "0x30")]
	private List<Vector3> startPos;

	[Token(Token = "0x4000A80")]
	[FieldOffset(Offset = "0x38")]
	private List<Quaternion> startRot;

	[Token(Token = "0x6000940")]
	[Address(RVA = "0x1E10688", Offset = "0x1E0F688", VA = "0x1E10688")]
	private void Start()
	{
	}

	[Token(Token = "0x6000941")]
	[Address(RVA = "0x1E10B48", Offset = "0x1E0FB48", VA = "0x1E10B48")]
	public void Respawn()
	{
	}

	[Token(Token = "0x6000942")]
	[Address(RVA = "0x1E10E7C", Offset = "0x1E0FE7C", VA = "0x1E10E7C")]
	public void ReloadScene()
	{
	}

	[Token(Token = "0x6000943")]
	[Address(RVA = "0x1E10EE8", Offset = "0x1E0FEE8", VA = "0x1E10EE8")]
	public ButtonDemoRespawn()
	{
	}
}
