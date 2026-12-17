using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.XR;

[Token(Token = "0x200006C")]
public class XRHandOffset : MonoBehaviour
{
	[Token(Token = "0x40002B6")]
	[FieldOffset(Offset = "0x20")]
	[Tooltip("DO NOT CHANGE THIS UNLESS YOU ARE REDOING THE RELATIVE POSITIONS. This is the device that you are using to setup the innital proper orientation of the hand, all offsets are relative to this device")]
	public string defaultDevice;

	[Token(Token = "0x40002B7")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	public Transform[] rightOffsets;

	[Token(Token = "0x40002B8")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	public Transform[] leftOffsets;

	[Token(Token = "0x40002B9")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	public DeviceData[] devices;

	[Token(Token = "0x40002BA")]
	[FieldOffset(Offset = "0x40")]
	private bool offsetDone;

	[Token(Token = "0x40002BB")]
	[FieldOffset(Offset = "0x41")]
	private bool hasProvider;

	[Token(Token = "0x600028F")]
	[Address(RVA = "0x1D9ED38", Offset = "0x1D9DD38", VA = "0x1D9ED38")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000290")]
	[Address(RVA = "0x1D9F25C", Offset = "0x1D9E25C", VA = "0x1D9F25C")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000291")]
	[Address(RVA = "0x1D9EA0C", Offset = "0x1D9DA0C", VA = "0x1D9EA0C")]
	internal void AdjustPositions(XRHandOffset otherOffset)
	{
	}

	[Token(Token = "0x6000292")]
	[Address(RVA = "0x1D9EF18", Offset = "0x1D9DF18", VA = "0x1D9EF18")]
	private void DeviceConnected(InputDevice inputDevice)
	{
	}

	[Token(Token = "0x6000293")]
	[Address(RVA = "0x1D9F530", Offset = "0x1D9E530", VA = "0x1D9F530")]
	private Vector3 GetPositionOffset(string from, string to)
	{
		return default;
	}

	[Token(Token = "0x6000294")]
	[Address(RVA = "0x1D9F6F4", Offset = "0x1D9E6F4", VA = "0x1D9F6F4")]
	private Vector3 GetRotationOffset(string from, string to)
	{
		return default;
	}

	[Token(Token = "0x6000295")]
	[Address(RVA = "0x1D9F2E8", Offset = "0x1D9E2E8", VA = "0x1D9F2E8")]
	protected Vector3 GetDefaultPositionOffset()
	{
		return default;
	}

	[Token(Token = "0x6000296")]
	[Address(RVA = "0x1D9F40C", Offset = "0x1D9E40C", VA = "0x1D9F40C")]
	protected Vector3 GetDefaultRotationOffset()
	{
		return default;
	}

	[Token(Token = "0x6000297")]
	[Address(RVA = "0x1D9F8B8", Offset = "0x1D9E8B8", VA = "0x1D9F8B8")]
	public XRHandOffset()
	{
	}
}
