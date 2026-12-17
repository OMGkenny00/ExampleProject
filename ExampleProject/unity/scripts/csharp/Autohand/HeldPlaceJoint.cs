using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000D2")]
public class HeldPlaceJoint : PlacePoint
{
	[Token(Token = "0x4000505")]
	[FieldOffset(Offset = "0x140")]
	[AutoHeader("Held Place Joint", 0, 0)]
	public bool ignoreMe1;

	[Token(Token = "0x4000506")]
	[FieldOffset(Offset = "0x148")]
	public Grabbable connectedGrabbable;

	[Token(Token = "0x4000507")]
	[FieldOffset(Offset = "0x150")]
	public Vector3 pivotOffset;

	[Token(Token = "0x4000508")]
	[FieldOffset(Offset = "0x15C")]
	public float heldMassScale;

	[Token(Token = "0x4000509")]
	[FieldOffset(Offset = "0x160")]
	[Space]
	public float xMaxLimit;

	[Token(Token = "0x400050A")]
	[FieldOffset(Offset = "0x164")]
	public float xMinLimit;

	[Token(Token = "0x400050B")]
	[FieldOffset(Offset = "0x168")]
	public float xSpring;

	[Token(Token = "0x400050C")]
	[FieldOffset(Offset = "0x16C")]
	[Space]
	public float yMaxLimit;

	[Token(Token = "0x400050D")]
	[FieldOffset(Offset = "0x170")]
	public float yMinLimit;

	[Token(Token = "0x400050E")]
	[FieldOffset(Offset = "0x174")]
	public float ySpring;

	[Token(Token = "0x400050F")]
	[FieldOffset(Offset = "0x178")]
	[Space]
	public float zMaxLimit;

	[Token(Token = "0x4000510")]
	[FieldOffset(Offset = "0x17C")]
	public float zMinLimit;

	[Token(Token = "0x4000511")]
	[FieldOffset(Offset = "0x180")]
	public float zSpring;

	[Token(Token = "0x4000512")]
	[FieldOffset(Offset = "0x184")]
	[Space]
	[Range(0f, 1f)]
	[Tooltip("The percentage from the min/max distance needed to trigger the event, good for creating a buffer for the event to trigger slightly before the max range to help prevent missed event")]
	public float eventOffset;

	[Token(Token = "0x4000513")]
	[FieldOffset(Offset = "0x188")]
	public UnityHandGrabEvent OnMinDistanceEvent;

	[Token(Token = "0x4000514")]
	[FieldOffset(Offset = "0x190")]
	public UnityHandGrabEvent OnMaxDistanceEvent;

	[Token(Token = "0x4000515")]
	[FieldOffset(Offset = "0x198")]
	private GrabbableHeldJoint heldJoint;

	[Token(Token = "0x600047E")]
	[Address(RVA = "0x1DBBCA0", Offset = "0x1DBACA0", VA = "0x1DBBCA0", Slot = "4")]
	protected override void Start()
	{
	}

	[Token(Token = "0x600047F")]
	[Address(RVA = "0x1DBBE0C", Offset = "0x1DBAE0C", VA = "0x1DBBE0C", Slot = "8")]
	public override bool CanPlace(Grabbable placeObj)
	{
		return default;
	}

	[Token(Token = "0x6000480")]
	[Address(RVA = "0x1DBC12C", Offset = "0x1DBB12C", VA = "0x1DBC12C", Slot = "10")]
	public override void Place(Grabbable placeObj)
	{
	}

	[Token(Token = "0x6000481")]
	[Address(RVA = "0x1DBD2D8", Offset = "0x1DBC2D8", VA = "0x1DBD2D8", Slot = "11")]
	public override void Remove(Grabbable placeObj)
	{
	}

	[Token(Token = "0x6000482")]
	[Address(RVA = "0x1DBDB2C", Offset = "0x1DBCB2C", VA = "0x1DBDB2C")]
	public HeldPlaceJoint()
	{
	}
}
