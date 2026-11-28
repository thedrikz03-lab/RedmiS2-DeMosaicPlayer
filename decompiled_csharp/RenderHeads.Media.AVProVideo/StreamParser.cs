using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x2000030")]
public class StreamParser : MonoBehaviour
{
	[Token(Token = "0x2000031")]
	public enum StreamType
	{
		[Token(Token = "0x400015E")]
		HLS
	}

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000155")]
	public string _url;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000156")]
	public StreamType _streamType;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000157")]
	public bool _autoLoad;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000158")]
	private Stream _parser;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000159")]
	private bool _loaded;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400015A")]
	private List<Stream> _substreams;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400015B")]
	private List<Stream.Chunk> _chunks;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400015C")]
	private StreamParserEvent _events;

	[Token(Token = "0x17000031")]
	public StreamParserEvent Events
	{
		[Token(Token = "0x60001A7")]
		[Address(RVA = "0x9196A2", Offset = "0x9196A2", VA = "0x9196A2")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000032")]
	public bool Loaded
	{
		[Token(Token = "0x60001A9")]
		[Address(RVA = "0x919A3C", Offset = "0x919A3C", VA = "0x919A3C")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000033")]
	public Stream Root
	{
		[Token(Token = "0x60001AA")]
		[Address(RVA = "0x919A45", Offset = "0x919A45", VA = "0x919A45")]
		get
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x17000034")]
	public List<Stream> SubStreams
	{
		[Token(Token = "0x60001AB")]
		[Address(RVA = "0x919A55", Offset = "0x919A55", VA = "0x919A55")]
		get
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x17000035")]
	public List<Stream.Chunk> Chunks
	{
		[Token(Token = "0x60001AC")]
		[Address(RVA = "0x919A65", Offset = "0x919A65", VA = "0x919A65")]
		get
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x60001A6")]
	[Address(RVA = "0x919677", Offset = "0x919677", VA = "0x919677")]
	public StreamParser()
	{
	}

	[Token(Token = "0x60001A8")]
	[Address(RVA = "0x919756", Offset = "0x919756", VA = "0x919756")]
	private void LoadFile()
	{
		//IL_000c: Expected Obj, but got I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Debug.Log(0);
		string text = default;
		if (text != null)
		{
		}
	}

	[Token(Token = "0x60001AD")]
	[Address(RVA = "0x919A75", Offset = "0x919A75", VA = "0x919A75")]
	public void ParseStream()
	{
		int num = 0;
		int num2 = 0;
		if (num != 0)
		{
		}
	}

	[Token(Token = "0x60001AE")]
	[Address(RVA = "0x919B27", Offset = "0x919B27", VA = "0x919B27")]
	private void Start()
	{
	}
}
