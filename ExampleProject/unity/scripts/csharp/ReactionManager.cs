using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RootMotion.Dynamics;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200005B")]
public class ReactionManager : MonoBehaviour
{
	[Token(Token = "0x200005D")]
	[CompilerGenerated]
	private sealed class _003CFadeLipAudioClipIE_003Ed__57 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400024C")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400024D")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x400024E")]
		[FieldOffset(Offset = "0x20")]
		public AudioClip toAudio;

		[Token(Token = "0x400024F")]
		[FieldOffset(Offset = "0x28")]
		public ReactionManager _003C_003E4__this;

		[Token(Token = "0x4000250")]
		[FieldOffset(Offset = "0x30")]
		public bool startRand;

		[Token(Token = "0x4000251")]
		[FieldOffset(Offset = "0x34")]
		private float _003CvolumeDelta_003E5__2;

		[Token(Token = "0x1700004D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600023B")]
			[Address(RVA = "0x1D9A9B0", Offset = "0x1D999B0", VA = "0x1D9A9B0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700004E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600023D")]
			[Address(RVA = "0x1D9A9F0", Offset = "0x1D999F0", VA = "0x1D9A9F0", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000238")]
		[Address(RVA = "0x1D9A5D4", Offset = "0x1D995D4", VA = "0x1D9A5D4")]
		[DebuggerHidden]
		public _003CFadeLipAudioClipIE_003Ed__57(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000239")]
		[Address(RVA = "0x1D9A780", Offset = "0x1D99780", VA = "0x1D9A780", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600023A")]
		[Address(RVA = "0x1D9A784", Offset = "0x1D99784", VA = "0x1D9A784", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600023C")]
		[Address(RVA = "0x1D9A9B8", Offset = "0x1D999B8", VA = "0x1D9A9B8", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x200005E")]
	[CompilerGenerated]
	private sealed class _003COneShotIE_003Ed__59 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000252")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000253")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000254")]
		[FieldOffset(Offset = "0x20")]
		public ReactionManager _003C_003E4__this;

		[Token(Token = "0x4000255")]
		[FieldOffset(Offset = "0x28")]
		public AudioClip clip;

		[Token(Token = "0x1700004F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000241")]
			[Address(RVA = "0x1D9AC7C", Offset = "0x1D99C7C", VA = "0x1D9AC7C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000050")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000243")]
			[Address(RVA = "0x1D9ACBC", Offset = "0x1D99CBC", VA = "0x1D9ACBC", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600023E")]
		[Address(RVA = "0x1D9A684", Offset = "0x1D99684", VA = "0x1D9A684")]
		[DebuggerHidden]
		public _003COneShotIE_003Ed__59(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600023F")]
		[Address(RVA = "0x1D9A9F8", Offset = "0x1D999F8", VA = "0x1D9A9F8", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000240")]
		[Address(RVA = "0x1D9A9FC", Offset = "0x1D999FC", VA = "0x1D9A9FC", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000242")]
		[Address(RVA = "0x1D9AC84", Offset = "0x1D99C84", VA = "0x1D9AC84", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x200005F")]
	[CompilerGenerated]
	private sealed class _003COrgasmIE_003Ed__48 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000256")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000257")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000258")]
		[FieldOffset(Offset = "0x20")]
		public ReactionManager _003C_003E4__this;

		[Token(Token = "0x4000259")]
		[FieldOffset(Offset = "0x28")]
		public float sec;

		[Token(Token = "0x400025A")]
		[FieldOffset(Offset = "0x2C")]
		private float _003Ct_003E5__2;

		[Token(Token = "0x17000051")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000247")]
			[Address(RVA = "0x1D9AFF8", Offset = "0x1D99FF8", VA = "0x1D9AFF8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000052")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000249")]
			[Address(RVA = "0x1D9B038", Offset = "0x1D9A038", VA = "0x1D9B038", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000244")]
		[Address(RVA = "0x1D99F68", Offset = "0x1D98F68", VA = "0x1D99F68")]
		[DebuggerHidden]
		public _003COrgasmIE_003Ed__48(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000245")]
		[Address(RVA = "0x1D9ACC4", Offset = "0x1D99CC4", VA = "0x1D9ACC4", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000246")]
		[Address(RVA = "0x1D9ACC8", Offset = "0x1D99CC8", VA = "0x1D9ACC8", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000248")]
		[Address(RVA = "0x1D9B000", Offset = "0x1D9A000", VA = "0x1D9B000", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x2000060")]
	[CompilerGenerated]
	private sealed class _003CSlideMuscleWeights_003Ed__49 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400025B")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400025C")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x400025D")]
		[FieldOffset(Offset = "0x20")]
		public ReactionManager _003C_003E4__this;

		[Token(Token = "0x400025E")]
		[FieldOffset(Offset = "0x28")]
		public bool enable;

		[Token(Token = "0x400025F")]
		[FieldOffset(Offset = "0x2C")]
		private float _003Cstart_003E5__2;

		[Token(Token = "0x4000260")]
		[FieldOffset(Offset = "0x30")]
		private float _003Cend_003E5__3;

		[Token(Token = "0x4000261")]
		[FieldOffset(Offset = "0x34")]
		private float _003Crate_003E5__4;

		[Token(Token = "0x17000053")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600024D")]
			[Address(RVA = "0x1D9B1FC", Offset = "0x1D9A1FC", VA = "0x1D9B1FC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000054")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600024F")]
			[Address(RVA = "0x1D9B23C", Offset = "0x1D9A23C", VA = "0x1D9B23C", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600024A")]
		[Address(RVA = "0x1D9A010", Offset = "0x1D99010", VA = "0x1D9A010")]
		[DebuggerHidden]
		public _003CSlideMuscleWeights_003Ed__49(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600024B")]
		[Address(RVA = "0x1D9B040", Offset = "0x1D9A040", VA = "0x1D9B040", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600024C")]
		[Address(RVA = "0x1D9B044", Offset = "0x1D9A044", VA = "0x1D9B044", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600024E")]
		[Address(RVA = "0x1D9B204", Offset = "0x1D9A204", VA = "0x1D9B204", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x2000061")]
	[CompilerGenerated]
	private sealed class _003CSlideOrgasmLayerWeight_003Ed__50 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000262")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000263")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000264")]
		[FieldOffset(Offset = "0x20")]
		public ReactionManager _003C_003E4__this;

		[Token(Token = "0x4000265")]
		[FieldOffset(Offset = "0x28")]
		public bool enable;

		[Token(Token = "0x4000266")]
		[FieldOffset(Offset = "0x2C")]
		private float _003Cstart_003E5__2;

		[Token(Token = "0x4000267")]
		[FieldOffset(Offset = "0x30")]
		private float _003Cend_003E5__3;

		[Token(Token = "0x4000268")]
		[FieldOffset(Offset = "0x34")]
		private float _003Crate_003E5__4;

		[Token(Token = "0x17000055")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000253")]
			[Address(RVA = "0x1D9B374", Offset = "0x1D9A374", VA = "0x1D9B374", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000056")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000255")]
			[Address(RVA = "0x1D9B3B4", Offset = "0x1D9A3B4", VA = "0x1D9B3B4", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000250")]
		[Address(RVA = "0x1D9A0B8", Offset = "0x1D990B8", VA = "0x1D9A0B8")]
		[DebuggerHidden]
		public _003CSlideOrgasmLayerWeight_003Ed__50(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000251")]
		[Address(RVA = "0x1D9B244", Offset = "0x1D9A244", VA = "0x1D9B244", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000252")]
		[Address(RVA = "0x1D9B248", Offset = "0x1D9A248", VA = "0x1D9B248", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000254")]
		[Address(RVA = "0x1D9B37C", Offset = "0x1D9A37C", VA = "0x1D9B37C", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4000230")]
	[FieldOffset(Offset = "0x20")]
	private CharacterManager charaMgr;

	[Token(Token = "0x4000231")]
	[FieldOffset(Offset = "0x28")]
	private int breastGrabCount;

	[Token(Token = "0x4000232")]
	[FieldOffset(Offset = "0x30")]
	internal BreastSuck breastSuck;

	[Token(Token = "0x4000233")]
	[FieldOffset(Offset = "0x38")]
	internal DanmenManager danmen;

	[Token(Token = "0x4000234")]
	[FieldOffset(Offset = "0x40")]
	internal FingerFuckManager fingerFuck;

	[Token(Token = "0x4000235")]
	[FieldOffset(Offset = "0x48")]
	internal KissDetector kiss;

	[Token(Token = "0x4000236")]
	[FieldOffset(Offset = "0x50")]
	internal BlowJobManager blowJob;

	[Token(Token = "0x4000237")]
	[FieldOffset(Offset = "0x58")]
	[Header("声 関連")]
	private AudioSource lipAudio;

	[Token(Token = "0x4000238")]
	[FieldOffset(Offset = "0x60")]
	private Coroutine lipCoroutine;

	[Token(Token = "0x4000239")]
	[FieldOffset(Offset = "0x68")]
	private bool playingOneShot;

	[Token(Token = "0x400023A")]
	[FieldOffset(Offset = "0x6C")]
	private int pistonSpeedLevel;

	[Token(Token = "0x400023B")]
	[FieldOffset(Offset = "0x70")]
	private int fingerFuckSpeedLevel;

	[Token(Token = "0x400023C")]
	[FieldOffset(Offset = "0x78")]
	internal SexVoiceSet cv;

	[Token(Token = "0x400023D")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	[Header("表情関連")]
	private int oneShotFacePattern;

	[Token(Token = "0x400023E")]
	[FieldOffset(Offset = "0x84")]
	[SerializeField]
	private int orgasmFacePattern;

	[Token(Token = "0x400023F")]
	[FieldOffset(Offset = "0x88")]
	private Animator anim;

	[Token(Token = "0x4000240")]
	[FieldOffset(Offset = "0x90")]
	internal string faceTrigger;

	[Token(Token = "0x4000241")]
	[FieldOffset(Offset = "0x98")]
	[Header("絶頂度 関連")]
	[SerializeField]
	private Slider orgasmSlider;

	[Token(Token = "0x4000242")]
	[FieldOffset(Offset = "0xA0")]
	private float orgasmLevel;

	[Token(Token = "0x4000243")]
	[FieldOffset(Offset = "0xA4")]
	internal float orgasmWeight;

	[Token(Token = "0x4000244")]
	[FieldOffset(Offset = "0xA8")]
	internal bool isOrgasm;

	[Token(Token = "0x4000245")]
	[FieldOffset(Offset = "0xB0")]
	private SaveData save;

	[Token(Token = "0x4000246")]
	[FieldOffset(Offset = "0xB8")]
	private SaveData.Character character;

	[Token(Token = "0x4000247")]
	[FieldOffset(Offset = "0xBC")]
	[SerializeField]
	private bool dbgOrgasm;

	[Token(Token = "0x4000248")]
	[FieldOffset(Offset = "0xC0")]
	private float[] voiceVolList;

	[Token(Token = "0x4000249")]
	[FieldOffset(Offset = "0xC8")]
	private Muscle[] wristMuscles;

	[Token(Token = "0x600020E")]
	[Address(RVA = "0x1D996C8", Offset = "0x1D986C8", VA = "0x1D996C8")]
	private void Start()
	{
	}

	[Token(Token = "0x600020F")]
	[Address(RVA = "0x1D999EC", Offset = "0x1D989EC", VA = "0x1D999EC")]
	private void Update()
	{
	}

	[Token(Token = "0x6000210")]
	[Address(RVA = "0x1D99C40", Offset = "0x1D98C40", VA = "0x1D99C40")]
	internal void ClothOff()
	{
	}

	[Token(Token = "0x6000211")]
	[Address(RVA = "0x1D99CDC", Offset = "0x1D98CDC", VA = "0x1D99CDC")]
	internal void StartBreastGrab()
	{
	}

	[Token(Token = "0x6000212")]
	[Address(RVA = "0x1D99D4C", Offset = "0x1D98D4C", VA = "0x1D99D4C")]
	internal void EndBreastGrab()
	{
	}

	[Token(Token = "0x6000213")]
	[Address(RVA = "0x1D99D5C", Offset = "0x1D98D5C", VA = "0x1D99D5C")]
	internal void StartBreastSuck()
	{
	}

	[Token(Token = "0x6000214")]
	[Address(RVA = "0x1D99DC0", Offset = "0x1D98DC0", VA = "0x1D99DC0")]
	internal void EndBreastSuck()
	{
	}

	[Token(Token = "0x6000215")]
	[Address(RVA = "0x1D99DC4", Offset = "0x1D98DC4", VA = "0x1D99DC4")]
	internal void StartPenetration()
	{
	}

	[Token(Token = "0x6000216")]
	[Address(RVA = "0x1D99E00", Offset = "0x1D98E00", VA = "0x1D99E00")]
	internal void PenetrationOneShot()
	{
	}

	[Token(Token = "0x6000217")]
	[Address(RVA = "0x1D99E34", Offset = "0x1D98E34", VA = "0x1D99E34")]
	internal void PenetrationEjaculated()
	{
	}

	[Token(Token = "0x6000218")]
	[Address(RVA = "0x1D99E94", Offset = "0x1D98E94", VA = "0x1D99E94")]
	internal void EndPenetration()
	{
	}

	[Token(Token = "0x6000219")]
	[Address(RVA = "0x1D97C18", Offset = "0x1D96C18", VA = "0x1D97C18")]
	internal void StartFingerFuck()
	{
	}

	[Token(Token = "0x600021A")]
	[Address(RVA = "0x1D97940", Offset = "0x1D96940", VA = "0x1D97940")]
	internal void FingerFuckOneShot()
	{
	}

	[Token(Token = "0x600021B")]
	[Address(RVA = "0x1D97D5C", Offset = "0x1D96D5C", VA = "0x1D97D5C")]
	internal void EndFingerFuck()
	{
	}

	[Token(Token = "0x600021C")]
	[Address(RVA = "0x1D97A7C", Offset = "0x1D96A7C", VA = "0x1D97A7C")]
	internal void ChangeFingerFuckSpeedLevel(int level)
	{
	}

	[Token(Token = "0x600021D")]
	[Address(RVA = "0x1D98DD8", Offset = "0x1D97DD8", VA = "0x1D98DD8")]
	internal void StartKiss()
	{
	}

	[Token(Token = "0x600021E")]
	[Address(RVA = "0x1D9967C", Offset = "0x1D9867C", VA = "0x1D9967C")]
	internal void EndKiss()
	{
	}

	[Token(Token = "0x600021F")]
	[Address(RVA = "0x1D99EA4", Offset = "0x1D98EA4", VA = "0x1D99EA4")]
	internal void StartBlowJob()
	{
	}

	[Token(Token = "0x6000220")]
	[Address(RVA = "0x1D99EA8", Offset = "0x1D98EA8", VA = "0x1D99EA8")]
	internal void EndBlowJob()
	{
	}

	[Token(Token = "0x6000221")]
	[Address(RVA = "0x1D99EB0", Offset = "0x1D98EB0", VA = "0x1D99EB0")]
	internal void SpermSplashed()
	{
	}

	[Token(Token = "0x6000222")]
	[Address(RVA = "0x1D99E9C", Offset = "0x1D98E9C", VA = "0x1D99E9C")]
	internal void ChangePistonSpeed(int level)
	{
	}

	[Token(Token = "0x6000223")]
	[Address(RVA = "0x1D99A5C", Offset = "0x1D98A5C", VA = "0x1D99A5C")]
	private void CheckOrgasm()
	{
	}

	[Token(Token = "0x6000224")]
	[Address(RVA = "0x1D99EEC", Offset = "0x1D98EEC", VA = "0x1D99EEC")]
	[IteratorStateMachine(typeof(_003COrgasmIE_003Ed__48))]
	private IEnumerator OrgasmIE(float sec)
	{
		return null;
	}

	[Token(Token = "0x6000225")]
	[Address(RVA = "0x1D99F90", Offset = "0x1D98F90", VA = "0x1D99F90")]
	[IteratorStateMachine(typeof(_003CSlideMuscleWeights_003Ed__49))]
	private IEnumerator SlideMuscleWeights(bool enable)
	{
		return null;
	}

	[Token(Token = "0x6000226")]
	[Address(RVA = "0x1D9A038", Offset = "0x1D99038", VA = "0x1D9A038")]
	[IteratorStateMachine(typeof(_003CSlideOrgasmLayerWeight_003Ed__50))]
	private IEnumerator SlideOrgasmLayerWeight(bool enable)
	{
		return null;
	}

	[Token(Token = "0x6000227")]
	[Address(RVA = "0x1D9A0E0", Offset = "0x1D990E0", VA = "0x1D9A0E0")]
	private float GetAudioVol(AudioSource source)
	{
		return default;
	}

	[Token(Token = "0x6000228")]
	[Address(RVA = "0x1D9A1B8", Offset = "0x1D991B8", VA = "0x1D9A1B8")]
	private void SetFace(string trigger)
	{
	}

	[Token(Token = "0x6000229")]
	[Address(RVA = "0x1D99C7C", Offset = "0x1D98C7C", VA = "0x1D99C7C")]
	private AudioClip GetClip(AudioClip[] audios)
	{
		return null;
	}

	[Token(Token = "0x600022A")]
	[Address(RVA = "0x1D9A1F4", Offset = "0x1D991F4", VA = "0x1D9A1F4")]
	private AudioClip GetCurrentLoopClip()
	{
		return null;
	}

	[Token(Token = "0x600022B")]
	[Address(RVA = "0x1D9A368", Offset = "0x1D99368", VA = "0x1D9A368")]
	private void ReloadLoopFace()
	{
	}

	[Token(Token = "0x600022C")]
	[Address(RVA = "0x1D96870", Offset = "0x1D95870", VA = "0x1D96870")]
	internal void ReloadLoopReaction()
	{
	}

	[Token(Token = "0x600022D")]
	[Address(RVA = "0x1D9A540", Offset = "0x1D99540", VA = "0x1D9A540")]
	[IteratorStateMachine(typeof(_003CFadeLipAudioClipIE_003Ed__57))]
	private IEnumerator FadeLipAudioClipIE(AudioClip toAudio, bool startRand = true)
	{
		return null;
	}

	[Token(Token = "0x600022E")]
	[Address(RVA = "0x1D99CBC", Offset = "0x1D98CBC", VA = "0x1D99CBC")]
	private void CutInOneShot(AudioClip clip)
	{
	}

	[Token(Token = "0x600022F")]
	[Address(RVA = "0x1D9A5FC", Offset = "0x1D995FC", VA = "0x1D9A5FC")]
	[IteratorStateMachine(typeof(_003COneShotIE_003Ed__59))]
	private IEnumerator OneShotIE(AudioClip clip)
	{
		return null;
	}

	[Token(Token = "0x6000230")]
	[Address(RVA = "0x1D9A6AC", Offset = "0x1D996AC", VA = "0x1D9A6AC")]
	public ReactionManager()
	{
	}
}
