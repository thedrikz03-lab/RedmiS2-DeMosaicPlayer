using Cpp2IlInjected;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x200003D")]
public interface IMediaSubtitles
{
	[Token(Token = "0x600026B")]
	[Address(Slot = "0")]
	bool LoadSubtitlesSRT(string data);

	[Token(Token = "0x600026C")]
	[Address(Slot = "1")]
	int GetSubtitleIndex();

	[Token(Token = "0x600026D")]
	[Address(Slot = "2")]
	string GetSubtitleText();
}
