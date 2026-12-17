using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000093")]
public class Material_Manager : MonoBehaviour
{
	[Token(Token = "0x2000094")]
	private enum MATERIAL_TYPE
	{
		[Token(Token = "0x4000376")]
		GENERALLY,
		[Token(Token = "0x4000377")]
		OLD
	}

	[Token(Token = "0x4000372")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Material[] Generally_SetMaterial;

	[Token(Token = "0x4000373")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Material[] Old_SetMaterial;

	[Token(Token = "0x4000374")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private MATERIAL_TYPE setMaterial;

	[Token(Token = "0x600036B")]
	[Address(RVA = "0x1DA9040", Offset = "0x1DA8040", VA = "0x1DA9040")]
	public void MaterialChange()
	{
	}

	[Token(Token = "0x600036C")]
	[Address(RVA = "0x1DA90C8", Offset = "0x1DA80C8", VA = "0x1DA90C8")]
	public Material_Manager()
	{
	}
}
