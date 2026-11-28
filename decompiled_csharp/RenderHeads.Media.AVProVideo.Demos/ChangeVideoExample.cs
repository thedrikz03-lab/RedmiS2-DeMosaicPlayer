using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo.Demos;

[Token(Token = "0x2000003")]
public class ChangeVideoExample : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000005")]
	public MediaPlayer mp;

	[Token(Token = "0x6000005")]
	[Address(RVA = "0x8FA047", Offset = "0x8FA047", VA = "0x8FA047")]
	public ChangeVideoExample()
	{
	}

	[Token(Token = "0x6000006")]
	[Address(RVA = "0x8FA06D", Offset = "0x8FA06D", VA = "0x8FA06D")]
	public void NewVideo(string filePath)
	{
	}

	[Token(Token = "0x6000007")]
	[Address(RVA = "0x8FA119", Offset = "0x8FA119", VA = "0x8FA119")]
	private void OnGUI()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
		}
		bool flag2 = default;
		if (!flag2)
		{
		}
	}
}
