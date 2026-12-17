using Il2CppDummyDll;

namespace Autohand.Demo;

[Token(Token = "0x2000168")]
public enum CommonButton
{
	[Token(Token = "0x40009F9")]
	gripButton,
	[Token(Token = "0x40009FA")]
	menuButton,
	[Token(Token = "0x40009FB")]
	primaryButton,
	[Token(Token = "0x40009FC")]
	secondaryButton,
	[Token(Token = "0x40009FD")]
	triggerButton,
	[Token(Token = "0x40009FE")]
	primary2DAxisClick,
	[Token(Token = "0x40009FF")]
	primary2DAxisTouch,
	[Token(Token = "0x4000A00")]
	secondary2DAxisClick,
	[Token(Token = "0x4000A01")]
	secondary2DAxisTouch,
	[Token(Token = "0x4000A02")]
	primaryTouch,
	[Token(Token = "0x4000A03")]
	secondaryTouch,
	[Token(Token = "0x4000A04")]
	none
}
