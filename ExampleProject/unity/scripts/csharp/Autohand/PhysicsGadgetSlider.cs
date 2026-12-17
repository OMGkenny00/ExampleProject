using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace Autohand;

[Token(Token = "0x20000DB")]
public class PhysicsGadgetSlider : PhysicsGadgetConfigurableLimitReader
{
	[Token(Token = "0x4000583")]
	[FieldOffset(Offset = "0x4C")]
	[Tooltip("The percentage (0-1) from the required value needed to call the event, if threshold is 0.1 OnMax will be called at 0.9, OnMin at -0.9, and OnMiddle at -0.1 or 0.1")]
	[Min(0.01f)]
	public float threshold;

	[Token(Token = "0x4000584")]
	[FieldOffset(Offset = "0x50")]
	[Min(0f)]
	public int stepCount;

	[Token(Token = "0x4000585")]
	[FieldOffset(Offset = "0x54")]
	public int startStep;

	[Token(Token = "0x4000586")]
	[FieldOffset(Offset = "0x58")]
	private int prevStepCount;

	[Token(Token = "0x4000587")]
	[FieldOffset(Offset = "0x60")]
	public UnityEvent OnMax;

	[Token(Token = "0x4000588")]
	[FieldOffset(Offset = "0x68")]
	public UnityEvent OnMid;

	[Token(Token = "0x4000589")]
	[FieldOffset(Offset = "0x70")]
	public UnityEvent OnMin;

	[Token(Token = "0x400058A")]
	[FieldOffset(Offset = "0x78")]
	public StepEvent[] stepEvents;

	[Token(Token = "0x400058B")]
	[FieldOffset(Offset = "0x80")]
	private bool min;

	[Token(Token = "0x400058C")]
	[FieldOffset(Offset = "0x81")]
	private bool max;

	[Token(Token = "0x400058D")]
	[FieldOffset(Offset = "0x82")]
	private bool mid;

	[Token(Token = "0x400058E")]
	[FieldOffset(Offset = "0x84")]
	private int currStep;

	[Token(Token = "0x400058F")]
	[FieldOffset(Offset = "0x88")]
	private int prevStep;

	[Token(Token = "0x4000590")]
	[FieldOffset(Offset = "0x8C")]
	private float minimum;

	[Token(Token = "0x4000591")]
	[FieldOffset(Offset = "0x90")]
	private float maximum;

	[Token(Token = "0x4000592")]
	[FieldOffset(Offset = "0x98")]
	private float[] stepMarkers;

	[Token(Token = "0x60004B7")]
	[Address(RVA = "0x1DC09EC", Offset = "0x1DBF9EC", VA = "0x1DC09EC")]
	protected void FixedUpdate()
	{
	}

	[Token(Token = "0x60004B8")]
	[Address(RVA = "0x1DC0B74", Offset = "0x1DBFB74", VA = "0x1DC0B74", Slot = "4")]
	protected override void Start()
	{
	}

	[Token(Token = "0x60004B9")]
	[Address(RVA = "0x1DC0E30", Offset = "0x1DBFE30", VA = "0x1DC0E30")]
	private void Update()
	{
	}

	[Token(Token = "0x60004BA")]
	[Address(RVA = "0x1DC0E34", Offset = "0x1DBFE34", VA = "0x1DC0E34")]
	private void AdjustStep()
	{
	}

	[Token(Token = "0x60004BB")]
	[Address(RVA = "0x1DC0BB0", Offset = "0x1DBFBB0", VA = "0x1DC0BB0")]
	private bool FindSteps()
	{
		return default;
	}

	[Token(Token = "0x60004BC")]
	[Address(RVA = "0x1DC0CF8", Offset = "0x1DBFCF8", VA = "0x1DC0CF8")]
	public void SetSpring(int step)
	{
	}

	[Token(Token = "0x60004BD")]
	[Address(RVA = "0x1DC0F38", Offset = "0x1DBFF38", VA = "0x1DC0F38")]
	public void SetSpring(float stepRotation)
	{
	}

	[Token(Token = "0x60004BE")]
	[Address(RVA = "0x1DC0E68", Offset = "0x1DBFE68", VA = "0x1DC0E68")]
	private float FindCurrentStep()
	{
		return default;
	}

	[Token(Token = "0x60004BF")]
	[Address(RVA = "0x1DC0FCC", Offset = "0x1DBFFCC", VA = "0x1DC0FCC")]
	private float GetStep()
	{
		return default;
	}

	[Token(Token = "0x60004C0")]
	[Address(RVA = "0x1DC0FF0", Offset = "0x1DBFFF0", VA = "0x1DC0FF0")]
	private float GetScalar()
	{
		return default;
	}

	[Token(Token = "0x60004C1")]
	[Address(RVA = "0x1DC1004", Offset = "0x1DC0004", VA = "0x1DC1004")]
	private float GetMinimumStep(int index)
	{
		return default;
	}

	[Token(Token = "0x60004C2")]
	[Address(RVA = "0x1DC1060", Offset = "0x1DC0060", VA = "0x1DC1060")]
	private float GetMaximumStep(int index)
	{
		return default;
	}

	[Token(Token = "0x60004C3")]
	[Address(RVA = "0x1DC0B0C", Offset = "0x1DBFB0C", VA = "0x1DC0B0C")]
	private void Max()
	{
	}

	[Token(Token = "0x60004C4")]
	[Address(RVA = "0x1DC0B50", Offset = "0x1DBFB50", VA = "0x1DC0B50")]
	private void Mid()
	{
	}

	[Token(Token = "0x60004C5")]
	[Address(RVA = "0x1DC0B2C", Offset = "0x1DBFB2C", VA = "0x1DC0B2C")]
	private void Min()
	{
	}

	[Token(Token = "0x60004C6")]
	[Address(RVA = "0x1DC10BC", Offset = "0x1DC00BC", VA = "0x1DC10BC")]
	private void Step()
	{
	}

	[Token(Token = "0x60004C7")]
	[Address(RVA = "0x1DC1198", Offset = "0x1DC0198", VA = "0x1DC1198")]
	public PhysicsGadgetSlider()
	{
	}
}
