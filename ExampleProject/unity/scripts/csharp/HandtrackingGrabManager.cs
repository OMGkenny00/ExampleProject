using System.Collections.Generic;
using Autohand;
using Autohand.Demo;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000040")]
public class HandtrackingGrabManager : MonoBehaviour
{
	[Token(Token = "0x4000173")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private OVRAutoHandTracker[] hands;

	[Token(Token = "0x4000174")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Grabbable otimpo;

	[Token(Token = "0x4000175")]
	[FieldOffset(Offset = "0x30")]
	private List<FingerBend[]> conditions;

	[Token(Token = "0x4000176")]
	[FieldOffset(Offset = "0x38")]
	private bool grabEnabled;

	[Token(Token = "0x4000177")]
	[FieldOffset(Offset = "0x40")]
	private Dictionary<Hand, Collider[]> handColDic;

	[Token(Token = "0x4000178")]
	[FieldOffset(Offset = "0x48")]
	public CharacterRoot[] characterPrefabs;

	[Token(Token = "0x4000179")]
	[FieldOffset(Offset = "0x0")]
	private static HandtrackingGrabManager instance;

	[Token(Token = "0x1700003C")]
	public static HandtrackingGrabManager Instance
	{
		[Token(Token = "0x600015C")]
		[Address(RVA = "0x1D9120C", Offset = "0x1D9020C", VA = "0x1D9120C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600015D")]
	[Address(RVA = "0x1D913EC", Offset = "0x1D903EC", VA = "0x1D913EC")]
	private void Start()
	{
	}

	[Token(Token = "0x600015E")]
	[Address(RVA = "0x1D914D8", Offset = "0x1D904D8", VA = "0x1D914D8")]
	private void InitHandColDic()
	{
	}

	[Token(Token = "0x600015F")]
	[Address(RVA = "0x1D91714", Offset = "0x1D90714", VA = "0x1D91714")]
	private void GetChildColliders(Transform parent, List<Collider> cols)
	{
	}

	[Token(Token = "0x6000160")]
	[Address(RVA = "0x1D91ADC", Offset = "0x1D90ADC", VA = "0x1D91ADC")]
	public void DisableGrab()
	{
	}

	[Token(Token = "0x6000161")]
	[Address(RVA = "0x1D91B88", Offset = "0x1D90B88", VA = "0x1D91B88")]
	public void EnableGrab()
	{
	}

	[Token(Token = "0x6000162")]
	[Address(RVA = "0x1D91C3C", Offset = "0x1D90C3C", VA = "0x1D91C3C")]
	public void DisableTinGrab()
	{
	}

	[Token(Token = "0x6000163")]
	[Address(RVA = "0x1D91C5C", Offset = "0x1D90C5C", VA = "0x1D91C5C")]
	public void EnableTinGrab()
	{
	}

	[Token(Token = "0x6000164")]
	[Address(RVA = "0x1D91C7C", Offset = "0x1D90C7C", VA = "0x1D91C7C")]
	public void SwitchGrab()
	{
	}

	[Token(Token = "0x6000165")]
	[Address(RVA = "0x1D91C94", Offset = "0x1D90C94", VA = "0x1D91C94")]
	internal void SwitchHandColliders(Hand hand, bool on)
	{
	}

	[Token(Token = "0x6000166")]
	[Address(RVA = "0x1D91D4C", Offset = "0x1D90D4C", VA = "0x1D91D4C")]
	public HandtrackingGrabManager()
	{
	}
}
