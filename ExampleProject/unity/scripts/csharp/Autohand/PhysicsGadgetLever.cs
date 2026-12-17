using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace Autohand;

[Token(Token = "0x20000DA")]
public class PhysicsGadgetLever : PhysicsGadgetHingeAngleReader
{
	[Token(Token = "0x4000573")]
	[FieldOffset(Offset = "0x54")]
	[Tooltip("The percentage (0-1) from the required value needed to call the event, if threshold is 0.1 OnMax will be called at 0.9, OnMin at -0.9, and OnMiddle at -0.1 or 0.1")]
	[Min(0.01f)]
	public float threshold;

	[Token(Token = "0x4000574")]
	[FieldOffset(Offset = "0x58")]
	[Min(0f)]
	public int stepCount;

	[Token(Token = "0x4000575")]
	[FieldOffset(Offset = "0x5C")]
	public int startStep;

	[Token(Token = "0x4000576")]
	[FieldOffset(Offset = "0x60")]
	private int prevStepCount;

	[Token(Token = "0x4000577")]
	[FieldOffset(Offset = "0x68")]
	public UnityEvent OnMax;

	[Token(Token = "0x4000578")]
	[FieldOffset(Offset = "0x70")]
	public UnityEvent OnMid;

	[Token(Token = "0x4000579")]
	[FieldOffset(Offset = "0x78")]
	public UnityEvent OnMin;

	[Token(Token = "0x400057A")]
	[FieldOffset(Offset = "0x80")]
	public StepEvent[] stepEvents;

	[Token(Token = "0x400057B")]
	[FieldOffset(Offset = "0x88")]
	private bool min;

	[Token(Token = "0x400057C")]
	[FieldOffset(Offset = "0x89")]
	private bool max;

	[Token(Token = "0x400057D")]
	[FieldOffset(Offset = "0x8A")]
	private bool mid;

	[Token(Token = "0x400057E")]
	[FieldOffset(Offset = "0x8C")]
	private int currStep;

	[Token(Token = "0x400057F")]
	[FieldOffset(Offset = "0x90")]
	private int prevStep;

	[Token(Token = "0x4000580")]
	[FieldOffset(Offset = "0x94")]
	private float minimum;

	[Token(Token = "0x4000581")]
	[FieldOffset(Offset = "0x98")]
	private float maximum;

	[Token(Token = "0x4000582")]
	[FieldOffset(Offset = "0xA0")]
	private float[] stepMarkers;

	[Token(Token = "0x60004A6")]
	[Address(RVA = "0x1DC01E8", Offset = "0x1DBF1E8", VA = "0x1DC01E8")]
	protected void FixedUpdate()
	{
	}

	[Token(Token = "0x60004A7")]
	[Address(RVA = "0x1DC0370", Offset = "0x1DBF370", VA = "0x1DC0370", Slot = "4")]
	protected override void Start()
	{
	}

	[Token(Token = "0x60004A8")]
	[Address(RVA = "0x1DC0698", Offset = "0x1DBF698", VA = "0x1DC0698")]
	private void Update()
	{
	}

	[Token(Token = "0x60004A9")]
	[Address(RVA = "0x1DC069C", Offset = "0x1DBF69C", VA = "0x1DC069C")]
	private void AdjustStep()
	{
	}

	[Token(Token = "0x60004AA")]
	[Address(RVA = "0x1DC03AC", Offset = "0x1DBF3AC", VA = "0x1DC03AC")]
	private bool FindSteps()
	{
		return default;
	}

	[Token(Token = "0x60004AB")]
	[Address(RVA = "0x1DC051C", Offset = "0x1DBF51C", VA = "0x1DC051C")]
	public void SetSpring(int step)
	{
	}

	[Token(Token = "0x60004AC")]
	[Address(RVA = "0x1DC07A8", Offset = "0x1DBF7A8", VA = "0x1DC07A8")]
	public void SetSpring(float stepRotation)
	{
	}

	[Token(Token = "0x60004AD")]
	[Address(RVA = "0x1DC06D0", Offset = "0x1DBF6D0", VA = "0x1DC06D0")]
	private float FindCurrentStep()
	{
		return default;
	}

	[Token(Token = "0x60004AE")]
	[Address(RVA = "0x1DC07E8", Offset = "0x1DBF7E8", VA = "0x1DC07E8")]
	private float GetStep()
	{
		return default;
	}

	[Token(Token = "0x60004AF")]
	[Address(RVA = "0x1DC080C", Offset = "0x1DBF80C", VA = "0x1DC080C")]
	private float GetRange()
	{
		return default;
	}

	[Token(Token = "0x60004B0")]
	[Address(RVA = "0x1DC0828", Offset = "0x1DBF828", VA = "0x1DC0828")]
	private float GetMinimumStep(int index)
	{
		return default;
	}

	[Token(Token = "0x60004B1")]
	[Address(RVA = "0x1DC0884", Offset = "0x1DBF884", VA = "0x1DC0884")]
	private float GetMaximumStep(int index)
	{
		return default;
	}

	[Token(Token = "0x60004B2")]
	[Address(RVA = "0x1DC0308", Offset = "0x1DBF308", VA = "0x1DC0308")]
	private void Max()
	{
	}

	[Token(Token = "0x60004B3")]
	[Address(RVA = "0x1DC034C", Offset = "0x1DBF34C", VA = "0x1DC034C")]
	private void Mid()
	{
	}

	[Token(Token = "0x60004B4")]
	[Address(RVA = "0x1DC0328", Offset = "0x1DBF328", VA = "0x1DC0328")]
	private void Min()
	{
	}

	[Token(Token = "0x60004B5")]
	[Address(RVA = "0x1DC08E0", Offset = "0x1DBF8E0", VA = "0x1DC08E0")]
	private void Step()
	{
	}

	[Token(Token = "0x60004B6")]
	[Address(RVA = "0x1DC09BC", Offset = "0x1DBF9BC", VA = "0x1DC09BC")]
	public PhysicsGadgetLever()
	{
	}
}
