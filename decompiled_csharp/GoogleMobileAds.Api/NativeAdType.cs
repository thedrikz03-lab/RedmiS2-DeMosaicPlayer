using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace GoogleMobileAds.Api;

[StructLayout((LayoutKind)3, Size = 4)]
[Token(Token = "0x2000055")]
public enum NativeAdType
{
	[Token(Token = "0x4000210")]
	CustomTemplate
}
