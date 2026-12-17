using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Autohand;
using Il2CppDummyDll;
using RootMotion.Dynamics;
using RootMotion.FinalIK;
using UnityEngine;

[Token(Token = "0x2000052")]
public class CharacterManager : MonoBehaviour
{
	[Token(Token = "0x2000053")]
	[CompilerGenerated]
	private sealed class _003CSetPuppetVal_003Ed__37 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40001F9")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40001FA")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40001FB")]
		[FieldOffset(Offset = "0x20")]
		public CharacterManager _003C_003E4__this;

		[Token(Token = "0x40001FC")]
		[FieldOffset(Offset = "0x28")]
		public float pinWinght;

		[Token(Token = "0x40001FD")]
		[FieldOffset(Offset = "0x2C")]
		public float muscleWeight;

		[Token(Token = "0x17000043")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60001DE")]
			[Address(RVA = "0x1D970D4", Offset = "0x1D960D4", VA = "0x1D970D4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000044")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60001E0")]
			[Address(RVA = "0x1D97114", Offset = "0x1D96114", VA = "0x1D97114", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60001DB")]
		[Address(RVA = "0x1D9695C", Offset = "0x1D9595C", VA = "0x1D9695C")]
		[DebuggerHidden]
		public _003CSetPuppetVal_003Ed__37(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60001DC")]
		[Address(RVA = "0x1D97064", Offset = "0x1D96064", VA = "0x1D97064", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60001DD")]
		[Address(RVA = "0x1D97068", Offset = "0x1D96068", VA = "0x1D97068", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60001DF")]
		[Address(RVA = "0x1D970DC", Offset = "0x1D960DC", VA = "0x1D970DC", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x40001E0")]
	[FieldOffset(Offset = "0x20")]
	private bool initialized;

	[Token(Token = "0x40001E1")]
	[FieldOffset(Offset = "0x28")]
	internal LookAtIK laik;

	[Token(Token = "0x40001E2")]
	[FieldOffset(Offset = "0x30")]
	private PlayerManager player;

	[Token(Token = "0x40001E3")]
	[FieldOffset(Offset = "0x38")]
	private Animator anim;

	[Token(Token = "0x40001E4")]
	[FieldOffset(Offset = "0x40")]
	private ReactionManager reaction;

	[Token(Token = "0x40001E5")]
	[FieldOffset(Offset = "0x48")]
	private PuppetMaster puppet;

	[Token(Token = "0x40001E6")]
	[FieldOffset(Offset = "0x50")]
	private List<Grabbable> puppetGrabs;

	[Token(Token = "0x40001E7")]
	[FieldOffset(Offset = "0x58")]
	private Transform puppetHip;

	[Token(Token = "0x40001E8")]
	[FieldOffset(Offset = "0x60")]
	private Transform charaT;

	[Token(Token = "0x40001E9")]
	[FieldOffset(Offset = "0x68")]
	private float targetSize;

	[Token(Token = "0x40001EA")]
	[FieldOffset(Offset = "0x6C")]
	internal float actualSize;

	[Token(Token = "0x40001EB")]
	[FieldOffset(Offset = "0x70")]
	private Dictionary<Muscle, Vector3> initConnectedVec;

	[Token(Token = "0x40001EC")]
	[FieldOffset(Offset = "0x78")]
	private BreastSizeSetter breastSizeSetter;

	[Token(Token = "0x40001ED")]
	[FieldOffset(Offset = "0x80")]
	internal float breastSize;

	[Token(Token = "0x40001EE")]
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	private Transform[] sizeableObjs;

	[Token(Token = "0x40001EF")]
	[FieldOffset(Offset = "0x90")]
	private Vector3[] sizeableBaseSize;

	[Token(Token = "0x40001F0")]
	[FieldOffset(Offset = "0x98")]
	private CharacterClothInfo clothInfo;

	[Token(Token = "0x40001F1")]
	[FieldOffset(Offset = "0xA0")]
	internal bool autoPiston;

	[Token(Token = "0x40001F2")]
	[FieldOffset(Offset = "0xA4")]
	internal float autoPistonSpeed;

	[Token(Token = "0x40001F3")]
	[FieldOffset(Offset = "0xA8")]
	internal float orgasmLevel;

	[Token(Token = "0x40001F4")]
	[FieldOffset(Offset = "0xAC")]
	internal int characterMode;

	[Token(Token = "0x40001F5")]
	[FieldOffset(Offset = "0xB0")]
	private bool charaToPuppetFlg;

	[Token(Token = "0x40001F6")]
	[FieldOffset(Offset = "0xB4")]
	private int currentMotionIndex;

	[Token(Token = "0x40001F7")]
	[FieldOffset(Offset = "0xB8")]
	private GrabCharacter grabChara;

	[Token(Token = "0x40001F8")]
	[FieldOffset(Offset = "0xC0")]
	private AudioSource lipTop;

	[Token(Token = "0x60001C4")]
	[Address(RVA = "0x1D957C4", Offset = "0x1D947C4", VA = "0x1D957C4")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60001C5")]
	[Address(RVA = "0x1D95E04", Offset = "0x1D94E04", VA = "0x1D95E04")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60001C6")]
	[Address(RVA = "0x1D95ED8", Offset = "0x1D94ED8", VA = "0x1D95ED8")]
	private void Update()
	{
	}

	[Token(Token = "0x60001C7")]
	[Address(RVA = "0x1D96050", Offset = "0x1D95050", VA = "0x1D96050")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x60001C8")]
	[Address(RVA = "0x1D960AC", Offset = "0x1D950AC", VA = "0x1D960AC")]
	private void CharacterToPuppet()
	{
	}

	[Token(Token = "0x60001C9")]
	[Address(RVA = "0x1D96254", Offset = "0x1D95254", VA = "0x1D96254")]
	internal void SwitchCloth(int index, bool on)
	{
	}

	[Token(Token = "0x60001CA")]
	[Address(RVA = "0x1D96338", Offset = "0x1D95338", VA = "0x1D96338")]
	internal void ChangeWholeSize(float val)
	{
	}

	[Token(Token = "0x60001CB")]
	[Address(RVA = "0x1D9635C", Offset = "0x1D9535C", VA = "0x1D9635C")]
	internal void ChangeBreastSize(float val)
	{
	}

	[Token(Token = "0x60001CC")]
	[Address(RVA = "0x1D96380", Offset = "0x1D95380", VA = "0x1D96380")]
	internal void SwitchAutoPiston(bool on)
	{
	}

	[Token(Token = "0x60001CD")]
	[Address(RVA = "0x1D9638C", Offset = "0x1D9538C", VA = "0x1D9638C")]
	internal void ChangePistonSpeed(float val)
	{
	}

	[Token(Token = "0x60001CE")]
	[Address(RVA = "0x1D96394", Offset = "0x1D95394", VA = "0x1D96394")]
	internal void ChangeMode(int val)
	{
	}

	[Token(Token = "0x60001CF")]
	[Address(RVA = "0x1D964EC", Offset = "0x1D954EC", VA = "0x1D964EC")]
	private void SetLookAtWeight()
	{
	}

	[Token(Token = "0x60001D0")]
	[Address(RVA = "0x1D965A8", Offset = "0x1D955A8", VA = "0x1D965A8")]
	[IteratorStateMachine(typeof(_003CSetPuppetVal_003Ed__37))]
	private IEnumerator SetPuppetVal(float pinWinght, float muscleWeight)
	{
		return null;
	}

	[Token(Token = "0x60001D1")]
	[Address(RVA = "0x1D96628", Offset = "0x1D95628", VA = "0x1D96628")]
	private void SetPuppetGrab(bool on)
	{
	}

	[Token(Token = "0x60001D2")]
	[Address(RVA = "0x1D96780", Offset = "0x1D95780", VA = "0x1D96780")]
	internal void ChangeMotion(int motionIndex)
	{
	}

	[Token(Token = "0x60001D3")]
	[Address(RVA = "0x1D96984", Offset = "0x1D95984", VA = "0x1D96984")]
	internal void ChangeMotionSpeed(float val)
	{
	}

	[Token(Token = "0x60001D4")]
	[Address(RVA = "0x1D969E8", Offset = "0x1D959E8", VA = "0x1D969E8")]
	internal void ChangeVoice(SaveData.VoiceActor actor)
	{
	}

	[Token(Token = "0x60001D5")]
	[Address(RVA = "0x1D96F1C", Offset = "0x1D95F1C", VA = "0x1D96F1C")]
	internal void ChangeVoicePitch(float val)
	{
	}

	[Token(Token = "0x60001D6")]
	[Address(RVA = "0x1D96F38", Offset = "0x1D95F38", VA = "0x1D96F38")]
	internal void SwitchLookAtWeight(bool on)
	{
	}

	[Token(Token = "0x60001D7")]
	[Address(RVA = "0x1D96FE4", Offset = "0x1D95FE4", VA = "0x1D96FE4")]
	public CharacterManager()
	{
	}
}
