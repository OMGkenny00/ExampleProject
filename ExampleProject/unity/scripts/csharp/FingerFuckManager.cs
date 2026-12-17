using Autohand;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000055")]
public class FingerFuckManager : MonoBehaviour
{
	[Token(Token = "0x40001FE")]
	[FieldOffset(Offset = "0x20")]
	private bool grabbingLeft;

	[Token(Token = "0x40001FF")]
	[FieldOffset(Offset = "0x24")]
	private readonly float distanceLimit;

	[Token(Token = "0x4000200")]
	[FieldOffset(Offset = "0x28")]
	private Transform refPoint;

	[Token(Token = "0x4000201")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private AudioClip fuckStartAudio;

	[Token(Token = "0x4000202")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private AudioClip[] fuckingAudios;

	[Token(Token = "0x4000203")]
	[FieldOffset(Offset = "0x40")]
	private AudioSource audioSource;

	[Token(Token = "0x4000204")]
	[FieldOffset(Offset = "0x48")]
	private ReactionManager reaction;

	[Token(Token = "0x4000205")]
	[FieldOffset(Offset = "0x50")]
	private float checkMoveTime;

	[Token(Token = "0x4000206")]
	[FieldOffset(Offset = "0x54")]
	private Vector3 prevHandPos;

	[Token(Token = "0x4000207")]
	[FieldOffset(Offset = "0x60")]
	private int moveDeltaIndex;

	[Token(Token = "0x4000208")]
	[FieldOffset(Offset = "0x68")]
	private float[] moveDeltaDistList;

	[Token(Token = "0x4000209")]
	[FieldOffset(Offset = "0x70")]
	private float timeFromPrevMove;

	[Token(Token = "0x400020A")]
	[FieldOffset(Offset = "0x74")]
	private int moveDeltaTimeIndex;

	[Token(Token = "0x400020B")]
	[FieldOffset(Offset = "0x78")]
	private float[] moveDeltaTimeList;

	[Token(Token = "0x400020C")]
	[FieldOffset(Offset = "0x80")]
	private float moveAverageTime;

	[Token(Token = "0x400020D")]
	[FieldOffset(Offset = "0x84")]
	private int speedLevel;

	[Token(Token = "0x60001E3")]
	[Address(RVA = "0x1D97224", Offset = "0x1D96224", VA = "0x1D97224")]
	private void Start()
	{
	}

	[Token(Token = "0x60001E4")]
	[Address(RVA = "0x1D9734C", Offset = "0x1D9634C", VA = "0x1D9734C")]
	private void Update()
	{
	}

	[Token(Token = "0x60001E5")]
	[Address(RVA = "0x1D976B8", Offset = "0x1D966B8", VA = "0x1D976B8")]
	private void CheckMove(Vector3 actualHand)
	{
	}

	[Token(Token = "0x60001E6")]
	[Address(RVA = "0x1D97900", Offset = "0x1D96900", VA = "0x1D97900")]
	private AudioClip GetRand(AudioClip[] audios)
	{
		return null;
	}

	[Token(Token = "0x60001E7")]
	[Address(RVA = "0x1D9788C", Offset = "0x1D9688C", VA = "0x1D9788C")]
	private void UpdateDeltaTimeList()
	{
	}

	[Token(Token = "0x60001E8")]
	[Address(RVA = "0x1D97974", Offset = "0x1D96974", VA = "0x1D97974")]
	private void CulcSpeedLevel()
	{
	}

	[Token(Token = "0x60001E9")]
	[Address(RVA = "0x1D97A84", Offset = "0x1D96A84", VA = "0x1D97A84")]
	public void StartGrab(Hand hand, Grabbable _)
	{
	}

	[Token(Token = "0x60001EA")]
	[Address(RVA = "0x1D97C58", Offset = "0x1D96C58", VA = "0x1D97C58")]
	public void EndGrab()
	{
	}

	[Token(Token = "0x60001EB")]
	[Address(RVA = "0x1D97D60", Offset = "0x1D96D60", VA = "0x1D97D60")]
	public FingerFuckManager()
	{
	}
}
