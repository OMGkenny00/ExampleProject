using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200002B")]
public class SceneMeshIndication : MonoBehaviour
{
	[Token(Token = "0x400011B")]
	[FieldOffset(Offset = "0x20")]
	private MeshRenderer clearMesh;

	[Token(Token = "0x400011C")]
	[FieldOffset(Offset = "0x28")]
	private MeshRenderer faintMesh;

	[Token(Token = "0x60000DF")]
	[Address(RVA = "0x1D89508", Offset = "0x1D88508", VA = "0x1D89508")]
	private void Update()
	{
	}

	[Token(Token = "0x60000E0")]
	[Address(RVA = "0x1D897F0", Offset = "0x1D887F0", VA = "0x1D897F0")]
	public void SetMesh(int level)
	{
	}

	[Token(Token = "0x60000E1")]
	[Address(RVA = "0x1D89870", Offset = "0x1D88870", VA = "0x1D89870")]
	private void SwitchFaintMesh(bool on)
	{
	}

	[Token(Token = "0x60000E2")]
	[Address(RVA = "0x1D89900", Offset = "0x1D88900", VA = "0x1D89900")]
	public SceneMeshIndication()
	{
	}
}
