using System;
using Autohand;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000013")]
public class OtimpoManager : MonoBehaviour
{
	[Token(Token = "0x400008B")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private int defaultLayer;

	[Token(Token = "0x400008C")]
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	private int avoidCharacterLayer;

	[Token(Token = "0x400008D")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Material defaultMaterial;

	[Token(Token = "0x400008E")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Material zTestMaterial;

	[Token(Token = "0x400008F")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private SkinnedMeshRenderer mesh;

	[NonSerialized]
	[Token(Token = "0x4000090")]
	[FieldOffset(Offset = "0x40")]
	public bool inserting;

	[Token(Token = "0x4000091")]
	[FieldOffset(Offset = "0x48")]
	private OtimpoAutoEjaculation ejaculator;

	[Token(Token = "0x4000092")]
	[FieldOffset(Offset = "0x50")]
	private Hand grabbingHand;

	[Token(Token = "0x4000093")]
	[FieldOffset(Offset = "0x58")]
	private int invalidFrames;

	[Token(Token = "0x4000094")]
	[FieldOffset(Offset = "0x60")]
	private Transform insertingTransform;

	[Token(Token = "0x4000095")]
	[FieldOffset(Offset = "0x68")]
	private InsertTargetBase insertingTarget;

	[Token(Token = "0x4000096")]
	[FieldOffset(Offset = "0x70")]
	private CharacterManager insertingCharaMgr;

	[Token(Token = "0x4000097")]
	[FieldOffset(Offset = "0x78")]
	internal ReactionManager targetReaction;

	[Token(Token = "0x4000098")]
	[FieldOffset(Offset = "0x80")]
	private float pistonLength;

	[Token(Token = "0x4000099")]
	[FieldOffset(Offset = "0x88")]
	private readonly string danmenTriggerName;

	[Token(Token = "0x400009A")]
	[FieldOffset(Offset = "0x90")]
	private readonly string lipTrigger;

	[Token(Token = "0x400009B")]
	[FieldOffset(Offset = "0x98")]
	private float insertDepth;

	[Token(Token = "0x400009C")]
	[FieldOffset(Offset = "0x9C")]
	public bool autoPiston;

	[NonSerialized]
	[Token(Token = "0x400009D")]
	[FieldOffset(Offset = "0xA0")]
	public float autoPistonSpeed;

	[Token(Token = "0x400009E")]
	[FieldOffset(Offset = "0xA4")]
	private float autoPistonRadian;

	[Token(Token = "0x400009F")]
	[FieldOffset(Offset = "0xA8")]
	private bool isInsertRangeLong;

	[Token(Token = "0x40000A0")]
	[FieldOffset(Offset = "0xB0")]
	private AudioSource audioSource;

	[Token(Token = "0x40000A1")]
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	private AudioClip insertStart;

	[Token(Token = "0x40000A2")]
	[FieldOffset(Offset = "0xC0")]
	[SerializeField]
	private AudioClip insertEnd;

	[Token(Token = "0x40000A3")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private AudioClip ejaculation;

	[Token(Token = "0x40000A4")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private AudioClip[] insertingEffects;

	[Token(Token = "0x40000A5")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private GameObject explanationPanel;

	[Token(Token = "0x40000A6")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private Transform particleEmitters;

	[Token(Token = "0x40000A7")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private bool dbgEjaculate;

	[Token(Token = "0x600006F")]
	[Address(RVA = "0x1D8476C", Offset = "0x1D8376C", VA = "0x1D8476C")]
	private void Start()
	{
	}

	[Token(Token = "0x6000070")]
	[Address(RVA = "0x1D84824", Offset = "0x1D83824", VA = "0x1D84824")]
	private void Update()
	{
	}

	[Token(Token = "0x6000071")]
	[Address(RVA = "0x1D84A80", Offset = "0x1D83A80", VA = "0x1D84A80")]
	private void FixPosByCenter(Transform center)
	{
	}

	[Token(Token = "0x6000072")]
	[Address(RVA = "0x1D84178", Offset = "0x1D83178", VA = "0x1D84178")]
	internal bool IsInsertRangeLongThisFrame()
	{
		return default;
	}

	[Token(Token = "0x6000073")]
	[Address(RVA = "0x1D8500C", Offset = "0x1D8400C", VA = "0x1D8500C")]
	private void OnTriggerEnter(Collider other)
	{
	}

	[Token(Token = "0x6000074")]
	[Address(RVA = "0x1D852CC", Offset = "0x1D842CC", VA = "0x1D852CC")]
	internal void OnTriggerExit(Collider other)
	{
	}

	[Token(Token = "0x6000075")]
	[Address(RVA = "0x1D854D0", Offset = "0x1D844D0", VA = "0x1D854D0")]
	private void OnTriggerStay(Collider other)
	{
	}

	[Token(Token = "0x6000076")]
	[Address(RVA = "0x1D8382C", Offset = "0x1D8282C", VA = "0x1D8382C")]
	internal void ChangeMaterial(bool zMaterial)
	{
	}

	[Token(Token = "0x6000077")]
	[Address(RVA = "0x1D8426C", Offset = "0x1D8326C", VA = "0x1D8426C")]
	internal void Ejaculate()
	{
	}

	[Token(Token = "0x6000078")]
	[Address(RVA = "0x1D85550", Offset = "0x1D84550", VA = "0x1D85550")]
	public void StartGrab(Hand hand, Grabbable _)
	{
	}

	[Token(Token = "0x6000079")]
	[Address(RVA = "0x1D85604", Offset = "0x1D84604", VA = "0x1D85604")]
	public void EndGrab()
	{
	}

	[Token(Token = "0x600007A")]
	[Address(RVA = "0x1D856AC", Offset = "0x1D846AC", VA = "0x1D856AC")]
	public void OnHighlight()
	{
	}

	[Token(Token = "0x600007B")]
	[Address(RVA = "0x1D856DC", Offset = "0x1D846DC", VA = "0x1D856DC")]
	public OtimpoManager()
	{
	}
}
