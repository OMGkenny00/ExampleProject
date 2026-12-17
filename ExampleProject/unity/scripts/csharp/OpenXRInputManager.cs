using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000042")]
public class OpenXRInputManager : MonoBehaviour
{
	[Token(Token = "0x400017A")]
	[FieldOffset(Offset = "0x20")]
	public CustomInputActions input;

	[Token(Token = "0x600017A")]
	[Address(RVA = "0x1D92590", Offset = "0x1D91590", VA = "0x1D92590")]
	private void Awake()
	{
	}

	[Token(Token = "0x600017B")]
	[Address(RVA = "0x1D92608", Offset = "0x1D91608", VA = "0x1D92608", Slot = "4")]
	public virtual bool APressed()
	{
		return default;
	}

	[Token(Token = "0x600017C")]
	[Address(RVA = "0x1D92648", Offset = "0x1D91648", VA = "0x1D92648", Slot = "5")]
	public virtual bool APressing()
	{
		return default;
	}

	[Token(Token = "0x600017D")]
	[Address(RVA = "0x1D92700", Offset = "0x1D91700", VA = "0x1D92700", Slot = "6")]
	public virtual bool BPressed()
	{
		return default;
	}

	[Token(Token = "0x600017E")]
	[Address(RVA = "0x1D92740", Offset = "0x1D91740", VA = "0x1D92740", Slot = "7")]
	public virtual bool BPressing()
	{
		return default;
	}

	[Token(Token = "0x600017F")]
	[Address(RVA = "0x1D91EB8", Offset = "0x1D90EB8", VA = "0x1D91EB8", Slot = "8")]
	public virtual bool XPressed()
	{
		return default;
	}

	[Token(Token = "0x6000180")]
	[Address(RVA = "0x1D91EFC", Offset = "0x1D90EFC", VA = "0x1D91EFC", Slot = "9")]
	public virtual bool YPressing()
	{
		return default;
	}

	[Token(Token = "0x6000181")]
	[Address(RVA = "0x1D927F8", Offset = "0x1D917F8", VA = "0x1D927F8", Slot = "10")]
	public virtual bool YPressed()
	{
		return default;
	}

	[Token(Token = "0x6000182")]
	[Address(RVA = "0x1D92838", Offset = "0x1D91838", VA = "0x1D92838", Slot = "11")]
	public virtual bool YReleased()
	{
		return default;
	}

	[Token(Token = "0x6000183")]
	[Address(RVA = "0x1D92950", Offset = "0x1D91950", VA = "0x1D92950", Slot = "12")]
	public virtual Vector2 StickL()
	{
		return default;
	}

	[Token(Token = "0x6000184")]
	[Address(RVA = "0x1D929C0", Offset = "0x1D919C0", VA = "0x1D929C0", Slot = "13")]
	public virtual Vector2 TrackpadL()
	{
		return default;
	}

	[Token(Token = "0x6000185")]
	[Address(RVA = "0x1D92A30", Offset = "0x1D91A30", VA = "0x1D92A30", Slot = "14")]
	public virtual Vector2 StickR()
	{
		return default;
	}

	[Token(Token = "0x6000186")]
	[Address(RVA = "0x1D92AA0", Offset = "0x1D91AA0", VA = "0x1D92AA0", Slot = "15")]
	public virtual Vector2 TrackpadR()
	{
		return default;
	}

	[Token(Token = "0x6000187")]
	[Address(RVA = "0x1D92B10", Offset = "0x1D91B10", VA = "0x1D92B10", Slot = "16")]
	public virtual bool StickClickedL()
	{
		return default;
	}

	[Token(Token = "0x6000188")]
	[Address(RVA = "0x1D92B50", Offset = "0x1D91B50", VA = "0x1D92B50", Slot = "17")]
	public virtual bool StickClickedR()
	{
		return default;
	}

	[Token(Token = "0x6000189")]
	[Address(RVA = "0x1D92B90", Offset = "0x1D91B90", VA = "0x1D92B90", Slot = "18")]
	public virtual bool TriggerPressed()
	{
		return default;
	}

	[Token(Token = "0x600018A")]
	[Address(RVA = "0x1D92C14", Offset = "0x1D91C14", VA = "0x1D92C14", Slot = "19")]
	public virtual bool TriggerUnpressed()
	{
		return default;
	}

	[Token(Token = "0x600018B")]
	[Address(RVA = "0x1D92C98", Offset = "0x1D91C98", VA = "0x1D92C98", Slot = "20")]
	public virtual bool TriggerPressing()
	{
		return default;
	}

	[Token(Token = "0x600018C")]
	[Address(RVA = "0x1D92D1C", Offset = "0x1D91D1C", VA = "0x1D92D1C", Slot = "21")]
	public virtual bool MenuPressed()
	{
		return default;
	}

	[Token(Token = "0x600018D")]
	[Address(RVA = "0x1D92D5C", Offset = "0x1D91D5C", VA = "0x1D92D5C", Slot = "22")]
	public virtual void VibrationStart(bool left)
	{
	}

	[Token(Token = "0x600018E")]
	[Address(RVA = "0x1D92D60", Offset = "0x1D91D60", VA = "0x1D92D60", Slot = "23")]
	public virtual void VibrationEnd()
	{
	}

	[Token(Token = "0x600018F")]
	[Address(RVA = "0x1D92D64", Offset = "0x1D91D64", VA = "0x1D92D64", Slot = "24")]
	public virtual bool IsHandTracking()
	{
		return default;
	}

	[Token(Token = "0x6000190")]
	[Address(RVA = "0x1D92D6C", Offset = "0x1D91D6C", VA = "0x1D92D6C", Slot = "25")]
	public virtual void FoveatedRendering()
	{
	}

	[Token(Token = "0x6000191")]
	[Address(RVA = "0x1D92588", Offset = "0x1D91588", VA = "0x1D92588")]
	public OpenXRInputManager()
	{
	}
}
