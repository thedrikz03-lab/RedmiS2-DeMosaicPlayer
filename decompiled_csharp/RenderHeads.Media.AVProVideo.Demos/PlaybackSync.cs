using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo.Demos;

[Token(Token = "0x200000B")]
public class PlaybackSync : MonoBehaviour
{
	[Token(Token = "0x200000C")]
	private enum State
	{
		[Token(Token = "0x4000028")]
		Loading,
		[Token(Token = "0x4000029")]
		Playing,
		[Token(Token = "0x400002A")]
		Finished
	}

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000021")]
	public MediaPlayer _masterPlayer;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000022")]
	public MediaPlayer[] _slavePlayers;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000023")]
	public float _toleranceMs;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000024")]
	public bool _matchVideo;

	[FieldOffset(Offset = "0x19")]
	[Token(Token = "0x4000025")]
	public bool _muteSlaves;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000026")]
	private State _state;

	[Token(Token = "0x6000027")]
	[Address(RVA = "0x8FBF41", Offset = "0x8FBF41", VA = "0x8FBF41")]
	public PlaybackSync()
	{
	}

	[Token(Token = "0x6000028")]
	[Address(RVA = "0x8FBF75", Offset = "0x8FBF75", VA = "0x8FBF75")]
	private void Start()
	{
		int num = 0;
		num++;
		int num2 = 0;
		if (false)
		{
		}
	}

	[Token(Token = "0x6000029")]
	[Address(RVA = "0x8FC0AE", Offset = "0x8FC0AE", VA = "0x8FC0AE")]
	private void LateUpdate()
	{
		bool flag = default;
		if (flag)
		{
			int num = 0;
			num++;
			int num2 = 0;
		}
		int num3 = 0;
		int num4 = 0;
		num4++;
		if (num4 == 0)
		{
		}
		if (num4 == 0)
		{
		}
		int num5 = 0;
		num5++;
		int num6 = 0;
		num6++;
		if (num5 == 0)
		{
		}
		if (num5 == 0)
		{
		}
		int num7 = 0;
		while (num5 != 0)
		{
		}
		int num8 = 0;
		num8++;
		if (num5 == 0)
		{
		}
		if (num5 == 0)
		{
		}
		int num9 = 0;
		if (num5 == 0)
		{
		}
		if (num5 == 0)
		{
		}
		int num10 = 0;
		num10++;
		if (340 == 0)
		{
		}
		if (num10 == 0)
		{
		}
		int num11 = 0;
		num11++;
		if (num11 == 0)
		{
		}
		if (num11 == 0)
		{
		}
		int num12 = 0;
		num12++;
		while (340 == 0)
		{
		}
		if (340 == 0)
		{
		}
		bool flag2 = default;
		if (!flag2)
		{
		}
	}

	[Token(Token = "0x600002A")]
	[Address(RVA = "0x8FC72C", Offset = "0x8FC72C", VA = "0x8FC72C")]
	private bool IsAllVideosLoaded()
	{
		bool flag = default;
		while (!flag)
		{
		}
		int num = 0;
		int num2 = 0;
		num++;
		bool flag2 = default;
		while (true)
		{
			if (!flag2)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x600002B")]
	[Address(RVA = "0x8FC8C0", Offset = "0x8FC8C0", VA = "0x8FC8C0")]
	private static bool IsVideoLoaded(MediaPlayer player)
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
		if (num3 + 1 != 0)
		{
			int num4 = 0;
			num4++;
		}
		int num5 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600002C")]
	[Address(RVA = "0x8FC7C2", Offset = "0x8FC7C2", VA = "0x8FC7C2")]
	private static bool IsPlaybackFinished(MediaPlayer player)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			num2++;
		}
		int num3 = 0;
		/*Error: End of method reached without returning.*/;
	}
}
