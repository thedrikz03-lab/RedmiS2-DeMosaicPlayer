using Cpp2IlInjected;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x200003C")]
public interface IMediaPlayer
{
	[Token(Token = "0x6000268")]
	[Address(Slot = "0")]
	void OnEnable();

	[Token(Token = "0x6000269")]
	[Address(Slot = "1")]
	void Update();

	[Token(Token = "0x600026A")]
	[Address(Slot = "2")]
	void Render();
}
