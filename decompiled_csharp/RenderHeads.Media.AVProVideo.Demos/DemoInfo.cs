using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo.Demos;

[Token(Token = "0x2000004")]
public class DemoInfo : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000006")]
	public string _title;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000007")]
	[Multiline]
	public string _description;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000008")]
	public MediaPlayer _media;

	[Token(Token = "0x6000008")]
	[Address(RVA = "0x8FA1D8", Offset = "0x8FA1D8", VA = "0x8FA1D8")]
	public DemoInfo()
	{
	}
}
