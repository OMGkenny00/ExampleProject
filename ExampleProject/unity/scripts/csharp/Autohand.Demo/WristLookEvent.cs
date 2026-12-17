using Il2CppDummyDll;
using UnityEngine;

namespace Autohand.Demo;

[Token(Token = "0x200018F")]
public class WristLookEvent : MonoBehaviour
{
	[Token(Token = "0x4000AA8")]
	[FieldOffset(Offset = "0x20")]
	public Hand hand;

	[Token(Token = "0x4000AA9")]
	[FieldOffset(Offset = "0x28")]
	public Camera head;

	[Token(Token = "0x4000AAA")]
	[FieldOffset(Offset = "0x30")]
	[Tooltip("The minimum head->wrist distance required to activate")]
	public float maxDistance;

	[Token(Token = "0x4000AAB")]
	[FieldOffset(Offset = "0x34")]
	[Tooltip("The angle precisness required to activate; 0 is any angle, 1 is exactly pointed at the face")]
	[Range(0f, 1f)]
	public float anglePreciseness;

	[Token(Token = "0x4000AAC")]
	[FieldOffset(Offset = "0x38")]
	public bool disableWhileHolding;

	[Token(Token = "0x4000AAD")]
	[FieldOffset(Offset = "0x40")]
	[Header("Events")]
	public UnityHandEvent OnShow;

	[Token(Token = "0x4000AAE")]
	[FieldOffset(Offset = "0x48")]
	public UnityHandEvent OnHide;

	[Token(Token = "0x4000AAF")]
	[FieldOffset(Offset = "0x50")]
	private bool showing;

	[Token(Token = "0x6000966")]
	[Address(RVA = "0x1E12284", Offset = "0x1E11284", VA = "0x1E12284")]
	private void Update()
	{
	}

	[Token(Token = "0x6000967")]
	[Address(RVA = "0x1E125A4", Offset = "0x1E115A4", VA = "0x1E125A4")]
	public WristLookEvent()
	{
	}
}
