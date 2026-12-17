using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000D3")]
public class PlaceJoint : PlacePoint
{
	[Token(Token = "0x4000516")]
	[FieldOffset(Offset = "0x140")]
	[Tooltip("This is for connecting grabbables together, leave empty if using a static")]
	public Grabbable localGrabbable;

	[Token(Token = "0x4000517")]
	[FieldOffset(Offset = "0x148")]
	public Rigidbody localRigidbody;

	[Token(Token = "0x4000518")]
	[FieldOffset(Offset = "0x150")]
	public Vector3 anchor;

	[Token(Token = "0x4000519")]
	[FieldOffset(Offset = "0x15C")]
	public Vector3 axis;

	[Token(Token = "0x400051A")]
	[FieldOffset(Offset = "0x168")]
	public bool autoConfigureConnection;

	[Token(Token = "0x400051B")]
	[FieldOffset(Offset = "0x16C")]
	public Vector3 connectedAnchor;

	[Token(Token = "0x400051C")]
	[FieldOffset(Offset = "0x178")]
	public Vector3 secondaryAxis;

	[Token(Token = "0x400051D")]
	[FieldOffset(Offset = "0x184")]
	public ConfigurableJointMotion xMotion;

	[Token(Token = "0x400051E")]
	[FieldOffset(Offset = "0x188")]
	public ConfigurableJointMotion yMotion;

	[Token(Token = "0x400051F")]
	[FieldOffset(Offset = "0x18C")]
	public ConfigurableJointMotion zMotion;

	[Token(Token = "0x4000520")]
	[FieldOffset(Offset = "0x190")]
	public ConfigurableJointMotion angularXMotion;

	[Token(Token = "0x4000521")]
	[FieldOffset(Offset = "0x194")]
	public ConfigurableJointMotion angularYMotion;

	[Token(Token = "0x4000522")]
	[FieldOffset(Offset = "0x198")]
	public ConfigurableJointMotion angularZMotion;

	[Token(Token = "0x4000523")]
	[FieldOffset(Offset = "0x1A0")]
	[SerializeField]
	public SerializedSoftJointLimitSpring linearLimitSpring;

	[Token(Token = "0x4000524")]
	[FieldOffset(Offset = "0x1A8")]
	[SerializeField]
	public SerializedSoftJointLimit linearLimit;

	[Token(Token = "0x4000525")]
	[FieldOffset(Offset = "0x1B0")]
	[SerializeField]
	public SerializedSoftJointLimitSpring angularXLimitSpring;

	[Token(Token = "0x4000526")]
	[FieldOffset(Offset = "0x1B8")]
	public SerializedSoftJointLimit lowAngularXLimit;

	[Token(Token = "0x4000527")]
	[FieldOffset(Offset = "0x1C0")]
	public SerializedSoftJointLimit highAngularXLimit;

	[Token(Token = "0x4000528")]
	[FieldOffset(Offset = "0x1C8")]
	public SerializedSoftJointLimitSpring angularYZLimitSpring;

	[Token(Token = "0x4000529")]
	[FieldOffset(Offset = "0x1D0")]
	public SerializedSoftJointLimit angularYLimit;

	[Token(Token = "0x400052A")]
	[FieldOffset(Offset = "0x1D8")]
	public SerializedSoftJointLimit angularZLimit;

	[Token(Token = "0x400052B")]
	[FieldOffset(Offset = "0x1E0")]
	public Vector3 targetPosition;

	[Token(Token = "0x400052C")]
	[FieldOffset(Offset = "0x1EC")]
	public Vector3 targetVelocity;

	[Token(Token = "0x400052D")]
	[FieldOffset(Offset = "0x1F8")]
	public SerializedJointDrive xDrive;

	[Token(Token = "0x400052E")]
	[FieldOffset(Offset = "0x200")]
	public SerializedJointDrive yDrive;

	[Token(Token = "0x400052F")]
	[FieldOffset(Offset = "0x208")]
	public SerializedJointDrive zDrive;

	[Token(Token = "0x4000530")]
	[FieldOffset(Offset = "0x210")]
	public Vector3 targetAngularVelocity;

	[Token(Token = "0x4000531")]
	[FieldOffset(Offset = "0x21C")]
	public RotationDriveMode rotationDriveMode;

	[Token(Token = "0x4000532")]
	[FieldOffset(Offset = "0x220")]
	public SerializedJointDrive angularXDrive;

	[Token(Token = "0x4000533")]
	[FieldOffset(Offset = "0x228")]
	public SerializedJointDrive angularYZDrive;

	[Token(Token = "0x4000534")]
	[FieldOffset(Offset = "0x230")]
	public SerializedJointDrive slerpDrive;

	[Token(Token = "0x4000535")]
	[FieldOffset(Offset = "0x238")]
	public JointProjectionMode projectionMode;

	[Token(Token = "0x4000536")]
	[FieldOffset(Offset = "0x23C")]
	public float projectionDistance;

	[Token(Token = "0x4000537")]
	[FieldOffset(Offset = "0x240")]
	public float projectionAngle;

	[Token(Token = "0x4000538")]
	[FieldOffset(Offset = "0x244")]
	public bool configuredInWorldSpace;

	[Token(Token = "0x4000539")]
	[FieldOffset(Offset = "0x245")]
	public bool swapBodies;

	[Token(Token = "0x400053A")]
	[FieldOffset(Offset = "0x246")]
	public bool enableCollision;

	[Token(Token = "0x400053B")]
	[FieldOffset(Offset = "0x247")]
	public bool enablePreprocessing;

	[Token(Token = "0x400053C")]
	[FieldOffset(Offset = "0x248")]
	public float breakForce;

	[Token(Token = "0x400053D")]
	[FieldOffset(Offset = "0x24C")]
	public float breakTorque;

	[Token(Token = "0x400053E")]
	[FieldOffset(Offset = "0x250")]
	public float massScale;

	[Token(Token = "0x400053F")]
	[FieldOffset(Offset = "0x254")]
	public float connectedMassScale;

	[Token(Token = "0x4000540")]
	[FieldOffset(Offset = "0x258")]
	[Range(1f, 255f)]
	[Tooltip("The solver iterations to use while a placeJoint is connected, higher is higher quality joint stability but more expensive 1-255")]
	public int solverIterations;

	[Token(Token = "0x4000541")]
	[FieldOffset(Offset = "0x25C")]
	[Range(1f, 255f)]
	[Tooltip("The velocity solver iterations to use while a placeJoint is connected, higher is higher quality joint stability but more expensive 1-255")]
	public int velocitySolverIterations;

	[Token(Token = "0x4000542")]
	[FieldOffset(Offset = "0x260")]
	private Quaternion targetRotation;

	[Token(Token = "0x4000543")]
	[FieldOffset(Offset = "0x270")]
	private ConfigurableJoint connectionJoint;

	[Token(Token = "0x4000544")]
	[FieldOffset(Offset = "0x278")]
	private Vector3 prePlacedPos;

	[Token(Token = "0x4000545")]
	[FieldOffset(Offset = "0x284")]
	private Quaternion prePlacedRot;

	[Token(Token = "0x4000546")]
	[FieldOffset(Offset = "0x294")]
	private Vector3 pregrabPos;

	[Token(Token = "0x4000547")]
	[FieldOffset(Offset = "0x2A0")]
	private Quaternion pregrabRot;

	[Token(Token = "0x6000483")]
	[Address(RVA = "0x1DBDBF0", Offset = "0x1DBCBF0", VA = "0x1DBDBF0", Slot = "4")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6000484")]
	[Address(RVA = "0x1DBDC14", Offset = "0x1DBCC14", VA = "0x1DBDC14", Slot = "12")]
	internal override void Highlight(Grabbable placeObj)
	{
	}

	[Token(Token = "0x6000485")]
	[Address(RVA = "0x1DBE150", Offset = "0x1DBD150", VA = "0x1DBE150", Slot = "8")]
	public override bool CanPlace(Grabbable placeObj)
	{
		return default;
	}

	[Token(Token = "0x6000486")]
	[Address(RVA = "0x1DBE1E0", Offset = "0x1DBD1E0", VA = "0x1DBE1E0", Slot = "10")]
	public override void Place(Grabbable placeObj)
	{
	}

	[Token(Token = "0x6000487")]
	[Address(RVA = "0x1DBEAC4", Offset = "0x1DBDAC4", VA = "0x1DBEAC4")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x6000488")]
	[Address(RVA = "0x1DBEB70", Offset = "0x1DBDB70", VA = "0x1DBEB70", Slot = "11")]
	public override void Remove(Grabbable placeObj)
	{
	}

	[Token(Token = "0x6000489")]
	[Address(RVA = "0x1DBE4C8", Offset = "0x1DBD4C8", VA = "0x1DBE4C8")]
	public void CreateConnection(Grabbable connection)
	{
	}

	[Token(Token = "0x600048A")]
	[Address(RVA = "0x1DBF2F4", Offset = "0x1DBE2F4", VA = "0x1DBF2F4")]
	public void Destroyjoint()
	{
	}

	[Token(Token = "0x600048B")]
	[Address(RVA = "0x1DBF3B4", Offset = "0x1DBE3B4", VA = "0x1DBF3B4")]
	public PlaceJoint()
	{
	}
}
