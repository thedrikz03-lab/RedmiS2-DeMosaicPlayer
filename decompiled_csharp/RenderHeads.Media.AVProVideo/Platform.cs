using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace RenderHeads.Media.AVProVideo;

[StructLayout((LayoutKind)3, Size = 4)]
[Token(Token = "0x2000042")]
public enum Platform
{
	[Token(Token = "0x400019F")]
	Windows = 0,
	[Token(Token = "0x40001A0")]
	MacOSX = 1,
	[Token(Token = "0x40001A1")]
	iOS = 2,
	[Token(Token = "0x40001A2")]
	tvOS = 3,
	[Token(Token = "0x40001A3")]
	Android = 4,
	[Token(Token = "0x40001A4")]
	WindowsPhone = 5,
	[Token(Token = "0x40001A5")]
	WindowsUWP = 6,
	[Token(Token = "0x40001A6")]
	WebGL = 7,
	[Token(Token = "0x40001A7")]
	PS4 = 8,
	[Token(Token = "0x40001A8")]
	Count = 9,
	[Token(Token = "0x40001A9")]
	Unknown = 100
}
