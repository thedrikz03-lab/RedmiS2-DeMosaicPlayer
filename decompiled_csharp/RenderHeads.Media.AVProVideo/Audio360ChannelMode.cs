using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace RenderHeads.Media.AVProVideo;

[StructLayout((LayoutKind)3, Size = 4)]
[Token(Token = "0x200004B")]
public enum Audio360ChannelMode
{
	[Token(Token = "0x40001C5")]
	TBE_8_2,
	[Token(Token = "0x40001C6")]
	TBE_8,
	[Token(Token = "0x40001C7")]
	TBE_6_2,
	[Token(Token = "0x40001C8")]
	TBE_6,
	[Token(Token = "0x40001C9")]
	TBE_4_2,
	[Token(Token = "0x40001CA")]
	TBE_4,
	[Token(Token = "0x40001CB")]
	TBE_8_PAIR0,
	[Token(Token = "0x40001CC")]
	TBE_8_PAIR1,
	[Token(Token = "0x40001CD")]
	TBE_8_PAIR2,
	[Token(Token = "0x40001CE")]
	TBE_8_PAIR3,
	[Token(Token = "0x40001CF")]
	TBE_CHANNEL0,
	[Token(Token = "0x40001D0")]
	TBE_CHANNEL1,
	[Token(Token = "0x40001D1")]
	TBE_CHANNEL2,
	[Token(Token = "0x40001D2")]
	TBE_CHANNEL3,
	[Token(Token = "0x40001D3")]
	TBE_CHANNEL4,
	[Token(Token = "0x40001D4")]
	TBE_CHANNEL5,
	[Token(Token = "0x40001D5")]
	TBE_CHANNEL6,
	[Token(Token = "0x40001D6")]
	TBE_CHANNEL7,
	[Token(Token = "0x40001D7")]
	HEADLOCKED_STEREO,
	[Token(Token = "0x40001D8")]
	HEADLOCKED_CHANNEL0,
	[Token(Token = "0x40001D9")]
	HEADLOCKED_CHANNEL1,
	[Token(Token = "0x40001DA")]
	AMBIX_4,
	[Token(Token = "0x40001DB")]
	AMBIX_9,
	[Token(Token = "0x40001DC")]
	AMBIX_9_2,
	[Token(Token = "0x40001DD")]
	INVALID
}
