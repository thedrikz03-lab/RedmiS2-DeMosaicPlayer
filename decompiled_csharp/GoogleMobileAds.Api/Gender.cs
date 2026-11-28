using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace GoogleMobileAds.Api;

[StructLayout((LayoutKind)3, Size = 4)]
[Token(Token = "0x200005F")]
public enum Gender
{
	[Token(Token = "0x4000246")]
	Unknown,
	[Token(Token = "0x4000247")]
	Male,
	[Token(Token = "0x4000248")]
	Female
}
