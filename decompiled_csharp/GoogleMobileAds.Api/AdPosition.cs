using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace GoogleMobileAds.Api;

[StructLayout((LayoutKind)3, Size = 4)]
[Token(Token = "0x2000058")]
public enum AdPosition
{
	[Token(Token = "0x400021D")]
	Top,
	[Token(Token = "0x400021E")]
	Bottom,
	[Token(Token = "0x400021F")]
	TopLeft,
	[Token(Token = "0x4000220")]
	TopRight,
	[Token(Token = "0x4000221")]
	BottomLeft,
	[Token(Token = "0x4000222")]
	BottomRight,
	[Token(Token = "0x4000223")]
	Center
}
