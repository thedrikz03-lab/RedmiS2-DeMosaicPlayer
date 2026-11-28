using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace RenderHeads.Media.AVProVideo;

[StructLayout((LayoutKind)3, Size = 4)]
[Token(Token = "0x2000043")]
public enum StereoPacking
{
	[Token(Token = "0x40001AB")]
	None,
	[Token(Token = "0x40001AC")]
	TopBottom,
	[Token(Token = "0x40001AD")]
	LeftRight,
	[Token(Token = "0x40001AE")]
	CustomUV
}
