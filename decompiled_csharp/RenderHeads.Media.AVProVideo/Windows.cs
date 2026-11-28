using Cpp2IlInjected;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x2000047")]
public static class Windows
{
	[Token(Token = "0x2000048")]
	public enum VideoApi
	{
		[Token(Token = "0x40001BF")]
		MediaFoundation,
		[Token(Token = "0x40001C0")]
		DirectShow
	}

	[Token(Token = "0x40001BC")]
	public const string AudioDeviceOutputName_Vive = "HTC VIVE USB Audio";

	[Token(Token = "0x40001BD")]
	public const string AudioDeviceOutputName_Rift = "Rift Audio";
}
