using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x2000039")]
public class HLSStream : Stream
{
	[Token(Token = "0x4000189")]
	private const string BANDWITH_NAME = "BANDWIDTH=";

	[Token(Token = "0x400018A")]
	private const string RESOLUTION_NAME = "RESOLUTION=";

	[Token(Token = "0x400018B")]
	private const string CHUNK_TAG = "#EXTINF";

	[Token(Token = "0x400018C")]
	private const string STREAM_TAG = "#EXT-X-STREAM-INF";

	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400018D")]
	private List<Stream> _streams;

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400018E")]
	private List<Chunk> _chunks;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400018F")]
	private string _streamURL;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000190")]
	private int _width;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000191")]
	private int _height;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000192")]
	private int _bandwidth;

	[Token(Token = "0x17000037")]
	public override int Width
	{
		[Token(Token = "0x600025C")]
		[Address(RVA = "0x90AC01", Offset = "0x90AC01", VA = "0x90AC01", Slot = "4")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000038")]
	public override int Height
	{
		[Token(Token = "0x600025D")]
		[Address(RVA = "0x90AC09", Offset = "0x90AC09", VA = "0x90AC09", Slot = "5")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000039")]
	public override int Bandwidth
	{
		[Token(Token = "0x600025E")]
		[Address(RVA = "0x90AC11", Offset = "0x90AC11", VA = "0x90AC11", Slot = "6")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700003A")]
	public override string URL
	{
		[Token(Token = "0x600025F")]
		[Address(RVA = "0x90AC19", Offset = "0x90AC19", VA = "0x90AC19", Slot = "7")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x600025B")]
	[Address(RVA = "0x90A1B8", Offset = "0x90A1B8", VA = "0x90A1B8")]
	public HLSStream(string filename, int width = 0, int height = 0, int bandwidth = 0)
	{
		int num = 0;
		string text = default;
		if (text == null)
		{
		}
		bool flag = default;
		if (!flag)
		{
			string text2 = default;
			if (text2 == null)
			{
			}
			bool flag2 = default;
			if (!flag2)
			{
				goto IL_001d;
			}
		}
		int num2 = 0;
		string text3 = default;
		if (text3 != null)
		{
		}
		goto IL_001d;
		IL_001d:
		int num3 = 0;
		int num5 = default;
		int num4 = num5;
		num4++;
		int num6 = 0;
	}

	[Token(Token = "0x6000260")]
	[Address(RVA = "0x90AC21", Offset = "0x90AC21", VA = "0x90AC21", Slot = "8")]
	public override List<Chunk> GetAllChunks()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000261")]
	[Address(RVA = "0x90AD87", Offset = "0x90AD87", VA = "0x90AD87", Slot = "9")]
	public override List<Chunk> GetChunks()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000262")]
	[Address(RVA = "0x90AD8F", Offset = "0x90AD8F", VA = "0x90AD8F", Slot = "10")]
	public override List<Stream> GetAllStreams()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000263")]
	[Address(RVA = "0x90AEFE", Offset = "0x90AEFE", VA = "0x90AEFE", Slot = "11")]
	public override List<Stream> GetStreams()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000264")]
	[Address(RVA = "0x90AF06", Offset = "0x90AF06", VA = "0x90AF06")]
	private unsafe bool ExtractStreamInfo(string line, ref int width, ref int height, ref int bandwidth)
	{
		bool flag = default;
		int num = default;
		int num4 = default;
		int num5 = default;
		int num6 = default;
		int num7 = default;
		bool flag2 = default;
		int num12 = default;
		int num14 = default;
		int num15 = default;
		int num16 = default;
		int num17 = default;
		ulong num18 = default;
		int num19 = default;
		int num21 = default;
		string text = default;
		int num22 = default;
		bool flag3 = default;
		int num25 = default;
		int num27 = default;
		bool flag4 = default;
		while (true)
		{
			int num3;
			if (flag)
			{
				if (num == 0)
				{
				}
				int num2 = 0;
				num3 = num4;
				num3 = num5;
				if (num5 == 0)
				{
				}
				num3 -= num6;
				if (num6 == 0)
				{
				}
				num3 -= num7;
				int num8 = 0;
				int num9 = 0;
				int num10 = 0;
				if (flag2)
				{
				}
			}
			int num11 = num12;
			int num13 = 0;
			num3 = num14;
			num3 += num11;
			num3 = num15;
			num3 = num16;
			num16 = num3;
			if (num16 != 9)
			{
				continue;
			}
			if (num16 == 0)
			{
			}
			num3 -= num17;
			if (num3 > num11)
			{
				if (num17 == 0)
				{
				}
				num3 -= num11;
				if (num18 == 0)
				{
					num11 = num19;
					num19 = num11;
				}
				num3 -= num19;
				int num20 = 0;
				num11 = num21;
				if (text == null)
				{
				}
				num3 = num22;
				if (text == null)
				{
				}
				int startIndex = 0;
				string text2 = text.Substring(startIndex, num3);
				if (!flag3)
				{
					break;
				}
				if (text != null)
				{
					int length = text.Length;
					int value = 0;
					((int*)num20)->m_value = value;
				}
				int num23 = 0;
				int num24 = 0;
				num3++;
				num25 -= num3;
				int num26 = 0;
				string text3 = text.Substring(num3, num25);
				num27 = 0;
				if (!flag4)
				{
					break;
				}
			}
		}
		int value2 = 0;
		((int*)num27)->m_value = value2;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000265")]
	[Address(RVA = "0x90B358", Offset = "0x90B358", VA = "0x90B358")]
	private static bool IsChunk(string line)
	{
		bool result = default;
		return result;
	}

	[Token(Token = "0x6000266")]
	[Address(RVA = "0x90A543", Offset = "0x90A543", VA = "0x90A543")]
	private void ParseFile(string[] text, string path)
	{
		//IL_0072: Expected Obj, but got I4
		int num = 0;
		int num2 = 0;
		num2++;
		bool flag = default;
		if (flag)
		{
		}
		bool flag2 = default;
		if (flag2)
		{
		}
		ulong num3 = default;
		if (num3 != 1 || num3 == 1)
		{
			string text2 = default;
			char start_char = text2.start_char;
		}
		int num4 = 0;
		if (num3 == 0)
		{
		}
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		if (num11 != 0)
		{
			int num13 = 0;
		}
		int num14 = 0;
		int num15 = 0;
		int num16 = 0;
		if (num3 == 0)
		{
		}
		int num17 = 0;
		int num18 = 0;
		int num19 = 0;
		Debug.LogError(0);
	}
}
