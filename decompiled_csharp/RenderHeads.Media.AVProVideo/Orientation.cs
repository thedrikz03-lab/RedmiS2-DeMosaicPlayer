using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace RenderHeads.Media.AVProVideo;

[StructLayout((LayoutKind)3, Size = 4)]
[Token(Token = "0x2000046")]
public enum Orientation
{
	[Token(Token = "0x40001B8")]
	Landscape,
	[Token(Token = "0x40001B9")]
	LandscapeFlipped,
	[Token(Token = "0x40001BA")]
	Portrait,
	[Token(Token = "0x40001BB")]
	PortraitFlipped
}
