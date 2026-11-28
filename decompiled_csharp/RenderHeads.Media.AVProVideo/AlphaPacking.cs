using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace RenderHeads.Media.AVProVideo;

[StructLayout((LayoutKind)3, Size = 4)]
[Token(Token = "0x2000044")]
public enum AlphaPacking
{
	[Token(Token = "0x40001B0")]
	None,
	[Token(Token = "0x40001B1")]
	TopBottom,
	[Token(Token = "0x40001B2")]
	LeftRight
}
