using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000096")]
public class RASCALProperties : MonoBehaviour
{
	[Token(Token = "0x400037D")]
	[FieldOffset(Offset = "0x20")]
	[Tooltip("If checked, this material will override any other physics material settings.")]
	public bool overrideOtherMats;

	[Token(Token = "0x400037E")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("The physics material to apply to the bone mesh colliders.")]
	public PhysicMaterial physicsMaterial;

	[Token(Token = "0x400037F")]
	[FieldOffset(Offset = "0x30")]
	[Tooltip("When generating colliders, the bone weight for the vertex must be above this for the vertex to be added to the collider.")]
	public float boneWeightThreshold;

	[Token(Token = "0x4000380")]
	[FieldOffset(Offset = "0x34")]
	[Tooltip("Overrides the RASCAL convex setting when applied to a bone or skinned mesh.")]
	public bool convex;

	[Token(Token = "0x4000381")]
	[FieldOffset(Offset = "0x38")]
	[Tooltip("If present, will control which vertices of the mesh are included for collision. White is included, black is excluded. NOTE: Only used when this component is on a SkinnedMeshRenderer.")]
	public Texture2D exclusionMap;

	[Token(Token = "0x4000382")]
	[FieldOffset(Offset = "0x40")]
	[Range(0f, 3f)]
	public int exclusionMapChannel;

	[Token(Token = "0x4000383")]
	[FieldOffset(Offset = "0x48")]
	private Color32[] exclusionPixels;

	[Token(Token = "0x4000384")]
	[FieldOffset(Offset = "0x50")]
	private List<Vector2> tmpExclusionUvs;

	[Token(Token = "0x6000370")]
	[Address(RVA = "0x1DA931C", Offset = "0x1DA831C", VA = "0x1DA931C")]
	public bool InitExclusionMap(Mesh skinnedMesh)
	{
		return default;
	}

	[Token(Token = "0x6000371")]
	[Address(RVA = "0x1DA9584", Offset = "0x1DA8584", VA = "0x1DA9584")]
	public bool GetExcludedVert(int vertexIdx)
	{
		return default;
	}

	[Token(Token = "0x6000372")]
	[Address(RVA = "0x1DA9828", Offset = "0x1DA8828", VA = "0x1DA9828")]
	public void FinishExlusions()
	{
	}

	[Token(Token = "0x6000373")]
	[Address(RVA = "0x1DA9850", Offset = "0x1DA8850", VA = "0x1DA9850")]
	public RASCALProperties()
	{
	}
}
