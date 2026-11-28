using System;
using Cpp2IlInjected;
using UnityEngine.Events;

namespace RenderHeads.Media.AVProVideo;

[Serializable]
[Token(Token = "0x200003A")]
public class MediaPlayerEvent : UnityEvent<MediaPlayer, MediaPlayerEvent.EventType, ErrorCode>
{
	[Token(Token = "0x200003B")]
	public enum EventType
	{
		[Token(Token = "0x4000194")]
		MetaDataReady,
		[Token(Token = "0x4000195")]
		ReadyToPlay,
		[Token(Token = "0x4000196")]
		Started,
		[Token(Token = "0x4000197")]
		FirstFrameReady,
		[Token(Token = "0x4000198")]
		FinishedPlaying,
		[Token(Token = "0x4000199")]
		Closing,
		[Token(Token = "0x400019A")]
		Error,
		[Token(Token = "0x400019B")]
		SubtitleChange,
		[Token(Token = "0x400019C")]
		Stalled,
		[Token(Token = "0x400019D")]
		Unstalled
	}

	[Token(Token = "0x6000267")]
	[Address(RVA = "0x90D3D6", Offset = "0x90D3D6", VA = "0x90D3D6")]
	public MediaPlayerEvent()
	{
	}
}
