using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

[Token(Token = "0x2000038")]
public class CustomInputActions : IInputActionCollection2, IInputActionCollection, IEnumerable<InputAction>, IEnumerable, IDisposable
{
	[Token(Token = "0x2000039")]
	public struct DefaultActions
	{
		[Token(Token = "0x400015C")]
		[FieldOffset(Offset = "0x0")]
		private CustomInputActions m_Wrapper;

		[Token(Token = "0x1700002A")]
		public InputAction A_Button
		{
			[Token(Token = "0x6000122")]
			[Address(RVA = "0x1D8B90C", Offset = "0x1D8A90C", VA = "0x1D8B90C")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700002B")]
		public InputAction B_Button
		{
			[Token(Token = "0x6000123")]
			[Address(RVA = "0x1D8B928", Offset = "0x1D8A928", VA = "0x1D8B928")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700002C")]
		public InputAction X_Button
		{
			[Token(Token = "0x6000124")]
			[Address(RVA = "0x1D8B944", Offset = "0x1D8A944", VA = "0x1D8B944")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700002D")]
		public InputAction Y_Button
		{
			[Token(Token = "0x6000125")]
			[Address(RVA = "0x1D8B960", Offset = "0x1D8A960", VA = "0x1D8B960")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700002E")]
		public InputAction Vive_AB
		{
			[Token(Token = "0x6000126")]
			[Address(RVA = "0x1D8B97C", Offset = "0x1D8A97C", VA = "0x1D8B97C")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700002F")]
		public InputAction Vive_XY
		{
			[Token(Token = "0x6000127")]
			[Address(RVA = "0x1D8B998", Offset = "0x1D8A998", VA = "0x1D8B998")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000030")]
		public InputAction ViveRTrigger
		{
			[Token(Token = "0x6000128")]
			[Address(RVA = "0x1D8B9B4", Offset = "0x1D8A9B4", VA = "0x1D8B9B4")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000031")]
		public InputAction ViveLTrigger
		{
			[Token(Token = "0x6000129")]
			[Address(RVA = "0x1D8B9D0", Offset = "0x1D8A9D0", VA = "0x1D8B9D0")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000032")]
		public InputAction StickR
		{
			[Token(Token = "0x600012A")]
			[Address(RVA = "0x1D8B9EC", Offset = "0x1D8A9EC", VA = "0x1D8B9EC")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000033")]
		public InputAction StickR_Vive
		{
			[Token(Token = "0x600012B")]
			[Address(RVA = "0x1D8BA08", Offset = "0x1D8AA08", VA = "0x1D8BA08")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000034")]
		public InputAction StickL
		{
			[Token(Token = "0x600012C")]
			[Address(RVA = "0x1D8BA24", Offset = "0x1D8AA24", VA = "0x1D8BA24")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000035")]
		public InputAction StickL_Vive
		{
			[Token(Token = "0x600012D")]
			[Address(RVA = "0x1D8BA40", Offset = "0x1D8AA40", VA = "0x1D8BA40")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000036")]
		public InputAction TriggerR
		{
			[Token(Token = "0x600012E")]
			[Address(RVA = "0x1D8BA5C", Offset = "0x1D8AA5C", VA = "0x1D8BA5C")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000037")]
		public InputAction TriggerL
		{
			[Token(Token = "0x600012F")]
			[Address(RVA = "0x1D8BA78", Offset = "0x1D8AA78", VA = "0x1D8BA78")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000038")]
		public InputAction StickClickR
		{
			[Token(Token = "0x6000130")]
			[Address(RVA = "0x1D8BA94", Offset = "0x1D8AA94", VA = "0x1D8BA94")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000039")]
		public InputAction StickClickL
		{
			[Token(Token = "0x6000131")]
			[Address(RVA = "0x1D8BAB0", Offset = "0x1D8AAB0", VA = "0x1D8BAB0")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700003A")]
		public InputAction Menu
		{
			[Token(Token = "0x6000132")]
			[Address(RVA = "0x1D8BACC", Offset = "0x1D8AACC", VA = "0x1D8BACC")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700003B")]
		public bool enabled
		{
			[Token(Token = "0x6000136")]
			[Address(RVA = "0x1D8BB4C", Offset = "0x1D8AB4C", VA = "0x1D8BB4C")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x6000121")]
		[Address(RVA = "0x1D8B904", Offset = "0x1D8A904", VA = "0x1D8B904")]
		public DefaultActions(CustomInputActions wrapper)
		{
		}

		[Token(Token = "0x6000133")]
		[Address(RVA = "0x1D8BAE8", Offset = "0x1D8AAE8", VA = "0x1D8BAE8")]
		public InputActionMap Get()
		{
			return null;
		}

		[Token(Token = "0x6000134")]
		[Address(RVA = "0x1D8BB04", Offset = "0x1D8AB04", VA = "0x1D8BB04")]
		public void Enable()
		{
		}

		[Token(Token = "0x6000135")]
		[Address(RVA = "0x1D8BB28", Offset = "0x1D8AB28", VA = "0x1D8BB28")]
		public void Disable()
		{
		}

		[Token(Token = "0x6000137")]
		[Address(RVA = "0x1D8BB70", Offset = "0x1D8AB70", VA = "0x1D8BB70")]
		public static implicit operator InputActionMap(DefaultActions set)
		{
			return null;
		}

		[Token(Token = "0x6000138")]
		[Address(RVA = "0x1D8BB88", Offset = "0x1D8AB88", VA = "0x1D8BB88")]
		public void SetCallbacks(IDefaultActions instance)
		{
		}
	}

	[Token(Token = "0x200003A")]
	public interface IDefaultActions
	{
		[Token(Token = "0x6000139")]
		void OnA_Button(InputAction.CallbackContext context);

		[Token(Token = "0x600013A")]
		void OnB_Button(InputAction.CallbackContext context);

		[Token(Token = "0x600013B")]
		void OnX_Button(InputAction.CallbackContext context);

		[Token(Token = "0x600013C")]
		void OnY_Button(InputAction.CallbackContext context);

		[Token(Token = "0x600013D")]
		void OnVive_AB(InputAction.CallbackContext context);

		[Token(Token = "0x600013E")]
		void OnVive_XY(InputAction.CallbackContext context);

		[Token(Token = "0x600013F")]
		void OnViveRTrigger(InputAction.CallbackContext context);

		[Token(Token = "0x6000140")]
		void OnViveLTrigger(InputAction.CallbackContext context);

		[Token(Token = "0x6000141")]
		void OnStickR(InputAction.CallbackContext context);

		[Token(Token = "0x6000142")]
		void OnStickR_Vive(InputAction.CallbackContext context);

		[Token(Token = "0x6000143")]
		void OnStickL(InputAction.CallbackContext context);

		[Token(Token = "0x6000144")]
		void OnStickL_Vive(InputAction.CallbackContext context);

		[Token(Token = "0x6000145")]
		void OnTriggerR(InputAction.CallbackContext context);

		[Token(Token = "0x6000146")]
		void OnTriggerL(InputAction.CallbackContext context);

		[Token(Token = "0x6000147")]
		void OnStickClickR(InputAction.CallbackContext context);

		[Token(Token = "0x6000148")]
		void OnStickClickL(InputAction.CallbackContext context);

		[Token(Token = "0x6000149")]
		void OnMenu(InputAction.CallbackContext context);
	}

	[Token(Token = "0x4000149")]
	[FieldOffset(Offset = "0x18")]
	private readonly InputActionMap m_Default;

	[Token(Token = "0x400014A")]
	[FieldOffset(Offset = "0x20")]
	private IDefaultActions m_DefaultActionsCallbackInterface;

	[Token(Token = "0x400014B")]
	[FieldOffset(Offset = "0x28")]
	private readonly InputAction m_Default_A_Button;

	[Token(Token = "0x400014C")]
	[FieldOffset(Offset = "0x30")]
	private readonly InputAction m_Default_B_Button;

	[Token(Token = "0x400014D")]
	[FieldOffset(Offset = "0x38")]
	private readonly InputAction m_Default_X_Button;

	[Token(Token = "0x400014E")]
	[FieldOffset(Offset = "0x40")]
	private readonly InputAction m_Default_Y_Button;

	[Token(Token = "0x400014F")]
	[FieldOffset(Offset = "0x48")]
	private readonly InputAction m_Default_Vive_AB;

	[Token(Token = "0x4000150")]
	[FieldOffset(Offset = "0x50")]
	private readonly InputAction m_Default_Vive_XY;

	[Token(Token = "0x4000151")]
	[FieldOffset(Offset = "0x58")]
	private readonly InputAction m_Default_ViveRTrigger;

	[Token(Token = "0x4000152")]
	[FieldOffset(Offset = "0x60")]
	private readonly InputAction m_Default_ViveLTrigger;

	[Token(Token = "0x4000153")]
	[FieldOffset(Offset = "0x68")]
	private readonly InputAction m_Default_StickR;

	[Token(Token = "0x4000154")]
	[FieldOffset(Offset = "0x70")]
	private readonly InputAction m_Default_StickR_Vive;

	[Token(Token = "0x4000155")]
	[FieldOffset(Offset = "0x78")]
	private readonly InputAction m_Default_StickL;

	[Token(Token = "0x4000156")]
	[FieldOffset(Offset = "0x80")]
	private readonly InputAction m_Default_StickL_Vive;

	[Token(Token = "0x4000157")]
	[FieldOffset(Offset = "0x88")]
	private readonly InputAction m_Default_TriggerR;

	[Token(Token = "0x4000158")]
	[FieldOffset(Offset = "0x90")]
	private readonly InputAction m_Default_TriggerL;

	[Token(Token = "0x4000159")]
	[FieldOffset(Offset = "0x98")]
	private readonly InputAction m_Default_StickClickR;

	[Token(Token = "0x400015A")]
	[FieldOffset(Offset = "0xA0")]
	private readonly InputAction m_Default_StickClickL;

	[Token(Token = "0x400015B")]
	[FieldOffset(Offset = "0xA8")]
	private readonly InputAction m_Default_Menu;

	[Token(Token = "0x17000024")]
	public InputActionAsset asset
	{
		[Token(Token = "0x6000110")]
		[Address(RVA = "0x1D8B158", Offset = "0x1D8A158", VA = "0x1D8B158")]
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000025")]
	public InputBinding? bindingMask
	{
		[Token(Token = "0x6000113")]
		[Address(RVA = "0x1D8B6A4", Offset = "0x1D8A6A4", VA = "0x1D8B6A4", Slot = "7")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000114")]
		[Address(RVA = "0x1D8B6CC", Offset = "0x1D8A6CC", VA = "0x1D8B6CC", Slot = "8")]
		set
		{
		}
	}

	[Token(Token = "0x17000026")]
	public ReadOnlyArray<InputDevice>? devices
	{
		[Token(Token = "0x6000115")]
		[Address(RVA = "0x1D8B718", Offset = "0x1D8A718", VA = "0x1D8B718", Slot = "9")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000116")]
		[Address(RVA = "0x1D8B758", Offset = "0x1D8A758", VA = "0x1D8B758", Slot = "10")]
		set
		{
		}
	}

	[Token(Token = "0x17000027")]
	public ReadOnlyArray<InputControlScheme> controlSchemes
	{
		[Token(Token = "0x6000117")]
		[Address(RVA = "0x1D8B7A4", Offset = "0x1D8A7A4", VA = "0x1D8B7A4", Slot = "11")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000028")]
	public IEnumerable<InputBinding> bindings
	{
		[Token(Token = "0x600011D")]
		[Address(RVA = "0x1D8B84C", Offset = "0x1D8A84C", VA = "0x1D8B84C", Slot = "4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000029")]
	public DefaultActions Default
	{
		[Token(Token = "0x6000120")]
		[Address(RVA = "0x1D8B8E4", Offset = "0x1D8A8E4", VA = "0x1D8B8E4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000111")]
	[Address(RVA = "0x1D8B160", Offset = "0x1D8A160", VA = "0x1D8B160")]
	public CustomInputActions()
	{
	}

	[Token(Token = "0x6000112")]
	[Address(RVA = "0x1D8B648", Offset = "0x1D8A648", VA = "0x1D8B648", Slot = "17")]
	public void Dispose()
	{
	}

	[Token(Token = "0x6000118")]
	[Address(RVA = "0x1D8B7C0", Offset = "0x1D8A7C0", VA = "0x1D8B7C0", Slot = "12")]
	public bool Contains(InputAction action)
	{
		return default;
	}

	[Token(Token = "0x6000119")]
	[Address(RVA = "0x1D8B7DC", Offset = "0x1D8A7DC", VA = "0x1D8B7DC", Slot = "15")]
	public IEnumerator<InputAction> GetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x600011A")]
	[Address(RVA = "0x1D8B7F8", Offset = "0x1D8A7F8", VA = "0x1D8B7F8", Slot = "16")]
	private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x600011B")]
	[Address(RVA = "0x1D8B814", Offset = "0x1D8A814", VA = "0x1D8B814", Slot = "13")]
	public void Enable()
	{
	}

	[Token(Token = "0x600011C")]
	[Address(RVA = "0x1D8B830", Offset = "0x1D8A830", VA = "0x1D8B830", Slot = "14")]
	public void Disable()
	{
	}

	[Token(Token = "0x600011E")]
	[Address(RVA = "0x1D8B868", Offset = "0x1D8A868", VA = "0x1D8B868", Slot = "5")]
	public InputAction FindAction(string actionNameOrId, bool throwIfNotFound = false)
	{
		return null;
	}

	[Token(Token = "0x600011F")]
	[Address(RVA = "0x1D8B888", Offset = "0x1D8A888", VA = "0x1D8B888", Slot = "6")]
	public int FindBinding(InputBinding bindingMask, out InputAction action)
	{
		return default;
	}
}
