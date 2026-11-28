using System;
using Cpp2IlInjected;
using UnityEngine.Events;

namespace RenderHeads.Media.AVProVideo;

[Serializable]
[Token(Token = "0x200002E")]
public class StreamParserEvent : UnityEvent<StreamParser, StreamParserEvent.EventType>
{
	[Token(Token = "0x200002F")]
	public enum EventType
	{
		[Token(Token = "0x4000153")]
		Success,
		[Token(Token = "0x4000154")]
		Failed
	}

	[Token(Token = "0x60001A5")]
	[Address(RVA = "0x919706", Offset = "0x919706", VA = "0x919706")]
	public StreamParserEvent()
	{
	}
}
