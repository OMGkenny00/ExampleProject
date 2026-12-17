using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace RASCAL;

[Token(Token = "0x20000B8")]
public class UnityChanExample : MonoBehaviour
{
	[Token(Token = "0x4000444")]
	[FieldOffset(Offset = "0x20")]
	public Text meshGenText;

	[Token(Token = "0x4000445")]
	[FieldOffset(Offset = "0x28")]
	public Text updateText;

	[Token(Token = "0x4000446")]
	[FieldOffset(Offset = "0x30")]
	public Text yieldText;

	[Token(Token = "0x4000447")]
	[FieldOffset(Offset = "0x38")]
	public Text passText;

	[Token(Token = "0x4000448")]
	[FieldOffset(Offset = "0x40")]
	public Text materialText;

	[Token(Token = "0x4000449")]
	[FieldOffset(Offset = "0x48")]
	public RASCALSkinnedMeshCollider rascal;

	[Token(Token = "0x400044A")]
	[FieldOffset(Offset = "0x50")]
	public Shader matShader;

	[Token(Token = "0x400044B")]
	[FieldOffset(Offset = "0x58")]
	private RaycastPlacer rayPlacer;

	[Token(Token = "0x400044C")]
	[FieldOffset(Offset = "0x60")]
	private Stopwatch sw;

	[Token(Token = "0x400044D")]
	[FieldOffset(Offset = "0x68")]
	private List<MeshRenderer> collMeshDisplayRends;

	[Token(Token = "0x400044E")]
	[FieldOffset(Offset = "0x70")]
	private bool meshColVisibleState;

	[Token(Token = "0x400044F")]
	[FieldOffset(Offset = "0x71")]
	private bool updatingState;

	[Token(Token = "0x6000406")]
	[Address(RVA = "0x1DB3FE0", Offset = "0x1DB2FE0", VA = "0x1DB3FE0")]
	private Color GetRndClr()
	{
		return default;
	}

	[Token(Token = "0x6000407")]
	[Address(RVA = "0x1DB402C", Offset = "0x1DB302C", VA = "0x1DB402C")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000408")]
	[Address(RVA = "0x1DB4274", Offset = "0x1DB3274", VA = "0x1DB4274")]
	private void Start()
	{
	}

	[Token(Token = "0x6000409")]
	[Address(RVA = "0x1DB4910", Offset = "0x1DB3910", VA = "0x1DB4910")]
	private void UpdateYieldText(double time)
	{
	}

	[Token(Token = "0x600040A")]
	[Address(RVA = "0x1DB49B8", Offset = "0x1DB39B8", VA = "0x1DB49B8")]
	private void UpdatePassText(double time)
	{
	}

	[Token(Token = "0x600040B")]
	[Address(RVA = "0x1DB4A60", Offset = "0x1DB3A60", VA = "0x1DB4A60")]
	private void UpdateMaterialText(RaycastHit hit)
	{
	}

	[Token(Token = "0x600040C")]
	[Address(RVA = "0x1DB4B68", Offset = "0x1DB3B68", VA = "0x1DB4B68")]
	private Material GetMaterial(Collider collider)
	{
		return null;
	}

	[Token(Token = "0x600040D")]
	[Address(RVA = "0x1DB4E20", Offset = "0x1DB3E20", VA = "0x1DB4E20")]
	public void ShowMeshCol(Text btnText)
	{
	}

	[Token(Token = "0x600040E")]
	[Address(RVA = "0x1DB4094", Offset = "0x1DB3094", VA = "0x1DB4094")]
	public void ProcessMesh()
	{
	}

	[Token(Token = "0x600040F")]
	[Address(RVA = "0x1DB418C", Offset = "0x1DB318C", VA = "0x1DB418C")]
	public void UpdateBoneMeshes()
	{
	}

	[Token(Token = "0x6000410")]
	[Address(RVA = "0x1DB5048", Offset = "0x1DB4048", VA = "0x1DB5048")]
	public void SetUpdating(Text btnText)
	{
	}

	[Token(Token = "0x6000411")]
	[Address(RVA = "0x1DB5120", Offset = "0x1DB4120", VA = "0x1DB5120")]
	public UnityChanExample()
	{
	}
}
