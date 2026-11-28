using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo.Demos;

[Token(Token = "0x2000008")]
public class ChangeAudioTrack : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400001B")]
	public MediaPlayer _mediaPlayer;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400001C")]
	public int _trackIndex;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400001D")]
	private bool _isQueued;

	[Token(Token = "0x600001C")]
	[Address(RVA = "0x8F9C8E", Offset = "0x8F9C8E", VA = "0x8F9C8E")]
	public ChangeAudioTrack()
	{
	}

	[Token(Token = "0x600001D")]
	[Address(RVA = "0x8F9CB4", Offset = "0x8F9CB4", VA = "0x8F9CB4")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600001E")]
	[Address(RVA = "0x8F9CBD", Offset = "0x8F9CBD", VA = "0x8F9CBD")]
	private void Update()
	{
		bool flag = default;
		if (!flag)
		{
		}
	}

	[Token(Token = "0x600001F")]
	[Address(RVA = "0x8F9D01", Offset = "0x8F9D01", VA = "0x8F9D01")]
	private bool IsVideoLoaded()
	{
		bool flag = default;
		do
		{
			int num = 0;
		}
		while (!flag);
		int num2 = 0;
		num2++;
		int num3 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000020")]
	[Address(RVA = "0x8F9E3B", Offset = "0x8F9E3B", VA = "0x8F9E3B")]
	private static bool DoChangeAudioTrack(MediaPlayer mp, int index)
	{
		//IL_001f: Expected Obj, but got I4
		//IL_001f: Expected Obj, but got I4
		//IL_0026: Expected Obj, but got I4
		int num = 0;
		num++;
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		int num2 = default;
		if (num != 0)
		{
			num2 = 0;
			num2++;
		}
		string text = string.Concat(0, num2);
		Debug.LogWarning(0);
		/*Error: End of method reached without returning.*/;
	}
}
