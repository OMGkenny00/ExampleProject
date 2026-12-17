using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000003")]
public class BreastSizeSetter : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000004")]
	public class MeshIndexSet
	{
		[Token(Token = "0x4000029")]
		[FieldOffset(Offset = "0x10")]
		public SkinnedMeshRenderer targetMesh;

		[Token(Token = "0x400002A")]
		[FieldOffset(Offset = "0x18")]
		public int smallIndex;

		[Token(Token = "0x400002B")]
		[FieldOffset(Offset = "0x1C")]
		public int bigIndex;

		[Token(Token = "0x400002C")]
		[FieldOffset(Offset = "0x20")]
		public float additionalSize;

		[Token(Token = "0x400002D")]
		[FieldOffset(Offset = "0x24")]
		public float baseSize;

		[Token(Token = "0x6000013")]
		[Address(RVA = "0x1D80CB4", Offset = "0x1D7FCB4", VA = "0x1D80CB4")]
		public MeshIndexSet()
		{
		}
	}

	[Token(Token = "0x4000012")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	internal bool isNotSizable;

	[Token(Token = "0x4000013")]
	[FieldOffset(Offset = "0x24")]
	[Range(0f, 100f)]
	[SerializeField]
	private float settingSize;

	[Token(Token = "0x4000014")]
	[FieldOffset(Offset = "0x28")]
	private float radius;

	[Token(Token = "0x4000015")]
	[FieldOffset(Offset = "0x2C")]
	private float rangeFromMinSize;

	[Token(Token = "0x4000016")]
	[FieldOffset(Offset = "0x30")]
	private Transform minSizeL;

	[Token(Token = "0x4000017")]
	[FieldOffset(Offset = "0x38")]
	private Transform maxSizeL;

	[Token(Token = "0x4000018")]
	[FieldOffset(Offset = "0x40")]
	private Transform centerL;

	[Token(Token = "0x4000019")]
	[FieldOffset(Offset = "0x48")]
	private Transform centerR;

	[Token(Token = "0x400001A")]
	[FieldOffset(Offset = "0x50")]
	private SphereCollider minCol;

	[Token(Token = "0x400001B")]
	[FieldOffset(Offset = "0x58")]
	private SphereCollider maxCol;

	[Token(Token = "0x400001C")]
	[FieldOffset(Offset = "0x60")]
	private SphereCollider centerLCol;

	[Token(Token = "0x400001D")]
	[FieldOffset(Offset = "0x68")]
	private SphereCollider centerRCol;

	[Token(Token = "0x400001E")]
	[FieldOffset(Offset = "0x70")]
	private bool initialized;

	[Token(Token = "0x400001F")]
	[FieldOffset(Offset = "0x74")]
	[SerializeField]
	[Header("シェイプキー")]
	private float smallMaxVal;

	[Token(Token = "0x4000020")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private float bigMaxVal;

	[Token(Token = "0x4000021")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	private MeshIndexSet[] meshSets;

	[Token(Token = "0x4000022")]
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	[Header("Puppet Collider")]
	private CapsuleCollider puppetL;

	[Token(Token = "0x4000023")]
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	private CapsuleCollider puppetR;

	[Token(Token = "0x4000024")]
	[FieldOffset(Offset = "0x98")]
	[Header("Suck Point")]
	[SerializeField]
	private BreastSuck suckPointL;

	[Token(Token = "0x4000025")]
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	private BreastSuck suckPointR;

	[Token(Token = "0x4000026")]
	[FieldOffset(Offset = "0xA8")]
	private CharacterManager charaMgr;

	[Token(Token = "0x4000027")]
	[FieldOffset(Offset = "0xB0")]
	[Header("Grab Collider")]
	[SerializeField]
	private SphereCollider grabColL;

	[Token(Token = "0x4000028")]
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	private SphereCollider grabColR;

	[Token(Token = "0x6000007")]
	[Address(RVA = "0x1D7FE34", Offset = "0x1D7EE34", VA = "0x1D7FE34")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000008")]
	[Address(RVA = "0x1D7FF14", Offset = "0x1D7EF14", VA = "0x1D7FF14")]
	internal void ChangeSize(float val)
	{
	}

	[Token(Token = "0x6000009")]
	[Address(RVA = "0x1D7FEDC", Offset = "0x1D7EEDC", VA = "0x1D7FEDC")]
	[ContextMenu("Debug All")]
	private void SetAll()
	{
	}

	[Token(Token = "0x600000A")]
	[Address(RVA = "0x1D7FF1C", Offset = "0x1D7EF1C", VA = "0x1D7FF1C")]
	private void InitObjects()
	{
	}

	[Token(Token = "0x600000B")]
	[Address(RVA = "0x1D80108", Offset = "0x1D7F108", VA = "0x1D80108")]
	[ContextMenu("Debug BlendShape")]
	private void SetBlendShape()
	{
	}

	[Token(Token = "0x600000C")]
	[Address(RVA = "0x1D801F0", Offset = "0x1D7F1F0", VA = "0x1D801F0")]
	private void SetCenter()
	{
	}

	[Token(Token = "0x600000D")]
	[Address(RVA = "0x1D80494", Offset = "0x1D7F494", VA = "0x1D80494")]
	private void SetPuppetCol()
	{
	}

	[Token(Token = "0x600000E")]
	[Address(RVA = "0x1D806DC", Offset = "0x1D7F6DC", VA = "0x1D806DC")]
	private void SetGrabColliders()
	{
	}

	[Token(Token = "0x600000F")]
	[Address(RVA = "0x1D807BC", Offset = "0x1D7F7BC", VA = "0x1D807BC")]
	internal void SetSuckPoint()
	{
	}

	[Token(Token = "0x6000010")]
	[Address(RVA = "0x1D80AA8", Offset = "0x1D7FAA8", VA = "0x1D80AA8")]
	private void SetDBColliders()
	{
	}

	[Token(Token = "0x6000011")]
	[Address(RVA = "0x1D80AAC", Offset = "0x1D7FAAC", VA = "0x1D80AAC")]
	private void DeleteColliders()
	{
	}

	[Token(Token = "0x6000012")]
	[Address(RVA = "0x1D80CAC", Offset = "0x1D7FCAC", VA = "0x1D80CAC")]
	public BreastSizeSetter()
	{
	}
}
