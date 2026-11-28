using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x2000040")]
public interface IMediaProducer
{
	[Token(Token = "0x60002B0")]
	[Address(Slot = "0")]
	int GetTextureCount();

	[Token(Token = "0x60002B1")]
	[Address(Slot = "1")]
	Texture GetTexture(int index = 0);

	[Token(Token = "0x60002B2")]
	[Address(Slot = "2")]
	int GetTextureFrameCount();

	[Token(Token = "0x60002B3")]
	[Address(Slot = "3")]
	long GetTextureTimeStamp();

	[Token(Token = "0x60002B4")]
	[Address(Slot = "4")]
	bool RequiresVerticalFlip();
}
