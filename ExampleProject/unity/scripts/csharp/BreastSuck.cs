using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000005")]
public class BreastSuck : MonoBehaviour
{
	[Token(Token = "0x400002E")]
	[FieldOffset(Offset = "0x20")]
	private bool sucking;

	[Token(Token = "0x400002F")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	internal Transform endBone;

	[Token(Token = "0x4000030")]
	[FieldOffset(Offset = "0x30")]
	internal Vector3 localSuckPointFromEnd;

	[Token(Token = "0x4000031")]
	[FieldOffset(Offset = "0x40")]
	private DynamicBone dbBone;

	[Token(Token = "0x4000032")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private float leaveDistance;

	[Token(Token = "0x4000033")]
	[FieldOffset(Offset = "0x4C")]
	[SerializeField]
	private float gravityMagnitude;

	[Token(Token = "0x4000034")]
	[FieldOffset(Offset = "0x50")]
	private CharacterManager charaMgr;

	[Token(Token = "0x4000035")]
	[FieldOffset(Offset = "0x58")]
	private AudioSource audioSource;

	[Token(Token = "0x4000036")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private AudioClip breastSuckingClip;

	[Token(Token = "0x4000037")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private AudioClip startSucking;

	[Token(Token = "0x4000038")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private AudioClip endSucking;

	[Token(Token = "0x4000039")]
	[FieldOffset(Offset = "0x78")]
	private ReactionManager reaction;

	[Token(Token = "0x17000001")]
	internal bool Sucking
	{
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x1D80CBC", Offset = "0x1D7FCBC", VA = "0x1D80CBC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000015")]
	[Address(RVA = "0x1D80CC4", Offset = "0x1D7FCC4", VA = "0x1D80CC4")]
	private void Start()
	{
	}

	[Token(Token = "0x6000016")]
	[Address(RVA = "0x1D80E20", Offset = "0x1D7FE20", VA = "0x1D80E20")]
	private void Update()
	{
	}

	[Token(Token = "0x6000017")]
	[Address(RVA = "0x1D81188", Offset = "0x1D80188", VA = "0x1D81188")]
	public BreastSuck()
	{
	}
}
