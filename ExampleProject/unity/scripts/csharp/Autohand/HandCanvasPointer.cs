using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x2000145")]
[HelpURL("https://app.gitbook.com/s/5zKO0EvOjzUDeT2aiFk3/auto-hand/extras/ui-interaction")]
public class HandCanvasPointer : MonoBehaviour
{
	[Token(Token = "0x4000902")]
	[FieldOffset(Offset = "0x20")]
	[Header("References")]
	public GameObject hitPointMarker;

	[Token(Token = "0x4000903")]
	[FieldOffset(Offset = "0x28")]
	private LineRenderer lineRenderer;

	[Token(Token = "0x4000904")]
	[FieldOffset(Offset = "0x30")]
	[Header("Ray settings")]
	public float raycastLength;

	[Token(Token = "0x4000905")]
	[FieldOffset(Offset = "0x34")]
	public bool autoShowTarget;

	[Token(Token = "0x4000906")]
	[FieldOffset(Offset = "0x38")]
	public LayerMask UILayer;

	[Token(Token = "0x4000907")]
	[FieldOffset(Offset = "0x40")]
	[Header("Events")]
	public UnityCanvasPointerEvent StartSelect;

	[Token(Token = "0x4000908")]
	[FieldOffset(Offset = "0x48")]
	public UnityCanvasPointerEvent StopSelect;

	[Token(Token = "0x4000909")]
	[FieldOffset(Offset = "0x50")]
	public UnityCanvasPointerEvent StartPoint;

	[Token(Token = "0x400090A")]
	[FieldOffset(Offset = "0x58")]
	public UnityCanvasPointerEvent StopPoint;

	[Token(Token = "0x400090B")]
	[FieldOffset(Offset = "0x60")]
	public GameObject _currTarget;

	[Token(Token = "0x400090D")]
	[FieldOffset(Offset = "0x94")]
	private bool hover;

	[Token(Token = "0x400090E")]
	[FieldOffset(Offset = "0x98")]
	private AutoInputModule inputModule;

	[Token(Token = "0x400090F")]
	[FieldOffset(Offset = "0xA0")]
	private float lineSegements;

	[Token(Token = "0x4000910")]
	[FieldOffset(Offset = "0x0")]
	private static Camera cam;

	[Token(Token = "0x4000911")]
	[FieldOffset(Offset = "0xA4")]
	private int pointerIndex;

	[Token(Token = "0x170000CE")]
	public GameObject currTarget
	{
		[Token(Token = "0x600082C")]
		[Address(RVA = "0x1E00A7C", Offset = "0x1DFFA7C", VA = "0x1E00A7C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000CF")]
	public RaycastHit lastHit
	{
		[Token(Token = "0x600082D")]
		[Address(RVA = "0x1E00A84", Offset = "0x1DFFA84", VA = "0x1E00A84")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x600082E")]
		[Address(RVA = "0x1E00A9C", Offset = "0x1DFFA9C", VA = "0x1E00A9C")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x170000D0")]
	public static Camera UICamera
	{
		[Token(Token = "0x600082F")]
		[Address(RVA = "0x1E00ABC", Offset = "0x1DFFABC", VA = "0x1E00ABC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000830")]
	[Address(RVA = "0x1E00DCC", Offset = "0x1DFFDCC", VA = "0x1E00DCC")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000831")]
	[Address(RVA = "0x1E00EDC", Offset = "0x1DFFEDC", VA = "0x1E00EDC")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000832")]
	[Address(RVA = "0x1E00F64", Offset = "0x1DFFF64", VA = "0x1E00F64")]
	public void SetIndex(int index)
	{
	}

	[Token(Token = "0x6000833")]
	[Address(RVA = "0x1DFEA2C", Offset = "0x1DFDA2C", VA = "0x1DFEA2C")]
	internal void Preprocess()
	{
	}

	[Token(Token = "0x6000834")]
	[Address(RVA = "0x1E00F6C", Offset = "0x1DFFF6C", VA = "0x1E00F6C")]
	public void Press()
	{
	}

	[Token(Token = "0x6000835")]
	[Address(RVA = "0x1E01188", Offset = "0x1E00188", VA = "0x1E01188")]
	public void Release()
	{
	}

	[Token(Token = "0x6000836")]
	[Address(RVA = "0x1E01388", Offset = "0x1E00388", VA = "0x1E01388")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000837")]
	[Address(RVA = "0x1E01618", Offset = "0x1E00618", VA = "0x1E01618")]
	private void Update()
	{
	}

	[Token(Token = "0x6000838")]
	[Address(RVA = "0x1E0161C", Offset = "0x1E0061C", VA = "0x1E0161C")]
	private void UpdateLine()
	{
	}

	[Token(Token = "0x6000839")]
	[Address(RVA = "0x1E01E00", Offset = "0x1E00E00", VA = "0x1E01E00")]
	private RaycastHit CreateRaycast(float dist)
	{
		return default;
	}

	[Token(Token = "0x600083A")]
	[Address(RVA = "0x1E00E98", Offset = "0x1DFFE98", VA = "0x1E00E98")]
	private void ShowRay(bool show)
	{
	}

	[Token(Token = "0x600083B")]
	[Address(RVA = "0x1E01FD0", Offset = "0x1E00FD0", VA = "0x1E01FD0")]
	public HandCanvasPointer()
	{
	}
}
