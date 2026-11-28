using Cpp2IlInjected;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x2000049")]
public static class Android
{
	[Token(Token = "0x200004A")]
	public enum VideoApi
	{
		[Token(Token = "0x40001C2")]
		MediaPlayer = 1,
		[Token(Token = "0x40001C3")]
		ExoPlayer
	}
}
