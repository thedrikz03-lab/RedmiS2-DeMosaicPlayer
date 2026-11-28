using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo.Demos;

[Token(Token = "0x200000A")]
public class NativeMediaOpen : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000020")]
	public MediaPlayer player;

	[Token(Token = "0x6000023")]
	[Address(RVA = "0x8FBE08", Offset = "0x8FBE08", VA = "0x8FBE08")]
	public NativeMediaOpen()
	{
	}

	[Token(Token = "0x6000024")]
	[Address(RVA = "0x8FBE2E", Offset = "0x8FBE2E", VA = "0x8FBE2E")]
	private void Start()
	{
	}

	[Token(Token = "0x6000025")]
	[Address(RVA = "0x8FBE2F", Offset = "0x8FBE2F", VA = "0x8FBE2F")]
	private void OnGUI()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
	}

	[Token(Token = "0x6000026")]
	[Address(RVA = "0x8FBF40", Offset = "0x8FBF40", VA = "0x8FBF40")]
	private void Update()
	{
	}
}
