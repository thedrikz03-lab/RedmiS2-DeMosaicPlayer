using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace RenderHeads.Media.AVProVideo;

[StructLayout((LayoutKind)3, Size = 4)]
[Token(Token = "0x2000045")]
public enum ErrorCode
{
	[Token(Token = "0x40001B4")]
	None = 0,
	[Token(Token = "0x40001B5")]
	LoadFailed = 100,
	[Token(Token = "0x40001B6")]
	DecodeFailed = 200
}
