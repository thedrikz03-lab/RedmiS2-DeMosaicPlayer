using System.Collections.Generic;
using Cpp2IlInjected;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x2000052")]
public abstract class Stream
{
	[Token(Token = "0x2000053")]
	public struct Chunk
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400020D")]
		public string name;
	}

	[Token(Token = "0x17000042")]
	public abstract int Width
	{
		[Token(Token = "0x6000317")]
		[Address(Slot = "4")]
		get;
	}

	[Token(Token = "0x17000043")]
	public abstract int Height
	{
		[Token(Token = "0x6000318")]
		[Address(Slot = "5")]
		get;
	}

	[Token(Token = "0x17000044")]
	public abstract int Bandwidth
	{
		[Token(Token = "0x6000319")]
		[Address(Slot = "6")]
		get;
	}

	[Token(Token = "0x17000045")]
	public abstract string URL
	{
		[Token(Token = "0x600031A")]
		[Address(Slot = "7")]
		get;
	}

	[Token(Token = "0x6000316")]
	[Address(RVA = "0x90A51D", Offset = "0x90A51D", VA = "0x90A51D")]
	protected Stream()
	{
	}

	[Token(Token = "0x600031B")]
	[Address(Slot = "8")]
	public abstract List<Chunk> GetAllChunks();

	[Token(Token = "0x600031C")]
	[Address(Slot = "9")]
	public abstract List<Chunk> GetChunks();

	[Token(Token = "0x600031D")]
	[Address(Slot = "10")]
	public abstract List<Stream> GetAllStreams();

	[Token(Token = "0x600031E")]
	[Address(Slot = "11")]
	public abstract List<Stream> GetStreams();
}
