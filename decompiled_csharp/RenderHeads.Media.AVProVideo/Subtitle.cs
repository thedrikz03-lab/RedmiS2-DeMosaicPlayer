using Cpp2IlInjected;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x200004C")]
public class Subtitle
{
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40001DE")]
	public int index;

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40001DF")]
	public string text;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001E0")]
	public int timeStartMs;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40001E1")]
	public int timeEndMs;

	[Token(Token = "0x60002B5")]
	[Address(RVA = "0x919B4E", Offset = "0x919B4E", VA = "0x919B4E")]
	public Subtitle()
	{
	}

	[Token(Token = "0x60002B6")]
	[Address(RVA = "0x919B74", Offset = "0x919B74", VA = "0x919B74")]
	public bool IsBefore(float time)
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60002B7")]
	[Address(RVA = "0x919B9E", Offset = "0x919B9E", VA = "0x919B9E")]
	public bool IsTime(float time)
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}
}
