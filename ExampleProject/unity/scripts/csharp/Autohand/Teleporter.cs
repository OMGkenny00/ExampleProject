using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace Autohand;

[Token(Token = "0x2000140")]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/teleportation")]
public class Teleporter : MonoBehaviour
{
	[Token(Token = "0x40008DE")]
	[FieldOffset(Offset = "0x20")]
	[Header("Teleport")]
	[Tooltip("The object to teleport")]
	public GameObject teleportObject;

	[Token(Token = "0x40008DF")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("Can be left empty - Used for if there is a container that should be teleported in addition to the main teleport object")]
	public Transform[] additionalTeleports;

	[Token(Token = "0x40008E0")]
	[FieldOffset(Offset = "0x30")]
	[Header("Aim Settings")]
	[Tooltip("The Object to Shoot the Beam From")]
	public Transform aimer;

	[Token(Token = "0x40008E1")]
	[FieldOffset(Offset = "0x38")]
	[Tooltip("Layers You Can Teleport On")]
	public LayerMask layer;

	[Token(Token = "0x40008E2")]
	[FieldOffset(Offset = "0x3C")]
	[Tooltip("The Maximum Slope You Can Teleport On")]
	public float maxSurfaceAngle;

	[Token(Token = "0x40008E3")]
	[FieldOffset(Offset = "0x40")]
	[Min(0f)]
	public float distanceMultiplyer;

	[Token(Token = "0x40008E4")]
	[FieldOffset(Offset = "0x44")]
	[Min(0f)]
	public float curveStrength;

	[Token(Token = "0x40008E5")]
	[FieldOffset(Offset = "0x48")]
	[Tooltip("Use Worldspace Must be True")]
	public LineRenderer line;

	[Token(Token = "0x40008E6")]
	[FieldOffset(Offset = "0x50")]
	[Tooltip("Maximum Length of The Teleport Line")]
	public int lineSegments;

	[Token(Token = "0x40008E7")]
	[FieldOffset(Offset = "0x58")]
	[Header("Line Settings")]
	public Gradient canTeleportColor;

	[Token(Token = "0x40008E8")]
	[FieldOffset(Offset = "0x60")]
	public Gradient cantTeleportColor;

	[Token(Token = "0x40008E9")]
	[FieldOffset(Offset = "0x68")]
	[Tooltip("This gameobject will match the position of the teleport point when aiming")]
	public GameObject indicator;

	[Token(Token = "0x40008EA")]
	[FieldOffset(Offset = "0x70")]
	[Header("Unity Events")]
	public UnityEvent OnStartTeleport;

	[Token(Token = "0x40008EB")]
	[FieldOffset(Offset = "0x78")]
	public UnityEvent OnStopTeleport;

	[Token(Token = "0x40008EC")]
	[FieldOffset(Offset = "0x80")]
	public UnityEvent OnTeleport;

	[Token(Token = "0x40008ED")]
	[FieldOffset(Offset = "0x88")]
	private Vector3[] lineArr;

	[Token(Token = "0x40008EE")]
	[FieldOffset(Offset = "0x90")]
	private bool aiming;

	[Token(Token = "0x40008EF")]
	[FieldOffset(Offset = "0x91")]
	private bool hitting;

	[Token(Token = "0x40008F0")]
	[FieldOffset(Offset = "0x94")]
	private RaycastHit aimHit;

	[Token(Token = "0x40008F1")]
	[FieldOffset(Offset = "0xC0")]
	private HandTeleportGuard[] teleportGuards;

	[Token(Token = "0x40008F2")]
	[FieldOffset(Offset = "0xC8")]
	private AutoHandPlayer playerBody;

	[Token(Token = "0x60007F7")]
	[Address(RVA = "0x1DFCF08", Offset = "0x1DFBF08", VA = "0x1DFCF08")]
	private void Start()
	{
	}

	[Token(Token = "0x60007F8")]
	[Address(RVA = "0x1DFD070", Offset = "0x1DFC070", VA = "0x1DFD070")]
	private void Update()
	{
	}

	[Token(Token = "0x60007F9")]
	[Address(RVA = "0x1DFD0B0", Offset = "0x1DFC0B0", VA = "0x1DFD0B0")]
	private void CalculateTeleport()
	{
	}

	[Token(Token = "0x60007FA")]
	[Address(RVA = "0x1DFD648", Offset = "0x1DFC648", VA = "0x1DFD648")]
	private void DrawIndicator()
	{
	}

	[Token(Token = "0x60007FB")]
	[Address(RVA = "0x1DFD75C", Offset = "0x1DFC75C", VA = "0x1DFD75C")]
	public void StartTeleport()
	{
	}

	[Token(Token = "0x60007FC")]
	[Address(RVA = "0x1DFD77C", Offset = "0x1DFC77C", VA = "0x1DFD77C")]
	public void CancelTeleport()
	{
	}

	[Token(Token = "0x60007FD")]
	[Address(RVA = "0x1DFD7BC", Offset = "0x1DFC7BC", VA = "0x1DFD7BC")]
	public void Teleport()
	{
	}

	[Token(Token = "0x60007FE")]
	[Address(RVA = "0x1DFDB0C", Offset = "0x1DFCB0C", VA = "0x1DFDB0C")]
	public Teleporter()
	{
	}
}
