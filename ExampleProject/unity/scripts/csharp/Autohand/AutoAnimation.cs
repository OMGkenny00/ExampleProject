using Il2CppDummyDll;
using NaughtyAttributes;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000C5")]
public class AutoAnimation : MonoBehaviour
{
	[Token(Token = "0x4000498")]
	[FieldOffset(Offset = "0x20")]
	[Tooltip("This each transform that will be animated")]
	public AnimationCurve animationCurve;

	[Token(Token = "0x4000499")]
	[FieldOffset(Offset = "0x28")]
	public bool recordChildTransforms;

	[Token(Token = "0x400049A")]
	[FieldOffset(Offset = "0x29")]
	public bool setPositions;

	[Token(Token = "0x400049B")]
	[FieldOffset(Offset = "0x2A")]
	public bool setRotations;

	[Token(Token = "0x400049C")]
	[FieldOffset(Offset = "0x2B")]
	public bool setScale;

	[Token(Token = "0x400049D")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[HideInInspector]
	private Transform[] transformReferences;

	[Token(Token = "0x400049E")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[HideInInspector]
	private Vector3[] maxValuePositions;

	[Token(Token = "0x400049F")]
	[FieldOffset(Offset = "0x40")]
	[HideInInspector]
	[SerializeField]
	private Quaternion[] maxValueRotations;

	[Token(Token = "0x40004A0")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[HideInInspector]
	private Vector3[] maxValueScales;

	[Token(Token = "0x40004A1")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[HideInInspector]
	private Vector3[] minValuePositions;

	[Token(Token = "0x40004A2")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	[HideInInspector]
	private Quaternion[] minValueRotations;

	[Token(Token = "0x40004A3")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	[HideInInspector]
	private Vector3[] minValueScales;

	[Token(Token = "0x40004A4")]
	[FieldOffset(Offset = "0x68")]
	private Transform transformRoot;

	[Token(Token = "0x40004A5")]
	[FieldOffset(Offset = "0x70")]
	[Range(0f, 1f)]
	public float setTestValue;

	[Token(Token = "0x600043E")]
	[Address(RVA = "0x1DB729C", Offset = "0x1DB629C", VA = "0x1DB729C")]
	public void SetAnimation(float point)
	{
	}

	[Token(Token = "0x600043F")]
	[Address(RVA = "0x1DB7594", Offset = "0x1DB6594", VA = "0x1DB7594")]
	internal Vector3 GetTransformPositionAtPoint(int index, float point)
	{
		return default;
	}

	[Token(Token = "0x6000440")]
	[Address(RVA = "0x1DB7644", Offset = "0x1DB6644", VA = "0x1DB7644")]
	internal int GetTransformIndex(Transform transform)
	{
		return default;
	}

	[Token(Token = "0x6000441")]
	[Address(RVA = "0x1DB76BC", Offset = "0x1DB66BC", VA = "0x1DB76BC")]
	[ContextMenu("Save Start")]
	[Button("Save Start", EButtonEnableMode.Always)]
	public void SaveAnimationStart()
	{
	}

	[Token(Token = "0x6000442")]
	[Address(RVA = "0x1DB791C", Offset = "0x1DB691C", VA = "0x1DB791C")]
	[ContextMenu("Save End")]
	[Button("Save End", EButtonEnableMode.Always)]
	public void SaveAnimationEnd()
	{
	}

	[Token(Token = "0x6000443")]
	[Address(RVA = "0x1DB7994", Offset = "0x1DB6994", VA = "0x1DB7994")]
	[Button("Set", EButtonEnableMode.Always)]
	public void SetAnimation()
	{
	}

	[Token(Token = "0x6000444")]
	[Address(RVA = "0x1DB7734", Offset = "0x1DB6734", VA = "0x1DB7734")]
	public void SaveAnimation(AnimationPoint animationPoint)
	{
	}

	[Token(Token = "0x6000445")]
	[Address(RVA = "0x1DB7B68", Offset = "0x1DB6B68", VA = "0x1DB7B68")]
	public AutoAnimation()
	{
	}
}
